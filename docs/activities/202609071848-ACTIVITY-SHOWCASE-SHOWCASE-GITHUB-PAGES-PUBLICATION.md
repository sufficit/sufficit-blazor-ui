# Publication of the display at GitHub Pages

Status: completed. User authorization: adjust, commit and push directly on main and deliver the public link for testing.

## Result

Published site: https://sufficit.github.io/sufficit-blazor-ui/

- 02ecf3e commit: display implementation, themes, component contracts, documentation, workflow Pages and CodeQL alignment.
- Commit 98128e7: four regenerated visual references in GitHub's runner.
- This record and the links in README/runbook are the final documentary update.

CodeQL init/analyze use the same SHA as the 4.37.9 tag. Dependabot now groups CodeQL actions; the old PRs 14 and 15 were automatically closed after the changes entered the main. No force-push was used.

GitHub Pages was created via API with built_type=workflow; HTTPS is active. There was no NuGet publication. The window deploy is independent of the package release.

## Verification

- validated YAML; SHA of annotated tag CodeQL confirmed; 548 local tests have passed.
- Pages: https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34163712273 completed build, static tests and successful deploy.
- CodeQL: https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34163712446 successfully concluded.
- The first Chromium Server comparison revealed a difference of 18 px at the time of a local capture versus runner. The image was inspected and the recapture performed by the existing flow in the IC environment, preserving tolerance.
- Recapture: https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34163967306 passed all jobs and recorded the references on the main.
- Later normal comparison, no update mode: https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34164207611 passed CSS, build, component tests, package, Chromium, Firefox, WebKit and Lighthouse. Publication NuGet was correctly ignored, without tag.
- Browser in public URL: HTTP 200, 68 component links, SUIButton page with direct charge, persistent dark theme, mobile 390 px without overflow and no JavaScript error. Local capture at artifacts/catalog-implementation/public-deployment.png.

The temporary publication plan was closed and removed after these validations. The operation procedure is in ../RUNBOOK-SHOWCASE-PAGES.md.
