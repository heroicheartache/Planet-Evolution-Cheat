using System;
using System.Collections.Generic;
using Il2CppDummyDll;

[Token(Token = "0x200032B")]
public static class dy
{
	[Token(Token = "0x200032C")]
	public enum NotificationTypes
	{
		[Token(Token = "0x4001402")]
		OFFLINE_EARNINGS_READY_DAY_1,
		[Token(Token = "0x4001403")]
		OFFLINE_EARNINGS_READY_DAY_2,
		[Token(Token = "0x4001404")]
		OFFLINE_EARNINGS_READY_DAY_3,
		[Token(Token = "0x4001405")]
		OFFLINE_EARNINGS_READY_DAY_5,
		[Token(Token = "0x4001406")]
		OFFLINE_EARNINGS_READY_DAY_7
	}

	[Token(Token = "0x200032D")]
	internal class HeaderTextPair
	{
		[Token(Token = "0x4001407")]
		[FieldOffset(Offset = "0x10")]
		public string Header;

		[Token(Token = "0x4001408")]
		[FieldOffset(Offset = "0x18")]
		public string Text;

		[Token(Token = "0x6001B0A")]
		[Address(RVA = "0x230234C", Offset = "0x22FE34C", VA = "0x230234C")]
		public HeaderTextPair()
		{
		}
	}

	[Token(Token = "0x40013F8")]
	private const int dmu = 1001;

	[Token(Token = "0x40013F9")]
	private const int dmv = 1101;

	[Token(Token = "0x40013FA")]
	private const int dmw = 1010;

	[Token(Token = "0x40013FB")]
	private const int dmx = 1110;

	[Token(Token = "0x40013FC")]
	private const int dmy = 1011;

	[Token(Token = "0x40013FD")]
	private const string dmz = "channel_offline_earnings";

	[Token(Token = "0x40013FE")]
	private const string dna = "Offline-Earnings";

	[Token(Token = "0x40013FF")]
	private const string dnb = "Notify on collectable Offline-Earnings";

	[Token(Token = "0x4001400")]
	[FieldOffset(Offset = "0x0")]
	private static bool dnc;

	[Token(Token = "0x6001AF6")]
	[Address(RVA = "0x230179C", Offset = "0x22FD79C", VA = "0x230179C")]
	internal static void mdw()
	{
	}

	[Token(Token = "0x6001AF7")]
	[Address(RVA = "0x23018CC", Offset = "0x22FD8CC", VA = "0x23018CC")]
	internal static void byd(NotificationTypes a, TimeSpan b, HeaderTextPair c)
	{
	}

	[Token(Token = "0x6001AF8")]
	[Address(RVA = "0x2301D90", Offset = "0x22FDD90", VA = "0x2301D90")]
	private static void byc(object a, bool b)
	{
	}

	[Token(Token = "0x6001AF9")]
	[Address(RVA = "0x2301DC0", Offset = "0x22FDDC0", VA = "0x2301DC0")]
	internal static List<HeaderTextPair> caf()
	{
		return null;
	}

	[Token(Token = "0x6001AFA")]
	[Address(RVA = "0x2302358", Offset = "0x22FE358", VA = "0x2302358")]
	internal static void byb()
	{
	}

	[Token(Token = "0x6001AFB")]
	[Address(RVA = "0x23024D0", Offset = "0x22FE4D0", VA = "0x23024D0")]
	internal static void bgd()
	{
	}

	[Token(Token = "0x6001AFC")]
	[Address(RVA = "0x2302648", Offset = "0x22FE648", VA = "0x2302648")]
	internal static List<HeaderTextPair> coy()
	{
		return null;
	}

	[Token(Token = "0x6001AFD")]
	[Address(RVA = "0x2302BD4", Offset = "0x22FEBD4", VA = "0x2302BD4")]
	internal static bool kqb()
	{
		return default;
	}

	[Token(Token = "0x6001AFE")]
	[Address(RVA = "0x2302C90", Offset = "0x22FEC90", VA = "0x2302C90")]
	internal static bool coz()
	{
		return default;
	}

	[Token(Token = "0x6001AFF")]
	[Address(RVA = "0x2302D4C", Offset = "0x22FED4C", VA = "0x2302D4C")]
	internal static void byf(NotificationTypes a)
	{
	}

	[Token(Token = "0x6001B00")]
	[Address(RVA = "0x2302E30", Offset = "0x22FEE30", VA = "0x2302E30")]
	internal static void nzp()
	{
	}

	[Token(Token = "0x6001B01")]
	[Address(RVA = "0x2302FA8", Offset = "0x22FEFA8", VA = "0x2302FA8")]
	internal static void iai()
	{
	}

	[Token(Token = "0x6001B02")]
	[Address(RVA = "0x2303120", Offset = "0x22FF120", VA = "0x2303120")]
	internal static void ijt()
	{
	}

	[Token(Token = "0x6001B03")]
	[Address(RVA = "0x2303298", Offset = "0x22FF298", VA = "0x2303298")]
	internal static void byj()
	{
	}

	[Token(Token = "0x6001B04")]
	[Address(RVA = "0x2303300", Offset = "0x22FF300", VA = "0x2303300")]
	internal static bool gjn()
	{
		return default;
	}

	[Token(Token = "0x6001B05")]
	[Address(RVA = "0x2301BC8", Offset = "0x22FDBC8", VA = "0x2301BC8")]
	internal static bool byg()
	{
		return default;
	}

	[Token(Token = "0x6001B06")]
	[Address(RVA = "0x2301C84", Offset = "0x22FDC84", VA = "0x2301C84")]
	private static TimeSpan byi(TimeSpan a)
	{
		return default;
	}

	[Token(Token = "0x6001B07")]
	[Address(RVA = "0x23033BC", Offset = "0x22FF3BC", VA = "0x23033BC")]
	internal static List<HeaderTextPair> byh()
	{
		return null;
	}

	[Token(Token = "0x6001B08")]
	[Address(RVA = "0x2303948", Offset = "0x22FF948", VA = "0x2303948")]
	private static TimeSpan nmp(TimeSpan a)
	{
		return default;
	}

	[Token(Token = "0x6001B09")]
	[Address(RVA = "0x2301808", Offset = "0x22FD808", VA = "0x2301808")]
	internal static void bye()
	{
	}
}
