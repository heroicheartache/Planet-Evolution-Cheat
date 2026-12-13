import json
import threading
import time
import tkinter as tk
import frida

PATCHES = [
    ("1024x Premium Currency Gain (cu.bhn)", 0x2279FD4, "0000130b", [0x00, 0x28, 0x13, 0x0B]),
    ("Spend Adds Currency 1 (cu.bhm)",       0x2278D28, "0000134b", [0x00, 0x00, 0x13, 0x0B]),
    ("Bypass Currency Check (cu.bhl)",       0x2279D34, "0b0a0054", [0x1F, 0x20, 0x03, 0xD5]),
    ("Spend Adds Currency 2 (cu.bhl)",       0x2279D88, "0000134b", [0x00, 0x00, 0x13, 0x0B]),
    ("Bypass Gravity Check (cu.bhh)",        0x227A788, "640f0054", [0x1F, 0x20, 0x03, 0xD5]),
    ("Upgrade Adds Gravity (cu.bhh)",        0x227A7F0, "0038681e", [0x00, 0x28, 0x68, 0x1E]),
    ("Prestige Bypass Planet Check",         0x22BF3FC, "ab080054", [0x1F, 0x20, 0x03, 0xD5]),
    ("Prestige Bypass Mult Check",           0x22BF48C, "2d040054", [0x1F, 0x20, 0x03, 0xD5]),
    ("Prestige +16x Mult/Click (bm.tq)",     0x2223E10, "0008611e", [0x00, 0x10, 0x66, 0x1E]),
    ("Prestige 2x Mult (bi.Prestige)",       0x223ED08, "0829691e", [0x08, 0x29, 0x68, 0x1E]),
]

JS_TEMPLATE = """
const patches = %s;
const restore = %s;

function toHex(buf) {
    return Array.from(new Uint8Array(buf)).map(b => b.toString(16).padStart(2, '0')).join('');
}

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

function run() {
    const base = findLoadedIl2cppBase();
    if (!base) return false;
    send({ type: "status", msg: "libil2cpp.so base: " + base });
    for (const p of patches) {
        const addr = base.add(p.rva);
        const target = restore ? p.origBytes : p.bytes;
        const targetHex = restore ? p.expected : p.patchedHex;
        const cur = toHex(addr.readByteArray(4));
        if (cur === targetHex) {
            send({ type: "patch", name: p.name, state: restore ? "Restored" : "Active" });
            continue;
        }
        Memory.protect(addr, 4, 'rwx');
        addr.writeByteArray(target);
        send({ type: "patch", name: p.name, state: restore ? "Restored" : "Active" });
    }
    return true;
}

if (!run()) {
    const iv = setInterval(() => {
        if (run()) clearInterval(iv);
    }, 200);
}
"""


class ModWindow:
    def __init__(self, root: tk.Tk):
        self.root = root
        self.root.title("Planet Evolution")
        self.root.resizable(False, False)
        self.root.configure(bg="#141414")

        outer = tk.Frame(root, bg="#141414", padx=16, pady=14)
        outer.pack(fill="both", expand=True)

        tk.Label(
            outer,
            text="Planet Evolution",
            fg="#f0f0f0",
            bg="#141414",
            font=("Segoe UI", 11, "bold"),
            anchor="w",
        ).pack(fill="x", pady=(0, 10))

        btn_frame = tk.Frame(outer, bg="#141414")
        btn_frame.pack(fill="x", pady=(0, 12))
        btn_frame.columnconfigure((0, 1, 2), weight=1)

        btn_opts = dict(
            bg="#242424",
            fg="#e6e6e6",
            activebackground="#323232",
            activeforeground="#ffffff",
            relief="flat",
            bd=0,
            padx=10,
            pady=6,
            font=("Segoe UI", 9),
            cursor="hand2",
        )
        tk.Button(btn_frame, text="Launch & Patch", command=lambda: self.run_frida(True, False), **btn_opts).grid(row=0, column=0, sticky="ew", padx=(0, 6))
        tk.Button(btn_frame, text="Attach", command=lambda: self.run_frida(False, False), **btn_opts).grid(row=0, column=1, sticky="ew", padx=3)
        tk.Button(btn_frame, text="Restore", command=lambda: self.run_frida(False, True), **btn_opts).grid(row=0, column=2, sticky="ew", padx=(6, 0))

        self.patch_vars = {}
        self.patch_labels = {}
        list_frame = tk.Frame(outer, bg="#1b1b1b", padx=10, pady=8)
        list_frame.pack(fill="x")
        for name, *_ in PATCHES:
            row = tk.Frame(list_frame, bg="#1b1b1b")
            row.pack(fill="x", pady=2)
            tk.Label(row, text=name, fg="#cccccc", bg="#1b1b1b", font=("Segoe UI", 9), width=36, anchor="w").pack(side="left")
            var = tk.StringVar(value="-")
            self.patch_vars[name] = var
            lbl = tk.Label(row, textvariable=var, fg="#777777", bg="#1b1b1b", font=("Segoe UI", 9), width=9, anchor="e")
            lbl.pack(side="right")
            self.patch_labels[name] = lbl

        self.status_var = tk.StringVar(value="127.0.0.1:27042")
        tk.Label(
            outer,
            textvariable=self.status_var,
            fg="#888888",
            bg="#141414",
            font=("Segoe UI", 8),
            anchor="w",
        ).pack(fill="x", pady=(10, 0))

    def run_frida(self, spawn_mode: bool, restore: bool):
        threading.Thread(target=self._worker, args=(spawn_mode, restore), daemon=True).start()

    def _worker(self, spawn_mode: bool, restore: bool):
        try:
            self.root.after(0, lambda: self.status_var.set("Connecting to 127.0.0.1:27042..."))
            dev = frida.get_device_manager().add_remote_device("127.0.0.1:27042")
            if spawn_mode:
                pid = dev.spawn(["com.leekandribsgames.planetevolution"])
                sess = dev.attach(pid)
            else:
                proc = next(p for p in dev.enumerate_processes() if p.name == "Planet Evolution" or "planetevolution" in p.name)
                sess = dev.attach(proc.pid)

            js_patches = [
                {
                    "name": name,
                    "rva": rva,
                    "expected": exp,
                    "bytes": pat,
                    "origBytes": [int(exp[i:i+2], 16) for i in range(0, 8, 2)],
                    "patchedHex": "".join(f"{b:02x}" for b in pat),
                }
                for name, rva, exp, pat in PATCHES
            ]

            script = sess.create_script(JS_TEMPLATE % (json.dumps(js_patches), "true" if restore else "false"))

            def on_message(message, _data):
                if message.get("type") == "send":
                    payload = message["payload"]
                    if payload.get("type") == "status":
                        self.root.after(0, lambda m=payload["msg"]: self.status_var.set(m))
                    elif payload.get("type") == "patch":
                        name = payload["name"]
                        state = payload["state"]
                        color = "#7bd88f" if state == "Active" else "#a3a3a3"
                        self.root.after(0, lambda n=name, s=state, c=color: (
                            self.patch_vars[n].set(s),
                            self.patch_labels[n].config(fg=c),
                        ))

            script.on("message", on_message)
            script.load()
            if spawn_mode:
                dev.resume(pid)
                time.sleep(5)
            else:
                time.sleep(1)
            sess.detach()
        except Exception as ex:
            self.root.after(0, lambda e=str(ex): self.status_var.set(f"Error: {e}"))


if __name__ == "__main__":
    root = tk.Tk()
    ModWindow(root)
    root.mainloop()
