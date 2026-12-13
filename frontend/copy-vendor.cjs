const fs = require('node:fs');
const path = require('node:path');
const destination = path.join(__dirname, '../Happy Cup/wwwroot/lib/signalr');
fs.mkdirSync(destination, { recursive: true });
fs.copyFileSync(require.resolve('@microsoft/signalr/dist/browser/signalr.min.js'), path.join(destination, 'signalr.min.js'));

// Keep Vietnamese diacritics and Latin letters in the same font at every UI weight.
// Preserve upstream unicode-range declarations so the browser loads only what it needs.
const fontPackage = path.join(__dirname, '../node_modules/@fontsource/roboto');
const fontDestination = path.join(__dirname, '../Happy Cup/wwwroot/fonts/roboto');
fs.mkdirSync(fontDestination, { recursive: true });
const faces = [];
for (const weight of [400, 500, 600, 700, 800]) {
  const source = fs.readFileSync(path.join(fontPackage, `${weight}.css`), 'utf8');
  const selected = source.match(/\/\* roboto-(?:vietnamese|latin-ext|latin)-\d+-normal \*\/\s*@font-face\s*\{[^}]+\}/g);
  if (!selected || selected.length !== 3) throw new Error(`Missing Roboto subsets for weight ${weight}`);
  for (const face of selected) {
    for (const match of face.matchAll(/url\(\.\/files\/([^)]*\.woff2)\)/g)) {
      fs.copyFileSync(path.join(fontPackage, 'files', match[1]), path.join(fontDestination, match[1]));
    }
    faces.push(face.replace(/, url\([^)]*\.woff\) format\('woff'\)/g, '')
      .replaceAll('./files/', '../fonts/roboto/'));
  }
}
fs.copyFileSync(path.join(fontPackage, 'LICENSE'), path.join(fontDestination, 'LICENSE.txt'));
fs.writeFileSync(path.join(__dirname, '../Happy Cup/wwwroot/css/fonts.css'), faces.join('\n\n') + '\n');
