using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x2000326")]
public struct PrioritizedDecorationPrefabContainer
{
	[Token(Token = "0x40013EA")]
	[FieldOffset(Offset = "0x0")]
	public int Group;

	[Token(Token = "0x40013EB")]
	[FieldOffset(Offset = "0x4")]
	public int TileStepSize;

	[Token(Token = "0x40013EC")]
	[FieldOffset(Offset = "0x8")]
	public int SpawnCountMin;

	[Token(Token = "0x40013ED")]
	[FieldOffset(Offset = "0xC")]
	public int SpawnCountMax;

	[Token(Token = "0x40013EE")]
	[FieldOffset(Offset = "0x10")]
	public DecorationObject DecorationObject;
}
