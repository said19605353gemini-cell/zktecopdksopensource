const fs = require('fs');
const path = require('path');
const { execSync } = require('child_process');

const msbuild = 'C:\\Program Files\\Microsoft Visual Studio\\18\\Community\\MSBuild\\Current\\Bin\\MSBuild.exe';
const projectPath = 'C:\\Users\\SaidNurs\\Desktop\\v5\\zkteco\\ZkPdksApp.csproj';
const distBase = 'C:\\Users\\SaidNurs\\Desktop\\v5\\zkteco\\dist';

if (!fs.existsSync(distBase)) {
    fs.mkdirSync(distBase, { recursive: true });
}

const platforms = ['x86', 'x64', 'ARM64', 'AnyCPU'];

function copyDirRecursive(src, dest) {
    if (!fs.existsSync(dest)) fs.mkdirSync(dest, { recursive: true });
    for (const entry of fs.readdirSync(src)) {
        const srcPath = path.join(src, entry);
        const destPath = path.join(dest, entry);
        if (fs.statSync(srcPath).isDirectory()) {
            copyDirRecursive(srcPath, destPath);
        } else if (path.extname(entry).toLowerCase() === '.dll') {
            fs.copyFileSync(srcPath, destPath);
        }
    }
}

function cleanAndPackage(sourceDir, targetDir) {
    if (fs.existsSync(targetDir)) {
        fs.rmSync(targetDir, { recursive: true, force: true });
    }
    fs.mkdirSync(targetDir, { recursive: true });
    const dllerDir = path.join(targetDir, 'dller');
    fs.mkdirSync(dllerDir, { recursive: true });

    const items = fs.readdirSync(sourceDir);
    for (const item of items) {
        const srcPath = path.join(sourceDir, item);
        const stat = fs.statSync(srcPath);

        if (stat.isDirectory()) {
            if (item === 'x86' || item === 'x64') {
                copyDirRecursive(srcPath, path.join(dllerDir, item));
            } else if (item === 'dller') {
                copyDirRecursive(srcPath, dllerDir);
            }
        } else {
            const ext = path.extname(item).toLowerCase();
            if (ext === '.dll') {
                fs.copyFileSync(srcPath, path.join(dllerDir, item));
            } else if (ext === '.exe' || ext === '.config') {
                // Only keep main exe and exe.config in root (never .pdb, .db, or Logs)
                if (item.startsWith('ZkPdksApp.') && !item.endsWith('.pdb')) {
                    fs.copyFileSync(srcPath, path.join(targetDir, item));
                }
            }
        }
    }
}

for (const platform of platforms) {
    console.log(`\n========================================`);
    console.log(`BUILDING: Configuration=Release, Platform=${platform}`);
    console.log(`========================================`);
    try {
        // Clear target bin folder before Rebuild so stale DLL copies (e.g. dller/x86/*) never persist
        const candidateBinDirs = platform === 'AnyCPU'
            ? [`C:\\Users\\SaidNurs\\Desktop\\v5\\zkteco\\bin\\Release\\net48`]
            : [`C:\\Users\\SaidNurs\\Desktop\\v5\\zkteco\\bin\\${platform}\\Release\\net48`];
        for (const d of candidateBinDirs) {
            if (fs.existsSync(d)) {
                fs.rmSync(d, { recursive: true, force: true });
            }
        }

        const cmd = `"${msbuild}" "${projectPath}" /p:Configuration=Release /p:Platform=${platform} /t:Rebuild /verbosity:minimal`;
        execSync(cmd, { stdio: 'inherit' });

        // Identify build output dir
        // Usually bin/Release/net48 or bin/<platform>/Release/net48 or bin/Release/<platform>/net48
        let candidateDirs = [
            `C:\\Users\\SaidNurs\\Desktop\\v5\\zkteco\\bin\\${platform}\\Release\\net48`,
            `C:\\Users\\SaidNurs\\Desktop\\v5\\zkteco\\bin\\Release\\${platform}\\net48`,
            `C:\\Users\\SaidNurs\\Desktop\\v5\\zkteco\\bin\\Release\\net48`
        ];

        let foundDir = candidateDirs.find(d => fs.existsSync(path.join(d, 'ZkPdksApp.exe')));
        if (!foundDir) {
            console.error(`Could not locate output for ${platform}!`);
            continue;
        }

        console.log(`Found output in: ${foundDir}`);
        const targetDist = path.join(distBase, `ZKTeco_PDKS_Release_${platform}`);
        cleanAndPackage(foundDir, targetDist);

        console.log(`Platform ${platform} packaged to: ${targetDist}`);
        console.log(`Root contents: `, fs.readdirSync(targetDist));
        console.log(`dller contents count: `, fs.readdirSync(path.join(targetDist, 'dller')).length);
    } catch (err) {
        console.error(`Build failed for ${platform}:`, err.message);
    }
}
