using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x2000079")]
public class DebugTenjin : BaseTenjin
{
	[Token(Token = "0x6000532")]
	[Address(RVA = "0x2437268", Offset = "0x2433268", VA = "0x2437268", Slot = "8")]
	public override void Connect()
	{
	}

	[Token(Token = "0x6000533")]
	[Address(RVA = "0x2437308", Offset = "0x2433308", VA = "0x2437308", Slot = "9")]
	public override void Connect(string deferredDeeplink)
	{
	}

	[Token(Token = "0x6000534")]
	[Address(RVA = "0x24373A8", Offset = "0x24333A8", VA = "0x24373A8", Slot = "4")]
	public override void Init(string apiKey)
	{
	}

	[Token(Token = "0x6000535")]
	[Address(RVA = "0x2437448", Offset = "0x2433448", VA = "0x2437448", Slot = "5")]
	public override void InitWithSharedSecret(string apiKey, string sharedSecret)
	{
	}

	[Token(Token = "0x6000536")]
	[Address(RVA = "0x24374E8", Offset = "0x24334E8", VA = "0x24374E8", Slot = "6")]
	public override void InitWithAppSubversion(string apiKey, int appSubversion)
	{
	}

	[Token(Token = "0x6000537")]
	[Address(RVA = "0x24375C0", Offset = "0x24335C0", VA = "0x24375C0", Slot = "7")]
	public override void InitWithSharedSecretAppSubversion(string apiKey, string sharedSecret, int appSubversion)
	{
	}

	[Token(Token = "0x6000538")]
	[Address(RVA = "0x2437698", Offset = "0x2433698", VA = "0x2437698", Slot = "18")]
	public override void SendEvent(string eventName)
	{
	}

	[Token(Token = "0x6000539")]
	[Address(RVA = "0x2437738", Offset = "0x2433738", VA = "0x2437738", Slot = "19")]
	public override void SendEvent(string eventName, string eventValue)
	{
	}

	[Token(Token = "0x600053A")]
	[Address(RVA = "0x24377FC", Offset = "0x24337FC", VA = "0x24377FC", Slot = "20")]
	public override void Transaction(string productId, string currencyCode, int quantity, double unitPrice, string transactionId, string receipt, string signature)
	{
	}

	[Token(Token = "0x600053B")]
	[Address(RVA = "0x2437A1C", Offset = "0x2433A1C", VA = "0x2437A1C", Slot = "21")]
	public override void TransactionAmazon(string productId, string currencyCode, int quantity, double unitPrice, string receiptId, string userId)
	{
	}

	[Token(Token = "0x600053C")]
	[Address(RVA = "0x2437C0C", Offset = "0x2433C0C", VA = "0x2437C0C", Slot = "22")]
	public override void Subscription(string productId, string currencyCode, double unitPrice, string transactionId, string originalTransactionId, string receipt, string skTransaction, string purchaseToken, string purchaseData, string dataSignature)
	{
	}

	[Token(Token = "0x600053D")]
	[Address(RVA = "0x2437D6C", Offset = "0x2433D6C", VA = "0x2437D6C", Slot = "23")]
	public override void SubscriptionWithStoreKit(string productId, string currencyCode, double unitPrice)
	{
	}

	[Token(Token = "0x600053E")]
	[Address(RVA = "0x2437ECC", Offset = "0x2433ECC", VA = "0x2437ECC", Slot = "24")]
	public override void GetDeeplink(Tenjin.DeferredDeeplinkDelegate deferredDeeplinkDelegate)
	{
	}

	[Token(Token = "0x600053F")]
	[Address(RVA = "0x2437F5C", Offset = "0x2433F5C", VA = "0x2437F5C", Slot = "25")]
	public override void GetAttributionInfo(Tenjin.AttributionInfoDelegate attributionInfoDelegate)
	{
	}

	[Token(Token = "0x6000540")]
	[Address(RVA = "0x2437FEC", Offset = "0x2433FEC", VA = "0x2437FEC", Slot = "10")]
	public override void OptIn()
	{
	}

	[Token(Token = "0x6000541")]
	[Address(RVA = "0x243807C", Offset = "0x243407C", VA = "0x243807C", Slot = "11")]
	public override void OptOut()
	{
	}

	[Token(Token = "0x6000542")]
	[Address(RVA = "0x243810C", Offset = "0x243410C", VA = "0x243810C", Slot = "12")]
	public override void OptInParams(List<string> parameters)
	{
	}

