import frida

dev = frida.get_device_manager().add_remote_device("127.0.0.1:27042")
sess = dev.attach(7893)
js = """
const ranges = Process.enumerateRanges('r--').filter(r => r.file && r.file.path.indexOf("libil2cpp.so") !== -1);
console.log("RANGES:", JSON.stringify(ranges.slice(0, 5)));
if (ranges.length > 0) {
    // Find the ELF header range (starts with 7f 45 4c 46)
    for (const r of ranges) {
        const hdr = r.base.readByteArray(4);
        const bytes = new Uint8Array(hdr);
        if (bytes[0] === 0x7f && bytes[1] === 0x45 && bytes[2] === 0x4c && bytes[3] === 0x46) {
            console.log("ELF BASE:", r.base);
            console.log("RVA 0x2279FD4:", hexdump(r.base.add(0x2279FD4), {length: 4, header: false, ansi: false}));
            console.log("OFF 0x2275FD4:", hexdump(r.base.add(0x2275FD4), {length: 4, header: false, ansi: false}));
        }
    }
}
"""
script = sess.create_script(js)
script.load()
sess.detach()
