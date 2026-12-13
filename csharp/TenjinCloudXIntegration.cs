using System;
using Il2CppDummyDll;

[Token(Token = "0x2000087")]
public class TenjinCloudXIntegration
{
	[Token(Token = "0x400030A")]
	[FieldOffset(Offset = "0x0")]
	private static bool _subscribed_cloudx;

	[Token(Token = "0x60005E1")]
	[Address(RVA = "0x243ED0C", Offset = "0x243AD0C", VA = "0x243ED0C")]
	public TenjinCloudXIntegration()
	{
	}

	[Token(Token = "0x60005E2")]
	[Address(RVA = "0x243ED18", Offset = "0x243AD18", VA = "0x243ED18")]
	public static void ListenForImpressions(Action<string> callback)
	{
	}
}
