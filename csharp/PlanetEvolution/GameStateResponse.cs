using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x2000357")]
public struct GameStateResponse
{
	[Token(Token = "0x4001500")]
	[FieldOffset(Offset = "0x0")]
	public long ServerTime;

	[Token(Token = "0x4001501")]
	[FieldOffset(Offset = "0x8")]
	public int GameVersion;

	[Token(Token = "0x4001502")]
	[FieldOffset(Offset = "0x10")]
	public string PlayerName;

	[Token(Token = "0x4001503")]
	[FieldOffset(Offset = "0x18")]
	public bool InLoveWithUs;

	[Token(Token = "0x4001504")]
	[FieldOffset(Offset = "0x20")]
	public string RecoveryCode;

	[Token(Token = "0x4001505")]
	[FieldOffset(Offset = "0x28")]
	public List<string> Receipts;

	[Token(Token = "0x4001506")]
	[FieldOffset(Offset = "0x30")]
	public List<ServerEvent> ReceiptsNew;

	[Token(Token = "0x4001507")]
	[FieldOffset(Offset = "0x38")]
	public string PlayerLiveRankText;

	[Token(Token = "0x4001508")]
	[FieldOffset(Offset = "0x40")]
	public int PlayerRank;

	[Token(Token = "0x4001509")]
	[FieldOffset(Offset = "0x48")]
	public long IAP_SpecialOffer1ActiveTimer;
}
