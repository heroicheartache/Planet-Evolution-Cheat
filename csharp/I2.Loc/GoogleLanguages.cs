using System.Collections.Generic;
using Il2CppDummyDll;

namespace I2.Loc;

[Token(Token = "0x2000164")]
public static class GoogleLanguages
{
	[Token(Token = "0x2000165")]
	public struct LanguageCodeDef
	{
		[Token(Token = "0x400084D")]
		[FieldOffset(Offset = "0x0")]
		public string Code;

		[Token(Token = "0x400084E")]
		[FieldOffset(Offset = "0x8")]
		public string GoogleCode;

		[Token(Token = "0x400084F")]
		[FieldOffset(Offset = "0x10")]
		public bool HasJoinedWords;

		[Token(Token = "0x4000850")]
		[FieldOffset(Offset = "0x14")]
		public int PluralRule;
	}

	[Token(Token = "0x400084C")]
	[FieldOffset(Offset = "0x0")]
	public static Dictionary<string, LanguageCodeDef> mLanguageDef;

	[Token(Token = "0x60009C4")]
	[Address(RVA = "0x2496C84", Offset = "0x2492C84", VA = "0x2496C84")]
	public static string GetLanguageCode(string Filter, bool ShowWarnings = false)
	{
		return null;
	}

	[Token(Token = "0x60009C5")]
	[Address(RVA = "0x24970D4", Offset = "0x24930D4", VA = "0x24970D4")]
	public static List<string> GetLanguagesForDropdown(string Filter, string CodesToExclude)
	{
		return null;
	}

	[Token(Token = "0x60009C6")]
	[Address(RVA = "0x2496F58", Offset = "0x2492F58", VA = "0x2496F58")]
	private static bool LanguageMatchesFilter(string Language, string[] Filters)
	{
		return default;
	}

	[Token(Token = "0x60009C7")]
	[Address(RVA = "0x2497680", Offset = "0x2493680", VA = "0x2497680")]
	public static string GetFormatedLanguageName(string Language)
	{
		return null;
	}

	[Token(Token = "0x60009C8")]
	[Address(RVA = "0x24977FC", Offset = "0x24937FC", VA = "0x24977FC")]
	public static string GetCodedLanguage(string Language, string code)
	{
		return null;
	}

	[Token(Token = "0x60009C9")]
	[Address(RVA = "0x24978E8", Offset = "0x24938E8", VA = "0x24978E8")]
	public static void UnPackCodeFromLanguageName(string CodedLanguage, out string Language, out string code)
	{
	}

	[Token(Token = "0x60009CA")]
	[Address(RVA = "0x2497A5C", Offset = "0x2493A5C", VA = "0x2497A5C")]
	public static string GetGoogleLanguageCode(string InternationalCode)
	{
		return null;
	}

	[Token(Token = "0x60009CB")]
	[Address(RVA = "0x2497C44", Offset = "0x2493C44", VA = "0x2497C44")]
	public static string GetLanguageName(string code, bool useParenthesesForRegion = false, bool allowDiscardRegion = true)
	{
		return null;
	}

	[Token(Token = "0x60009CC")]
	[Address(RVA = "0x2497F60", Offset = "0x2493F60", VA = "0x2497F60")]
	public static List<string> GetAllInternationalCodes()
	{
		return null;
	}

	[Token(Token = "0x60009CD")]
	[Address(RVA = "0x24981E0", Offset = "0x24941E0", VA = "0x24981E0")]
	public static bool LanguageCode_HasJoinedWord(string languageCode)
	{
		return default;
	}

	[Token(Token = "0x60009CE")]
	[Address(RVA = "0x2498384", Offset = "0x2494384", VA = "0x2498384")]
	private static int GetPluralRule(string langCode)
	{
		return default;
	}

	[Token(Token = "0x60009CF")]
	[Address(RVA = "0x2498554", Offset = "0x2494554", VA = "0x2498554")]
	public static bool LanguageHasPluralType(string langCode, string pluralType)
	{
		return default;
	}

	[Token(Token = "0x60009D0")]
	[Address(RVA = "0x24987B4", Offset = "0x24947B4", VA = "0x24987B4")]
	public static ePluralType GetPluralType(string langCode, int n)
	{
		return default;
	}

	[Token(Token = "0x60009D1")]
	[Address(RVA = "0x2498E5C", Offset = "0x2494E5C", VA = "0x2498E5C")]
	public static int GetPluralTestNumber(string langCode, ePluralType pluralType)
	{
		return default;
	}

	[Token(Token = "0x60009D2")]
	[Address(RVA = "0x2498E48", Offset = "0x2494E48", VA = "0x2498E48")]
	private static bool inRange(int amount, int min, int max)
	{
		return default;
	}
}
