using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000074")]
public class AndroidTenjin : BaseTenjin
{
	[Token(Token = "0x2000075")]
	private class DeferredDeeplinkListener : AndroidJavaProxy
	{
		[Token(Token = "0x40002CD")]
		[FieldOffset(Offset = "0x20")]
		private Tenjin.DeferredDeeplinkDelegate callback;

		[Token(Token = "0x60004E5")]
		[Address(RVA = "0x24319FC", Offset = "0x242D9FC", VA = "0x24319FC")]
		public DeferredDeeplinkListener(Tenjin.DeferredDeeplinkDelegate deferredDeeplinkCallback)
		{
		}

		[Token(Token = "0x60004E6")]
		[Address(RVA = "0x2436434", Offset = "0x2432434", VA = "0x2436434")]
		public void onSuccess(bool clickedTenjinLink, bool isFirstSession, AndroidJavaObject data)
		{
		}
	}

	[Token(Token = "0x2000076")]
	private class AttributionInfoListener : AndroidJavaProxy
	{
		[Token(Token = "0x40002CE")]
		[FieldOffset(Offset = "0x20")]
		private Tenjin.AttributionInfoDelegate callback;

		[Token(Token = "0x60004E7")]
		[Address(RVA = "0x2431BFC", Offset = "0x242DBFC", VA = "0x2431BFC")]
		public AttributionInfoListener(Tenjin.AttributionInfoDelegate getAttributionInfoCallback)
		{
		}

		[Token(Token = "0x60004E8")]
		[Address(RVA = "0x2436B1C", Offset = "0x2432B1C", VA = "0x2436B1C")]
		public void onSuccess(AndroidJavaObject data)
		{
		}
	}

	[Token(Token = "0x40002C9")]
	private const string AndroidJavaTenjinClass = "com.tenjin.android.TenjinSDK";

	[Token(Token = "0x40002CA")]
	private const string AndroidJavaTenjinAppStoreType = "com.tenjin.android.TenjinSDK$AppStoreType";

	[Token(Token = "0x40002CB")]
	[FieldOffset(Offset = "0x40")]
	private AndroidJavaObject tenjinJava;

	[Token(Token = "0x40002CC")]
	[FieldOffset(Offset = "0x48")]
	private AndroidJavaObject activity;

	[Token(Token = "0x6000495")]
	[Address(RVA = "0x242F224", Offset = "0x242B224", VA = "0x242F224", Slot = "4")]
	public override void Init(string apiKey)
	{
	}

	[Token(Token = "0x6000496")]
	[Address(RVA = "0x242F7CC", Offset = "0x242B7CC", VA = "0x242F7CC", Slot = "5")]
	public override void InitWithSharedSecret(string apiKey, string sharedSecret)
	{
	}

	[Token(Token = "0x6000497")]
	[Address(RVA = "0x242FA78", Offset = "0x242BA78", VA = "0x242FA78", Slot = "6")]
	public override void InitWithAppSubversion(string apiKey, int appSubversion)
	{
	}

	[Token(Token = "0x6000498")]
	[Address(RVA = "0x242FDFC", Offset = "0x242BDFC", VA = "0x242FDFC", Slot = "7")]
	public override void InitWithSharedSecretAppSubversion(string apiKey, string sharedSecret, int appSubversion)
	{
	}

	[Token(Token = "0x6000499")]
	[Address(RVA = "0x242F4A4", Offset = "0x242B4A4", VA = "0x242F4A4")]
	private void SetUnityVersionInNativeSDK()
	{
	}

	[Token(Token = "0x600049A")]
	[Address(RVA = "0x242F700", Offset = "0x242B700", VA = "0x242F700")]
	private void initActivity()
	{
	}

	[Token(Token = "0x600049B")]
	[Address(RVA = "0x24301B8", Offset = "0x242C1B8", VA = "0x24301B8", Slot = "8")]
	public override void Connect()
	{
	}

	[Token(Token = "0x600049C")]
	[Address(RVA = "0x24302EC", Offset = "0x242C2EC", VA = "0x24302EC", Slot = "9")]
	public override void Connect(string deferredDeeplink)
	{
	}

	[Token(Token = "0x600049D")]
	[Address(RVA = "0x2430448", Offset = "0x242C448", VA = "0x2430448", Slot = "18")]
	public override void SendEvent(string eventName)
	{
	}

