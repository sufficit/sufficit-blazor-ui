import { readFile, writeFile, readdir, mkdir } from "node:fs/promises";
import { brotliCompressSync, gzipSync, constants as zlibConstants } from "node:zlib";
import { fileURLToPath } from "node:url";
import path from "node:path";
import process from "node:process";
import { bundle } from "lightningcss";

const scriptDirectory = path.dirname(fileURLToPath(import.meta.url));
const repositoryRoot = path.resolve(scriptDirectory, "..");
const entryPath = path.join(repositoryRoot, "src", "styles", "sui-entry.css");
const outputPath = path.join(repositoryRoot, "src", "wwwroot", "sufficit-ui.css");
const checkOnly = process.argv.includes("--check");

const budgets = {
  // Ratcheted 2026-12-09 for the consumer-migration wave (Fleet on SUI): form rhythm,
  // responsive-drawer pre-script rules, SUIFactList, selectable/accent SUIChip.
  // Measured 67,739 / 12,310 / 10,741 B; budgets = measured x 1.03 rounded up.
  // Soft buttons add 235 B raw / 41 B gzip after removing redundant rules.
  // Includes viewport-safe autocomplete and semantic action contrasts (2026-09 review).
  // Includes the accessible responsive drawer, focus-safe full-screen mode,
  // safe-area handling, navigation overlay states, and the opt-in labelled
  // mobile-table presentation. The package-level ceiling remains 56 KiB.
  // Button label flex/alignment adds 60 B raw; wrapping uses the existing root policy.
  // Shared pressed feedback and tonal border; compressed budget remains below 10 KiB.
  // Headroom rule: measured × 1.03 rounded up (see AssetBudgetTests). Measured
  // 2026-09-18 (toast host stack + tone variants + action button): raw 56,202 /
  // gzip 10,336 / brotli 9,009 B. Raw headroom is now 198 B (0.35%); next
  // addition that crosses the measured×1.03 line must ratchet the ceiling in a
  // dedicated change or shave bytes elsewhere. The package-level ceiling
  // follows AssetBudgetTests (58,624 / 11,008 / 9,472 B as of 2026-10-01).
  // Raised 2026-09-23 for the SUISection rhythm (default gap between stacked
  // sections + attached seam): the element carried no style at all, so every
  // page had to re-add its own margin and forgetting it left cards touching.
  // Cost +310 B raw / +80 B gzip / +80 B brotli; measured 56,512 / 10,416 /
  // 9,089 B. Kept under the AssetBudgetTests ceilings (57,344 / 10,496 / 9,216)
  // so this script still fails before CI does.
  // Ratcheted 2026-10-01 for the .sui-datetime__token nowrap rule (each
  // date/time token never breaks internally, while the spaces between tokens
  // keep their soft-wrap opportunities): measured 56,780 / 10,480 / 9,128 B,
  // within the budgets below and under the AssetBudgetTests ceilings
  // (58,624 / 11,008 / 9,472), so this script still fails before CI does.
  // Ratcheted 2026-10-04 for the design-consolidation stages: state tints,
  // focus/motion/nav tokens and the L2 inline-style -> class migration
  // (strict-CSP safe; component markup shrinks as CSS grows). Measured
  // 58,993 / 10,848 / 9,476 B. Kept under the AssetBudgetTests ceilings
  // (60,928 / 11,264 / 9,984) so this script still fails before CI does.
  // Ratcheted 2026-10-04 (stage F1/F4) for the cascading density token:
  // control heights/paddings now derive from --sui-density-scale via calc().
  // Measured 59,213 / 10,877 / 9,490 B; gzip/brotli still fit the previous
  // script budgets, only raw moved.
  // Ratcheted 2026-10-25 for SUISection Flat (divider rule with the section
  // gap on both sides, secondary overline title): +218 B raw. Measured
  // 59,609 / 10,921 / 9,557 B, under the AssetBudgetTests ceilings
  // (60,928 / 11,264 / 9,984), so this script still fails before CI does.
  // Ratcheted 2026-10-28 for consumer-migration field states: the warning
  // message (shares the error rule, tone override only), the "(opcional)"
  // label marker and the monospace input: +193 B raw. Component-only rules
  // (checkbox description, rich tooltip) went to CSS isolation instead.
  // Under the AssetBudgetTests ceilings (60,928 / 11,264 / 9,984).
  // Ratcheted 2026-10-28 for strict CSP (style-src-attr 'none'): values SUI
  // used to write as style="…" became classes (SUISection gap 0-6, SUIText
  // tones that must beat .sui-text) or CSSOM custom properties with CSS
  // fallbacks (skeleton size, capped nav collapse). Measured 60,770 / 11,104 /
  // 9,674 B; raw now sits at the AssetBudgetTests ceiling, so the next rule
  // must shave bytes elsewhere or ratchet both in a dedicated change.
  // Ratcheted 2026-10-28 for SUISection ToneValue (danger/warning border and
  // title, one shared --tone class) and the header decision row (actions wrap
  // under the copy below 16rem instead of squeezing it): +481 B raw.
  // Measured 61,251 / 11,193 / 9,765 B, under the AssetBudgetTests ceilings
  // (63,232 / 11,776 / 10,240), so this script still fails before CI does.
  // 2026-11-16: keep passive snackbar feedback clear of active save/cancel bars.
  // Adds 89 B raw; retain a stricter ceiling than AssetBudgetTests (63,232 B).
  // Indeterminate progress adds transform-only motion and a reduced-motion fallback.
  // Keep bundle ceilings aligned with the existing package AssetBudgetTests limits.
  // 2026-11-17: opt-in full-label chip wrapping adds 642 B raw / 114 B gzip /
  // 94 B Brotli. Measured 63,741 / 11,640 / 10,139 B. Only raw crosses the
  // previous ceiling; apply the documented 3% rule rounded to 256 B.
  // 2026-11-23: SUIArtwork (generated decorative layer: host box, calm masks,
  // hover drift) and the SUICard Glass surface add 1,108 B raw / 186 B gzip /
  // 188 B Brotli. Measured 64,849 / 11,826 / 10,327 B; documented 3% rule
  // rounded up to 256 B.
  // 2026-12-09 (second wave, sufficit-blazor adoption gaps): SUITable stacking by
  // container width (the stacked rules repeated under @container: a container
  // query cannot share the @media block), quiet/neutral SUIAlert, plain,
  // described and phone-full-width SUIButton, SUIText truncate/nowrap and dense
  // SUISection: +2,606 B raw / +367 B gzip. Measured 71,128 / 12,811 / 11,145 B;
  // raised minimally to the next 256 B, brotli unchanged.
  // 2026-12-10 (release C, sufficit-blazor shell and helpers): SUIBreadcrumbs (trail,
  // CSS separators, phone collapse), SUISlider, SUIScrollArea, SUIAppBar HideOnScroll,
  // SUIDrawer rail column, SUIFact hint line and the pressed SUIIconButton: +2,906 B raw /
  // +527 B gzip / +464 B brotli, all zero-specificity :where() defaults. Measured
  // 74,034 / 13,338 / 11,605 B; raised minimally to the next 256 B.
  // 2026-12-10 (release C follow-up): the rail's pre-script width (64px fallback) and
  // SUIDrawer FullScreenOnPhone (full-screen sheet and page lock only below 600px):
  // +330 B raw / +45 B gzip / +39 B brotli. Measured 74,364 / 13,383 / 11,644 B;
  // raised minimally to the next 256 B, gzip and brotli unchanged.
  // 2026-12-12: the opt-in full-width app bar owns the drawer and content grid.
  // Measured 75,517 / 13,564 / 11,821 B. .NET gzip measures 13,571 B.
  raw: 77_824,
  gzip: 14_080,
  brotli: 12_288,
};

