using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x200035A")]
public class RecoveryResponse
{
	[Token(Token = "0x4001513")]
	[FieldOffset(Offset = "0x10")]
	public GameState TheGameState;

	[Token(Token = "0x4001514")]
	[FieldOffset(Offset = "0x148")]
	public string Hash;

	[Token(Token = "0x6001C55")]
	[Address(RVA = "0x2351F98", Offset = "0x234DF98", VA = "0x2351F98")]
	public RecoveryResponse()
	{
	}
}
