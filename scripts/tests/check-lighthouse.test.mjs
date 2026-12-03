import assert from 'node:assert/strict'
import { spawnSync } from 'node:child_process'
import { mkdtempSync, rmSync, writeFileSync } from 'node:fs'
import { tmpdir } from 'node:os'
import { join } from 'node:path'
import { test } from 'node:test'
import { fileURLToPath } from 'node:url'

const gate = fileURLToPath(new URL('../check-lighthouse.mjs', import.meta.url))

function check(t, modify) {
  const dir = mkdtempSync(join(tmpdir(), 'sui-lighthouse-'))
  t.after(() => rmSync(dir, { recursive: true, force: true }))
  const metrics = {
    firstContentfulPaint: 100, largestContentfulPaint: 200, interactive: 400,
    totalBlockingTime: 0, cumulativeLayoutShift: 0, speedIndex: 200,
  }
  const resources = ['total', 'script', 'stylesheet', 'font', 'image', 'third-party']
    .map(resourceType => ({ resourceType, transferSize: 0, requestCount: 0 }))
  Object.assign(resources[0], { transferSize: 100, requestCount: 1 })
  const audits = { metrics: { details: { items: [metrics] } }, 'resource-summary': { details: { items: resources } } }
  modify?.({ metrics, resources, audits })
  const categories = Object.fromEntries(['performance', 'accessibility', 'best-practices', 'seo'].map(key => [key, { score: 1 }]))
  const report = join(dir, 'report.json')
  writeFileSync(report, JSON.stringify({ categories, audits }))
  return spawnSync(process.execPath, [gate, report], { encoding: 'utf8' })
}

test('complete measurements allow zero blocking time, layout shift and unused resources', t => {
  const result = check(t)
  assert.equal(result.status, 0, result.stderr)
})

for (const [label, modify, expected] of [
  ['missing speed index', ({ metrics }) => delete metrics.speedIndex, /speed-index/],
  ['zero paint', ({ metrics }) => { metrics.largestContentfulPaint = 0 }, /largest-contentful-paint/],
  ['missing resource summary', ({ audits }) => delete audits['resource-summary'], /total.transferSize/],
  ['missing resource row', ({ resources }) => resources.pop(), /third-party.requestCount/],
  ['missing size', ({ resources }) => delete resources[1].transferSize, /script.transferSize/],
  ['excess CSS', ({ resources }) => { resources[2].transferSize = 80 * 1024 + 1 }, /stylesheet.transferSize/],
  ['excess requests', ({ resources }) => { resources[0].requestCount = 31 }, /total.requestCount/],
]) {
  test(label, t => {
    const result = check(t, modify)
    assert.equal(result.status, 1)
    assert.match(result.stderr, expected)
  })
}