	[Token(Token = "0x600049E")]
	[Address(RVA = "0x243052C", Offset = "0x242C52C", VA = "0x243052C", Slot = "19")]
	public override void SendEvent(string eventName, string eventValue)
	{
	}

	[Token(Token = "0x600049F")]
	[Address(RVA = "0x243063C", Offset = "0x242C63C", VA = "0x243063C", Slot = "20")]
	public override void Transaction(string productId, string currencyCode, int quantity, double unitPrice, string transactionId, string receipt, string signature)
	{
	}

	[Token(Token = "0x60004A0")]
	[Address(RVA = "0x2430BE4", Offset = "0x242CBE4", VA = "0x2430BE4", Slot = "22")]
	public override void Subscription(string productId, string currencyCode, double unitPrice, string transactionId, string originalTransactionId, string receipt, string skTransaction, string purchaseToken, string purchaseData, string dataSignature)
	{
	}

	[Token(Token = "0x60004A1")]
	[Address(RVA = "0x2431200", Offset = "0x242D200", VA = "0x2431200", Slot = "23")]
	public override void SubscriptionWithStoreKit(string productId, string currencyCode, double unitPrice)
	{
	}

	[Token(Token = "0x60004A2")]
	[Address(RVA = "0x24312BC", Offset = "0x242D2BC", VA = "0x24312BC", Slot = "21")]
	public override void TransactionAmazon(string productId, string currencyCode, int quantity, double unitPrice, string receiptId, string userId)
	{
	}

	[Token(Token = "0x60004A3")]
	[Address(RVA = "0x24318E8", Offset = "0x242D8E8", VA = "0x24318E8", Slot = "24")]
	public override void GetDeeplink(Tenjin.DeferredDeeplinkDelegate deferredDeeplinkDelegate)
	{
	}

	[Token(Token = "0x60004A4")]
	[Address(RVA = "0x2431AA8", Offset = "0x242DAA8", VA = "0x2431AA8", Slot = "25")]
	public override void GetAttributionInfo(Tenjin.AttributionInfoDelegate attributionInfoDelegate)
	{
	}

	[Token(Token = "0x60004A5")]
	[Address(RVA = "0x2431CA8", Offset = "0x242DCA8", VA = "0x2431CA8", Slot = "10")]
	public override void OptIn()
	{
	}

	[Token(Token = "0x60004A6")]
	[Address(RVA = "0x2431D98", Offset = "0x242DD98", VA = "0x2431D98", Slot = "11")]
	public override void OptOut()
	{
	}

	[Token(Token = "0x60004A7")]
	[Address(RVA = "0x2431E88", Offset = "0x242DE88", VA = "0x2431E88", Slot = "12")]
	public override void OptInParams(List<string> parameters)
	{
	}

	[Token(Token = "0x60004A8")]
	[Address(RVA = "0x2431F9C", Offset = "0x242DF9C", VA = "0x2431F9C", Slot = "13")]
	public override void OptOutParams(List<string> parameters)
	{
	}

	[Token(Token = "0x60004A9")]
	[Address(RVA = "0x24320B0", Offset = "0x242E0B0", VA = "0x24320B0", Slot = "14")]
	public override bool OptInOutUsingCMP()
	{
		return default;
	}

	[Token(Token = "0x60004AA")]
	[Address(RVA = "0x24321EC", Offset = "0x242E1EC", VA = "0x24321EC", Slot = "15")]
	public override void OptInGoogleDMA()
	{
	}

	[Token(Token = "0x60004AB")]
	[Address(RVA = "0x24322D4", Offset = "0x242E2D4", VA = "0x24322D4", Slot = "16")]
	public override void OptOutGoogleDMA()
	{
	}

	[Token(Token = "0x60004AC")]
	[Address(RVA = "0x24323BC", Offset = "0x242E3BC", VA = "0x24323BC", Slot = "26")]
	public override void RegisterAppForAdNetworkAttribution()
	{
	}

	[Token(Token = "0x60004AD")]
	[Address(RVA = "0x24323C4", Offset = "0x242E3C4", VA = "0x24323C4", Slot = "27")]
	public override void UpdateConversionValue(int conversionValue)
	{
	}

