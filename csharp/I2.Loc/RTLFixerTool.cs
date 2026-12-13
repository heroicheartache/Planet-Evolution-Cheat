using System.Collections.Generic;
using Il2CppDummyDll;

namespace I2.Loc;

[Token(Token = "0x20001BC")]
internal class RTLFixerTool
{
	[Token(Token = "0x40009C2")]
	[FieldOffset(Offset = "0x0")]
	internal static bool showTashkeel;

	[Token(Token = "0x40009C3")]
	[FieldOffset(Offset = "0x1")]
	internal static bool useHinduNumbers;

	[Token(Token = "0x6000C09")]
	[Address(RVA = "0x21D8E90", Offset = "0x21D4E90", VA = "0x21D8E90")]
	internal static string RemoveTashkeel(string str, out List<TashkeelLocation> tashkeelLocation)
	{
		return null;
	}

	[Token(Token = "0x6000C0A")]
	[Address(RVA = "0x21D93CC", Offset = "0x21D53CC", VA = "0x21D93CC")]
	internal static char[] ReturnTashkeel(char[] letters, List<TashkeelLocation> tashkeelLocation)
	{
		return null;
	}

	[Token(Token = "0x6000C0B")]
	[Address(RVA = "0x21D666C", Offset = "0x21D266C", VA = "0x21D666C")]
	internal static string FixLine(string str)
	{
		return null;
	}

	[Token(Token = "0x6000C0C")]
	[Address(RVA = "0x21D95F4", Offset = "0x21D55F4", VA = "0x21D95F4")]
	internal static bool IsIgnoredCharacter(char ch)
	{
		return default;
	}

	[Token(Token = "0x6000C0D")]
	[Address(RVA = "0x21D9B68", Offset = "0x21D5B68", VA = "0x21D9B68")]
	internal static bool IsLeadingLetter(char[] letters, int index)
	{
		return default;
	}

	[Token(Token = "0x6000C0E")]
	[Address(RVA = "0x21D9A48", Offset = "0x21D5A48", VA = "0x21D9A48")]
	internal static bool IsFinishingLetter(char[] letters, int index)
	{
		return default;
	}

	[Token(Token = "0x6000C0F")]
	[Address(RVA = "0x21D974C", Offset = "0x21D574C", VA = "0x21D974C")]
	internal static bool IsMiddleLetter(char[] letters, int index)
	{
		return default;
	}

	[Token(Token = "0x6000C10")]
	[Address(RVA = "0x21D9E3C", Offset = "0x21D5E3C", VA = "0x21D9E3C")]
	public RTLFixerTool()
	{
	}
}
