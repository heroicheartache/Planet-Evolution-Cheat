using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x2000358")]
public class LeaderboardResponse
{
	[Token(Token = "0x400150A")]
	[FieldOffset(Offset = "0x10")]
	public string[] PlayerNames;

	[Token(Token = "0x400150B")]
	[FieldOffset(Offset = "0x18")]
	public int PlayerRank;

	[Token(Token = "0x400150C")]
	[FieldOffset(Offset = "0x20")]
	public int[] PlayerRanks;

	[Token(Token = "0x400150D")]
	[FieldOffset(Offset = "0x28")]
	public double[] PlayerScores;

	[Token(Token = "0x400150E")]
	[FieldOffset(Offset = "0x30")]
	public bool[] PlayerOnlineStates;

	[Token(Token = "0x400150F")]
	[FieldOffset(Offset = "0x38")]
	public bool ListEndReachedTop;

	[Token(Token = "0x4001510")]
	[FieldOffset(Offset = "0x39")]
	public bool ListEndReachedBottom;

	[Token(Token = "0x4001511")]
	[FieldOffset(Offset = "0x40")]
	public bool[] GoldenNames;

	[Token(Token = "0x6001C54")]
	[Address(RVA = "0x2351F8C", Offset = "0x234DF8C", VA = "0x2351F8C")]
	public LeaderboardResponse()
	{
	}
}
