const task = await taskSpace("little-game full roster authoring handbook review");
const page = task.page("p1");
await page.goto("http://localhost:4173/Handbook/combat/skills.html");
console.log({taskSpaceId: task.spaceId, page: page.label});
console.log(await page.snapshot({scope:"full_page"}));
