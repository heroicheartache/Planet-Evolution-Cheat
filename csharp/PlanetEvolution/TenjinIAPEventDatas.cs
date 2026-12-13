using Il2CppDummyDll;

namespace PlanetEvolution;

[Token(Token = "0x2000339")]
public struct TenjinIAPEventDatas
{
	[Token(Token = "0x4001437")]
	[FieldOffset(Offset = "0x0")]
	public string ProductID;

	[Token(Token = "0x4001438")]
	[FieldOffset(Offset = "0x8")]
	public string CurrencyCode;

	[Token(Token = "0x4001439")]
	[FieldOffset(Offset = "0x10")]
	public double UnitPrice;

	[Token(Token = "0x400143A")]
	[FieldOffset(Offset = "0x18")]
	public string Signature;

	[Token(Token = "0x400143B")]
	[FieldOffset(Offset = "0x20")]
	public string TransactionID;

	[Token(Token = "0x400143C")]
	[FieldOffset(Offset = "0x28")]
	public string Receipt;

	[Token(Token = "0x6001BC5")]
	[Address(RVA = "0x231390C", Offset = "0x230F90C", VA = "0x231390C", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
