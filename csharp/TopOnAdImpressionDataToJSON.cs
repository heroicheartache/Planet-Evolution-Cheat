using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x2000091")]
internal class TopOnAdImpressionDataToJSON
{
	[Token(Token = "0x4000349")]
	[FieldOffset(Offset = "0x10")]
	public string show_id;

	[Token(Token = "0x400034A")]
	[FieldOffset(Offset = "0x18")]
	public double publisher_revenue;

	[Token(Token = "0x400034B")]
	[FieldOffset(Offset = "0x20")]
	public string currency;

	[Token(Token = "0x400034C")]
	[FieldOffset(Offset = "0x28")]
	public string country;

	[Token(Token = "0x400034D")]
	[FieldOffset(Offset = "0x30")]
	public string top_on_placement_id;

	[Token(Token = "0x400034E")]
	[FieldOffset(Offset = "0x38")]
	public string top_on_ad_format;

	[Token(Token = "0x400034F")]
	[FieldOffset(Offset = "0x40")]
	public string ecpm_precision;

	[Token(Token = "0x4000350")]
	[FieldOffset(Offset = "0x48")]
	public string ad_network_type;

	[Token(Token = "0x4000351")]
	[FieldOffset(Offset = "0x50")]
	public string network_placement_id;

	[Token(Token = "0x4000352")]
	[FieldOffset(Offset = "0x58")]
	public int ecpm_level;

	[Token(Token = "0x4000353")]
	[FieldOffset(Offset = "0x5C")]
	public int segment_id;

	[Token(Token = "0x4000354")]
	[FieldOffset(Offset = "0x60")]
	public string scenario_id;

	[Token(Token = "0x4000355")]
	[FieldOffset(Offset = "0x68")]
	public string scenario_reward_name;

	[Token(Token = "0x4000356")]
	[FieldOffset(Offset = "0x70")]
	public int scenario_reward_number;

	[Token(Token = "0x4000357")]
	[FieldOffset(Offset = "0x78")]
	public string channel;

	[Token(Token = "0x4000358")]
	[FieldOffset(Offset = "0x80")]
	public string sub_channel;

	[Token(Token = "0x4000359")]
	[FieldOffset(Offset = "0x88")]
	public string custom_rule;

	[Token(Token = "0x400035A")]
	[FieldOffset(Offset = "0x90")]
	public int network_firm_id;

	[Token(Token = "0x400035B")]
	[FieldOffset(Offset = "0x98")]
	public string adsource_id;

	[Token(Token = "0x400035C")]
	[FieldOffset(Offset = "0xA0")]
	public int adsource_index;

	[Token(Token = "0x400035D")]
	[FieldOffset(Offset = "0xA8")]
	public double ecpm;

	[Token(Token = "0x400035E")]
	[FieldOffset(Offset = "0xB0")]
	public int is_header_bidding_adsource;

	[Token(Token = "0x400035F")]
	[FieldOffset(Offset = "0xB8")]
	public string reward_user_custom_data;

	[Token(Token = "0x60005F7")]
	[Address(RVA = "0x243F1B0", Offset = "0x243B1B0", VA = "0x243F1B0")]
	public TopOnAdImpressionDataToJSON()
	{
	}
}
