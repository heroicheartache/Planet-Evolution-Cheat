using Il2CppDummyDll;

namespace HexasphereGrid;

[Token(Token = "0x2000207")]
internal struct PFNodeFast
{
	[Token(Token = "0x4000B57")]
	[FieldOffset(Offset = "0x0")]
	public float f;

	[Token(Token = "0x4000B58")]
	[FieldOffset(Offset = "0x4")]
	public float g;

	[Token(Token = "0x4000B59")]
	[FieldOffset(Offset = "0x8")]
	public int prevIndex;

	[Token(Token = "0x4000B5A")]
	[FieldOffset(Offset = "0xC")]
	public byte status;
}
