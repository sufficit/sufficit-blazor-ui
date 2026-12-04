# Runbook — release do pacote SUI

## Pré-condições

- worktree limpa e commit alvo presente em `main`;
- `CHANGELOG.md` atualizado e migrações incompatíveis documentadas;
- versão no padrão Sufficit `2.yy.MMdd.HHmm` UTC (formato do Identity.Core, major 2);
- política Trusted Publishing no NuGet para `sufficit/sufficit-blazor-ui`,
  arquivo `build.yml`, environment `production`, autorizando publicar novas versões
  de `Sufficit.Blazor.UI`;
- gates de build, componentes, navegador e pacote aprovados.

## Autenticação do dia a dia

`build.yml` usa `NuGet/login` fixado por commit e autenticação OIDC do GitHub.
A permissão `id-token: write` existe somente nos jobs de publicação e de
verificação explícita de login. O login ocorre depois da validação do pacote,
imediatamente antes do push; a chave temporária não é registrada em logs nem
armazenada como secret. Não há fallback para `secrets.NUGET_API_KEY` na publicação.

Configure a variável Actions `NUGET_USER` com o nome do usuário NuGet que
**criou a política** (não email nem necessariamente o proprietário do pacote).
A variável é obrigatória e não tem fallback: o proprietário público `sufficit`
não foi reconhecido como criador no teste de autenticação. Sem essa variável,
o workflow falha explicitamente antes de solicitar a credencial. A política deve corresponder a:

- Repository Owner: `sufficit`;
- Repository: `sufficit-blazor-ui`;
- Workflow File: `publish.yml`;
- Environment: `production` (também configurado nos jobs de login e publicação);
- Escopos: *Push new packages and package versions* **e** *Unlist or relist
  package versions* (o job de limpeza usa a mesma credencial).

O NuGet valida o arquivo de workflow **onde o token OIDC é gerado**, não quem
disparou a execução. Por isso todo job que chama `NuGet/login` fica em
`publish.yml`; os gates moram em `build.yml` e são reusados via `workflow_call`.
Um job de login declarado no workflow reusável reportaria `build.yml` e falharia
com `HTTP 401 Workflow mismatch`.

Para validar somente a troca OIDC, sem gerar/publicar pacote adicional:

```bash
gh workflow run publish.yml --repo sufficit/sufficit-blazor-ui --ref main \
  -f verify-auth=true
```

A execução manual com essa opção não roda os demais gates nem publica pacotes.
As publicações por tag continuam exigindo todos os gates. Uma política ausente,
perfil incorreto ou escopo insuficiente deve falhar explicitamente no login.
Referência: https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing

## Publicação

1. Gere uma versão UTC normalizada, valide-a e crie a tag do commit aprovado:

   ```bash
   package_version="$(python3 scripts/release_version.py)"
   git tag -a "v$package_version" -m "Sufficit.Blazor.UI $package_version"
   git push origin "v$package_version"
   ```

2. `Build` valida a data real e rejeita SemVer legado/Debug. O empacotamento
   recebe `/p:VersionSuffix="$SUI_PACKAGE_VERSION"`, mantendo versão do pacote,
   assembly e arquivo iguais. Não usar `/p:Version` isoladamente.
3. Após os gates de .NET 10, bUnit, Playwright/axe e Lighthouse, o job
   `Publish tagged package` recria, inspeciona e testa o pacote em consumidores
   mínimos antes do push. Push em `main` não publica NuGet.
4. Confira a versão publicada e atualize os consumidores com uma versão exata
   e seus lockfiles. O prefixo `1` não implica suporte aos TFMs históricos.

Debug permanece `2.99.0.0`. Release/Packing locais usam o relógio UTC; builds
CI sem tag validam um pacote com timestamp sem publicá-lo. O NuGet normaliza
zeros: `2.26.0908.0005` equivale a `2.26.908.5`. Não há sufixo prerelease neste
contrato; validar antes da publicação com pacote local.

## Verificação

- confira versão, TFMs, CSS global/isolation e módulos `.razor.js`;
- execute `python3 -m unittest discover -s scripts -p 'test_*.py'`;
- execute `scripts/validate-package.sh <arquivo.nupkg>`;
- instale a versão exata em um consumidor e registre a evidência da release.

## Record a listed release

