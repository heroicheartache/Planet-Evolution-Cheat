using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000086")]
internal class CASAdImpressionData
{
	[Token(Token = "0x4000303")]
	[FieldOffset(Offset = "0x10")]
	public double revenue;

	[Token(Token = "0x4000304")]
	[FieldOffset(Offset = "0x18")]
	public string ad_revenue_currency;

	[Token(Token = "0x4000305")]
	[FieldOffset(Offset = "0x20")]
	public string network_name;

	[Token(Token = "0x4000306")]
	[FieldOffset(Offset = "0x28")]
	public string ad_unit_id;

	[Token(Token = "0x4000307")]
	[FieldOffset(Offset = "0x30")]
	public string format;

	[Token(Token = "0x4000308")]
	[FieldOffset(Offset = "0x38")]
	public string creative_id;

	[Token(Token = "0x4000309")]
	[FieldOffset(Offset = "0x40")]
	public string revenue_precision;

	[Token(Token = "0x60005E0")]
	[Address(RVA = "0x243ED00", Offset = "0x243AD00", VA = "0x243ED00")]
	public CASAdImpressionData()
	{
	}
}
