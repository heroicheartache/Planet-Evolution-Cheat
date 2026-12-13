using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x200008B")]
internal class HyperBidAdImpressionDataToJSON
{
	[Token(Token = "0x4000315")]
	[FieldOffset(Offset = "0x10")]
	public string show_id;

	[Token(Token = "0x4000316")]
	[FieldOffset(Offset = "0x18")]
	public double publisher_revenue;

	[Token(Token = "0x4000317")]
	[FieldOffset(Offset = "0x20")]
	public string currency;

	[Token(Token = "0x4000318")]
	[FieldOffset(Offset = "0x28")]
	public string country;

	[Token(Token = "0x4000319")]
	[FieldOffset(Offset = "0x30")]
	public string hyper_bid_placement_id;

	[Token(Token = "0x400031A")]
	[FieldOffset(Offset = "0x38")]
	public string hyper_bid_ad_format;

	[Token(Token = "0x400031B")]
	[FieldOffset(Offset = "0x40")]
	public string ecpm_precision;

	[Token(Token = "0x400031C")]
	[FieldOffset(Offset = "0x48")]
	public string ad_network_type;

	[Token(Token = "0x400031D")]
	[FieldOffset(Offset = "0x50")]
	public string network_placement_id;

	[Token(Token = "0x400031E")]
	[FieldOffset(Offset = "0x58")]
	public int ecpm_level;

	[Token(Token = "0x400031F")]
	[FieldOffset(Offset = "0x5C")]
	public int segment_id;

	[Token(Token = "0x4000320")]
	[FieldOffset(Offset = "0x60")]
	public string scenario_id;

	[Token(Token = "0x4000321")]
	[FieldOffset(Offset = "0x68")]
	public string scenario_reward_name;

	[Token(Token = "0x4000322")]
	[FieldOffset(Offset = "0x70")]
	public int scenario_reward_number;

	[Token(Token = "0x4000323")]
	[FieldOffset(Offset = "0x78")]
	public string channel;

	[Token(Token = "0x4000324")]
	[FieldOffset(Offset = "0x80")]
	public string sub_channel;

	[Token(Token = "0x4000325")]
	[FieldOffset(Offset = "0x88")]
	public string custom_rule;

	[Token(Token = "0x4000326")]
	[FieldOffset(Offset = "0x90")]
	public int network_firm_id;

	[Token(Token = "0x4000327")]
	[FieldOffset(Offset = "0x98")]
	public string adsource_id;

	[Token(Token = "0x4000328")]
	[FieldOffset(Offset = "0xA0")]
	public int adsource_index;

	[Token(Token = "0x4000329")]
	[FieldOffset(Offset = "0xA8")]
	public double ecpm;

	[Token(Token = "0x400032A")]
	[FieldOffset(Offset = "0xB0")]
	public int is_header_bidding_adsource;

	[Token(Token = "0x400032B")]
	[FieldOffset(Offset = "0xB8")]
	public string reward_user_custom_data;

	[Token(Token = "0x60005E7")]
	[Address(RVA = "0x243ED4C", Offset = "0x243AD4C", VA = "0x243ED4C")]
	public HyperBidAdImpressionDataToJSON()
	{
	}
}
