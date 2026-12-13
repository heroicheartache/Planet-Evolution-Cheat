import sys
import time
import frida

PATCHES = [
    # (name, rva, expected_hex, patched_bytes)
    ("cu.bhn (1024x Premium Currency Gain)", 0x2279FD4, "0000130b", [0x00, 0x28, 0x13, 0x0B]),
    ("cu.bhm (Spend Adds Currency 1)",      0x2278D28, "0000134b", [0x00, 0x00, 0x13, 0x0B]),
    ("cu.bhl (Bypass Currency Check)",      0x2279D34, "0b0a0054", [0x1F, 0x20, 0x03, 0xD5]),
    ("cu.bhl (Spend Adds Currency 2)",      0x2279D88, "0000134b", [0x00, 0x00, 0x13, 0x0B]),
    ("cu.bhh (Bypass Gravity Upgrade Check)", 0x227A788, "640f0054", [0x1F, 0x20, 0x03, 0xD5]),
    ("cu.bhh (Upgrade Adds Gravity)",       0x227A7F0, "0038681e", [0x00, 0x28, 0x68, 0x1E]),
    ("Prestige (Bypass Planet Check)",      0x22BF3FC, "ab080054", [0x1F, 0x20, 0x03, 0xD5]),
    ("Prestige (Bypass Mult Check)",        0x22BF48C, "2d040054", [0x1F, 0x20, 0x03, 0xD5]),
    ("bm.tq (+16x Prestige Mult/Click)",    0x2223E10, "0008611e", [0x00, 0x10, 0x66, 0x1E]),
    ("bi.Prestige (2x Prestige Mult)",      0x223ED08, "0829691e", [0x08, 0x29, 0x68, 0x1E]),
]

JS_TEMPLATE = """
const patches = %s;

function findLoadedIl2cppBase() {
    const ranges = Process.enumerateRanges('r--').filter(r =>
        r.file && r.file.path.indexOf("libil2cpp.so") !== -1 && r.file.offset === 0 && r.size < 50000000
    );
    for (const r of ranges) {
        try {
            const bytes = new Uint8Array(r.base.readByteArray(4));
            if (bytes[0] === 0x7f && bytes[1] === 0x45 && bytes[2] === 0x4c && bytes[3] === 0x46) {
                const probe = toHex(r.base.add(0x2279FD4).readByteArray(4));
                if (probe === "0000130b" || probe === "0028130b") {
                    return r.base;
                }
            }
        } catch (e) {}
    }
    return null;
}

function toHex(buf) {
    return Array.from(new Uint8Array(buf)).map(b => b.toString(16).padStart(2, '0')).join('');
}

function applyAll() {
    const base = findLoadedIl2cppBase();
    if (!base) return false;
    console.log("[+] Found libil2cpp.so ELF base:", base);
    for (const p of patches) {
        const addr = base.add(p.rva);
        const cur = toHex(addr.readByteArray(4));
        if (cur === p.patchedHex) {
            console.log("[=] Already patched:", p.name);
            continue;
        }
        if (cur !== p.expected) {
            console.log("[!] Mismatch at", p.name, "got", cur, "expected", p.expected);
            continue;
        }
        Memory.protect(addr, 4, 'rwx');
        addr.writeByteArray(p.bytes);
        const after = toHex(addr.readByteArray(4));
        console.log("[+] Patched", p.name, "->", after);
    }
    return true;
}

if (!applyAll()) {
    const iv = setInterval(() => {
        if (applyAll()) clearInterval(iv);
    }, 200);
}
"""

import json
js_patches = [
    {
        "name": name,
        "rva": rva,
        "expected": exp,
        "bytes": pat,
        "patchedHex": "".join(f"{b:02x}" for b in pat),
    }
    for name, rva, exp, pat in PATCHES
]

dev = frida.get_device_manager().add_remote_device("127.0.0.1:27042")
spawn_mode = "--spawn" in sys.argv
if spawn_mode:
    pid = dev.spawn(["com.leekandribsgames.planetevolution"])
    sess = dev.attach(pid)
else:
    proc = next(p for p in dev.enumerate_processes() if p.name == "Planet Evolution" or "planetevolution" in p.name)
    sess = dev.attach(proc.pid)

script = sess.create_script(JS_TEMPLATE % json.dumps(js_patches))
script.load()
if spawn_mode:
    dev.resume(pid)
    time.sleep(5)
else:
    time.sleep(1)
sess.detach()
