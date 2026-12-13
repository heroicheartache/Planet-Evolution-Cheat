using System.Collections.Generic;
using System.Text;
using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x2000182")]
public class LocalizationReader
{
	[Token(Token = "0x6000A91")]
	[Address(RVA = "0x24ADC2C", Offset = "0x24A9C2C", VA = "0x24ADC2C")]
	public static Dictionary<string, string> ReadTextAsset(TextAsset asset)
	{
		return null;
	}

	[Token(Token = "0x6000A92")]
	[Address(RVA = "0x24ADED8", Offset = "0x24A9ED8", VA = "0x24ADED8")]
	public static bool TextAsset_ReadLine(string line, out string key, out string value, out string category, out string comment, out string termType)
	{
		return default;
	}

	[Token(Token = "0x6000A93")]
	[Address(RVA = "0x24AE2F0", Offset = "0x24AA2F0", VA = "0x24AE2F0")]
	public static string ReadCSVfile(string Path, Encoding encoding)
	{
		return null;
	}

	[Token(Token = "0x6000A94")]
	[Address(RVA = "0x24A88AC", Offset = "0x24A48AC", VA = "0x24A88AC")]
	public static List<string[]> ReadCSV(string Text, char Separator = ',')
	{
		return null;
	}

	[Token(Token = "0x6000A95")]
	[Address(RVA = "0x24AE500", Offset = "0x24AA500", VA = "0x24AE500")]
	private static string[] ParseCSVline(string Line, ref int iStart, char Separator)
	{
		return null;
	}

	[Token(Token = "0x6000A96")]
	[Address(RVA = "0x24AE6F8", Offset = "0x24AA6F8", VA = "0x24AE6F8")]
	private static void AddCSVtoken(ref List<string> list, ref string Line, int iEnd, ref int iWordStart)
	{
	}

	[Token(Token = "0x6000A97")]
	[Address(RVA = "0x24A95C0", Offset = "0x24A55C0", VA = "0x24A95C0")]
	public static List<string[]> ReadI2CSV(string Text)
	{
		return null;
	}

	[Token(Token = "0x6000A98")]
	[Address(RVA = "0x24AE25C", Offset = "0x24AA25C", VA = "0x24AE25C")]
	public static void ValidateFullTerm(ref string Term)
	{
	}

	[Token(Token = "0x6000A99")]
	[Address(RVA = "0x24AE8A0", Offset = "0x24AA8A0", VA = "0x24AE8A0")]
	public static string EncodeString(string str)
	{
		return null;
	}

	[Token(Token = "0x6000A9A")]
	[Address(RVA = "0x24AE1A4", Offset = "0x24AA1A4", VA = "0x24AE1A4")]
	public static string DecodeString(string str)
	{
		return null;
	}

	[Token(Token = "0x6000A9B")]
	[Address(RVA = "0x24AE9B8", Offset = "0x24AA9B8", VA = "0x24AE9B8")]
	public LocalizationReader()
	{
	}
}
