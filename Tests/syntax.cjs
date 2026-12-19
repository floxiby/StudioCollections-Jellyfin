const fs = require('node:fs');
const vm = require('node:vm');
const path = require('node:path');
for (const name of ['studio.js', 'injector.js']) {
    new vm.Script(fs.readFileSync(path.join(__dirname, '../Web', name), 'utf8'));
}
const html = fs.readFileSync(path.join(__dirname, '../Web/config.html'), 'utf8');
for (const match of html.matchAll(/<script[^>]*>([\s\S]*?)<\/script>/g)) new vm.Script(match[1]);
console.log('PASS: JavaScript syntax');
