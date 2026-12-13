using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Il2CppDummyDll;
using UnityEngine.Networking;

namespace I2.Loc;

[Token(Token = "0x2000166")]
public static class GoogleTranslation
{
	[Token(Token = "0x2000167")]
	public delegate void fnOnTranslated(string Translation, string Error);

	[Token(Token = "0x2000168")]
	public delegate void fnOnTranslationReady(Dictionary<string, TranslationQuery> dict, string error);

	[Token(Token = "0x200016A")]
	[CompilerGenerated]
	private sealed class _003CWaitForTranslations_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000857")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000858")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x17000085")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60009FD")]
			[Address(RVA = "0x24A25F4", Offset = "0x249E5F4", VA = "0x24A25F4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000086")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60009FF")]
			[Address(RVA = "0x24A263C", Offset = "0x249E63C", VA = "0x24A263C", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60009FA")]
		[Address(RVA = "0x24A0158", Offset = "0x249C158", VA = "0x24A0158")]
		[DebuggerHidden]
		public _003CWaitForTranslations_003Ed__11(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60009FB")]
		[Address(RVA = "0x24A2460", Offset = "0x249E460", VA = "0x24A2460", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60009FC")]
		[Address(RVA = "0x24A2468", Offset = "0x249E468", VA = "0x24A2468", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60009FE")]
		[Address(RVA = "0x24A2600", Offset = "0x249E600", VA = "0x24A2600", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000851")]
	[FieldOffset(Offset = "0x0")]
	private static List<UnityWebRequest> mCurrentTranslations;

	[Token(Token = "0x4000852")]
	[FieldOffset(Offset = "0x8")]
	private static List<TranslationJob> mTranslationJobs;

	[Token(Token = "0x60009D4")]
	[Address(RVA = "0x249E948", Offset = "0x249A948", VA = "0x249E948")]
	public static bool CanTranslate()
	{
		return default;
	}

	[Token(Token = "0x60009D5")]
	[Address(RVA = "0x249EB7C", Offset = "0x249AB7C", VA = "0x249EB7C")]
	public static void Translate(string text, string LanguageCodeFrom, string LanguageCodeTo, fnOnTranslated OnTranslationReady)
	{
	}

	[Token(Token = "0x60009D6")]
	[Address(RVA = "0x249F304", Offset = "0x249B304", VA = "0x249F304")]
	public static string ForceTranslate(string text, string LanguageCodeFrom, string LanguageCodeTo)
	{
		return null;
	}

	[Token(Token = "0x60009D7")]
	[Address(RVA = "0x249F270", Offset = "0x249B270", VA = "0x249F270")]
	public static void Translate(Dictionary<string, TranslationQuery> requests, fnOnTranslationReady OnTranslationReady, bool usePOST = true)
	{
	}

	[Token(Token = "0x60009D8")]
	[Address(RVA = "0x249FA10", Offset = "0x249BA10", VA = "0x249FA10")]
	public static bool ForceTranslate(Dictionary<string, TranslationQuery> requests, bool usePOST = true)
	{
		return default;
	}

	[Token(Token = "0x60009D9")]
	[Address(RVA = "0x249FA94", Offset = "0x249BA94", VA = "0x249FA94")]
	public static List<string> ConvertTranslationRequest(Dictionary<string, TranslationQuery> requests, bool encodeGET)
	{
		return null;
	}

	[Token(Token = "0x60009DA")]
	[Address(RVA = "0x249F8F4", Offset = "0x249B8F4", VA = "0x249F8F4")]
	private static void AddTranslationJob(TranslationJob job)
	{
	}

	[Token(Token = "0x60009DB")]
	[Address(RVA = "0x24A00F8", Offset = "0x249C0F8", VA = "0x24A00F8")]
	[IteratorStateMachine(typeof(_003CWaitForTranslations_003Ed__11))]
	private static IEnumerator WaitForTranslations()
	{
		return null;
	}

	[Token(Token = "0x60009DC")]
	[Address(RVA = "0x24A0188", Offset = "0x249C188", VA = "0x24A0188")]
	public static string ParseTranslationResult(string html, Dictionary<string, TranslationQuery> requests)
	{
		return null;
	}

	[Token(Token = "0x60009DD")]
	[Address(RVA = "0x24A08BC", Offset = "0x249C8BC", VA = "0x24A08BC")]
	public static bool IsTranslating()
	{
		return default;
	}

	[Token(Token = "0x60009DE")]
	[Address(RVA = "0x24A0978", Offset = "0x249C978", VA = "0x24A0978")]
	public static void CancelCurrentGoogleTranslations()
	{
	}

	[Token(Token = "0x60009DF")]
	[Address(RVA = "0x249EF1C", Offset = "0x249AF1C", VA = "0x249EF1C")]
	public static void CreateQueries(string text, string LanguageCodeFrom, string LanguageCodeTo, Dictionary<string, TranslationQuery> dict)
	{
	}

	[Token(Token = "0x60009E0")]
	[Address(RVA = "0x24A0B74", Offset = "0x249CB74", VA = "0x24A0B74")]
	private static void CreateQueries_Plurals(string text, string LanguageCodeFrom, string LanguageCodeTo, Dictionary<string, TranslationQuery> dict)
	{
	}

	[Token(Token = "0x60009E1")]
	[Address(RVA = "0x249F4F0", Offset = "0x249B4F0", VA = "0x249F4F0")]
	public static void AddQuery(string text, string LanguageCodeFrom, string LanguageCodeTo, Dictionary<string, TranslationQuery> dict)
	{
	}

	[Token(Token = "0x60009E2")]
	[Address(RVA = "0x24A1784", Offset = "0x249D784", VA = "0x24A1784")]
	private static string GetTranslation(string text, string LanguageCodeTo, Dictionary<string, TranslationQuery> dict)
	{
		return null;
	}

	[Token(Token = "0x60009E3")]
	[Address(RVA = "0x24A0634", Offset = "0x249C634", VA = "0x24A0634")]
	private static TranslationQuery FindQueryFromOrigText(string origText, Dictionary<string, TranslationQuery> dict)
	{
		return default;
	}

	[Token(Token = "0x60009E4")]
	[Address(RVA = "0x24A0DF4", Offset = "0x249CDF4", VA = "0x24A0DF4")]
	public static bool HasParameters(string text)
	{
		return default;
	}

	[Token(Token = "0x60009E5")]
	[Address(RVA = "0x24A1064", Offset = "0x249D064", VA = "0x24A1064")]
	public static string GetPluralParameter(string text, bool forceTag)
	{
		return null;
	}

	[Token(Token = "0x60009E6")]
	[Address(RVA = "0x24A0EB8", Offset = "0x249CEB8", VA = "0x24A0EB8")]
	public static string GetPluralText(string text, string pluralType)
	{
		return null;
	}

	[Token(Token = "0x60009E7")]
	[Address(RVA = "0x24A18A4", Offset = "0x249D8A4", VA = "0x24A18A4")]
	private static int FindClosingTag(string tag, MatchCollection matches, int startIndex)
	{
		return default;
	}

	[Token(Token = "0x60009E8")]
	[Address(RVA = "0x24A07E0", Offset = "0x249C7E0", VA = "0x24A07E0")]
	private static string GetGoogleNoTranslateTag(int tagNumber)
	{
		return null;
	}

	[Token(Token = "0x60009E9")]
	[Address(RVA = "0x24A118C", Offset = "0x249D18C", VA = "0x24A118C")]
	private static void ParseNonTranslatableElements(ref TranslationQuery query)
	{
	}

	[Token(Token = "0x60009EA")]
	[Address(RVA = "0x249F7D0", Offset = "0x249B7D0", VA = "0x249F7D0")]
	public static string GetQueryResult(string text, string LanguageCodeTo, Dictionary<string, TranslationQuery> dict)
	{
		return null;
	}

	[Token(Token = "0x60009EB")]
	[Address(RVA = "0x24A1974", Offset = "0x249D974", VA = "0x24A1974")]
	public static string RebuildTranslation(string text, Dictionary<string, TranslationQuery> dict, string LanguageCodeTo)
	{
		return null;
	}

	[Token(Token = "0x60009EC")]
	[Address(RVA = "0x24A1CC8", Offset = "0x249DCC8", VA = "0x24A1CC8")]
	private static string RebuildTranslation_Plural(string text, Dictionary<string, TranslationQuery> dict, string LanguageCodeTo)
	{
		return null;
	}

	[Token(Token = "0x60009ED")]
	[Address(RVA = "0x24A2064", Offset = "0x249E064", VA = "0x24A2064")]
	public static string UppercaseFirst(string s)
	{
		return null;
	}

	[Token(Token = "0x60009EE")]
	[Address(RVA = "0x24A0044", Offset = "0x249C044", VA = "0x24A0044")]
	public static string TitleCase(string s)
	{
		return null;
	}
}
