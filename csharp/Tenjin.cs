using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200007B")]
public static class Tenjin
{
	[Token(Token = "0x200007C")]
	public delegate void DeferredDeeplinkDelegate(Dictionary<string, string> deferredLinkData);

	[Token(Token = "0x200007D")]
	public delegate void AttributionInfoDelegate(Dictionary<string, string> attributionInfoData);

	[Token(Token = "0x40002DA")]
	[FieldOffset(Offset = "0x0")]
	private static Dictionary<string, BaseTenjin> _instances;

	[Token(Token = "0x40002DB")]
	[FieldOffset(Offset = "0x8")]
	public static Action<int> authorizationStatusDelegate;

	[Token(Token = "0x60005BF")]
	[Address(RVA = "0x243D584", Offset = "0x2439584", VA = "0x243D584")]
	public static BaseTenjin getInstance(string apiKey)
	{
		return null;
	}

	[Token(Token = "0x60005C0")]
	[Address(RVA = "0x243D868", Offset = "0x2439868", VA = "0x243D868")]
	public static BaseTenjin getInstanceWithSharedSecret(string apiKey, string sharedSecret)
	{
		return null;
	}

	[Token(Token = "0x60005C1")]
	[Address(RVA = "0x243D9E0", Offset = "0x24399E0", VA = "0x243D9E0")]
	public static BaseTenjin getInstanceWithAppSubversion(string apiKey, int appSubversion)
	{
		return null;
	}

	[Token(Token = "0x60005C2")]
	[Address(RVA = "0x243DB6C", Offset = "0x2439B6C", VA = "0x243DB6C")]
	public static BaseTenjin getInstanceWithSharedSecretAppSubversion(string apiKey, string sharedSecret, int appSubversion)
	{
		return null;
	}

	[Token(Token = "0x60005C3")]
	[Address(RVA = "0x243D6A8", Offset = "0x24396A8", VA = "0x243D6A8")]
	private static BaseTenjin createTenjin(string apiKey, string sharedSecret, int appSubversion)
	{
		return null;
	}
}
