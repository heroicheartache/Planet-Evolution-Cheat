using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x2000307")]
public class IAPReceiptContents
{
	[Token(Token = "0x4001304")]
	[FieldOffset(Offset = "0x10")]
	public string Identifier;

	[Token(Token = "0x4001305")]
	[FieldOffset(Offset = "0x18")]
	public string Token;

	[Token(Token = "0x4001306")]
	[FieldOffset(Offset = "0x20")]
	public string Sand;

	[Token(Token = "0x4001307")]
	[FieldOffset(Offset = "0x28")]
	public string OrderId;

	[Token(Token = "0x4001308")]
	[FieldOffset(Offset = "0x30")]
	public string StoreName;

	[Token(Token = "0x4001309")]
	[FieldOffset(Offset = "0x38")]
	public long PurchaseTime;

	[Token(Token = "0x400130A")]
	[FieldOffset(Offset = "0x40")]
	public double PurchaseCost;

	[Token(Token = "0x400130B")]
	[FieldOffset(Offset = "0x48")]
	public string PurchaseCostCurrency;

	[Token(Token = "0x400130C")]
	[FieldOffset(Offset = "0x50")]
	public int StoreKitVersion;

	[Token(Token = "0x400130D")]
	[FieldOffset(Offset = "0x58")]
	public string TransactionData;

	[Token(Token = "0x400130E")]
	[FieldOffset(Offset = "0x60")]
	public string TransactionDataSignature;

	[Token(Token = "0x400130F")]
	[FieldOffset(Offset = "0x68")]
	public string UserId;

	[Token(Token = "0x6001A13")]
	[Address(RVA = "0x22EAA34", Offset = "0x22E6A34", VA = "0x22EAA34", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6001A14")]
	[Address(RVA = "0x22EACA8", Offset = "0x22E6CA8", VA = "0x22EACA8")]
	public IAPReceiptContents()
	{
	}
}
