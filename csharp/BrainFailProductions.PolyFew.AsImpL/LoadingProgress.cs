using System.Collections.Generic;
using Il2CppDummyDll;

namespace BrainFailProductions.PolyFew.AsImpL;

[Token(Token = "0x200011E")]
public class LoadingProgress
{
	[Token(Token = "0x40006F2")]
	[FieldOffset(Offset = "0x10")]
	public List<SingleLoadingProgress> singleProgress;

	[Token(Token = "0x600084A")]
	[Address(RVA = "0x247DA44", Offset = "0x2479A44", VA = "0x247DA44")]
	public LoadingProgress()
	{
	}
}