	[Token(Token = "0x60004AE")]
	[Address(RVA = "0x2432480", Offset = "0x242E480", VA = "0x2432480", Slot = "28")]
	public override void UpdatePostbackConversionValue(int conversionValue)
	{
	}

	[Token(Token = "0x60004AF")]
	[Address(RVA = "0x243253C", Offset = "0x242E53C", VA = "0x243253C", Slot = "29")]
	public override void UpdatePostbackConversionValue(int conversionValue, string coarseValue)
	{
	}

	[Token(Token = "0x60004B0")]
	[Address(RVA = "0x24325F8", Offset = "0x242E5F8", VA = "0x24325F8", Slot = "30")]
	public override void UpdatePostbackConversionValue(int conversionValue, string coarseValue, bool lockWindow)
	{
	}

	[Token(Token = "0x60004B1")]
	[Address(RVA = "0x24326B4", Offset = "0x242E6B4", VA = "0x24326B4", Slot = "31")]
	public override void RequestTrackingAuthorizationWithCompletionHandler(Action<int> trackingAuthorizationCallback)
	{
	}

	[Token(Token = "0x60004B2")]
	[Address(RVA = "0x24326BC", Offset = "0x242E6BC", VA = "0x24326BC", Slot = "17")]
	public override void AppendAppSubversion(int appSubversion)
	{
	}

	[Token(Token = "0x60004B3")]
	[Address(RVA = "0x24327C0", Offset = "0x242E7C0", VA = "0x24327C0", Slot = "32")]
	public override void DebugLogs()
	{
	}

	[Token(Token = "0x60004B4")]
	[Address(RVA = "0x2432850", Offset = "0x242E850", VA = "0x2432850", Slot = "34")]
	public override void SubscribeAppLovinImpressions()
	{
	}

	[Token(Token = "0x60004B5")]
	[Address(RVA = "0x2432970", Offset = "0x242E970", VA = "0x2432970", Slot = "35")]
	public override void AppLovinImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x60004B6")]
	[Address(RVA = "0x2432978", Offset = "0x242E978", VA = "0x2432978")]
	private void AppLovinImpressionHandler(string json)
	{
	}

	[Token(Token = "0x60004B7")]
	[Address(RVA = "0x2432AA8", Offset = "0x242EAA8", VA = "0x2432AA8", Slot = "36")]
	public override void SubscribeIronSourceImpressions()
	{
	}

	[Token(Token = "0x60004B8")]
	[Address(RVA = "0x2432BC8", Offset = "0x242EBC8", VA = "0x2432BC8", Slot = "38")]
	public override void SubscribeLevelPlayRewardedAdImpressions(object rewardedAd)
	{
	}

	[Token(Token = "0x60004B9")]
	[Address(RVA = "0x2432CFC", Offset = "0x242ECFC", VA = "0x2432CFC", Slot = "39")]
	public override void SubscribeLevelPlayInterstitialAdImpressions(object interstitialAd)
	{
	}

	[Token(Token = "0x60004BA")]
	[Address(RVA = "0x2432E30", Offset = "0x242EE30", VA = "0x2432E30", Slot = "40")]
	public override void SubscribeLevelPlayBannerAdImpressions(object bannerAd)
	{
	}

	[Token(Token = "0x60004BB")]
	[Address(RVA = "0x2432F64", Offset = "0x242EF64", VA = "0x2432F64", Slot = "37")]
	public override void IronSourceImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x60004BC")]
	[Address(RVA = "0x2432F6C", Offset = "0x242EF6C", VA = "0x2432F6C")]
	private void IronSourceImpressionHandler(string json)
	{
	}

	[Token(Token = "0x60004BD")]
	[Address(RVA = "0x243309C", Offset = "0x242F09C", VA = "0x243309C", Slot = "41")]
	public override void SubscribeHyperBidImpressions()
	{
	}

	[Token(Token = "0x60004BE")]
	[Address(RVA = "0x24331BC", Offset = "0x242F1BC", VA = "0x24331BC", Slot = "42")]
	public override void HyperBidImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x60004BF")]
	[Address(RVA = "0x24331C4", Offset = "0x242F1C4", VA = "0x24331C4")]
	private void HyperBidImpressionHandler(string json)
	{
	}

