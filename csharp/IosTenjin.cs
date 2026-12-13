using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200007A")]
public class IosTenjin : BaseTenjin
{
	[Token(Token = "0x600057D")]
	[Address(RVA = "0x243AAF8", Offset = "0x2436AF8", VA = "0x243AAF8", Slot = "4")]
	public override void Init(string apiKey)
	{
	}

	[Token(Token = "0x600057E")]
	[Address(RVA = "0x243ABAC", Offset = "0x2436BAC", VA = "0x243ABAC", Slot = "5")]
	public override void InitWithSharedSecret(string apiKey, string sharedSecret)
	{
	}

	[Token(Token = "0x600057F")]
	[Address(RVA = "0x243AC64", Offset = "0x2436C64", VA = "0x243AC64", Slot = "6")]
	public override void InitWithAppSubversion(string apiKey, int appSubversion)
	{
	}

	[Token(Token = "0x6000580")]
	[Address(RVA = "0x243AD54", Offset = "0x2436D54", VA = "0x243AD54", Slot = "7")]
	public override void InitWithSharedSecretAppSubversion(string apiKey, string sharedSecret, int appSubversion)
	{
	}

	[Token(Token = "0x6000581")]
	[Address(RVA = "0x243AE48", Offset = "0x2436E48", VA = "0x243AE48", Slot = "8")]
	public override void Connect()
	{
	}

	[Token(Token = "0x6000582")]
	[Address(RVA = "0x243AED8", Offset = "0x2436ED8", VA = "0x243AED8", Slot = "9")]
	public override void Connect(string deferredDeeplink)
	{
	}

	[Token(Token = "0x6000583")]
	[Address(RVA = "0x243AF78", Offset = "0x2436F78", VA = "0x243AF78", Slot = "18")]
	public override void SendEvent(string eventName)
	{
	}

	[Token(Token = "0x6000584")]
	[Address(RVA = "0x243B018", Offset = "0x2437018", VA = "0x243B018", Slot = "19")]
	public override void SendEvent(string eventName, string eventValue)
	{
	}

	[Token(Token = "0x6000585")]
	[Address(RVA = "0x243B0DC", Offset = "0x24370DC", VA = "0x243B0DC", Slot = "20")]
	public override void Transaction(string productId, string currencyCode, int quantity, double unitPrice, string transactionId, string receipt, string signature)
	{
	}

	[Token(Token = "0x6000586")]
	[Address(RVA = "0x243B2FC", Offset = "0x24372FC", VA = "0x243B2FC", Slot = "21")]
	public override void TransactionAmazon(string productId, string currencyCode, int quantity, double unitPrice, string receiptId, string userId)
	{
	}

	[Token(Token = "0x6000587")]
	[Address(RVA = "0x243B38C", Offset = "0x243738C", VA = "0x243B38C", Slot = "22")]
	public override void Subscription(string productId, string currencyCode, double unitPrice, string transactionId, string originalTransactionId, string receipt, string skTransaction, string purchaseToken, string purchaseData, string dataSignature)
	{
	}

	[Token(Token = "0x6000588")]
	[Address(RVA = "0x243B4EC", Offset = "0x24374EC", VA = "0x243B4EC", Slot = "23")]
	public override void SubscriptionWithStoreKit(string productId, string currencyCode, double unitPrice)
	{
	}

	[Token(Token = "0x6000589")]
	[Address(RVA = "0x243B64C", Offset = "0x243764C", VA = "0x243B64C", Slot = "24")]
	public override void GetDeeplink(Tenjin.DeferredDeeplinkDelegate deferredDeeplinkDelegate)
	{
	}

	[Token(Token = "0x600058A")]
	[Address(RVA = "0x243B6DC", Offset = "0x24376DC", VA = "0x243B6DC", Slot = "25")]
	public override void GetAttributionInfo(Tenjin.AttributionInfoDelegate attributionInfoDelegate)
	{
	}

	[Token(Token = "0x600058B")]
	[Address(RVA = "0x243B76C", Offset = "0x243776C", VA = "0x243B76C", Slot = "10")]
	public override void OptIn()
	{
	}

