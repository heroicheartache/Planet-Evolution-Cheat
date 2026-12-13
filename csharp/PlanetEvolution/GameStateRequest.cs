using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x2000353")]
public struct GameStateRequest
{
	[Token(Token = "0x40014F4")]
	[FieldOffset(Offset = "0x0")]
	public GameState TheGameState;

	[Token(Token = "0x40014F5")]
	[FieldOffset(Offset = "0x138")]
	public string Hash;
}
