using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000082")]
public class TenjinAppLovinIntegration
{
	[Token(Token = "0x40002F6")]
	[FieldOffset(Offset = "0x0")]
	private static bool _subscribed_applovin;

	[Token(Token = "0x60005D4")]
	[Address(RVA = "0x243E548", Offset = "0x243A548", VA = "0x243E548")]
	public TenjinAppLovinIntegration()
	{
	}

	[Token(Token = "0x60005D5")]
	[Address(RVA = "0x243E554", Offset = "0x243A554", VA = "0x243E554")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	private static void Register()
	{
	}

	[Token(Token = "0x60005D6")]
	[Address(RVA = "0x243E5F0", Offset = "0x243A5F0", VA = "0x243E5F0")]
	public static void ListenForImpressions(Action<string> callback)
	{
	}
}
