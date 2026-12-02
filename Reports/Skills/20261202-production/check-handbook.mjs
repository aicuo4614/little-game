const task = await taskSpace("little-game skill production handbook");
const page = task.page("p1");
await page.goto("http://127.0.0.1:4173/combat/skills");
console.log({ spaceId: task.spaceId, snapshot: await page.snapshot() });
await page.evaluate(() => document.getElementById("人工调整入口")?.scrollIntoView());
console.log({ screenshot: await page.screenshot({ path: "E:/Project/little-game/Reports/Skills/20261202-production/handbook-layout.png" }) });