	[Token(Token = "0x6000543")]
	[Address(RVA = "0x243819C", Offset = "0x243419C", VA = "0x243819C", Slot = "13")]
	public override void OptOutParams(List<string> parameters)
	{
	}

	[Token(Token = "0x6000544")]
	[Address(RVA = "0x243822C", Offset = "0x243422C", VA = "0x243822C", Slot = "14")]
	public override bool OptInOutUsingCMP()
	{
		return default;
	}

	[Token(Token = "0x6000545")]
	[Address(RVA = "0x24382C4", Offset = "0x24342C4", VA = "0x24382C4", Slot = "15")]
	public override void OptInGoogleDMA()
	{
	}

	[Token(Token = "0x6000546")]
	[Address(RVA = "0x2438354", Offset = "0x2434354", VA = "0x2438354", Slot = "16")]
	public override void OptOutGoogleDMA()
	{
	}

	[Token(Token = "0x6000547")]
	[Address(RVA = "0x24383E4", Offset = "0x24343E4", VA = "0x24383E4", Slot = "32")]
	public override void DebugLogs()
	{
	}

	[Token(Token = "0x6000548")]
	[Address(RVA = "0x2438474", Offset = "0x2434474", VA = "0x2438474", Slot = "17")]
	public override void AppendAppSubversion(int subversion)
	{
	}

	[Token(Token = "0x6000549")]
	[Address(RVA = "0x243852C", Offset = "0x243452C", VA = "0x243852C")]
	private void ImpressionHandler(string json)
	{
	}

	[Token(Token = "0x600054A")]
	[Address(RVA = "0x24385CC", Offset = "0x24345CC", VA = "0x24385CC", Slot = "34")]
	public override void SubscribeAppLovinImpressions()
	{
	}

	[Token(Token = "0x600054B")]
	[Address(RVA = "0x24386EC", Offset = "0x24346EC", VA = "0x24386EC", Slot = "35")]
	public override void AppLovinImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x600054C")]
	[Address(RVA = "0x243878C", Offset = "0x243478C", VA = "0x243878C")]
	private void AppLovinImpressionHandler(string json)
	{
	}

	[Token(Token = "0x600054D")]
	[Address(RVA = "0x243882C", Offset = "0x243482C", VA = "0x243882C", Slot = "36")]
	public override void SubscribeIronSourceImpressions()
	{
	}

	[Token(Token = "0x600054E")]
	[Address(RVA = "0x243894C", Offset = "0x243494C", VA = "0x243894C", Slot = "37")]
	public override void IronSourceImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x600054F")]
	[Address(RVA = "0x24389EC", Offset = "0x24349EC", VA = "0x24389EC", Slot = "38")]
	public override void SubscribeLevelPlayRewardedAdImpressions(object rewardedAd)
	{
	}

	[Token(Token = "0x6000550")]
	[Address(RVA = "0x2438B20", Offset = "0x2434B20", VA = "0x2438B20", Slot = "39")]
	public override void SubscribeLevelPlayInterstitialAdImpressions(object interstitialAd)
	{
	}

	[Token(Token = "0x6000551")]
	[Address(RVA = "0x2438C54", Offset = "0x2434C54", VA = "0x2438C54", Slot = "40")]
	public override void SubscribeLevelPlayBannerAdImpressions(object bannerAd)
	{
	}

	[Token(Token = "0x6000552")]
	[Address(RVA = "0x2438D88", Offset = "0x2434D88", VA = "0x2438D88")]
	private void IronSourceImpressionHandler(string json)
	{
	}

	[Token(Token = "0x6000553")]
	[Address(RVA = "0x2438E28", Offset = "0x2434E28", VA = "0x2438E28", Slot = "41")]
	public override void SubscribeHyperBidImpressions()
	{
	}

	[Token(Token = "0x6000554")]
	[Address(RVA = "0x2438F48", Offset = "0x2434F48", VA = "0x2438F48", Slot = "42")]
	public override void HyperBidImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x6000555")]
	[Address(RVA = "0x2438FE8", Offset = "0x2434FE8", VA = "0x2438FE8")]
	private void HyperBidImpressionHandler(string json)
	{
	}

	[Token(Token = "0x6000556")]
	[Address(RVA = "0x2439088", Offset = "0x2435088", VA = "0x2439088", Slot = "43")]
	public override void SubscribeAdMobBannerViewImpressions(object bannerView, string adUnitId)
	{
	}

