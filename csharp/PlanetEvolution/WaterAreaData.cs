using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x2000329")]
public struct WaterAreaData
{
	[Token(Token = "0x40013F3")]
	[FieldOffset(Offset = "0x0")]
	public int AreaCount;

	[Token(Token = "0x40013F4")]
	[FieldOffset(Offset = "0x4")]
	public int AreaMinSizeTileSteps;

	[Token(Token = "0x40013F5")]
	[FieldOffset(Offset = "0x8")]
	public int AreaMaxSizeTileSteps;
}
