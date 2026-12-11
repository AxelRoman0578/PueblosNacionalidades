const fs = require('node:fs');
const path = require('node:path');
const zlib = require('node:zlib');

const root = path.resolve(__dirname, '..');
const backupRoot = path.join(root, 'MigrationBackup', 'unity6');
function writeFile(destination, data) {
  if (fs.existsSync(destination)) {
    // Windows rejects opening hidden .meta files with the create/truncate flag.
    const fd = fs.openSync(destination, 'r+');
    try { fs.ftruncateSync(fd, 0); fs.writeFileSync(fd, data); }
    finally { fs.closeSync(fd); }
  } else fs.writeFileSync(destination, data);
}
function backup(relative) {
  const source = path.resolve(root, relative);
  if (!source.startsWith(root + path.sep)) throw new Error('Path outside project');
  const target = path.join(backupRoot, relative);
  if (fs.existsSync(source) && fs.statSync(source).isFile() && !fs.existsSync(target)) {
    fs.mkdirSync(path.dirname(target), { recursive: true });
    fs.copyFileSync(source, target);
  }
}
function entries(file) {
  const tar = zlib.gunzipSync(fs.readFileSync(file));
  const result = new Map();
  for (let offset = 0; offset + 512 <= tar.length;) {
    const name = tar.toString('utf8', offset, offset + 100).replace(/\0.*$/s, '');
    if (!name) break;
    const size = parseInt(tar.toString('ascii', offset + 124, offset + 136).replace(/\0.*$/s, '').trim(), 8) || 0;
    result.set(name.replace(/^\.\//, ''), tar.subarray(offset + 512, offset + 512 + size));
    offset += 512 + Math.ceil(size / 512) * 512;
  }
  return result;
}
if (require.main === module) {
  const apply = process.argv.includes('--apply');
  for (const moduleName of ['Analytics', 'AppCheck', 'Auth', 'Firestore']) {
    const source = process.argv.find(arg => arg.startsWith('--source='))?.slice(9) || 'Tools/SDK/Firebase14.1';
    const files = entries(path.join(root, source, `Firebase${moduleName}.unitypackage`));
    let count = 0;
    for (const [name, data] of files) {
      if (!name.endsWith('/pathname')) continue;
      const relative = data.toString('utf8').replace(/\0/g, '').trim();
      if (!relative.startsWith('Assets/') || relative.split('/').includes('..')) throw new Error('Unsafe asset path');
      // The resolver is already installed through Unity Package Manager.
      if (relative.startsWith('Assets/ExternalDependencyManager')) continue;
      const prefix = name.slice(0, -'pathname'.length);
      const asset = files.get(prefix + 'asset');
      if (relative.endsWith('Dependencies.xml') && asset) console.log(relative + '\n' + asset.toString('utf8'));
      if (!apply) continue;
      const destination = path.join(root, relative);
      if (asset) {
        backup(relative);
        fs.mkdirSync(path.dirname(destination), { recursive: true });
        writeFile(destination, asset);
      } else {
        fs.mkdirSync(destination, { recursive: true });
      }
      const meta = files.get(prefix + 'asset.meta');
      if (meta) {
        backup(relative + '.meta');
        writeFile(destination + '.meta', meta);
      }
      count++;
    }
    console.log(`${moduleName}: ${apply ? count + ' assets imported' : 'inspected'}`);
  }
}
module.exports = { backup, entries, root };
