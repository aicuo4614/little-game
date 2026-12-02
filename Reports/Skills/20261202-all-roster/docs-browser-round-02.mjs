const task = await taskSpace(3);
const page = task.page("p1");
await page.goto("http://localhost:4173/combat/skills.html");
console.log(await page.snapshot({scope:"full_page"}));
