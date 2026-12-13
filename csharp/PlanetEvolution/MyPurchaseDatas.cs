using Il2CppDummyDll;
using UnityEngine.Purchasing;

namespace PlanetEvolution;

[Token(Token = "0x200030D")]
public struct MyPurchaseDatas
{
	[Token(Token = "0x4001321")]
	[FieldOffset(Offset = "0x0")]
	public Product purchasedProduct;

	[Token(Token = "0x4001322")]
	[FieldOffset(Offset = "0x8")]
	public IAPReceiptContents iapReceiptContents;
}
