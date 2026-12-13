using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000081")]
public static class TenjinAdNetworks
{
	[Token(Token = "0x40002E6")]
	[FieldOffset(Offset = "0x0")]
	public static Action<Action<string>> AppLovinListenForImpressions;

	[Token(Token = "0x40002E7")]
	[FieldOffset(Offset = "0x8")]
	public static Action<Action<string>> IronSourceListenForImpressions;

	[Token(Token = "0x40002E8")]
	[FieldOffset(Offset = "0x10")]
	public static Action<object, Action<string>> IronSourceSubscribeLevelPlayRewardedImpressions;

	[Token(Token = "0x40002E9")]
	[FieldOffset(Offset = "0x18")]
	public static Action<object, Action<string>> IronSourceSubscribeLevelPlayInterstitialImpressions;

	[Token(Token = "0x40002EA")]
	[FieldOffset(Offset = "0x20")]
	public static Action<object, Action<string>> IronSourceSubscribeLevelPlayBannerImpressions;

	[Token(Token = "0x40002EB")]
	[FieldOffset(Offset = "0x28")]
	public static Action<Action<string>> HyperBidListenForImpressions;

	[Token(Token = "0x40002EC")]
	[FieldOffset(Offset = "0x30")]
	public static Action<object, string, Action<string>> AdMobListenForBannerViewImpressions;

	[Token(Token = "0x40002ED")]
	[FieldOffset(Offset = "0x38")]
	public static Action<object, string, Action<string>> AdMobListenForRewardedAdImpressions;

	[Token(Token = "0x40002EE")]
	[FieldOffset(Offset = "0x40")]
	public static Action<object, string, Action<string>> AdMobListenForInterstitialAdImpressions;

	[Token(Token = "0x40002EF")]
	[FieldOffset(Offset = "0x48")]
	public static Action<object, string, Action<string>> AdMobListenForRewardedInterstitialAdImpressions;

	[Token(Token = "0x40002F0")]
	[FieldOffset(Offset = "0x50")]
	public static Action<Action<string>> TopOnListenForImpressions;

	[Token(Token = "0x40002F1")]
	[FieldOffset(Offset = "0x58")]
	public static Action<Action<string>, object> CASListenForImpressions;

	[Token(Token = "0x40002F2")]
	[FieldOffset(Offset = "0x60")]
	public static Action<Action<string>, object> CASListenForBannerImpressions;

	[Token(Token = "0x40002F3")]
	[FieldOffset(Offset = "0x68")]
	public static Action<Action<string>> TradPlusListenForImpressions;

	[Token(Token = "0x40002F4")]
	[FieldOffset(Offset = "0x70")]
	public static Action<Action<string>, Dictionary<string, object>> TradPlusImpressionFromAdInfo;

	[Token(Token = "0x40002F5")]
	[FieldOffset(Offset = "0x78")]
	public static Action<Action<string>> CloudXListenForImpressions;
}
