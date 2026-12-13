using System.Text.RegularExpressions;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

namespace I2.Loc;

[Token(Token = "0x20001AF")]
public static class I2Utils
{
	[Token(Token = "0x4000958")]
	public const string ValidChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_";

	[Token(Token = "0x4000959")]
	public const string NumberChars = "0123456789";

	[Token(Token = "0x400095A")]
	public const string ValidNameSymbols = ".-_$#@*()[]{}+:?!&',^=<>~`";

	[Token(Token = "0x6000BE2")]
	[Address(RVA = "0x21D017C", Offset = "0x21CC17C", VA = "0x21D017C")]
	public static string ReverseText(string source)
	{
		return null;
	}

	[Token(Token = "0x6000BE3")]
	[Address(RVA = "0x21D4AE4", Offset = "0x21D0AE4", VA = "0x21D4AE4")]
	public static string GetValidTermName(string text, bool allowCategory = false)
	{
		return null;
	}

	[Token(Token = "0x6000BE4")]
	[Address(RVA = "0x21D4DC8", Offset = "0x21D0DC8", VA = "0x21D4DC8")]
	public static string SplitLine(string line, int maxCharacters)
	{
		return null;
	}

	[Token(Token = "0x6000BE5")]
	[Address(RVA = "0x21D5060", Offset = "0x21D1060", VA = "0x21D5060")]
	public static bool FindNextTag(string line, int iStart, out int tagStart, out int tagEnd)
	{
		return default;
	}

	[Token(Token = "0x6000BE6")]
	[Address(RVA = "0x21D51E0", Offset = "0x21D11E0", VA = "0x21D51E0")]
	public static string RemoveTags(string text)
	{
		return null;
	}

	[Token(Token = "0x6000BE7")]
	[Address(RVA = "0x21D5288", Offset = "0x21D1288", VA = "0x21D5288")]
	public static bool RemoveResourcesPath(ref string sPath)
	{
		return default;
	}

	[Token(Token = "0x6000BE8")]
	[Address(RVA = "0x21D5504", Offset = "0x21D1504", VA = "0x21D5504")]
	public static bool IsPlaying()
	{
		return default;
	}

	[Token(Token = "0x6000BE9")]
	[Address(RVA = "0x21D555C", Offset = "0x21D155C", VA = "0x21D555C")]
	public static string GetPath(this Transform tr)
	{
		return null;
	}

	[Token(Token = "0x6000BEA")]
	[Address(RVA = "0x21D5658", Offset = "0x21D1658", VA = "0x21D5658")]
	public static Transform FindObject(string objectPath)
	{
		return null;
	}

	[Token(Token = "0x6000BEB")]
	[Address(RVA = "0x21D56C0", Offset = "0x21D16C0", VA = "0x21D56C0")]
	public static Transform FindObject(Scene scene, string objectPath)
	{
		return null;
	}

	[Token(Token = "0x6000BEC")]
	[Address(RVA = "0x21D582C", Offset = "0x21D182C", VA = "0x21D582C")]
	public static Transform FindObject(Transform root, string objectPath)
	{
		return null;
	}

	[Token(Token = "0x6000BED")]
	public static H FindInParents<H>(Transform tr) where H : Component
	{
		return null;
	}

	[Token(Token = "0x6000BEE")]
	[Address(RVA = "0x21D5988", Offset = "0x21D1988", VA = "0x21D5988")]
	public static string GetCaptureMatch(Match match)
	{
		return null;
	}

	[Token(Token = "0x6000BEF")]
	[Address(RVA = "0x21D5A38", Offset = "0x21D1A38", VA = "0x21D5A38")]
	public static void SendWebRequest(UnityWebRequest www)
	{
	}
}
