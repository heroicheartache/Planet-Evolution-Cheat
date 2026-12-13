using System;
using Il2CppDummyDll;

namespace AndroidInstallReferrer;

[Token(Token = "0x200036D")]
public static class InstallReferrer
{
	[Token(Token = "0x6001D39")]
	[Address(RVA = "0x24272BC", Offset = "0x24232BC", VA = "0x24272BC")]
	public static void GetReferrer(Action<InstallReferrerData> callback)
	{
	}
}
