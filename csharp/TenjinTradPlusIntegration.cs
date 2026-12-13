using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000092")]
public class TenjinTradPlusIntegration
{
	[Token(Token = "0x4000360")]
	[FieldOffset(Offset = "0x0")]
	private static bool _subscribed_tradplus;

	[Token(Token = "0x60005F8")]
	[Address(RVA = "0x243F1BC", Offset = "0x243B1BC", VA = "0x243F1BC")]
	public TenjinTradPlusIntegration()
	{
	}

	[Token(Token = "0x60005F9")]
	[Address(RVA = "0x243F1C8", Offset = "0x243B1C8", VA = "0x243F1C8")]
	public static void ListenForImpressions(Action<string> callback)
	{
	}

	[Token(Token = "0x60005FA")]
	[Address(RVA = "0x243F1D0", Offset = "0x243B1D0", VA = "0x243F1D0")]
	public static void ImpressionFromAdInfo(Action<string> callback, Dictionary<string, object> adInfo)
	{
	}

	[Token(Token = "0x60005FB")]
	[Address(RVA = "0x243F2AC", Offset = "0x243B2AC", VA = "0x243F2AC")]
	private static TradPlusAdImpressionData MapAndroidAdData(Dictionary<string, object> adInfo)
	{
		return null;
	}

	[Token(Token = "0x60005FC")]
	[Address(RVA = "0x243F660", Offset = "0x243B660", VA = "0x243F660")]
	private static TradPlusAdImpressionData MapIosAdData(Dictionary<string, object> adInfo)
	{
		return null;
	}

	[Token(Token = "0x60005FD")]
	[Address(RVA = "0x243FA94", Offset = "0x243BA94", VA = "0x243FA94")]
	private static string FormatFromNumber(int number)
	{
		return null;
	}
}