From an up-to-date main checkout, finalize each successful Publish run. Pass
its tag and GitHub Actions run ID. The script checks the NuGet nuspec and
registration, validates the tag revision and six browser/theme results, and
writes the versioned accessibility report to the showcase. It advances the
package validation baseline for newer stable releases. If NuGet is still
indexing, repeat the command after the registration lists the version.

```bash
python3 scripts/finalize_release.py "$release_tag" --run "$publish_run_id"
dotnet restore src/Sufficit.Blazor.UI.csproj --no-cache --force --locked-mode
dotnet pack src/Sufficit.Blazor.UI.csproj -c Release --no-restore
```

Review and commit the generated report and project diff on main. Pages
serves the report at `accessibility/<normalized-version>.html`. For releases
predating the evidence artifacts, run the two catalog axe tests on each
engine against the exact tagged application, setting `GITHUB_SHA` to the
tag commit and `SUI_AXE_REPORT_DIR` to an empty directory. Pass that
directory with `--evidence` instead of `--run`.

## Update release dependency locks

The build, package inspection, and publication jobs restore the library
with `src/packages.lock.json` in locked mode. After an intentional NuGet
dependency change, regenerate and verify the lock before committing it.

```bash
dotnet restore src/Sufficit.Blazor.UI.csproj --force-evaluate
dotnet restore src/Sufficit.Blazor.UI.csproj --locked-mode
```

The Lighthouse gate installs its own toolchain with
`npm ci --prefix scripts/lighthouse`. For an intentional Lighthouse
dependency update, update its manifest and regenerate
`scripts/lighthouse/package-lock.json` with
`npm install --prefix scripts/lighthouse --package-lock-only`. Use the
installed `scripts/lighthouse/node_modules/.bin/lighthouse` for local audits.

## Corrigir versões antigas

NuGet.org não permite exclusão permanente por numeração incorreta. Deslistar
remove a descoberta normal e preserva restauração por versão exata:
https://learn.microsoft.com/en-us/nuget/nuget-org/policies/deleting-packages

O job manual `unlist-legacy`, em `publish.yml`, é limitado ao pacote
`Sufficit.Blazor.UI` e às versões `1.27.0`, `1.28.0`, `2.0.0`, `2.1.1`, `2.2.1`.
Primeiro publique uma substituta no padrão corporativo. Informe `replacement`;
`apply=false` apenas consulta, `apply=true` deslista. A credencial é a mesma
credencial OIDC de curta duração da publicação — a política de Trusted
Publishing precisa incluir o escopo *Unlist or relist package versions*, senão
o `DELETE` responde `HTTP 403`. Não há `NUGET_API_KEY` de vida longa no
repositório.

```bash
gh workflow run publish.yml --repo sufficit/sufficit-blazor-ui --ref main \
  -f unlist-legacy=true -f replacement=<2.yy.MMdd.HHmm> -f apply=false
```

O script rejeita substituta ausente ou não listada. Depois confira
`listed=false` no catálogo NuGet, considerando o atraso de indexação. Versões
corporativas anteriores não entram na operação.

Deslistar não afeta ranges flutuantes: `dotnet restore` resolve versões não
listadas quando são as mais altas do range (verificado em 2026-09-11 com
pacotes públicos). Por isso a linha corporativa usa major 2: `2.yy.MMdd.HHmm`
ordena acima de todas as legadas e `2.*` resolve sempre o calendário mais
recente. Os pacotes `1.26.*` publicados em agosto/setembro de 2026 ficam como
histórico. Não apague caches locais para simular remoção remota.

## Higiene após integrar

Toda worktree criada em `.worktrees/` para uma entrega deve ser removida
assim que o ramo entrar em `main` (`git worktree remove .worktrees/<nome>` e
`git branch -D <ramo>`). Worktree órfã carrega `bin/`, `obj/` e
`node_modules/` próprios e esconde arquivos não rastreados; em 2026-09-11
foram encontradas 16 já integradas.

## Falha e recuperação

Não reutilize versões já publicadas. Corrija e gere outro timestamp; releases
no mesmo minuto devem aguardar o minuto seguinte. Política OIDC inválida bloqueia publicação; a limpeza ainda requer uma chave
API com escopo Unlist. Falha de autenticação não equivale a pacote publicado ou deslistado. Se a falha ocorreu
antes do push, confirme a ausência no NuGet antes de corrigir a tag.
