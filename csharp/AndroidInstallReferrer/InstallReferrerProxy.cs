using System;
using Il2CppDummyDll;
using UnityEngine;

namespace AndroidInstallReferrer;

[Token(Token = "0x200036F")]
public class InstallReferrerProxy : AndroidJavaProxy
{
	[Token(Token = "0x400158F")]
	[FieldOffset(Offset = "0x20")]
	public Action<InstallReferrerData> Callback;

	[Token(Token = "0x6001D49")]
	[Address(RVA = "0x2427510", Offset = "0x2423510", VA = "0x2427510")]
	public InstallReferrerProxy()
	{
	}

	[Token(Token = "0x6001D4A")]
	[Address(RVA = "0x2427A34", Offset = "0x2423A34", VA = "0x2427A34")]
	private void Success(AndroidJavaObject javaObject)
	{
	}

	[Token(Token = "0x6001D4B")]
	[Address(RVA = "0x2427C1C", Offset = "0x2423C1C", VA = "0x2427C1C")]
	private void Error(string error)
	{
	}
}