	[Token(Token = "0x60004C0")]
	[Address(RVA = "0x24332F4", Offset = "0x242F2F4", VA = "0x24332F4", Slot = "43")]
	public override void SubscribeAdMobBannerViewImpressions(object bannerView, string adUnitId)
	{
	}

	[Token(Token = "0x60004C1")]
	[Address(RVA = "0x2433430", Offset = "0x242F430", VA = "0x2433430", Slot = "44")]
	public override void SubscribeAdMobRewardedAdImpressions(object rewardedAd, string adUnitId)
	{
	}

	[Token(Token = "0x60004C2")]
	[Address(RVA = "0x243356C", Offset = "0x242F56C", VA = "0x243356C", Slot = "45")]
	public override void SubscribeAdMobInterstitialAdImpressions(object interstitialAd, string adUnitId)
	{
	}

	[Token(Token = "0x60004C3")]
	[Address(RVA = "0x24336A8", Offset = "0x242F6A8", VA = "0x24336A8", Slot = "46")]
	public override void SubscribeAdMobRewardedInterstitialAdImpressions(object rewardedInterstitialAd, string adUnitId)
	{
	}

	[Token(Token = "0x60004C4")]
	[Address(RVA = "0x24337E4", Offset = "0x242F7E4", VA = "0x24337E4", Slot = "47")]
	public override void AdMobImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x60004C5")]
	[Address(RVA = "0x2433914", Offset = "0x242F914", VA = "0x2433914")]
	private void AdMobBannerViewImpressionHandler(string json)
	{
	}

	[Token(Token = "0x60004C6")]
	[Address(RVA = "0x2433A44", Offset = "0x242FA44", VA = "0x2433A44")]
	private void AdMobRewardedAdImpressionHandler(string json)
	{
	}

	[Token(Token = "0x60004C7")]
	[Address(RVA = "0x2433B74", Offset = "0x242FB74", VA = "0x2433B74")]
	private void AdMobInterstitialAdImpressionHandler(string json)
	{
	}

	[Token(Token = "0x60004C8")]
	[Address(RVA = "0x2433CA4", Offset = "0x242FCA4", VA = "0x2433CA4")]
	private void AdMobRewardedInterstitialAdImpressionHandler(string json)
	{
	}

	[Token(Token = "0x60004C9")]
	[Address(RVA = "0x2433DD4", Offset = "0x242FDD4", VA = "0x2433DD4", Slot = "48")]
	public override void SubscribeTopOnImpressions()
	{
	}

	[Token(Token = "0x60004CA")]
	[Address(RVA = "0x2433EF4", Offset = "0x242FEF4", VA = "0x2433EF4", Slot = "49")]
	public override void TopOnImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x60004CB")]
	[Address(RVA = "0x2433EFC", Offset = "0x242FEFC", VA = "0x2433EFC")]
	private void TopOnImpressionHandler(string json)
	{
	}

	[Token(Token = "0x60004CC")]
	[Address(RVA = "0x243402C", Offset = "0x243002C", VA = "0x243402C", Slot = "50")]
	public override void SubscribeCASImpressions(object casManager)
	{
	}

	[Token(Token = "0x60004CD")]
	[Address(RVA = "0x2434160", Offset = "0x2430160", VA = "0x2434160", Slot = "51")]
	public override void SubscribeCASBannerImpressions(object casBannerView)
	{
	}

	[Token(Token = "0x60004CE")]
	[Address(RVA = "0x2434294", Offset = "0x2430294", VA = "0x2434294", Slot = "52")]
	public override void CASImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x60004CF")]
	[Address(RVA = "0x243429C", Offset = "0x243029C", VA = "0x243429C")]
	private void CASImpressionHandler(string json)
	{
	}

	[Token(Token = "0x60004D0")]
	[Address(RVA = "0x24343CC", Offset = "0x24303CC", VA = "0x24343CC", Slot = "53")]
	public override void SubscribeTradPlusImpressions()
	{
	}

	[Token(Token = "0x60004D1")]
	[Address(RVA = "0x2434488", Offset = "0x2430488", VA = "0x2434488", Slot = "54")]
	public override void TradPlusImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x60004D2")]
	[Address(RVA = "0x24345E4", Offset = "0x24305E4", VA = "0x24345E4", Slot = "55")]
	public override void TradPlusImpressionFromAdInfo(Dictionary<string, object> adInfo)
	{
	}