	[Token(Token = "0x600058C")]
	[Address(RVA = "0x243B7FC", Offset = "0x24377FC", VA = "0x243B7FC", Slot = "11")]
	public override void OptOut()
	{
	}

	[Token(Token = "0x600058D")]
	[Address(RVA = "0x243B88C", Offset = "0x243788C", VA = "0x243B88C", Slot = "12")]
	public override void OptInParams(List<string> parameters)
	{
	}

	[Token(Token = "0x600058E")]
	[Address(RVA = "0x243B91C", Offset = "0x243791C", VA = "0x243B91C", Slot = "13")]
	public override void OptOutParams(List<string> parameters)
	{
	}

	[Token(Token = "0x600058F")]
	[Address(RVA = "0x243B9AC", Offset = "0x24379AC", VA = "0x243B9AC", Slot = "14")]
	public override bool OptInOutUsingCMP()
	{
		return default;
	}

	[Token(Token = "0x6000590")]
	[Address(RVA = "0x243BA44", Offset = "0x2437A44", VA = "0x243BA44", Slot = "15")]
	public override void OptInGoogleDMA()
	{
	}

	[Token(Token = "0x6000591")]
	[Address(RVA = "0x243BAD4", Offset = "0x2437AD4", VA = "0x243BAD4", Slot = "16")]
	public override void OptOutGoogleDMA()
	{
	}

	[Token(Token = "0x6000592")]
	[Address(RVA = "0x243BB64", Offset = "0x2437B64", VA = "0x243BB64", Slot = "26")]
	public override void RegisterAppForAdNetworkAttribution()
	{
	}

	[Token(Token = "0x6000593")]
	[Address(RVA = "0x243BBF4", Offset = "0x2437BF4", VA = "0x243BBF4", Slot = "27")]
	public override void UpdateConversionValue(int conversionValue)
	{
	}

	[Token(Token = "0x6000594")]
	[Address(RVA = "0x243BCAC", Offset = "0x2437CAC", VA = "0x243BCAC", Slot = "28")]
	public override void UpdatePostbackConversionValue(int conversionValue)
	{
	}

	[Token(Token = "0x6000595")]
	[Address(RVA = "0x243BD64", Offset = "0x2437D64", VA = "0x243BD64", Slot = "29")]
	public override void UpdatePostbackConversionValue(int conversionValue, string coarseValue)
	{
	}

	[Token(Token = "0x6000596")]
	[Address(RVA = "0x243BE2C", Offset = "0x2437E2C", VA = "0x243BE2C", Slot = "30")]
	public override void UpdatePostbackConversionValue(int conversionValue, string coarseValue, bool lockWindow)
	{
	}

	[Token(Token = "0x6000597")]
	[Address(RVA = "0x243BF28", Offset = "0x2437F28", VA = "0x243BF28", Slot = "31")]
	public override void RequestTrackingAuthorizationWithCompletionHandler(Action<int> trackingAuthorizationCallback)
	{
	}

	[Token(Token = "0x6000598")]
	[Address(RVA = "0x243BFB8", Offset = "0x2437FB8", VA = "0x243BFB8", Slot = "17")]
	public override void AppendAppSubversion(int subversion)
	{
	}

	[Token(Token = "0x6000599")]
	[Address(RVA = "0x243C048", Offset = "0x2438048", VA = "0x243C048", Slot = "32")]
	public override void DebugLogs()
	{
	}

	[Token(Token = "0x600059A")]
	[Address(RVA = "0x243C0D8", Offset = "0x24380D8", VA = "0x243C0D8", Slot = "34")]
	public override void SubscribeAppLovinImpressions()
	{
	}

	[Token(Token = "0x600059B")]
	[Address(RVA = "0x243C168", Offset = "0x2438168", VA = "0x243C168", Slot = "35")]
	public override void AppLovinImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x600059C")]
	[Address(RVA = "0x243C1F8", Offset = "0x24381F8", VA = "0x243C1F8", Slot = "36")]
	public override void SubscribeIronSourceImpressions()
	{
	}

