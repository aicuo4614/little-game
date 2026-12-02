const task = await taskSpace(3);
const page = task.page("p1");
await page.evaluate(() => [...document.querySelectorAll("h2")].find(h => h.textContent.includes("人工调整入口")).scrollIntoView());
console.log(await page.screenshot({path:"E:/Project/little-game/Reports/Skills/20261202-all-roster/handbook-skills.png"}));
console.log(await page.evaluate(() => ({width:innerWidth, documentWidth:document.documentElement.scrollWidth, text:document.querySelector("main").innerText})));
