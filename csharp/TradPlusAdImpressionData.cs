using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000093")]
internal class TradPlusAdImpressionData
{
	[Token(Token = "0x4000361")]
	[FieldOffset(Offset = "0x10")]
	public string revenue;

	[Token(Token = "0x4000362")]
	[FieldOffset(Offset = "0x18")]
	public string ad_revenue_currency;

	[Token(Token = "0x4000363")]
	[FieldOffset(Offset = "0x20")]
	public string network_name;

	[Token(Token = "0x4000364")]
	[FieldOffset(Offset = "0x28")]
	public string ad_unit_id;

	[Token(Token = "0x4000365")]
	[FieldOffset(Offset = "0x30")]
	public string format;

	[Token(Token = "0x4000366")]
	[FieldOffset(Offset = "0x38")]
	public string creative_id;

	[Token(Token = "0x4000367")]
	[FieldOffset(Offset = "0x40")]
	public string revenue_precision;

	[Token(Token = "0x4000368")]
	[FieldOffset(Offset = "0x48")]
	public string segment;

	[Token(Token = "0x4000369")]
	[FieldOffset(Offset = "0x50")]
	public string placement;

	[Token(Token = "0x400036A")]
	[FieldOffset(Offset = "0x58")]
	public string ab_test;

	[Token(Token = "0x400036B")]
	[FieldOffset(Offset = "0x60")]
	public string country;

	[Token(Token = "0x60005FE")]
	[Address(RVA = "0x243FA88", Offset = "0x243BA88", VA = "0x243FA88")]
	public TradPlusAdImpressionData()
	{
	}
}
