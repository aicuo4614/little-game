const task=await taskSpace(1);const page=task.page('p1');
await page.goto('https://assetstorev1-prd-cdn.unity3d.com/key-image/fe9a4c8a-e07e-4445-8d40-cb08467fa9a3.jpg');
console.log(await page.screenshot({path:'E:/Project/little-game/Reports/Design/20261201-unit-roster/orcs-official-preview.png'}));
