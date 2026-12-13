using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200008E")]
public class TenjinObject : MonoBehaviour
{
	[Token(Token = "0x4000338")]
	[FieldOffset(Offset = "0x20")]
	public string sdkKey;

	[Token(Token = "0x4000339")]
	[FieldOffset(Offset = "0x28")]
	public int appSubversion;

	[Token(Token = "0x400033A")]
	[FieldOffset(Offset = "0x2C")]
	public bool initializeOnAwake;

	[Token(Token = "0x400033B")]
	[FieldOffset(Offset = "0x2D")]
	public bool debugLogs;

	[Token(Token = "0x400033C")]
	[FieldOffset(Offset = "0x2E")]
	public bool optIn;

	[Token(Token = "0x400033D")]
	[FieldOffset(Offset = "0x2F")]
	public bool useConsentManagementPlatform;

	[Token(Token = "0x400033E")]
	[FieldOffset(Offset = "0x30")]
	public bool requestTrackingAuthorization;

	[Token(Token = "0x400033F")]
	[FieldOffset(Offset = "0x34")]
	public AppStoreType androidAppStoreType;

	[Token(Token = "0x4000340")]
	[FieldOffset(Offset = "0x38")]
	public bool enableGoogleDMA;

	[Token(Token = "0x4000341")]
	[FieldOffset(Offset = "0x39")]
	public bool adPersonalization;

	[Token(Token = "0x4000342")]
	[FieldOffset(Offset = "0x3A")]
	public bool adUserData;

	[Token(Token = "0x4000343")]
	[FieldOffset(Offset = "0x3B")]
	public bool cacheEvents;

	[Token(Token = "0x4000344")]
	[FieldOffset(Offset = "0x3C")]
	public bool encryptRequests;

	[Token(Token = "0x4000345")]
	[FieldOffset(Offset = "0x0")]
	private static TenjinObject _instance;

	[Token(Token = "0x17000034")]
	public static TenjinObject Instance
	{
		[Token(Token = "0x60005EF")]
		[Address(RVA = "0x243ED98", Offset = "0x243AD98", VA = "0x243ED98")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60005F0")]
	[Address(RVA = "0x243EDE8", Offset = "0x243ADE8", VA = "0x243EDE8")]
	private void Awake()
	{
	}

	[Token(Token = "0x60005F1")]
	[Address(RVA = "0x243EF18", Offset = "0x243AF18", VA = "0x243EF18")]
	public void Initialize()
	{
	}

	[Token(Token = "0x60005F2")]
	[Address(RVA = "0x243F0E8", Offset = "0x243B0E8", VA = "0x243F0E8")]
	public BaseTenjin GetTenjinInstance()
	{
		return null;
	}

	[Token(Token = "0x60005F3")]
	[Address(RVA = "0x243F170", Offset = "0x243B170", VA = "0x243F170")]
	public TenjinObject()
	{
	}
}
