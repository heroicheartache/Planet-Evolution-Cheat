using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

namespace I2.Loc;

[Serializable]
[Token(Token = "0x200017A")]
[ExecuteInEditMode]
public class LanguageSourceData
{
	[Token(Token = "0x200017B")]
	public enum MissingTranslationAction
	{
		[Token(Token = "0x40008B6")]
		Empty,
		[Token(Token = "0x40008B7")]
		Fallback,
		[Token(Token = "0x40008B8")]
		ShowWarning,
		[Token(Token = "0x40008B9")]
		ShowTerm
	}

	[Token(Token = "0x200017C")]
	public enum eAllowUnloadLanguages
	{
		[Token(Token = "0x40008BB")]
		Never,
		[Token(Token = "0x40008BC")]
		OnlyInDevice,
		[Token(Token = "0x40008BD")]
		EditorAndDevice
	}

	[Token(Token = "0x200017D")]
	public enum eGoogleUpdateFrequency
	{
		[Token(Token = "0x40008BF")]
		Always,
		[Token(Token = "0x40008C0")]
		Never,
		[Token(Token = "0x40008C1")]
		Daily,
		[Token(Token = "0x40008C2")]
		Weekly,
		[Token(Token = "0x40008C3")]
		Monthly,
		[Token(Token = "0x40008C4")]
		OnlyOnce,
		[Token(Token = "0x40008C5")]
		EveryOtherDay
	}

	[Token(Token = "0x200017E")]
	public enum eGoogleUpdateSynchronization
	{
		[Token(Token = "0x40008C7")]
		Manual,
		[Token(Token = "0x40008C8")]
		OnSceneLoaded,
		[Token(Token = "0x40008C9")]
		AsSoonAsDownloaded
	}

	[Token(Token = "0x2000180")]
	[CompilerGenerated]
	private sealed class _003CImport_Google_Coroutine_003Ed__65 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40008D1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40008D2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40008D3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public LanguageSourceData _003C_003E4__this;

