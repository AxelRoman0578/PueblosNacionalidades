const fs = require('node:fs');
const path = require('node:path');
const { backup } = require('./migrate-sdks.cjs');
const oldReference = 'm_Script: {fileID: -1631628248, guid: bab6fa851cf5a1a4bba3cec5f191cb8e, type: 3}';
const runtimeReference = 'm_Script: {fileID: -1631628248, guid: 8a9a760f95896c34689febc965510927, type: 3}';
let count = 0;
function walk(directory) {
  for (const item of fs.readdirSync(directory, { withFileTypes: true })) {
    const file = path.join(directory, item.name);
    if (item.isDirectory()) walk(file);
    else if (/\.(prefab|unity)$/.test(file)) {
      const text = fs.readFileSync(file, 'utf8');
      if (!text.includes(oldReference)) continue;
      backup(file);
      fs.writeFileSync(file, text.replaceAll(oldReference, runtimeReference));
      count++;
    }
  }
}
walk('Assets/Scenes');
walk('Assets/3D/Unity/Prefabs');
console.log(`${count} files repaired: ImageTargetBehaviour now references the cross-platform runtime assembly instead of the iOS-only DLL.`);
