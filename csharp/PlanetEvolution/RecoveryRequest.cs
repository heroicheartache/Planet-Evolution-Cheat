using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x2000356")]
public class RecoveryRequest
{
	[Token(Token = "0x40014FD")]
	[FieldOffset(Offset = "0x10")]
	public string PlayerUniqueIDPrivate;

	[Token(Token = "0x40014FE")]
	[FieldOffset(Offset = "0x18")]
	public string RecoveryCode;

	[Token(Token = "0x40014FF")]
	[FieldOffset(Offset = "0x20")]
	public int GameVersion;

	[Token(Token = "0x6001C53")]
	[Address(RVA = "0x2351F80", Offset = "0x234DF80", VA = "0x2351F80")]
	public RecoveryRequest()
	{
	}
}
