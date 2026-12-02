import { readdir, readFile, access } from 'node:fs/promises';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { groups } from './catalog.mjs';
const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..');
const docs = path.join(root, 'Docs/Handbook');
const errors = [];
let count = 0;
async function scan(dir) {
  for (const entry of await readdir(dir, { withFileTypes: true })) {
    if (entry.name === 'public') continue;
    const file = path.join(dir, entry.name);
    if (entry.isDirectory()) { await scan(file); continue; }
    if (!file.endsWith('.md')) continue;
    count++;
    const text = await readFile(file, 'utf8');
    const targets = [...text.matchAll(/\]\(([^)]+)\)|\bsrc="([^"]+)"/g)].map(m => m[1] || m[2]);
    for (const raw of targets) {
      if (/^(https?:|mailto:|#)/.test(raw)) continue;
      const target = raw.split('#')[0];
      let location = target.startsWith('/') ? path.join(docs, 'public', target) : path.resolve(path.dirname(file), target);
      if (!path.extname(location)) location += '.md';
      try { await access(location); } catch { errors.push(`${path.relative(docs, file)}: ${target}`); }
    }
  }
}
await scan(docs);
for (const [, pages] of groups) {
  for (const [, slug] of pages) {
    try { await access(path.join(docs, slug + '.md')); }
    catch { errors.push(`目录缺少页面: ${slug}`); }
  }
}
const pop = (await readFile(path.join(root, 'Assets/LittleGame/Resources/BattleTables/population.csv'), 'utf8')).trim().split(/\r?\n/).slice(1);
for (const line of pop) {
  const [level, , ...chances] = line.split(',').map(Number);
  if (chances.some(value => !Number.isFinite(value) || value < 0) || chances.reduce((a, b) => a+b, 0) !== 100) errors.push(`人口${level}品质概率不合法`);
}
if (errors.length) { console.error(errors.join('\n')); process.exitCode = 1; }
else console.log(`文档检查通过：${count}页，内部链接、图片及10档人口概率有效。`);
