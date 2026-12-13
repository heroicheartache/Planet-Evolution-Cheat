using System;
using Il2CppDummyDll;

[Token(Token = "0x200008C")]
public class TenjinIronSourceIntegration
{
	[Token(Token = "0x60005E8")]
	[Address(RVA = "0x243ED58", Offset = "0x243AD58", VA = "0x243ED58")]
	public static void ListenForImpressions(Action<string> callback)
	{
	}

	[Token(Token = "0x60005E9")]
	[Address(RVA = "0x243ED60", Offset = "0x243AD60", VA = "0x243ED60")]
	public static void SubscribeLevelPlayRewardedImpressions(object rewardedAd, Action<string> callback)
	{
	}

	[Token(Token = "0x60005EA")]
	[Address(RVA = "0x243ED68", Offset = "0x243AD68", VA = "0x243ED68")]
	public static void SubscribeLevelPlayInterstitialImpressions(object interstitialAd, Action<string> callback)
	{
	}

	[Token(Token = "0x60005EB")]
	[Address(RVA = "0x243ED70", Offset = "0x243AD70", VA = "0x243ED70")]
	public static void SubscribeLevelPlayBannerImpressions(object bannerAd, Action<string> callback)
	{
	}

	[Token(Token = "0x60005EC")]
	[Address(RVA = "0x243ED78", Offset = "0x243AD78", VA = "0x243ED78")]
	private static void SendLevelPlayImpression(object adInfoObj, Action<string> callback)
	{
	}

	[Token(Token = "0x60005ED")]
	[Address(RVA = "0x243ED80", Offset = "0x243AD80", VA = "0x243ED80")]
	public TenjinIronSourceIntegration()
	{
	}
}
