using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x2000359")]
public struct PlayerNameChangeResponse
{
	[Token(Token = "0x4001512")]
	[FieldOffset(Offset = "0x0")]
	public string FinalNewPlayerName;
}
