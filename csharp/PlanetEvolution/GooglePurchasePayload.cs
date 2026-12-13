using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x2000309")]
public struct GooglePurchasePayload
{
	[Token(Token = "0x4001311")]
	[FieldOffset(Offset = "0x0")]
	public string json;

	[Token(Token = "0x4001312")]
	[FieldOffset(Offset = "0x8")]
	public string signature;
}
