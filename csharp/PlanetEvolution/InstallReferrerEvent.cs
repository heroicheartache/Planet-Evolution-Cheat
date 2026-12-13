using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x200033D")]
public class InstallReferrerEvent
{
	[Token(Token = "0x400144F")]
	[FieldOffset(Offset = "0x10")]
	public string InstallReferrer;

	[Token(Token = "0x4001450")]
	[FieldOffset(Offset = "0x18")]
	public bool GooglePlayInstant;

	[Token(Token = "0x4001451")]
	[FieldOffset(Offset = "0x20")]
	public long InstallBeginTime;

	[Token(Token = "0x4001452")]
	[FieldOffset(Offset = "0x28")]
	public string InstallVersion;

	[Token(Token = "0x4001453")]
	[FieldOffset(Offset = "0x30")]
	public long ReferrerClickTime;

	[Token(Token = "0x4001454")]
	[FieldOffset(Offset = "0x38")]
	public long InstallBeginServerTime;

	[Token(Token = "0x4001455")]
	[FieldOffset(Offset = "0x40")]
	public long ReferrerClickServerTime;

	[Token(Token = "0x6001BCC")]
	[Address(RVA = "0x2313EBC", Offset = "0x230FEBC", VA = "0x2313EBC")]
	public InstallReferrerEvent()
	{
	}
}
