using Il2CppDummyDll;

namespace BrainFailProductions.PolyFew.AsImpL;

[Token(Token = "0x200011D")]
public class SingleLoadingProgress
{
	[Token(Token = "0x40006EC")]
	[FieldOffset(Offset = "0x10")]
	public string fileName;

	[Token(Token = "0x40006ED")]
	[FieldOffset(Offset = "0x18")]
	public string message;

	[Token(Token = "0x40006EE")]
	[FieldOffset(Offset = "0x20")]
	public float percentage;

	[Token(Token = "0x40006EF")]
	[FieldOffset(Offset = "0x24")]
	public int numObjects;

	[Token(Token = "0x40006F0")]
	[FieldOffset(Offset = "0x28")]
	public int numSubObjects;

	[Token(Token = "0x40006F1")]
	[FieldOffset(Offset = "0x2C")]
	public bool error;

	[Token(Token = "0x6000849")]
	[Address(RVA = "0x247DA38", Offset = "0x2479A38", VA = "0x247DA38")]
	public SingleLoadingProgress()
	{
	}
}
