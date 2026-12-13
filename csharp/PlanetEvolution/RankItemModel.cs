using Il2CppDummyDll;

namespace PlanetEvolution;

[Token(Token = "0x20002D5")]
public struct RankItemModel
{
	[Token(Token = "0x400118D")]
	[FieldOffset(Offset = "0x0")]
	public bool IsTopLoadingBar;

	[Token(Token = "0x400118E")]
	[FieldOffset(Offset = "0x1")]
	public bool IsBottomLoadingBar;

	[Token(Token = "0x400118F")]
	[FieldOffset(Offset = "0x4")]
	public int LoadingBarLeanTweenID;

	[Token(Token = "0x4001190")]
	[FieldOffset(Offset = "0x8")]
	public string PlayerName;

	[Token(Token = "0x4001191")]
	[FieldOffset(Offset = "0x10")]
	public bool HasGoldenName;

	[Token(Token = "0x4001192")]
	[FieldOffset(Offset = "0x14")]
	public int PlayerRank;

	[Token(Token = "0x4001193")]
	[FieldOffset(Offset = "0x18")]
	public double PlayerScore;

	[Token(Token = "0x4001194")]
	[FieldOffset(Offset = "0x20")]
	public bool IsLocalPlayer;

	[Token(Token = "0x4001195")]
	[FieldOffset(Offset = "0x21")]
	public bool PlayerIsOnline;
}
