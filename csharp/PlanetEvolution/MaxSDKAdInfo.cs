using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x200033E")]
public class MaxSDKAdInfo
{
	[Token(Token = "0x4001456")]
	[FieldOffset(Offset = "0x10")]
	public string AdUnitIdentifier;

	[Token(Token = "0x4001457")]
	[FieldOffset(Offset = "0x18")]
	public string AdFormat;

	[Token(Token = "0x4001458")]
	[FieldOffset(Offset = "0x20")]
	public string NetworkName;

	[Token(Token = "0x4001459")]
	[FieldOffset(Offset = "0x28")]
	public string NetworkPlacement;

	[Token(Token = "0x400145A")]
	[FieldOffset(Offset = "0x30")]
	public string Placement;

	[Token(Token = "0x400145B")]
	[FieldOffset(Offset = "0x38")]
	public string CreativeIdentifier;

	[Token(Token = "0x400145C")]
	[FieldOffset(Offset = "0x40")]
	public double Revenue;

	[Token(Token = "0x400145D")]
	[FieldOffset(Offset = "0x48")]
	public string RevenuePrecision;

	[Token(Token = "0x400145E")]
	[FieldOffset(Offset = "0x50")]
	public MaxSdkBase.WaterfallInfo WaterfallInfo;

	[Token(Token = "0x400145F")]
	[FieldOffset(Offset = "0x58")]
	public string DspName;

	[Token(Token = "0x6001BCD")]
	[Address(RVA = "0x2313EC8", Offset = "0x230FEC8", VA = "0x2313EC8")]
	internal static MaxSDKAdInfo cbi(eh a)
	{
		return null;
	}

	[Token(Token = "0x6001BCE")]
	[Address(RVA = "0x2313FFC", Offset = "0x230FFFC", VA = "0x2313FFC")]
	public MaxSDKAdInfo()
	{
	}
}
