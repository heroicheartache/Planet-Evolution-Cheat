using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x2000355")]
public struct PlayerNameChangeRequest
{
	[Token(Token = "0x40014FB")]
	[FieldOffset(Offset = "0x0")]
	public string PlayerUniqueIDPriv;

	[Token(Token = "0x40014FC")]
	[FieldOffset(Offset = "0x8")]
	public string NewPlayerName;
}
