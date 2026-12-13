using System;
using Il2CppDummyDll;

[Token(Token = "0x2000085")]
public class TenjinCASIntegration
{
	[Token(Token = "0x4000302")]
	[FieldOffset(Offset = "0x0")]
	private static bool _subscribed_cas;

	[Token(Token = "0x60005DD")]
	[Address(RVA = "0x243ECE4", Offset = "0x243ACE4", VA = "0x243ECE4")]
	public TenjinCASIntegration()
	{
	}

	[Token(Token = "0x60005DE")]
	[Address(RVA = "0x243ECF0", Offset = "0x243ACF0", VA = "0x243ECF0")]
	public static void ListenForImpressions(Action<string> callback, object casManager)
	{
	}

	[Token(Token = "0x60005DF")]
	[Address(RVA = "0x243ECF8", Offset = "0x243ACF8", VA = "0x243ECF8")]
	public static void ListenForBannerImpressions(Action<string> callback, object casBannerView)
	{
	}
}
