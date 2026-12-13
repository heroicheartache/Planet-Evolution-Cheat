using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x200007F")]
internal class AdMobImpressionDataToJSON
{
	[Token(Token = "0x40002E0")]
	[FieldOffset(Offset = "0x10")]
	public string currency_code;

	[Token(Token = "0x40002E1")]
	[FieldOffset(Offset = "0x18")]
	public string ad_unit_id;

	[Token(Token = "0x40002E2")]
	[FieldOffset(Offset = "0x20")]
	public string response_id;

	[Token(Token = "0x40002E3")]
	[FieldOffset(Offset = "0x28")]
	public string precision_type;

	[Token(Token = "0x40002E4")]
	[FieldOffset(Offset = "0x30")]
	public string mediation_adapter_class_name;

	[Token(Token = "0x40002E5")]
	[FieldOffset(Offset = "0x38")]
	public long value_micros;

	[Token(Token = "0x60005D2")]
	[Address(RVA = "0x243E0F0", Offset = "0x243A0F0", VA = "0x243E0F0")]
	public AdMobImpressionDataToJSON()
	{
	}
}