	[Token(Token = "0x600059D")]
	[Address(RVA = "0x243C288", Offset = "0x2438288", VA = "0x243C288", Slot = "38")]
	public override void SubscribeLevelPlayRewardedAdImpressions(object rewardedAd)
	{
	}

	[Token(Token = "0x600059E")]
	[Address(RVA = "0x243C318", Offset = "0x2438318", VA = "0x243C318", Slot = "39")]
	public override void SubscribeLevelPlayInterstitialAdImpressions(object interstitialAd)
	{
	}

	[Token(Token = "0x600059F")]
	[Address(RVA = "0x243C3A8", Offset = "0x24383A8", VA = "0x243C3A8", Slot = "40")]
	public override void SubscribeLevelPlayBannerAdImpressions(object bannerAd)
	{
	}

	[Token(Token = "0x60005A0")]
	[Address(RVA = "0x243C438", Offset = "0x2438438", VA = "0x243C438", Slot = "37")]
	public override void IronSourceImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x60005A1")]
	[Address(RVA = "0x243C4C8", Offset = "0x24384C8", VA = "0x243C4C8", Slot = "41")]
	public override void SubscribeHyperBidImpressions()
	{
	}

	[Token(Token = "0x60005A2")]
	[Address(RVA = "0x243C558", Offset = "0x2438558", VA = "0x243C558", Slot = "42")]
	public override void HyperBidImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x60005A3")]
	[Address(RVA = "0x243C5E8", Offset = "0x24385E8", VA = "0x243C5E8", Slot = "43")]
	public override void SubscribeAdMobBannerViewImpressions(object bannerView, string adUnitId)
	{
	}

	[Token(Token = "0x60005A4")]
	[Address(RVA = "0x243C678", Offset = "0x2438678", VA = "0x243C678", Slot = "44")]
	public override void SubscribeAdMobRewardedAdImpressions(object rewardedAd, string adUnitId)
	{
	}

	[Token(Token = "0x60005A5")]
	[Address(RVA = "0x243C708", Offset = "0x2438708", VA = "0x243C708", Slot = "45")]
	public override void SubscribeAdMobInterstitialAdImpressions(object interstitialAd, string adUnitId)
	{
	}

	[Token(Token = "0x60005A6")]
	[Address(RVA = "0x243C798", Offset = "0x2438798", VA = "0x243C798", Slot = "46")]
	public override void SubscribeAdMobRewardedInterstitialAdImpressions(object rewardedInterstitialAd, string adUnitId)
	{
	}

	[Token(Token = "0x60005A7")]
	[Address(RVA = "0x243C828", Offset = "0x2438828", VA = "0x243C828", Slot = "47")]
	public override void AdMobImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x60005A8")]
	[Address(RVA = "0x243C8B8", Offset = "0x24388B8", VA = "0x243C8B8", Slot = "48")]
	public override void SubscribeTopOnImpressions()
	{
	}

	[Token(Token = "0x60005A9")]
	[Address(RVA = "0x243C948", Offset = "0x2438948", VA = "0x243C948", Slot = "49")]
	public override void TopOnImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x60005AA")]
	[Address(RVA = "0x243C9D8", Offset = "0x24389D8", VA = "0x243C9D8", Slot = "50")]
	public override void SubscribeCASImpressions(object casManager)
	{
	}

	[Token(Token = "0x60005AB")]
	[Address(RVA = "0x243CA68", Offset = "0x2438A68", VA = "0x243CA68", Slot = "51")]
	public override void SubscribeCASBannerImpressions(object casBannerView)
	{
	}

	[Token(Token = "0x60005AC")]
	[Address(RVA = "0x243CAF8", Offset = "0x2438AF8", VA = "0x243CAF8", Slot = "52")]
	public override void CASImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x60005AD")]
	[Address(RVA = "0x243CB88", Offset = "0x2438B88", VA = "0x243CB88", Slot = "53")]
	public override void SubscribeTradPlusImpressions()
	{
	}

