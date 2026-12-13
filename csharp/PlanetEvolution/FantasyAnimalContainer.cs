using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x200032A")]
public struct FantasyAnimalContainer
{
	[Token(Token = "0x40013F6")]
	[FieldOffset(Offset = "0x0")]
	public int Group;

	[Token(Token = "0x40013F7")]
	[FieldOffset(Offset = "0x8")]
	public DecorationObject[] AnimalsPrefabs;
}
