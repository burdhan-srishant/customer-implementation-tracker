import assert from 'node:assert/strict';
import { chromium } from 'playwright';

const url = process.env.TRACKER_DEMO_URL ?? 'http://127.0.0.1:8737/';
const browser = await chromium.launch({ executablePath: process.env.TRACKER_BROWSER_EXECUTABLE || undefined });
const assertFocus = async (page, id) => {
  await page.waitForFunction(expected => document.activeElement?.id === expected, id);
};
try {
  for (const width of [1280, 375, 320]) {
    const page = await browser.newPage({ viewport: { width, height: 840 }, reducedMotion: 'reduce', hasTouch: width < 500 });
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
    assert.equal(await page.getByRole('button', { name: 'Complete: Configure single sign-on' }).count(), 0);
    assert.equal(await page.locator('#milestone-identity .overdue-label').innerText(), 'Overdue launch gate');
    const resolve = page.getByRole('button', { name: /Resolve blocker:/ });
    await resolve.focus();
    await resolve.press('Enter');
    await assertFocus(page, 'blockers-title');
    assert.match(await ticket.innerText(), /At risk/);
    await page.getByLabel('Show milestones').selectOption('Actionable');
    assert.equal(await page.locator('#milestone-uat').count(), 0);
    const complete = page.getByRole('button', { name: 'Complete: Configure single sign-on' });
    await complete.focus();
    await complete.press('Enter');
    await assertFocus(page, 'milestone-filter');
    assert.match(await ticket.innerText(), /On track/);
    await page.getByRole('button', { name: 'Start: Customer acceptance testing' }).click();
    assert.equal(await page.locator('#milestone-uat .flag').innerText(), 'In progress');
    await page.getByLabel('Switch customer').selectOption('cedar');
    await page.getByRole('heading', { level: 1, name: 'Cedar Freight' }).waitFor();
    assert.match(await ticket.innerText(), /On track/);
    assert.match(await page.getByRole('heading', { name: 'What moves next' }).locator('..').innerText(), /Validate dispatch data/);
    await page.getByLabel('Switch customer').selectOption('quarry');
    await page.getByRole('heading', { level: 1, name: 'Quarry Learning' }).waitFor();
    assert.match(await ticket.innerText(), /Ready/);
    assert.match(await page.locator('.progress-label').innerText(), /3 \/ 3/);
    assert.match(await page.getByRole('heading', { name: 'Open blockers' }).locator('..').innerText(), /No open blockers/);
    await page.getByLabel('Show milestones').selectOption('Complete');
    assert.equal(await page.locator('.timeline li').count(), 3);
    await page.getByLabel('Switch customer').selectOption('northstar');
    assert.match(await ticket.innerText(), /On track/);
    assert.equal(await page.locator('#milestone-uat .flag').innerText(), 'In progress');
    const reset = page.getByRole('button', { name: 'Reset this customer' });
    await reset.focus();
    await reset.press('Enter');
    await assertFocus(page, 'milestone-filter');
    assert.match(await ticket.innerText(), /Blocked/);
    assert.equal(await page.locator('#milestone-uat .flag').innerText(), 'Waiting');
    assert.equal(await page.evaluate(() => document.documentElement.scrollWidth <= innerWidth), true);
    assert.deepEqual(errors, []);
    console.log('Passed tracker browser smoke at ' + width + 'px');
    await page.close();
  }
} finally {
  await browser.close();
}
