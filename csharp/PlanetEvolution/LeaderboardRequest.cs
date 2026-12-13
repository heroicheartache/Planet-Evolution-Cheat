using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x2000354")]
public class LeaderboardRequest
{
	[Token(Token = "0x40014F6")]
	[FieldOffset(Offset = "0x10")]
	public string PlayerUniqueIDPrivate;

	[Token(Token = "0x40014F7")]
	[FieldOffset(Offset = "0x18")]
	public int Type;

	[Token(Token = "0x40014F8")]
	[FieldOffset(Offset = "0x1C")]
	public int RankStart;

	[Token(Token = "0x40014F9")]
	[FieldOffset(Offset = "0x20")]
	public int RankEnd;

	[Token(Token = "0x40014FA")]
	[FieldOffset(Offset = "0x24")]
	public int abc;

	[Token(Token = "0x6001C52")]
	[Address(RVA = "0x2351F74", Offset = "0x234DF74", VA = "0x2351F74")]
	public LeaderboardRequest()
	{
	}
}
