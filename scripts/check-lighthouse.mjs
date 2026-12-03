#!/usr/bin/env node
// Gates a Lighthouse JSON report against the committed thresholds.
// Usage: node scripts/check-lighthouse.mjs <report.json>
//
// Category scores guard the overall experience; the metric assertions guard the
// numbers a category score can hide, and the budget audit guards payload growth.
// Raising a threshold requires a reason in the pull request, not a quiet edit.

import { readFile } from 'node:fs/promises'

const CATEGORY_THRESHOLDS = {
  // Timing-driven, so it keeps a little headroom for runner variance.
  performance: 0.95,
  // Deterministic audits: the catalog scores a clean 1.0 and must keep it.
  accessibility: 1.0,
  'best-practices': 1.0,
  seo: 1.0,
}

const [budget] = JSON.parse(await readFile(new URL('../eng/lighthouse-budget.json', import.meta.url), 'utf8'))

const reportPath = process.argv[2]
if (!reportPath) {
  console.error('usage: node scripts/check-lighthouse.mjs <report.json>')
  process.exit(2)
}

const report = JSON.parse(await readFile(reportPath, 'utf8'))
const failures = []

for (const [category, threshold] of Object.entries(CATEGORY_THRESHOLDS)) {
  const score = report.categories?.[category]?.score
  if (!Number.isFinite(score) || score < 0 || score > 1) {
    failures.push(`category ${category}: missing from the report`)
    continue
  }

  if (score < threshold) {
    failures.push(`category ${category}: ${score.toFixed(2)} < ${threshold}`)
  }
}

const metrics = report.audits?.metrics?.details?.items?.[0] ?? {}
const measurements = []
const timings = [...budget.timings, { metric: 'speed-index', budget: 2000 }]
for (const { metric, budget: limit } of timings) {
  const key = metric.replace(/-([a-z])/g, (_, letter) => letter.toUpperCase())
  const value = metrics[key]
  measurements.push(`  ${metric}: ${value}`)
  const zeroAllowed = metric === 'total-blocking-time' || metric === 'cumulative-layout-shift'
  if (!Number.isFinite(value) || value < 0 || (value === 0 && !zeroAllowed)) {
    failures.push(`metric ${metric}: missing or invalid measurement`)
  } else if (value > limit) {
    failures.push(`metric ${metric}: ${value} > ${limit}`)
  }
}

// Lighthouse 12 supplies actual bytes and counts in its resource summary.
const resources = report.audits?.['resource-summary']?.details?.items
for (const [limits, field, multiplier] of [
  [budget.resourceSizes, 'transferSize', 1024],
  [budget.resourceCounts, 'requestCount', 1],
]) {
  for (const { resourceType, budget: limit } of limits) {
    const rows = Array.isArray(resources) ? resources.filter(row => row?.resourceType === resourceType) : []
    const value = rows.length === 1 ? rows[0][field] : null
    if (!Number.isSafeInteger(value) || value < 0 || (resourceType === 'total' && value === 0)) {
      failures.push(`resource ${resourceType}.${field}: missing or invalid measurement`)
    } else if (value > limit * multiplier) {
      failures.push(`resource ${resourceType}.${field}: ${value} > ${limit * multiplier}`)
    }
  }
}

const summary = Object.entries(report.categories ?? {})
  .map(([name, category]) => `${name}=${category.score}`)
  .join(' ')

if (failures.length > 0) {
  console.error(`lighthouse gate failed (${summary})`)
  for (const failure of failures) console.error(`  - ${failure}`)
  process.exit(1)
}

console.log(`lighthouse gate passed: ${summary}`)
console.log(measurements.join('\n'))