	[Token(Token = "0x6000557")]
	[Address(RVA = "0x24391C4", Offset = "0x24351C4", VA = "0x24391C4", Slot = "44")]
	public override void SubscribeAdMobRewardedAdImpressions(object rewardedAd, string adUnitId)
	{
	}

	[Token(Token = "0x6000558")]
	[Address(RVA = "0x2439300", Offset = "0x2435300", VA = "0x2439300", Slot = "45")]
	public override void SubscribeAdMobInterstitialAdImpressions(object interstitialAd, string adUnitId)
	{
	}

	[Token(Token = "0x6000559")]
	[Address(RVA = "0x243943C", Offset = "0x243543C", VA = "0x243943C", Slot = "46")]
	public override void SubscribeAdMobRewardedInterstitialAdImpressions(object rewardedInterstitialAd, string adUnitId)
	{
	}

	[Token(Token = "0x600055A")]
	[Address(RVA = "0x2439578", Offset = "0x2435578", VA = "0x2439578", Slot = "47")]
	public override void AdMobImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x600055B")]
	[Address(RVA = "0x2439618", Offset = "0x2435618", VA = "0x2439618")]
	private void AdMobBannerViewImpressionHandler(string json)
	{
	}

	[Token(Token = "0x600055C")]
	[Address(RVA = "0x24396B8", Offset = "0x24356B8", VA = "0x24396B8")]
	private void AdMobRewardedAdImpressionHandler(string json)
	{
	}

	[Token(Token = "0x600055D")]
	[Address(RVA = "0x2439758", Offset = "0x2435758", VA = "0x2439758")]
	private void AdMobInterstitialAdImpressionHandler(string json)
	{
	}

	[Token(Token = "0x600055E")]
	[Address(RVA = "0x24397F8", Offset = "0x24357F8", VA = "0x24397F8")]
	private void AdMobRewardedInterstitialAdImpressionHandler(string json)
	{
	}

	[Token(Token = "0x600055F")]
	[Address(RVA = "0x2439898", Offset = "0x2435898", VA = "0x2439898", Slot = "26")]
	public override void RegisterAppForAdNetworkAttribution()
	{
	}

	[Token(Token = "0x6000560")]
	[Address(RVA = "0x2439928", Offset = "0x2435928", VA = "0x2439928", Slot = "27")]
	public override void UpdateConversionValue(int conversionValue)
	{
	}

	[Token(Token = "0x6000561")]
	[Address(RVA = "0x24399E0", Offset = "0x24359E0", VA = "0x24399E0", Slot = "28")]
	public override void UpdatePostbackConversionValue(int conversionValue)
	{
	}

	[Token(Token = "0x6000562")]
	[Address(RVA = "0x2439A98", Offset = "0x2435A98", VA = "0x2439A98", Slot = "29")]
	public override void UpdatePostbackConversionValue(int conversionValue, string coarseValue)
	{
	}

	[Token(Token = "0x6000563")]
	[Address(RVA = "0x2439B60", Offset = "0x2435B60", VA = "0x2439B60", Slot = "30")]
	public override void UpdatePostbackConversionValue(int conversionValue, string coarseValue, bool lockWindow)
	{
	}

	[Token(Token = "0x6000564")]
	[Address(RVA = "0x2439C5C", Offset = "0x2435C5C", VA = "0x2439C5C", Slot = "48")]
	public override void SubscribeTopOnImpressions()
	{
	}

	[Token(Token = "0x6000565")]
	[Address(RVA = "0x2439D7C", Offset = "0x2435D7C", VA = "0x2439D7C", Slot = "49")]
	public override void TopOnImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x6000566")]
	[Address(RVA = "0x2439E1C", Offset = "0x2435E1C", VA = "0x2439E1C")]
	private void TopOnImpressionHandler(string json)
	{
	}

	[Token(Token = "0x6000567")]
	[Address(RVA = "0x2439EBC", Offset = "0x2435EBC", VA = "0x2439EBC", Slot = "31")]
	public override void RequestTrackingAuthorizationWithCompletionHandler(Action<int> trackingAuthorizationCallback)
	{
	}

	[Token(Token = "0x6000568")]
	[Address(RVA = "0x2439F4C", Offset = "0x2435F4C", VA = "0x2439F4C", Slot = "33")]
	public override void SetAppStoreType(AppStoreType appStoreType)
	{
	}