		[Token(Token = "0x40008D4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public bool forceUpdate;

		[Token(Token = "0x40008D5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x29")]
		public bool JustCheck;

		[Token(Token = "0x40008D6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private UnityWebRequest _003Cwww_003E5__2;

		[Token(Token = "0x1700008B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000A8E")]
			[Address(RVA = "0x24ADBD8", Offset = "0x24A9BD8", VA = "0x24ADBD8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700008C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000A90")]
			[Address(RVA = "0x24ADC20", Offset = "0x24A9C20", VA = "0x24ADC20", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000A8B")]
		[Address(RVA = "0x24AB18C", Offset = "0x24A718C", VA = "0x24AB18C")]
		[DebuggerHidden]
		public _003CImport_Google_Coroutine_003Ed__65(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000A8C")]
		[Address(RVA = "0x24AD8C8", Offset = "0x24A98C8", VA = "0x24AD8C8", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000A8D")]
		[Address(RVA = "0x24AD8D0", Offset = "0x24A98D0", VA = "0x24AD8D0", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000A8F")]
		[Address(RVA = "0x24ADBE4", Offset = "0x24A9BE4", VA = "0x24ADBE4", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[NonSerialized]
	[Token(Token = "0x400089A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	public ILanguageSource owner;

	[Token(Token = "0x400089B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public bool UserAgreesToHaveItOnTheScene;

	[Token(Token = "0x400089C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x19")]
	public bool UserAgreesToHaveItInsideThePluginsFolder;

	[Token(Token = "0x400089D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1A")]
	public bool GoogleLiveSyncIsUptoDate;

	[NonSerialized]
	[Token(Token = "0x400089E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1B")]
	public bool mIsGlobalSource;

	[Token(Token = "0x400089F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	public List<TermData> mTerms;

	[Token(Token = "0x40008A0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	public bool CaseInsensitiveTerms;

	[NonSerialized]
	[Token(Token = "0x40008A1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	public Dictionary<string, TermData> mDictionary;

	[Token(Token = "0x40008A2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	public MissingTranslationAction OnMissingTranslation;

	[Token(Token = "0x40008A3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	public string mTerm_AppName;

	[Token(Token = "0x40008A4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	public List<LanguageData> mLanguages;

	[Token(Token = "0x40008A5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	public bool IgnoreDeviceLanguage;

	[Token(Token = "0x40008A6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x54")]
	public eAllowUnloadLanguages _AllowUnloadingLanguages;

	[Token(Token = "0x40008A7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	public string Google_WebServiceURL;

	[Token(Token = "0x40008A8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	public string Google_SpreadsheetKey;

	[Token(Token = "0x40008A9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	public string Google_SpreadsheetName;

	[Token(Token = "0x40008AA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	public string Google_LastUpdatedVersion;

	[Token(Token = "0x40008AB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
	public eGoogleUpdateFrequency GoogleUpdateFrequency;

	[Token(Token = "0x40008AC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
	public eGoogleUpdateFrequency GoogleInEditorCheckFrequency;

	[Token(Token = "0x40008AD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
	public eGoogleUpdateSynchronization GoogleUpdateSynchronization;

	[Token(Token = "0x40008AE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x84")]
	public float GoogleUpdateDelay;

	[Token(Token = "0x40008AF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
	[CompilerGenerated]
	private LanguageSource.fnOnSourceUpdated m_Event_OnSourceUpdateFromGoogle;

	[Token(Token = "0x40008B0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
	public List<UnityEngine.Object> Assets;

	[NonSerialized]
	[Token(Token = "0x40008B1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x98")]
	public Dictionary<string, UnityEngine.Object> mAssetDictionary;

	[Token(Token = "0x40008B2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
	private string mDelayedGoogleData;

	[Token(Token = "0x40008B3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static string EmptyCategory;

	[Token(Token = "0x40008B4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	public static char[] CategorySeparators;

	[Token(Token = "0x1700008A")]
	public UnityEngine.Object ownerObject
	{
		[Token(Token = "0x6000A34")]
		[Address(RVA = "0x24A4E50", Offset = "0x24A0E50", VA = "0x24A4E50")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1400000A")]
	public event LanguageSource.fnOnSourceUpdated Event_OnSourceUpdateFromGoogle
	{
		[Token(Token = "0x6000A35")]
		[Address(RVA = "0x24A4A30", Offset = "0x24A0A30", VA = "0x24A4A30")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000A36")]
		[Address(RVA = "0x24A4ED4", Offset = "0x24A0ED4", VA = "0x24A4ED4")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x6000A37")]
	[Address(RVA = "0x24A420C", Offset = "0x24A020C", VA = "0x24A420C")]
	public void Awake()
	{
	}

	[Token(Token = "0x6000A38")]
	[Address(RVA = "0x24A42A8", Offset = "0x24A02A8", VA = "0x24A42A8")]
	public void OnDestroy()
	{
	}

	[Token(Token = "0x6000A39")]
	[Address(RVA = "0x24A5A30", Offset = "0x24A1A30", VA = "0x24A5A30")]
	public bool IsEqualTo(LanguageSourceData Source)
	{
		return default;
	}

	[Token(Token = "0x6000A3A")]
	[Address(RVA = "0x24A5F9C", Offset = "0x24A1F9C", VA = "0x24A5F9C")]
	internal bool ManagerHasASimilarSource()
	{
		return default;
	}

	[Token(Token = "0x6000A3B")]
	[Address(RVA = "0x24A60B4", Offset = "0x24A20B4", VA = "0x24A60B4")]
	public void ClearAllData()
	{
	}

	[Token(Token = "0x6000A3C")]
	[Address(RVA = "0x24A61A0", Offset = "0x24A21A0", VA = "0x24A61A0")]
	public bool IsGlobalSource()
	{
		return default;
	}

	[Token(Token = "0x6000A3D")]
	[Address(RVA = "0x24A61AC", Offset = "0x24A21AC", VA = "0x24A61AC")]
	public void Editor_SetDirty()
	{
	}

	[Token(Token = "0x6000A3E")]
	[Address(RVA = "0x24A54C4", Offset = "0x24A14C4", VA = "0x24A54C4")]
	public void UpdateAssetDictionary()
	{
	}

	[Token(Token = "0x6000A3F")]
	[Address(RVA = "0x24A61B4", Offset = "0x24A21B4", VA = "0x24A61B4")]
	public UnityEngine.Object FindAsset(string Name)
	{
		return null;
	}

	[Token(Token = "0x6000A40")]
	[Address(RVA = "0x24A6290", Offset = "0x24A2290", VA = "0x24A6290")]
	public bool HasAsset(UnityEngine.Object Obj)
	{
		return default;
	}

	[Token(Token = "0x6000A41")]
	[Address(RVA = "0x24A62F0", Offset = "0x24A22F0", VA = "0x24A62F0")]
	public void AddAsset(UnityEngine.Object Obj)
	{
	}

	[Token(Token = "0x6000A42")]
	[Address(RVA = "0x24A63D8", Offset = "0x24A23D8", VA = "0x24A63D8")]
	private string Export_Language_to_Cache(int langIndex, bool fillTermWithFallback)
	{
		return null;
	}

	[Token(Token = "0x6000A43")]
	[Address(RVA = "0x24A692C", Offset = "0x24A292C", VA = "0x24A692C")]
	public string Export_I2CSV(string Category, char Separator = ',', bool specializationsAsRows = true, bool sortRows = true)
	{
		return null;
	}

	[Token(Token = "0x6000A44")]
	[Address(RVA = "0x24A708C", Offset = "0x24A308C", VA = "0x24A708C")]
	private static void AppendI2Term(StringBuilder Builder, int nLanguages, string Term, TermData termData, char Separator, string forceSpecialization)
	{
	}

	[Token(Token = "0x6000A45")]
	[Address(RVA = "0x24A7320", Offset = "0x24A3320", VA = "0x24A7320")]
	private static void AppendI2Text(StringBuilder Builder, string text)
	{
	}

	[Token(Token = "0x6000A46")]
	[Address(RVA = "0x24A741C", Offset = "0x24A341C", VA = "0x24A741C")]
	public string Export_CSV(string Category, char Separator = ',', bool specializationsAsRows = true, bool sortRows = true)
	{
		return null;
	}

	[Token(Token = "0x6000A47")]
	[Address(RVA = "0x24A7D60", Offset = "0x24A3D60", VA = "0x24A7D60")]
	private static void AppendTerm(StringBuilder Builder, int nLanguages, string Term, TermData termData, string specialization, char Separator)
	{
	}

	[Token(Token = "0x6000A48")]
	[Address(RVA = "0x24A7BD8", Offset = "0x24A3BD8", VA = "0x24A7BD8")]
	private static void AppendString(StringBuilder Builder, string Text, char Separator)
	{
	}

	[Token(Token = "0x6000A49")]
	[Address(RVA = "0x24A7FE8", Offset = "0x24A3FE8", VA = "0x24A7FE8")]
	private static void AppendTranslation(StringBuilder Builder, string Text, char Separator, string tags)
	{
	}

	[Token(Token = "0x6000A4A")]
	[Address(RVA = "0x24A8190", Offset = "0x24A4190", VA = "0x24A8190")]
	public UnityWebRequest Export_Google_CreateWWWcall([Optional][MetadataOffset(Offset = "0x5B7CED")] eSpreadsheetUpdateMode UpdateMode)
	{
		return null;
	}

	[Token(Token = "0x6000A4B")]
	[Address(RVA = "0x24A833C", Offset = "0x24A433C", VA = "0x24A833C")]
	private string Export_Google_CreateData()
	{
		return null;
	}

	[Token(Token = "0x6000A4C")]
	[Address(RVA = "0x24A8868", Offset = "0x24A4868", VA = "0x24A8868")]
	public string Import_CSV(string Category, string CSVstring, [Optional][MetadataOffset(Offset = "0x5B7CEE")] eSpreadsheetUpdateMode UpdateMode, char Separator = ',')
	{
		return null;
	}

	[Token(Token = "0x6000A4D")]
	[Address(RVA = "0x24A9580", Offset = "0x24A5580", VA = "0x24A9580")]
	public string Import_I2CSV(string Category, string I2CSVstring, [Optional][MetadataOffset(Offset = "0x5B7CF1")] eSpreadsheetUpdateMode UpdateMode)
	{
		return null;
	}

	[Token(Token = "0x6000A4E")]
	[Address(RVA = "0x24A89E0", Offset = "0x24A49E0", VA = "0x24A89E0")]
	public string Import_CSV(string Category, List<string[]> CSV, [Optional][MetadataOffset(Offset = "0x5B7CF2")] eSpreadsheetUpdateMode UpdateMode)
	{
		return null;
	}

	[Token(Token = "0x6000A4F")]
	[Address(RVA = "0x24A97A0", Offset = "0x24A57A0", VA = "0x24A97A0")]
	private bool ArrayContains(string MainText, params string[] texts)
	{
		return default;
	}

	[Token(Token = "0x6000A50")]
	[Address(RVA = "0x24A9B48", Offset = "0x24A5B48", VA = "0x24A9B48")]
	public static eTermType GetTermType(string type)
	{
		return default;
	}

	[Token(Token = "0x6000A51")]
	[Address(RVA = "0x24A9E7C", Offset = "0x24A5E7C", VA = "0x24A9E7C")]
	private void Import_Language_from_Cache(int langIndex, string langData, bool useFallback, bool onlyCurrentSpecialization)
	{
	}

	[Token(Token = "0x6000A52")]
	[Address(RVA = "0x24AA0A0", Offset = "0x24A60A0", VA = "0x24AA0A0")]
	public static void FreeUnusedLanguages()
	{
	}

	[Token(Token = "0x6000A53")]
	[Address(RVA = "0x24AA254", Offset = "0x24A6254", VA = "0x24AA254")]
	public void Import_Google_FromCache()
	{
	}

	[Token(Token = "0x6000A54")]
	[Address(RVA = "0x24AA6D8", Offset = "0x24A66D8", VA = "0x24AA6D8")]
	private bool IsNewerVersion(string currentVersion, string newVersion)
	{
		return default;
	}

	[Token(Token = "0x6000A55")]
	[Address(RVA = "0x24AADFC", Offset = "0x24A6DFC", VA = "0x24AADFC")]
	public void Import_Google(bool ForceUpdate, bool justCheck)
	{
	}

	[Token(Token = "0x6000A56")]
	[Address(RVA = "0x24AA4EC", Offset = "0x24A64EC", VA = "0x24AA4EC")]
	private string GetSourcePlayerPrefName()
	{
		return null;
	}

	[Token(Token = "0x6000A57")]
	[Address(RVA = "0x24AB104", Offset = "0x24A7104", VA = "0x24AB104")]
	[IteratorStateMachine(typeof(_003CImport_Google_Coroutine_003Ed__65))]
	private IEnumerator Import_Google_Coroutine(bool forceUpdate, bool JustCheck)
	{
		return null;
	}

	[Token(Token = "0x6000A58")]
	[Address(RVA = "0x24AB1BC", Offset = "0x24A71BC", VA = "0x24AB1BC")]
	private void ApplyDownloadedDataOnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	[Token(Token = "0x6000A59")]
	[Address(RVA = "0x24AB270", Offset = "0x24A7270", VA = "0x24AB270")]
	public void ApplyDownloadedDataFromGoogle()
	{
	}

	[Token(Token = "0x6000A5A")]
	[Address(RVA = "0x24AB420", Offset = "0x24A7420", VA = "0x24AB420")]
	public UnityWebRequest Import_Google_CreateWWWcall(bool ForceUpdate, bool justCheck)
	{
		return null;
	}

	[Token(Token = "0x6000A5B")]
	[Address(RVA = "0x24AB5B8", Offset = "0x24A75B8", VA = "0x24AB5B8")]
	public bool HasGoogleSpreadsheet()
	{
		return default;
	}

	[Token(Token = "0x6000A5C")]
	[Address(RVA = "0x24AA770", Offset = "0x24A6770", VA = "0x24AA770")]
	public string Import_Google_Result(string JsonString, eSpreadsheetUpdateMode UpdateMode, bool saveInPlayerPrefs = false)
	{
		return null;
	}

	[Token(Token = "0x6000A5D")]
	[Address(RVA = "0x24A5B8C", Offset = "0x24A1B8C", VA = "0x24A5B8C")]
	public int GetLanguageIndex(string language, bool AllowDiscartingRegion = true, bool SkipDisabled = true)
	{
		return default;
	}

	[Token(Token = "0x6000A5E")]
	[Address(RVA = "0x24AB844", Offset = "0x24A7844", VA = "0x24AB844")]
	public LanguageData GetLanguageData(string language, bool AllowDiscartingRegion = true)
	{
		return null;
	}

	[Token(Token = "0x6000A5F")]
	[Address(RVA = "0x24AB8E0", Offset = "0x24A78E0", VA = "0x24AB8E0")]
	public bool IsCurrentLanguage(int languageIndex)
	{
		return default;
	}

	[Token(Token = "0x6000A60")]
	[Address(RVA = "0x24A9844", Offset = "0x24A5844", VA = "0x24A9844")]
	public int GetLanguageIndexFromCode(string Code, bool exactMatch = true, bool ignoreDisabled = false)
	{
		return default;
	}

	[Token(Token = "0x6000A61")]
	[Address(RVA = "0x24AB65C", Offset = "0x24A765C", VA = "0x24AB65C")]
	public static int GetCommonWordInLanguageNames(string Language1, string Language2)
	{
		return default;
	}

	[Token(Token = "0x6000A62")]
	[Address(RVA = "0x24AB98C", Offset = "0x24A798C", VA = "0x24AB98C")]
	public static bool AreTheSameLanguage(string Language1, string Language2)
	{
		return default;
	}

	[Token(Token = "0x6000A63")]
	[Address(RVA = "0x24ABA20", Offset = "0x24A7A20", VA = "0x24ABA20")]
	public static string GetLanguageWithoutRegion(string Language)
	{
		return null;
	}

	[Token(Token = "0x6000A64")]
	[Address(RVA = "0x24ABAD8", Offset = "0x24A7AD8", VA = "0x24ABAD8")]
	public void AddLanguage(string LanguageName)
	{
	}

	[Token(Token = "0x6000A65")]
	[Address(RVA = "0x24ABB58", Offset = "0x24A7B58", VA = "0x24ABB58")]
	public void AddLanguage(string LanguageName, string LanguageCode)
	{
	}

	[Token(Token = "0x6000A66")]
	[Address(RVA = "0x24ABD30", Offset = "0x24A7D30", VA = "0x24ABD30")]
	public void RemoveLanguage(string LanguageName)
	{
	}

	[Token(Token = "0x6000A67")]
	[Address(RVA = "0x24ABFEC", Offset = "0x24A7FEC", VA = "0x24ABFEC")]
	public List<string> GetLanguages(bool skipDisabled = true)
	{
		return null;
	}

	[Token(Token = "0x6000A68")]
	[Address(RVA = "0x24AC164", Offset = "0x24A8164", VA = "0x24AC164")]
	public List<string> GetLanguagesCode(bool allowRegions = true, bool skipDisabled = true)
	{
		return null;
	}

	[Token(Token = "0x6000A69")]
	[Address(RVA = "0x24AC358", Offset = "0x24A8358", VA = "0x24AC358")]
	public bool IsLanguageEnabled(string Language)
	{
		return default;
	}

	[Token(Token = "0x6000A6A")]
	[Address(RVA = "0x24AC3EC", Offset = "0x24A83EC", VA = "0x24AC3EC")]
	public void EnableLanguage(string Language, bool bEnabled)
	{
	}

	[Token(Token = "0x6000A6B")]
	[Address(RVA = "0x24AC488", Offset = "0x24A8488", VA = "0x24AC488")]
	public bool AllowUnloadingLanguages()
	{
		return default;
	}

	[Token(Token = "0x6000A6C")]
	[Address(RVA = "0x24AC49C", Offset = "0x24A849C", VA = "0x24AC49C")]
	private string GetSavedLanguageFileName(int languageIndex)
	{
		return null;
	}

	[Token(Token = "0x6000A6D")]
	[Address(RVA = "0x24AC5EC", Offset = "0x24A85EC", VA = "0x24AC5EC")]
	public void LoadLanguage(int languageIndex, bool UnloadOtherLanguages, bool useFallback, bool onlyCurrentSpecialization, bool forceLoad)
	{
	}

	[Token(Token = "0x6000A6E")]
	[Address(RVA = "0x24AC974", Offset = "0x24A8974", VA = "0x24AC974")]
	public void LoadAllLanguages(bool forceLoad = false)
	{
	}

	[Token(Token = "0x6000A6F")]
	[Address(RVA = "0x24AC760", Offset = "0x24A8760", VA = "0x24AC760")]
	public void UnloadLanguage(int languageIndex)
	{
	}

	[Token(Token = "0x6000A70")]
	[Address(RVA = "0x24A9C8C", Offset = "0x24A5C8C", VA = "0x24A9C8C")]
	public void SaveLanguages(bool unloadAll, PersistentStorage.eFileType fileLocation = PersistentStorage.eFileType.Temporal)
	{
	}

	[Token(Token = "0x6000A71")]
	[Address(RVA = "0x24A9BE8", Offset = "0x24A5BE8", VA = "0x24A9BE8")]
	public bool HasUnloadedLanguages()
	{
		return default;
	}

	[Token(Token = "0x6000A72")]
	[Address(RVA = "0x24A85B8", Offset = "0x24A45B8", VA = "0x24A85B8")]
	public List<string> GetCategories([Optional][DefaultParameterValue(false)] bool OnlyMainCategory, [Optional] List<string> Categories)
	{
		return null;
	}

	[Token(Token = "0x6000A73")]
	[Address(RVA = "0x24ACAF0", Offset = "0x24A8AF0", VA = "0x24ACAF0")]
	public static string GetKeyFromFullTerm(string FullTerm, bool OnlyMainCategory = false)
	{
		return null;
	}

	[Token(Token = "0x6000A74")]
	[Address(RVA = "0x24AC9FC", Offset = "0x24A89FC", VA = "0x24AC9FC")]
	public static string GetCategoryFromFullTerm(string FullTerm, bool OnlyMainCategory = false)
	{
		return null;
	}

	[Token(Token = "0x6000A75")]
	[Address(RVA = "0x24ACBC8", Offset = "0x24A8BC8", VA = "0x24ACBC8")]
	public static void DeserializeFullTerm(string FullTerm, out string Key, out string Category, bool OnlyMainCategory = false)
	{
	}

	[Token(Token = "0x6000A76")]
	[Address(RVA = "0x24A51C4", Offset = "0x24A11C4", VA = "0x24A51C4")]
	public void UpdateDictionary(bool force = false)
	{
	}

	[Token(Token = "0x6000A77")]
	[Address(RVA = "0x24ACCE4", Offset = "0x24A8CE4", VA = "0x24ACCE4")]
	public string GetTranslation(string term, [Optional] string overrideLanguage, [Optional] string overrideSpecialization, bool skipDisabled = false, bool allowCategoryMistmatch = false)
	{
		return null;
	}

	[Token(Token = "0x6000A78")]
	[Address(RVA = "0x24ACD14", Offset = "0x24A8D14", VA = "0x24ACD14")]
	public bool TryGetTranslation(string term, out string Translation, [Optional] string overrideLanguage, [Optional] string overrideSpecialization, bool skipDisabled = false, bool allowCategoryMistmatch = false)
	{
		return default;
	}

	[Token(Token = "0x6000A79")]
	[Address(RVA = "0x24A669C", Offset = "0x24A269C", VA = "0x24A669C")]
	private bool TryGetFallbackTranslation(TermData termData, out string Translation, int langIndex, [Optional] string overrideSpecialization, bool skipDisabled = false)
	{
		return default;
	}

	[Token(Token = "0x6000A7A")]
	[Address(RVA = "0x24AD01C", Offset = "0x24A901C", VA = "0x24AD01C")]
	public TermData AddTerm(string term)
	{
		return null;
	}

	[Token(Token = "0x6000A7B")]
	[Address(RVA = "0x24A5D44", Offset = "0x24A1D44", VA = "0x24A5D44")]
	public TermData GetTermData(string term, bool allowCategoryMistmatch = false)
	{
		return null;
	}

	[Token(Token = "0x6000A7C")]
	[Address(RVA = "0x24AD260", Offset = "0x24A9260", VA = "0x24AD260")]
	public bool ContainsTerm(string term)
	{
		return default;
	}

	[Token(Token = "0x6000A7D")]
	[Address(RVA = "0x24AD284", Offset = "0x24A9284", VA = "0x24AD284")]
	public List<string> GetTermsList([Optional] string Category)
	{
		return null;
	}

	[Token(Token = "0x6000A7E")]
	[Address(RVA = "0x24AD02C", Offset = "0x24A902C", VA = "0x24AD02C")]
	public TermData AddTerm(string NewTerm, eTermType termType, bool SaveSource = true)
	{
		return null;
	}

	[Token(Token = "0x6000A7F")]
	[Address(RVA = "0x24AD4D4", Offset = "0x24A94D4", VA = "0x24AD4D4")]
	public void RemoveTerm(string term)
	{
	}

	[Token(Token = "0x6000A80")]
	[Address(RVA = "0x24A99C0", Offset = "0x24A59C0", VA = "0x24A99C0")]
	public static void ValidateFullTerm(ref string Term)
	{
	}

	[Token(Token = "0x6000A81")]
	[Address(RVA = "0x24A47D8", Offset = "0x24A07D8", VA = "0x24A47D8")]
	public LanguageSourceData()
	{
	}
}