	[Token(Token = "0x60004D3")]
	[Address(RVA = "0x24346B4", Offset = "0x24306B4", VA = "0x24346B4", Slot = "56")]
	public override void SubscribeCloudXImpressions()
	{
	}

	[Token(Token = "0x60004D4")]
	[Address(RVA = "0x24347D4", Offset = "0x24307D4", VA = "0x24347D4", Slot = "57")]
	public override void CloudXImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x60004D5")]
	[Address(RVA = "0x24347DC", Offset = "0x24307DC", VA = "0x24347DC")]
	private void CloudXImpressionHandler(string json)
	{
	}

	[Token(Token = "0x60004D6")]
	[Address(RVA = "0x243490C", Offset = "0x243090C", VA = "0x243490C", Slot = "58")]
	public override void CustomImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x60004D7")]
	[Address(RVA = "0x2434490", Offset = "0x2430490", VA = "0x2434490")]
	public void TradPlusILRDHandler(string json)
	{
	}

	[Token(Token = "0x60004D8")]
	[Address(RVA = "0x2434A60", Offset = "0x2430A60", VA = "0x2434A60", Slot = "33")]
	public override void SetAppStoreType(AppStoreType appStoreType)
	{
	}

	[Token(Token = "0x60004D9")]
	[Address(RVA = "0x2434C58", Offset = "0x2430C58", VA = "0x2434C58", Slot = "59")]
	public override void HandleOpenUrl(string url)
	{
	}

	[Token(Token = "0x60004DA")]
	[Address(RVA = "0x2434D88", Offset = "0x2430D88", VA = "0x2434D88", Slot = "60")]
	public override void SetCustomerUserId(string userId)
	{
	}

	[Token(Token = "0x60004DB")]
	[Address(RVA = "0x2434EB8", Offset = "0x2430EB8", VA = "0x2434EB8", Slot = "61")]
	public override string GetCustomerUserId()
	{
		return null;
	}

	[Token(Token = "0x60004DC")]
	[Address(RVA = "0x2434FF4", Offset = "0x2430FF4", VA = "0x2434FF4", Slot = "62")]
	public override void SetSessionTime(int time)
	{
	}

	[Token(Token = "0x60004DD")]
	[Address(RVA = "0x2435164", Offset = "0x2431164", VA = "0x2435164", Slot = "63")]
	public override void SetCacheEventSetting(bool setting)
	{
	}

	[Token(Token = "0x60004DE")]
	[Address(RVA = "0x243558C", Offset = "0x243158C", VA = "0x243558C", Slot = "64")]
	public override void SetEncryptRequestsSetting(bool setting)
	{
	}

	[Token(Token = "0x60004DF")]
	[Address(RVA = "0x24359B4", Offset = "0x24319B4", VA = "0x24359B4", Slot = "65")]
	public override string GetAnalyticsInstallationId()
	{
		return null;
	}

	[Token(Token = "0x60004E0")]
	[Address(RVA = "0x2435AF0", Offset = "0x2431AF0", VA = "0x2435AF0", Slot = "66")]
	public override void SetGoogleDMAParameters(bool adPersonalization, bool adUserData)
	{
	}

	[Token(Token = "0x60004E1")]
	[Address(RVA = "0x2435C84", Offset = "0x2431C84", VA = "0x2435C84", Slot = "67")]
	public override Dictionary<string, string> GetUserProfileDictionary()
	{
		return null;
	}

	[Token(Token = "0x60004E2")]
	[Address(RVA = "0x2436294", Offset = "0x2432294", VA = "0x2436294", Slot = "68")]
	public override void ResetUserProfile()
	{
	}

	[Token(Token = "0x60004E3")]
	[Address(RVA = "0x2435DC8", Offset = "0x2431DC8", VA = "0x2435DC8")]
	private Dictionary<string, string> ConvertJavaMapToDict(AndroidJavaObject javaMap)
	{
		return null;
	}

	[Token(Token = "0x60004E4")]
	[Address(RVA = "0x24363BC", Offset = "0x24323BC", VA = "0x24363BC")]
	public AndroidTenjin()
	{
	}
}
