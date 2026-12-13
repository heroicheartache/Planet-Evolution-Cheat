using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000084")]
internal class AdImpressionData
{
	[Token(Token = "0x40002F8")]
	[FieldOffset(Offset = "0x10")]
	public double revenue;

	[Token(Token = "0x40002F9")]
	[FieldOffset(Offset = "0x18")]
	public string ad_revenue_currency;

	[Token(Token = "0x40002FA")]
	[FieldOffset(Offset = "0x20")]
	public string country;

	[Token(Token = "0x40002FB")]
	[FieldOffset(Offset = "0x28")]
	public string network_name;

	[Token(Token = "0x40002FC")]
	[FieldOffset(Offset = "0x30")]
	public string ad_unit_id;

	[Token(Token = "0x40002FD")]
	[FieldOffset(Offset = "0x38")]
	public string format;

	[Token(Token = "0x40002FE")]
	[FieldOffset(Offset = "0x40")]
	public string placement;

	[Token(Token = "0x40002FF")]
	[FieldOffset(Offset = "0x48")]
	public string network_placement;

	[Token(Token = "0x4000300")]
	[FieldOffset(Offset = "0x50")]
	public string creative_id;

	[Token(Token = "0x4000301")]
	[FieldOffset(Offset = "0x58")]
	public string revenue_precision;

	[Token(Token = "0x60005DC")]
	[Address(RVA = "0x243E948", Offset = "0x243A948", VA = "0x243E948")]
	public AdImpressionData()
	{
	}
}