	[Token(Token = "0x60005AE")]
	[Address(RVA = "0x243CC18", Offset = "0x2438C18", VA = "0x243CC18", Slot = "54")]
	public override void TradPlusImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x60005AF")]
	[Address(RVA = "0x243CCA8", Offset = "0x2438CA8", VA = "0x243CCA8", Slot = "55")]
	public override void TradPlusImpressionFromAdInfo(Dictionary<string, object> adInfo)
	{
	}

	[Token(Token = "0x60005B0")]
	[Address(RVA = "0x243CD38", Offset = "0x2438D38", VA = "0x243CD38", Slot = "56")]
	public override void SubscribeCloudXImpressions()
	{
	}

	[Token(Token = "0x60005B1")]
	[Address(RVA = "0x243CDC8", Offset = "0x2438DC8", VA = "0x243CDC8", Slot = "57")]
	public override void CloudXImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x60005B2")]
	[Address(RVA = "0x243CE58", Offset = "0x2438E58", VA = "0x243CE58", Slot = "58")]
	public override void CustomImpressionFromJSON(string json)
	{
	}

	[Token(Token = "0x60005B3")]
	[Address(RVA = "0x243CEE8", Offset = "0x2438EE8", VA = "0x243CEE8", Slot = "33")]
	public override void SetAppStoreType(AppStoreType appStoreType)
	{
	}

	[Token(Token = "0x60005B4")]
	[Address(RVA = "0x243CF78", Offset = "0x2438F78", VA = "0x243CF78", Slot = "59")]
	public override void HandleOpenUrl(string url)
	{
	}

	[Token(Token = "0x60005B5")]
	[Address(RVA = "0x243D018", Offset = "0x2439018", VA = "0x243D018", Slot = "60")]
	public override void SetCustomerUserId(string userId)
	{
	}

	[Token(Token = "0x60005B6")]
	[Address(RVA = "0x243D0A8", Offset = "0x24390A8", VA = "0x243D0A8", Slot = "61")]
	public override string GetCustomerUserId()
	{
		return null;
	}

	[Token(Token = "0x60005B7")]
	[Address(RVA = "0x243D140", Offset = "0x2439140", VA = "0x243D140", Slot = "62")]
	public override void SetSessionTime(int time)
	{
	}

	[Token(Token = "0x60005B8")]
	[Address(RVA = "0x243D1D0", Offset = "0x24391D0", VA = "0x243D1D0", Slot = "63")]
	public override void SetCacheEventSetting(bool setting)
	{
	}

	[Token(Token = "0x60005B9")]
	[Address(RVA = "0x243D260", Offset = "0x2439260", VA = "0x243D260", Slot = "64")]
	public override void SetEncryptRequestsSetting(bool setting)
	{
	}

	[Token(Token = "0x60005BA")]
	[Address(RVA = "0x243D2F0", Offset = "0x24392F0", VA = "0x243D2F0", Slot = "66")]
	public override void SetGoogleDMAParameters(bool adPersonalization, bool adUserData)
	{
	}

	[Token(Token = "0x60005BB")]
	[Address(RVA = "0x243D380", Offset = "0x2439380", VA = "0x243D380", Slot = "65")]
	public override string GetAnalyticsInstallationId()
	{
		return null;
	}

	[Token(Token = "0x60005BC")]
	[Address(RVA = "0x243D418", Offset = "0x2439418", VA = "0x243D418", Slot = "67")]
	public override Dictionary<string, string> GetUserProfileDictionary()
	{
		return null;
	}

	[Token(Token = "0x60005BD")]
	[Address(RVA = "0x243D4EC", Offset = "0x24394EC", VA = "0x243D4EC", Slot = "68")]
	public override void ResetUserProfile()
	{
	}

	[Token(Token = "0x60005BE")]
	[Address(RVA = "0x243D57C", Offset = "0x243957C", VA = "0x243D57C")]
	public IosTenjin()
	{
	}
}
