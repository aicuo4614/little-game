const task = await taskSpace(3);
const page = task.page("p1");
console.log(await page.url());
await page.goto("http://127.0.0.1:4174/combat/skills.html");
console.log(await page.snapshot({scope:"full_page"}));
