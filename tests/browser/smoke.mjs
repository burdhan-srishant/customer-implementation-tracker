import assert from 'node:assert/strict';
import { chromium } from 'playwright';

const url = process.env.TRACKER_DEMO_URL ?? 'http://127.0.0.1:8737/';
const browser = await chromium.launch({ executablePath: process.env.TRACKER_BROWSER_EXECUTABLE || undefined });
try {
  for (const width of [1280, 375]) {
    const page = await browser.newPage({ viewport: { width, height: 840 }, reducedMotion: 'reduce' });
    const errors = [];
    page.on('pageerror', error => errors.push(error.message));
    page.on('response', response => {
      if (response.url().startsWith(url) && response.status() >= 400) errors.push(response.url());
    });
    await page.goto(url);
    await page.getByRole('heading', { level: 1, name: 'Northstar Clinics' }).waitFor();
    const ticket = page.locator('.launch-ticket');
    assert.match(await ticket.innerText(), /Blocked/);
    assert.equal(await page.locator('#milestone-uat .flag').innerText(), 'Waiting');
    assert.match(await page.getByRole('heading', { name: 'Open blockers' }).locator('..').innerText(), /role mapping/);
    assert.equal(await page.getByRole('list', { name: 'Milestone status map' }).getByRole('link').count(), 5);
    await page.getByRole('link', { name: /03 Customer acceptance testing/ }).click();
    assert.equal(new URL(page.url()).hash, '#milestone-uat');
    await page.getByLabel('Switch customer').selectOption('cedar');
    await page.getByRole('heading', { level: 1, name: 'Cedar Freight' }).waitFor();
    assert.match(await ticket.innerText(), /On track/);
    assert.match(await page.getByRole('heading', { name: 'What moves next' }).locator('..').innerText(), /Validate dispatch data/);
    await page.getByLabel('Switch customer').selectOption('quarry');
    await page.getByRole('heading', { level: 1, name: 'Quarry Learning' }).waitFor();
    assert.match(await ticket.innerText(), /Ready/);
    assert.match(await page.locator('.progress-label').innerText(), /3 \/ 3/);
    assert.match(await page.getByRole('heading', { name: 'Open blockers' }).locator('..').innerText(), /No open blockers/);
    assert.equal(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth), true);
    assert.deepEqual(errors, []);
    console.log('Passed tracker browser smoke at ' + width + 'px');
    await page.close();
  }
} finally {
  await browser.close();
}
