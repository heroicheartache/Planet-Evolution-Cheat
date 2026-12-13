using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x200008D")]
internal class IronSourceAdImpressionData
{
	[Token(Token = "0x400032C")]
	[FieldOffset(Offset = "0x10")]
	public string ab;

	[Token(Token = "0x400032D")]
	[FieldOffset(Offset = "0x18")]
	public string ad_network;

	[Token(Token = "0x400032E")]
	[FieldOffset(Offset = "0x20")]
	public string ad_unit;

	[Token(Token = "0x400032F")]
	[FieldOffset(Offset = "0x28")]
	public string auction_id;

	[Token(Token = "0x4000330")]
	[FieldOffset(Offset = "0x30")]
	public string country;

	[Token(Token = "0x4000331")]
	[FieldOffset(Offset = "0x38")]
	public string instance_id;

	[Token(Token = "0x4000332")]
	[FieldOffset(Offset = "0x40")]
	public string instance_name;

	[Token(Token = "0x4000333")]
	[FieldOffset(Offset = "0x48")]
	public string placement;

	[Token(Token = "0x4000334")]
	[FieldOffset(Offset = "0x50")]
	public string precision;

	[Token(Token = "0x4000335")]
	[FieldOffset(Offset = "0x58")]
	public double revenue;

	[Token(Token = "0x4000336")]
	[FieldOffset(Offset = "0x60")]
	public string segment_name;

	[Token(Token = "0x4000337")]
	[FieldOffset(Offset = "0x68")]
	public string encrypted_cpm;

	[Token(Token = "0x60005EE")]
	[Address(RVA = "0x243ED8C", Offset = "0x243AD8C", VA = "0x243ED8C")]
	public IronSourceAdImpressionData()
	{
	}
}