const result = bundle({
  filename: entryPath,
  minify: true,
  sourceMap: false,
});
const generated = result.code;
const sizes = {
  raw: generated.byteLength,
  gzip: gzipSync(generated, { level: 9 }).byteLength,
  brotli: brotliCompressSync(generated, {
    params: {
      [zlibConstants.BROTLI_PARAM_QUALITY]: 11,
    },
  }).byteLength,
};

for (const [kind, size] of Object.entries(sizes)) {
  if (size > budgets[kind]) {
    throw new Error(`CSS ${kind} budget exceeded: ${size} > ${budgets[kind]} bytes`);
  }
}

if (checkOnly) {
  const committed = await readFile(outputPath);
  if (!committed.equals(generated)) {
    throw new Error("src/wwwroot/sufficit-ui.css is stale; run npm run build:css");
  }
} else {
  await writeFile(outputPath, generated);
}

// Preserve legacy asset URLs from the same authoring tree.
const sourceDirectory = path.join(repositoryRoot, "src", "styles");
const legacyDirectory = path.join(repositoryRoot, "src", "wwwroot", "styles");
await mkdir(legacyDirectory, { recursive: true });
for (const file of await readdir(sourceDirectory)) {
  if (!file.endsWith(".css")) continue;
  const source = await readFile(path.join(sourceDirectory, file));
  const destination = path.join(legacyDirectory, file);
  if (checkOnly) {
    const current = await readFile(destination);
    if (!source.equals(current)) throw new Error(`Legacy CSS is stale: ${file}`);
  } else await writeFile(destination, source);
}

process.stdout.write(`${checkOnly ? "checked" : "generated"} sufficit-ui.css `
  + `(raw=${sizes.raw}, gzip=${sizes.gzip}, brotli=${sizes.brotli})\n`);
