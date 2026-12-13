using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x200033B")]
public class ImpressionDataEvent
{
	[Token(Token = "0x400143D")]
	[FieldOffset(Offset = "0x10")]
	public string AB;

	[Token(Token = "0x400143E")]
	[FieldOffset(Offset = "0x18")]
	public string Country;

	[Token(Token = "0x400143F")]
	[FieldOffset(Offset = "0x20")]
	public string Precision;

	[Token(Token = "0x4001440")]
	[FieldOffset(Offset = "0x28")]
	public double Revenue;

	[Token(Token = "0x4001441")]
	[FieldOffset(Offset = "0x30")]
	public string EncryptedCPM;

	[Token(Token = "0x4001442")]
	[FieldOffset(Offset = "0x38")]
	public string Currency;

	[Token(Token = "0x4001443")]
	[FieldOffset(Offset = "0x40")]
	public string AdNetwork;

	[Token(Token = "0x4001444")]
	[FieldOffset(Offset = "0x48")]
	public string AdUnit;

	[Token(Token = "0x4001445")]
	[FieldOffset(Offset = "0x50")]
	public double LifetimeRevenue;

	[Token(Token = "0x6001BC6")]
	[Address(RVA = "0x230F494", Offset = "0x230B494", VA = "0x230F494")]
	internal static ImpressionDataEvent cbg(eg a)
	{
		return null;
	}

	[Token(Token = "0x6001BC7")]
	[Address(RVA = "0x230962C", Offset = "0x230562C", VA = "0x230962C")]
	public ImpressionDataEvent()
	{
	}
}
