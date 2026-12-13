using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x2000187")]
public static class LocalizationManager
{
	[Token(Token = "0x2000188")]
	public delegate bool FnCustomApplyLocalizationParams(ref string translation, _GetParam getParam, bool allowLocalizedParameters);

	[Token(Token = "0x2000189")]
	public delegate object _GetParam(string param);

	[Token(Token = "0x200018A")]
	public delegate void OnLocalizeCallback();

	[Token(Token = "0x2000191")]
	[CompilerGenerated]
	private sealed class _003CCoroutine_LocalizeAll_003Ed__88 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000923")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000924")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x17000094")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000B24")]
			[Address(RVA = "0x24B7170", Offset = "0x24B3170", VA = "0x24B7170", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000095")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000B26")]
			[Address(RVA = "0x24B71B8", Offset = "0x24B31B8", VA = "0x24B71B8", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000B21")]
		[Address(RVA = "0x24B6380", Offset = "0x24B2380", VA = "0x24B6380")]
		[DebuggerHidden]
		public _003CCoroutine_LocalizeAll_003Ed__88(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000B22")]
		[Address(RVA = "0x24B70A0", Offset = "0x24B30A0", VA = "0x24B70A0", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000B23")]
		[Address(RVA = "0x24B70A8", Offset = "0x24B30A8", VA = "0x24B70A8", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000B25")]
		[Address(RVA = "0x24B717C", Offset = "0x24B317C", VA = "0x24B717C", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000192")]
	[CompilerGenerated]
	private sealed class _003CDelayed_Import_Google_003Ed__63 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000925")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000926")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000927")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public float delay;

		[Token(Token = "0x4000928")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public LanguageSourceData source;

		[Token(Token = "0x4000929")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public bool justCheck;

		[Token(Token = "0x17000096")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000B2A")]
			[Address(RVA = "0x21CF4D8", Offset = "0x21CB4D8", VA = "0x21CF4D8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000097")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000B2C")]
			[Address(RVA = "0x21CF520", Offset = "0x21CB520", VA = "0x21CF520", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000B27")]
		[Address(RVA = "0x21CF3E4", Offset = "0x21CB3E4", VA = "0x21CF3E4")]
		[DebuggerHidden]
		public _003CDelayed_Import_Google_003Ed__63(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000B28")]
		[Address(RVA = "0x21CF414", Offset = "0x21CB414", VA = "0x21CF414", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000B29")]
		[Address(RVA = "0x21CF41C", Offset = "0x21CB41C", VA = "0x21CF41C", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000B2B")]
		[Address(RVA = "0x21CF4E4", Offset = "0x21CB4E4", VA = "0x21CF4E4", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000908")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static string mCurrentLanguage;

	[Token(Token = "0x4000909")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static string mLanguageCode;

	[Token(Token = "0x400090A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private static CultureInfo mCurrentCulture;

	[Token(Token = "0x400090B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private static bool mChangeCultureInfo;

	[Token(Token = "0x400090C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x19")]
	public static bool IsRight2Left;

	[Token(Token = "0x400090D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1A")]
	public static bool HasJoinedWords;

	[Token(Token = "0x400090E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	public static List<ILocalizationParamsManager> ParamManagers;

	[Token(Token = "0x400090F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	public static FnCustomApplyLocalizationParams CustomApplyLocalizationParams;

	[Token(Token = "0x4000910")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private static string[] LanguagesRTL;

	[Token(Token = "0x4000911")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	public static List<LanguageSourceData> Sources;

	[Token(Token = "0x4000912")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	public static string[] GlobalSources;

	[Token(Token = "0x4000913")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	public static Func<LanguageSourceData, bool> Callback_AllowSyncFromGoogle;

	[Token(Token = "0x4000914")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private static string mCurrentDeviceLanguage;

	[Token(Token = "0x4000915")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	public static List<ILocalizeTargetDescriptor> mLocalizeTargets;

	[Token(Token = "0x4000916")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	[CompilerGenerated]
	private static OnLocalizeCallback m_OnLocalizeEvent;

	[Token(Token = "0x4000917")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	private static bool mLocalizeIsScheduled;

	[Token(Token = "0x4000918")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x69")]
	private static bool mLocalizeIsScheduledWithForcedValue;

	[Token(Token = "0x4000919")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x6A")]
	public static bool HighlightLocalizedTargets;

	[Token(Token = "0x1700008F")]
	public static string CurrentLanguage
	{
		[Token(Token = "0x6000AC7")]
		[Address(RVA = "0x24AA1F0", Offset = "0x24A61F0", VA = "0x24AA1F0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000AC8")]
		[Address(RVA = "0x24B064C", Offset = "0x24AC64C", VA = "0x24B064C")]
		set
		{
		}
	}

	[Token(Token = "0x17000090")]
	public static string CurrentLanguageCode
	{
		[Token(Token = "0x6000AC9")]
		[Address(RVA = "0x24B28E4", Offset = "0x24AE8E4", VA = "0x24B28E4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000ACA")]
		[Address(RVA = "0x24B2948", Offset = "0x24AE948", VA = "0x24B2948")]
		set
		{
		}
	}

	[Token(Token = "0x17000091")]
	public static string CurrentRegion
	{
		[Token(Token = "0x6000ACB")]
		[Address(RVA = "0x24B2BD0", Offset = "0x24AEBD0", VA = "0x24B2BD0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000ACC")]
		[Address(RVA = "0x24B2D48", Offset = "0x24AED48", VA = "0x24B2D48")]
		set
		{
		}
	}

	[Token(Token = "0x17000092")]
	public static string CurrentRegionCode
	{
		[Token(Token = "0x6000ACD")]
		[Address(RVA = "0x24B2F04", Offset = "0x24AEF04", VA = "0x24B2F04")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000ACE")]
		[Address(RVA = "0x24B2FE8", Offset = "0x24AEFE8", VA = "0x24B2FE8")]
		set
		{
		}
	}

	[Token(Token = "0x17000093")]
	public static CultureInfo CurrentCulture
	{
		[Token(Token = "0x6000ACF")]
		[Address(RVA = "0x24B310C", Offset = "0x24AF10C", VA = "0x24B310C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1400000B")]
	public static event OnLocalizeCallback OnLocalizeEvent
	{
		[Token(Token = "0x6000AF8")]
		[Address(RVA = "0x24B0C08", Offset = "0x24ACC08", VA = "0x24B0C08")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000AF9")]
		[Address(RVA = "0x24B0E88", Offset = "0x24ACE88", VA = "0x24B0E88")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x6000AC3")]
	[Address(RVA = "0x249EE50", Offset = "0x249AE50", VA = "0x249EE50")]
	public static void InitializeIfNeeded()
	{
	}

	[Token(Token = "0x6000AC4")]
	[Address(RVA = "0x24B2134", Offset = "0x24AE134", VA = "0x24B2134")]
	public static string GetVersion()
	{
		return null;
	}

	[Token(Token = "0x6000AC5")]
	[Address(RVA = "0x24AB650", Offset = "0x24A7650", VA = "0x24AB650")]
	public static int GetRequiredWebServiceVersion()
	{
		return default;
	}

	[Token(Token = "0x6000AC6")]
	[Address(RVA = "0x249E9F4", Offset = "0x249A9F4", VA = "0x249E9F4")]
	public static string GetWebServiceURL([Optional] LanguageSourceData source)
	{
		return null;
	}

	[Token(Token = "0x6000AD0")]
	[Address(RVA = "0x24B26E8", Offset = "0x24AE6E8", VA = "0x24B26E8")]
	public static void SetLanguageAndCode(string LanguageName, string LanguageCode, bool RememberLanguage = true, bool Force = false)
	{
	}

	[Token(Token = "0x6000AD1")]
	[Address(RVA = "0x24B316C", Offset = "0x24AF16C", VA = "0x24B316C")]
	private static CultureInfo CreateCultureForCode(string code)
	{
		return null;
	}

	[Token(Token = "0x6000AD2")]
	[Address(RVA = "0x24B3378", Offset = "0x24AF378", VA = "0x24B3378")]
	public static void EnableChangingCultureInfo(bool bEnable)
	{
	}

	[Token(Token = "0x6000AD3")]
	[Address(RVA = "0x24B326C", Offset = "0x24AF26C", VA = "0x24B326C")]
	private static void SetCurrentCultureInfo()
	{
	}

	[Token(Token = "0x6000AD4")]
	[Address(RVA = "0x24B1D50", Offset = "0x24ADD50", VA = "0x24B1D50")]
	private static void SelectStartupLanguage()
	{
	}

	[Token(Token = "0x6000AD5")]
	[Address(RVA = "0x24B34B8", Offset = "0x24AF4B8", VA = "0x24B34B8")]
	public static bool HasLanguage(string Language, bool AllowDiscartingRegion = true, bool Initialize = true, bool SkipDisabled = true)
	{
		return default;
	}

	[Token(Token = "0x6000AD6")]
	[Address(RVA = "0x24B218C", Offset = "0x24AE18C", VA = "0x24B218C")]
	public static string GetSupportedLanguage(string Language, bool ignoreDisabled = false)
	{
		return null;
	}

	[Token(Token = "0x6000AD7")]
	[Address(RVA = "0x24B2538", Offset = "0x24AE538", VA = "0x24B2538")]
	public static string GetLanguageCode(string Language)
	{
		return null;
	}

	[Token(Token = "0x6000AD8")]
	[Address(RVA = "0x24B2A1C", Offset = "0x24AEA1C", VA = "0x24B2A1C")]
	public static string GetLanguageFromCode(string Code, bool exactMatch = true)
	{
		return null;
	}

	[Token(Token = "0x6000AD9")]
	[Address(RVA = "0x24B3678", Offset = "0x24AF678", VA = "0x24B3678")]
	public static List<string> GetAllLanguages(bool SkipDisabled = true)
	{
		return null;
	}

	[Token(Token = "0x6000ADA")]
	[Address(RVA = "0x24B38D0", Offset = "0x24AF8D0", VA = "0x24B38D0")]
	public static List<string> GetAllLanguagesCode(bool allowRegions = true, bool SkipDisabled = true)
	{
		return null;
	}

	[Token(Token = "0x6000ADB")]
	[Address(RVA = "0x24B3AF8", Offset = "0x24AFAF8", VA = "0x24B3AF8")]
	public static bool IsLanguageEnabled(string Language)
	{
		return default;
	}

	[Token(Token = "0x6000ADC")]
	[Address(RVA = "0x24B3C04", Offset = "0x24AFC04", VA = "0x24B3C04")]
	private static void LoadCurrentLanguage()
	{
	}

	[Token(Token = "0x6000ADD")]
	[Address(RVA = "0x24B3D34", Offset = "0x24AFD34", VA = "0x24B3D34")]
	public static void PreviewLanguage(string NewLanguage)
	{
	}

	[Token(Token = "0x6000ADE")]
	[Address(RVA = "0x24B1AEC", Offset = "0x24ADAEC", VA = "0x24B1AEC")]
	public static void AutoLoadGlobalParamManagers()
	{
	}

	[Token(Token = "0x6000ADF")]
	[Address(RVA = "0x24B3E10", Offset = "0x24AFE10", VA = "0x24B3E10")]
	public static void ApplyLocalizationParams(ref string translation, bool allowLocalizedParameters = true)
	{
	}

	[Token(Token = "0x6000AE0")]
	[Address(RVA = "0x24AFD90", Offset = "0x24ABD90", VA = "0x24AFD90")]
	public static void ApplyLocalizationParams(ref string translation, GameObject root, bool allowLocalizedParameters = true)
	{
	}

	[Token(Token = "0x6000AE1")]
	[Address(RVA = "0x24B4488", Offset = "0x24B0488", VA = "0x24B4488")]
	public static void ApplyLocalizationParams(ref string translation, Dictionary<string, object> parameters, bool allowLocalizedParameters = true)
	{
	}

	[Token(Token = "0x6000AE2")]
	[Address(RVA = "0x24B3FC4", Offset = "0x24AFFC4", VA = "0x24B3FC4")]
	public static void ApplyLocalizationParams(ref string translation, _GetParam getParam, bool allowLocalizedParameters = true)
	{
	}

	[Token(Token = "0x6000AE3")]
	[Address(RVA = "0x24B46CC", Offset = "0x24B06CC", VA = "0x24B46CC")]
	internal static string GetLocalizationParam(string ParamName, GameObject root)
	{
		return null;
	}

	[Token(Token = "0x6000AE4")]
	[Address(RVA = "0x24B495C", Offset = "0x24B095C", VA = "0x24B495C")]
	private static string GetPluralType(MatchCollection matches, string langCode, _GetParam getParam)
	{
		return null;
	}

	[Token(Token = "0x6000AE5")]
	[Address(RVA = "0x24B022C", Offset = "0x24AC22C", VA = "0x24B022C")]
	public static string ApplyRTLfix(string line)
	{
		return null;
	}

	[Token(Token = "0x6000AE6")]
	[Address(RVA = "0x24AFE80", Offset = "0x24ABE80", VA = "0x24AFE80")]
	public static string ApplyRTLfix(string line, int maxCharacters, bool ignoreNumbers)
	{
		return null;
	}

	[Token(Token = "0x6000AE7")]
	[Address(RVA = "0x24B4B14", Offset = "0x24B0B14", VA = "0x24B4B14")]
	public static string FixRTL_IfNeeded(string text, int maxCharacters = 0, bool ignoreNumber = false)
	{
		return null;
	}

	[Token(Token = "0x6000AE8")]
	[Address(RVA = "0x24B32EC", Offset = "0x24AF2EC", VA = "0x24B32EC")]
	public static bool IsRTL(string Code)
	{
		return default;
	}

	[Token(Token = "0x6000AE9")]
	[Address(RVA = "0x24B1CC4", Offset = "0x24ADCC4", VA = "0x24B1CC4")]
	public static bool UpdateSources()
	{
		return default;
	}

	[Token(Token = "0x6000AEA")]
	[Address(RVA = "0x24B4BBC", Offset = "0x24B0BBC", VA = "0x24B4BBC")]
	private static void UnregisterDeletededSources()
	{
	}

	[Token(Token = "0x6000AEB")]
	[Address(RVA = "0x24B4E60", Offset = "0x24B0E60", VA = "0x24B4E60")]
	private static void RegisterSceneSources()
	{
	}

	[Token(Token = "0x6000AEC")]
	[Address(RVA = "0x24B4CBC", Offset = "0x24B0CBC", VA = "0x24B4CBC")]
	private static void RegisterSourceInResources()
	{
	}

	[Token(Token = "0x6000AED")]
	[Address(RVA = "0x24B4FE0", Offset = "0x24B0FE0", VA = "0x24B4FE0")]
	private static bool AllowSyncFromGoogle(LanguageSourceData Source)
	{
		return default;
	}

	[Token(Token = "0x6000AEE")]
	[Address(RVA = "0x24A4F78", Offset = "0x24A0F78", VA = "0x24A4F78")]
	internal static void AddSource(LanguageSourceData Source)
	{
	}

	[Token(Token = "0x6000AEF")]
	[Address(RVA = "0x24B508C", Offset = "0x24B108C", VA = "0x24B508C")]
	[IteratorStateMachine(typeof(_003CDelayed_Import_Google_003Ed__63))]
	private static IEnumerator Delayed_Import_Google(LanguageSourceData source, float delay, bool justCheck)
	{
		return null;
	}

	[Token(Token = "0x6000AF0")]
	[Address(RVA = "0x24A59A8", Offset = "0x24A19A8", VA = "0x24A59A8")]
	internal static void RemoveSource(LanguageSourceData Source)
	{
	}

	[Token(Token = "0x6000AF1")]
	[Address(RVA = "0x24B5120", Offset = "0x24B1120", VA = "0x24B5120")]
	public static bool IsGlobalSource(string SourceName)
	{
		return default;
	}

	[Token(Token = "0x6000AF2")]
	[Address(RVA = "0x24B51AC", Offset = "0x24B11AC", VA = "0x24B51AC")]
	public static LanguageSourceData GetSourceContaining(string term, bool fallbackToFirst = true)
	{
		return null;
	}

	[Token(Token = "0x6000AF3")]
	[Address(RVA = "0x24B5360", Offset = "0x24B1360", VA = "0x24B5360")]
	public static UnityEngine.Object FindAsset(string value)
	{
		return null;
	}

	[Token(Token = "0x6000AF4")]
	[Address(RVA = "0x24B5494", Offset = "0x24B1494", VA = "0x24B5494")]
	public static void ApplyDownloadedDataFromGoogle()
	{
	}

	[Token(Token = "0x6000AF5")]
	[Address(RVA = "0x24B3414", Offset = "0x24AF414", VA = "0x24B3414")]
	public static string GetCurrentDeviceLanguage(bool force = false)
	{
		return null;
	}

	[Token(Token = "0x6000AF6")]
	[Address(RVA = "0x24B5574", Offset = "0x24B1574", VA = "0x24B5574")]
	private static void DetectDeviceLanguage()
	{
	}

	[Token(Token = "0x6000AF7")]
	[Address(RVA = "0x24B5A44", Offset = "0x24B1A44", VA = "0x24B5A44")]
	public static void RegisterTarget(ILocalizeTargetDescriptor desc)
	{
	}

	[Token(Token = "0x6000AFA")]
	[Address(RVA = "0x24AFCC4", Offset = "0x24ABCC4", VA = "0x24AFCC4")]
	public static string GetTranslation(string Term, [Optional][DefaultParameterValue(true)] bool FixForRTL, [Optional][DefaultParameterValue(0)] int maxLineLengthForRTL, [Optional][DefaultParameterValue(true)] bool ignoreRTLnumbers, [Optional][DefaultParameterValue(false)] bool applyParameters, [Optional] GameObject localParametersRoot, [Optional] string overrideLanguage, bool allowLocalizedParameters = true)
	{
		return null;
	}

	[Token(Token = "0x6000AFB")]
	[Address(RVA = "0x24B5EDC", Offset = "0x24B1EDC", VA = "0x24B5EDC")]
	public static string GetTermTranslation(string Term, [Optional][DefaultParameterValue(true)] bool FixForRTL, [Optional][DefaultParameterValue(0)] int maxLineLengthForRTL, [Optional][DefaultParameterValue(true)] bool ignoreRTLnumbers, [Optional][DefaultParameterValue(false)] bool applyParameters, [Optional] GameObject localParametersRoot, [Optional] string overrideLanguage, bool allowLocalizedParameters = true)
	{
		return null;
	}

	[Token(Token = "0x6000AFC")]
	[Address(RVA = "0x24B5CEC", Offset = "0x24B1CEC", VA = "0x24B5CEC")]
	public static bool TryGetTranslation(string Term, out string Translation, [Optional][DefaultParameterValue(true)] bool FixForRTL, [Optional][DefaultParameterValue(0)] int maxLineLengthForRTL, [Optional][DefaultParameterValue(true)] bool ignoreRTLnumbers, [Optional][DefaultParameterValue(false)] bool applyParameters, [Optional] GameObject localParametersRoot, [Optional] string overrideLanguage, bool allowLocalizedParameters = true)
	{
		return default;
	}

	[Token(Token = "0x6000AFD")]
	public static T GetTranslatedObject<T>(string AssetName, [Optional] Localize optionalLocComp) where T : UnityEngine.Object
	{
		return null;
	}

	[Token(Token = "0x6000AFE")]
	public static T GetTranslatedObjectByTermName<T>(string Term, [Optional] Localize optionalLocComp) where T : UnityEngine.Object
	{
		return null;
	}

	[Token(Token = "0x6000AFF")]
	[Address(RVA = "0x24B5F90", Offset = "0x24B1F90", VA = "0x24B5F90")]
	public static string GetAppName(string languageCode)
	{
		return null;
	}

	[Token(Token = "0x6000B00")]
	[Address(RVA = "0x24A58A8", Offset = "0x24A18A8", VA = "0x24A58A8")]
	public static void LocalizeAll(bool Force = false)
	{
	}

	[Token(Token = "0x6000B01")]
	[Address(RVA = "0x24B6320", Offset = "0x24B2320", VA = "0x24B6320")]
	[IteratorStateMachine(typeof(_003CCoroutine_LocalizeAll_003Ed__88))]
	private static IEnumerator Coroutine_LocalizeAll()
	{
		return null;
	}

	[Token(Token = "0x6000B02")]
	[Address(RVA = "0x24B61B0", Offset = "0x24B21B0", VA = "0x24B61B0")]
	private static void DoLocalizeAll(bool Force = false)
	{
	}

	[Token(Token = "0x6000B03")]
	[Address(RVA = "0x24B63B0", Offset = "0x24B23B0", VA = "0x24B63B0")]
	public static List<string> GetCategories()
	{
		return null;
	}

	[Token(Token = "0x6000B04")]
	[Address(RVA = "0x24B64D8", Offset = "0x24B24D8", VA = "0x24B64D8")]
	public static List<string> GetTermsList([Optional] string Category)
	{
		return null;
	}

	[Token(Token = "0x6000B05")]
	[Address(RVA = "0x24B6728", Offset = "0x24B2728", VA = "0x24B6728")]
	public static TermData GetTermData(string term)
	{
		return null;
	}

	[Token(Token = "0x6000B06")]
	[Address(RVA = "0x24B4584", Offset = "0x24B0584", VA = "0x24B4584")]
	public static TermData GetTermData(string term, out LanguageSourceData source)
	{
		return null;
	}
}
