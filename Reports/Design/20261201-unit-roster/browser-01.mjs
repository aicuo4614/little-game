const task = await taskSpace('unit roster visual review');
const page = task.page('p1');
await page.goto('https://assetstorev1-prd-cdn.unity3d.com/key-image/ffe5546d-f7a7-4ea5-b57a-b6bb1a0fe2d7.jpg');
console.log({spaceId:task.spaceId,page:page.label});
console.log(await page.screenshot({path:'E:/Project/little-game/Reports/Design/20261201-unit-roster/elves-official-preview.png'}));
