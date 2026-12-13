using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000088")]
internal class CloudXAdImpressionData
{
	[Token(Token = "0x400030B")]
	[FieldOffset(Offset = "0x10")]
	public double revenue;

	[Token(Token = "0x400030C")]
	[FieldOffset(Offset = "0x18")]
	public string ad_revenue_currency;

	[Token(Token = "0x400030D")]
	[FieldOffset(Offset = "0x20")]
	public string network_name;

	[Token(Token = "0x400030E")]
	[FieldOffset(Offset = "0x28")]
	public string ad_unit_id;

	[Token(Token = "0x400030F")]
	[FieldOffset(Offset = "0x30")]
	public string format;

	[Token(Token = "0x4000310")]
	[FieldOffset(Offset = "0x38")]
	public string placement;

	[Token(Token = "0x4000311")]
	[FieldOffset(Offset = "0x40")]
	public string network_placement;

	[Token(Token = "0x60005E3")]
	[Address(RVA = "0x243ED20", Offset = "0x243AD20", VA = "0x243ED20")]
	public CloudXAdImpressionData()
	{
	}
}
