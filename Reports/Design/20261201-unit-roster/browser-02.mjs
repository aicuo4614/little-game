const task=await taskSpace(1);const page=task.page('p1');
for(const [key,url] of [
 ['sea','https://www.meshtint.com/cdn/shop/files/UltimateShop-1-Square_1000x1000.png?v=1756199475'],
 ['beasts','https://www.meshtint.com/cdn/shop/products/Monsters-Ultimate-Pack-03_1000x1000.png?v=1609851647'],
 ['fish-man','https://www.meshtint.com/cdn/shop/files/Fish-Man-Cute_1000x1000.png?v=1707464620']]) {
 await page.goto(url);
 console.log(await page.screenshot({path:`E:/Project/little-game/Reports/Design/20261201-unit-roster/${key}-official-preview.png`}));
}
