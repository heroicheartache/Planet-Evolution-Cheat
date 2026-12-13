using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000078")]
public abstract class BaseTenjin : MonoBehaviour
{
	[Token(Token = "0x40002D4")]
	[FieldOffset(Offset = "0x20")]
	protected string apiKey;

	[Token(Token = "0x40002D5")]
	[FieldOffset(Offset = "0x28")]
	protected string sharedSecret;

	[Token(Token = "0x40002D6")]
	[FieldOffset(Offset = "0x30")]
	protected bool optIn;

	[Token(Token = "0x40002D7")]
	[FieldOffset(Offset = "0x31")]
	protected bool optOut;

	[Token(Token = "0x40002D8")]
	[FieldOffset(Offset = "0x34")]
	protected int appSubversion;

	[Token(Token = "0x17000030")]
	public string SdkVersion
	{
		[Token(Token = "0x60004E9")]
		[Address(RVA = "0x2437214", Offset = "0x2433214", VA = "0x2437214")]
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000031")]
	public string ApiKey
	{
		[Token(Token = "0x60004EA")]
		[Address(RVA = "0x2437220", Offset = "0x2433220", VA = "0x2437220")]
		get
		{
			return null;
		}
		[Token(Token = "0x60004EB")]
		[Address(RVA = "0x243722C", Offset = "0x243322C", VA = "0x243722C")]
		set
		{
		}
	}

	[Token(Token = "0x17000032")]
	public string SharedSecret
	{
		[Token(Token = "0x60004EC")]
		[Address(RVA = "0x2437238", Offset = "0x2433238", VA = "0x2437238")]
		get
		{
			return null;
		}
		[Token(Token = "0x60004ED")]
		[Address(RVA = "0x2437244", Offset = "0x2433244", VA = "0x2437244")]
		set
		{
		}
	}

	[Token(Token = "0x17000033")]
	public int AppSubversion
	{
		[Token(Token = "0x60004EE")]
		[Address(RVA = "0x2437250", Offset = "0x2433250", VA = "0x2437250")]
		get
		{
			return default;
		}
		[Token(Token = "0x60004EF")]
		[Address(RVA = "0x243725C", Offset = "0x243325C", VA = "0x243725C")]
		set
		{
		}
	}

	[Token(Token = "0x60004F0")]
	public abstract void Init(string apiKey);

	[Token(Token = "0x60004F1")]
	public abstract void InitWithSharedSecret(string apiKey, string sharedSecret);

	[Token(Token = "0x60004F2")]
	public abstract void InitWithAppSubversion(string apiKey, int appSubversion);

	[Token(Token = "0x60004F3")]
	public abstract void InitWithSharedSecretAppSubversion(string apiKey, string sharedSecret, int appSubversion);

	[Token(Token = "0x60004F4")]
	public abstract void Connect();

	[Token(Token = "0x60004F5")]
	public abstract void Connect(string deferredDeeplink);

	[Token(Token = "0x60004F6")]
	public abstract void OptIn();

	[Token(Token = "0x60004F7")]
	public abstract void OptOut();

	[Token(Token = "0x60004F8")]
	public abstract void OptInParams(List<string> parameters);

	[Token(Token = "0x60004F9")]
	public abstract void OptOutParams(List<string> parameters);

	[Token(Token = "0x60004FA")]
	public abstract bool OptInOutUsingCMP();

	[Token(Token = "0x60004FB")]
	public abstract void OptInGoogleDMA();

	[Token(Token = "0x60004FC")]
	public abstract void OptOutGoogleDMA();

	[Token(Token = "0x60004FD")]
	public abstract void AppendAppSubversion(int subversion);

	[Token(Token = "0x60004FE")]
	public abstract void SendEvent(string eventName);

	[Token(Token = "0x60004FF")]
	public abstract void SendEvent(string eventName, string eventValue);

	[Token(Token = "0x6000500")]
	public abstract void Transaction(string productId, string currencyCode, int quantity, double unitPrice, string transactionId, string receipt, string signature);

	[Token(Token = "0x6000501")]
	public abstract void TransactionAmazon(string productId, string currencyCode, int quantity, double unitPrice, string receiptId, string userId);

	[Token(Token = "0x6000502")]
	public abstract void Subscription(string productId, string currencyCode, double unitPrice, string transactionId, string originalTransactionId, string receipt, string skTransaction, string purchaseToken, string purchaseData, string dataSignature);

	[Token(Token = "0x6000503")]
	public abstract void SubscriptionWithStoreKit(string productId, string currencyCode, double unitPrice);

	[Token(Token = "0x6000504")]
	public abstract void GetDeeplink(Tenjin.DeferredDeeplinkDelegate deferredDeeplinkDelegate);

	[Token(Token = "0x6000505")]
	public abstract void GetAttributionInfo(Tenjin.AttributionInfoDelegate attributionInfoDelegate);

	[Token(Token = "0x6000506")]
	public abstract void RegisterAppForAdNetworkAttribution();

	[Token(Token = "0x6000507")]
	public abstract void UpdateConversionValue(int conversionValue);

	[Token(Token = "0x6000508")]
	public abstract void UpdatePostbackConversionValue(int conversionValue);

	[Token(Token = "0x6000509")]
	public abstract void UpdatePostbackConversionValue(int conversionValue, string coarseValue);

	[Token(Token = "0x600050A")]
	public abstract void UpdatePostbackConversionValue(int conversionValue, string coarseValue, bool lockWindow);

	[Token(Token = "0x600050B")]
	public abstract void RequestTrackingAuthorizationWithCompletionHandler(Action<int> trackingAuthorizationCallback);

	[Token(Token = "0x600050C")]
	public abstract void DebugLogs();

	[Token(Token = "0x600050D")]
	public abstract void SetAppStoreType(AppStoreType appStoreType);

	[Token(Token = "0x600050E")]
	public abstract void SubscribeAppLovinImpressions();

	[Token(Token = "0x600050F")]
	public abstract void AppLovinImpressionFromJSON(string json);

	[Token(Token = "0x6000510")]
	public abstract void SubscribeIronSourceImpressions();

	[Token(Token = "0x6000511")]
	public abstract void IronSourceImpressionFromJSON(string json);

	[Token(Token = "0x6000512")]
	public abstract void SubscribeLevelPlayRewardedAdImpressions(object rewardedAd);

	[Token(Token = "0x6000513")]
	public abstract void SubscribeLevelPlayInterstitialAdImpressions(object interstitialAd);

	[Token(Token = "0x6000514")]
	public abstract void SubscribeLevelPlayBannerAdImpressions(object bannerAd);

	[Token(Token = "0x6000515")]
	public abstract void SubscribeHyperBidImpressions();

	[Token(Token = "0x6000516")]
	public abstract void HyperBidImpressionFromJSON(string json);

	[Token(Token = "0x6000517")]
	public abstract void SubscribeAdMobBannerViewImpressions(object bannerView, string adUnitId);

	[Token(Token = "0x6000518")]
	public abstract void SubscribeAdMobRewardedAdImpressions(object rewardedAd, string adUnitId);

	[Token(Token = "0x6000519")]
	public abstract void SubscribeAdMobInterstitialAdImpressions(object interstitialAd, string adUnitId);

	[Token(Token = "0x600051A")]
	public abstract void SubscribeAdMobRewardedInterstitialAdImpressions(object rewardedInterstitialAd, string adUnitId);

	[Token(Token = "0x600051B")]
	public abstract void AdMobImpressionFromJSON(string json);

	[Token(Token = "0x600051C")]
	public abstract void SubscribeTopOnImpressions();

	[Token(Token = "0x600051D")]
	public abstract void TopOnImpressionFromJSON(string json);

	[Token(Token = "0x600051E")]
	public abstract void SubscribeCASImpressions(object casManager);

	[Token(Token = "0x600051F")]
	public abstract void SubscribeCASBannerImpressions(object bannerView);

	[Token(Token = "0x6000520")]
	public abstract void CASImpressionFromJSON(string json);

	[Token(Token = "0x6000521")]
	public abstract void SubscribeTradPlusImpressions();

	[Token(Token = "0x6000522")]
	public abstract void TradPlusImpressionFromJSON(string json);

	[Token(Token = "0x6000523")]
	public abstract void TradPlusImpressionFromAdInfo(Dictionary<string, object> adInfo);

	[Token(Token = "0x6000524")]
	public abstract void SubscribeCloudXImpressions();

	[Token(Token = "0x6000525")]
	public abstract void CloudXImpressionFromJSON(string json);

	[Token(Token = "0x6000526")]
	public abstract void CustomImpressionFromJSON(string json);

	[Token(Token = "0x6000527")]
	public abstract void HandleOpenUrl(string url);

	[Token(Token = "0x6000528")]
	public abstract void SetCustomerUserId(string userId);

	[Token(Token = "0x6000529")]
	public abstract string GetCustomerUserId();

	[Token(Token = "0x600052A")]
	public abstract void SetSessionTime(int time);

	[Token(Token = "0x600052B")]
	public abstract void SetCacheEventSetting(bool setting);

	[Token(Token = "0x600052C")]
	public abstract void SetEncryptRequestsSetting(bool setting);

	[Token(Token = "0x600052D")]
	public abstract string GetAnalyticsInstallationId();

	[Token(Token = "0x600052E")]
	public abstract void SetGoogleDMAParameters(bool adPersonalization, bool adUserData);

	[Token(Token = "0x600052F")]
	public abstract Dictionary<string, string> GetUserProfileDictionary();

	[Token(Token = "0x6000530")]
	public abstract void ResetUserProfile();

	[Token(Token = "0x6000531")]
	[Address(RVA = "0x24363C4", Offset = "0x24323C4", VA = "0x24363C4")]
	protected BaseTenjin()
	{
	}
}
