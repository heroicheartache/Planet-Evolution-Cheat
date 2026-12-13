using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x2000057")]
public class LeanTest
{
	[Token(Token = "0x40001BD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static int expected;

	[Token(Token = "0x40001BE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
	private static int tests;

	[Token(Token = "0x40001BF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static int passes;

	[Token(Token = "0x40001C0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC")]
	public static float timeout;

	[Token(Token = "0x40001C1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	public static bool timeoutStarted;

	[Token(Token = "0x40001C2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x11")]
	public static bool testsFinished;

	[Token(Token = "0x60002DC")]
	[Address(RVA = "0x22D4650", Offset = "0x22D0650", VA = "0x22D4650")]
	public static void debug(string name, bool didPass, [Optional] string failExplaination)
	{
	}

	[Token(Token = "0x60002DD")]
	[Address(RVA = "0x22D46C4", Offset = "0x22D06C4", VA = "0x22D46C4")]
	public static void expect(bool didPass, string definition, [Optional] string failExplaination)
	{
	}

	[Token(Token = "0x60002DE")]
	[Address(RVA = "0x22D4E44", Offset = "0x22D0E44", VA = "0x22D4E44")]
	public static string padRight(int len)
	{
		return null;
	}

	[Token(Token = "0x60002DF")]
	[Address(RVA = "0x22D4C08", Offset = "0x22D0C08", VA = "0x22D4C08")]
	public static float printOutLength(string str)
	{
		return default;
	}

	[Token(Token = "0x60002E0")]
	[Address(RVA = "0x22D4EE8", Offset = "0x22D0EE8", VA = "0x22D4EE8")]
	public static string formatBC(string str, string color)
	{
		return null;
	}

	[Token(Token = "0x60002E1")]
	[Address(RVA = "0x22D42B4", Offset = "0x22D02B4", VA = "0x22D42B4")]
	public static string formatB(string str)
	{
		return null;
	}

	[Token(Token = "0x60002E2")]
	[Address(RVA = "0x22D4D44", Offset = "0x22D0D44", VA = "0x22D4D44")]
	public static string formatC(string str, string color)
	{
		return null;
	}

	[Token(Token = "0x60002E3")]
	[Address(RVA = "0x22D4330", Offset = "0x22D0330", VA = "0x22D4330")]
	public static void overview()
	{
	}

	[Token(Token = "0x60002E4")]
	[Address(RVA = "0x22D4F58", Offset = "0x22D0F58", VA = "0x22D4F58")]
	public LeanTest()
	{
	}
}
