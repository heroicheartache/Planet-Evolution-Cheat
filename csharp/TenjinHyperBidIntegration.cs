using System;
using Il2CppDummyDll;

[Token(Token = "0x2000089")]
public class TenjinHyperBidIntegration
{
	[Token(Token = "0x4000312")]
	[FieldOffset(Offset = "0x0")]
	private static bool _subscribed_hyperbid;

	[Token(Token = "0x60005E4")]
	[Address(RVA = "0x243ED2C", Offset = "0x243AD2C", VA = "0x243ED2C")]
	public TenjinHyperBidIntegration()
	{
	}

	[Token(Token = "0x60005E5")]
	[Address(RVA = "0x243ED38", Offset = "0x243AD38", VA = "0x243ED38")]
	public static void ListenForImpressions(Action<string> callback)
	{
	}
}
