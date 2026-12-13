using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace AndroidInstallReferrer;

[Token(Token = "0x200036E")]
public class InstallReferrerData
{
	[Token(Token = "0x17000230")]
	public string InstallReferrer
	{
		[Token(Token = "0x6001D3A")]
		[Address(RVA = "0x24275A8", Offset = "0x24235A8", VA = "0x24275A8")]
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000231")]
	public string InstallVersion
	{
		[Token(Token = "0x6001D3B")]
		[Address(RVA = "0x24275B4", Offset = "0x24235B4", VA = "0x24275B4")]
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000232")]
	public bool GooglePlayInstant
	{
		[Token(Token = "0x6001D3C")]
		[Address(RVA = "0x24275C0", Offset = "0x24235C0", VA = "0x24275C0")]
		[CompilerGenerated]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000233")]
	public DateTime InstallBeginTime
	{
		[Token(Token = "0x6001D3D")]
		[Address(RVA = "0x24275CC", Offset = "0x24235CC", VA = "0x24275CC")]
		[CompilerGenerated]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000234")]
	public DateTime InstallBeginServerTime
	{
		[Token(Token = "0x6001D3E")]
		[Address(RVA = "0x24275D8", Offset = "0x24235D8", VA = "0x24275D8")]
		[CompilerGenerated]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000235")]
	public DateTime ReferrerClickTime
	{
		[Token(Token = "0x6001D3F")]
		[Address(RVA = "0x24275E4", Offset = "0x24235E4", VA = "0x24275E4")]
		[CompilerGenerated]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000236")]
	public DateTime ReferrerClickServerTime
	{
		[Token(Token = "0x6001D40")]
		[Address(RVA = "0x24275F0", Offset = "0x24235F0", VA = "0x24275F0")]
		[CompilerGenerated]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000237")]
	public string Error
	{
		[Token(Token = "0x6001D41")]
		[Address(RVA = "0x24275FC", Offset = "0x24235FC", VA = "0x24275FC")]
		[CompilerGenerated]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000238")]
	public bool IsSuccess
	{
		[Token(Token = "0x6001D42")]
		[Address(RVA = "0x2427608", Offset = "0x2423608", VA = "0x2427608")]
		[CompilerGenerated]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6001D43")]
	[Address(RVA = "0x2427614", Offset = "0x2423614", VA = "0x2427614")]
	public InstallReferrerData(string installReferrer, string installVersion, bool googlePlayInstant, long installBeginTimestampSeconds, long installBeginTimestampServerSeconds, long referrerClickTimestampSeconds, long referrerClickTimestampServerSeconds)
	{
	}

	[Token(Token = "0x6001D44")]
	[Address(RVA = "0x2427764", Offset = "0x2423764", VA = "0x2427764")]
	public InstallReferrerData(string installReferrer, string installVersion, bool googlePlayInstant, DateTime installBeginTimestampSeconds, DateTime installBeginTimestampServerSeconds, DateTime referrerClickTimestampSeconds, DateTime referrerClickTimestampServerSeconds)
	{
	}

	[Token(Token = "0x6001D45")]
	[Address(RVA = "0x24277D8", Offset = "0x24237D8", VA = "0x24277D8")]
	public InstallReferrerData(string error)
	{
	}

	[Token(Token = "0x6001D46")]
	[Address(RVA = "0x242780C", Offset = "0x242380C", VA = "0x242780C")]
	public string[] SplitParameters()
	{
		return null;
	}

	[Token(Token = "0x6001D47")]
	[Address(RVA = "0x24278A0", Offset = "0x24238A0", VA = "0x24278A0")]
	public Dictionary<string, string> ParseParameters()
	{
		return null;
	}

	[Token(Token = "0x6001D48")]
	[Address(RVA = "0x24276B0", Offset = "0x24236B0", VA = "0x24276B0")]
	private DateTime TimestampToDateTime(long timestamp)
	{
		return default;
	}
}
