using System;
using Il2CppDummyDll;

[Token(Token = "0x200007E")]
public class TenjinAdMobIntegration
{
	[Token(Token = "0x40002DC")]
	[FieldOffset(Offset = "0x0")]
	private static bool _subscribed_banner;

	[Token(Token = "0x40002DD")]
	[FieldOffset(Offset = "0x1")]
	private static bool _subscribed_rewarded;

	[Token(Token = "0x40002DE")]
	[FieldOffset(Offset = "0x2")]
	private static bool _subscribed_interstitial;

	[Token(Token = "0x40002DF")]
	[FieldOffset(Offset = "0x3")]
	private static bool _subscribed_rewarded_interstitial;

	[Token(Token = "0x60005CD")]
	[Address(RVA = "0x243E0C4", Offset = "0x243A0C4", VA = "0x243E0C4")]
	public TenjinAdMobIntegration()
	{
	}

	[Token(Token = "0x60005CE")]
	[Address(RVA = "0x243E0D0", Offset = "0x243A0D0", VA = "0x243E0D0")]
	public static void ListenForBannerViewImpressions(object bannerView, string adUnitId, Action<string> callback)
	{
	}

	[Token(Token = "0x60005CF")]
	[Address(RVA = "0x243E0D8", Offset = "0x243A0D8", VA = "0x243E0D8")]
	public static void ListenForRewardedAdImpressions(object rewardedAd, string adUnitId, Action<string> callback)
	{
	}

	[Token(Token = "0x60005D0")]
	[Address(RVA = "0x243E0E0", Offset = "0x243A0E0", VA = "0x243E0E0")]
	public static void ListenForInterstitialAdImpressions(object interstitialAd, string adUnitId, Action<string> callback)
	{
	}

	[Token(Token = "0x60005D1")]
	[Address(RVA = "0x243E0E8", Offset = "0x243A0E8", VA = "0x243E0E8")]
	public static void ListenForRewardedInterstitialAdImpressions(object rewardedInterstitialAd, string adUnitId, Action<string> callback)
	{
	}
}