	[Token(Token = "0x6000569")]
	[Address(RVA = "0x2439FDC", Offset = "0x2435FDC", VA = "0x2439FDC", Slot = "59")]
	public override void HandleOpenUrl(string url)
	{
	}

	[Token(Token = "0x600056A")]
	[Address(RVA = "0x243A07C", Offset = "0x243607C", VA = "0x243A07C", Slot = "60")]
	public override void SetCustomerUserId(string userId)
	{
	}

	[Token(Token = "0x600056B")]
	[Address(RVA = "0x243A10C", Offset = "0x243610C", VA = "0x243A10C", Slot = "61")]
	public override string GetCustomerUserId()
	{
		return null;
	}

	[Token(Token = "0x600056C")]
	[Address(RVA = "0x243A1A4", Offset = "0x24361A4", VA = "0x243A1A4", Slot = "62")]
	public override void SetSessionTime(int time)
	{
	}

	[Token(Token = "0x600056D")]
	[Address(RVA = "0x243A234", Offset = "0x2436234", VA = "0x243A234", Slot = "63")]
	public override void SetCacheEventSetting(bool setting)
	{
	}

	[Token(Token = "0x600056E")]
	[Address(RVA = "0x243A2C4", Offset = "0x24362C4", VA = "0x243A2C4", Slot = "64")]
	public override void SetEncryptRequestsSetting(bool setting)
	{
	}

	[Token(Token = "0x600056F")]
	[Address(RVA = "0x243A354", Offset = "0x2436354", VA = "0x243A354", Slot = "66")]
	public override void SetGoogleDMAParameters(bool adPersonalization, bool adUserData)
	{
	}

	[Token(Token = "0x6000570")]
	[Address(RVA = "0x243A3E4", Offset = "0x24363E4", VA = "0x243A3E4", Slot = "65")]
	public override string GetAnalyticsInstallationId()
	{
		return null;
	}

	[Token(Token = "0x6000571")]
	[Address(RVA = "0x243A47C", Offset = "0x243647C", VA = "0x243A47C", Slot = "52")]
	public override void CASImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x6000572")]
	[Address(RVA = "0x243A50C", Offset = "0x243650C", VA = "0x243A50C", Slot = "50")]
	public override void SubscribeCASImpressions(object casManager)
	{
	}

	[Token(Token = "0x6000573")]
	[Address(RVA = "0x243A59C", Offset = "0x243659C", VA = "0x243A59C", Slot = "51")]
	public override void SubscribeCASBannerImpressions(object bannerView)
	{
	}

	[Token(Token = "0x6000574")]
	[Address(RVA = "0x243A62C", Offset = "0x243662C", VA = "0x243A62C", Slot = "53")]
	public override void SubscribeTradPlusImpressions()
	{
	}

	[Token(Token = "0x6000575")]
	[Address(RVA = "0x243A6BC", Offset = "0x24366BC", VA = "0x243A6BC", Slot = "54")]
	public override void TradPlusImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x6000576")]
	[Address(RVA = "0x243A74C", Offset = "0x243674C", VA = "0x243A74C", Slot = "55")]
	public override void TradPlusImpressionFromAdInfo(Dictionary<string, object> adInfo)
	{
	}

	[Token(Token = "0x6000577")]
	[Address(RVA = "0x243A7DC", Offset = "0x24367DC", VA = "0x243A7DC", Slot = "56")]
	public override void SubscribeCloudXImpressions()
	{
	}

	[Token(Token = "0x6000578")]
	[Address(RVA = "0x243A86C", Offset = "0x243686C", VA = "0x243A86C", Slot = "57")]
	public override void CloudXImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x6000579")]
	[Address(RVA = "0x243A8FC", Offset = "0x24368FC", VA = "0x243A8FC", Slot = "58")]
	public override void CustomImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x600057A")]
	[Address(RVA = "0x243A98C", Offset = "0x243698C", VA = "0x243A98C", Slot = "67")]
	public override Dictionary<string, string> GetUserProfileDictionary()
	{
		return null;
	}

	[Token(Token = "0x600057B")]
	[Address(RVA = "0x243AA60", Offset = "0x2436A60", VA = "0x243AA60", Slot = "68")]
	public override void ResetUserProfile()
	{
	}

	[Token(Token = "0x600057C")]
	[Address(RVA = "0x243AAF0", Offset = "0x2436AF0", VA = "0x243AAF0")]
	public DebugTenjin()
	{
	}
}
