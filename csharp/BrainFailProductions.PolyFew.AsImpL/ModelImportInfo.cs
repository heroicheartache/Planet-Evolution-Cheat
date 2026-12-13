using System;
using Il2CppDummyDll;

namespace BrainFailProductions.PolyFew.AsImpL;

[Serializable]
[Token(Token = "0x200011F")]
public class ModelImportInfo
{
	[Token(Token = "0x40006F3")]
	[FieldOffset(Offset = "0x10")]
	public string name;

	[Token(Token = "0x40006F4")]
	[FieldOffset(Offset = "0x18")]
	public string path;

	[Token(Token = "0x40006F5")]
	[FieldOffset(Offset = "0x20")]
	public bool skip;

	[Token(Token = "0x40006F6")]
	[FieldOffset(Offset = "0x28")]
	public ImportOptions loaderOptions;

	[Token(Token = "0x600084B")]
	[Address(RVA = "0x247DAC8", Offset = "0x2479AC8", VA = "0x247DAC8")]
	public ModelImportInfo()
	{
	}
}
