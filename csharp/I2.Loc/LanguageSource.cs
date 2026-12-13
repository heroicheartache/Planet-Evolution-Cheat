using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x2000176")]
[ExecuteInEditMode]
public class LanguageSource : MonoBehaviour, ISerializationCallbackReceiver, ILanguageSource
{
	[Token(Token = "0x2000177")]
	public delegate void fnOnSourceUpdated(LanguageSourceData source, bool ReceivedNewData, string errorMsg);

	[Token(Token = "0x4000884")]
	[FieldOffset(Offset = "0x20")]
	public LanguageSourceData mSource;

	[Token(Token = "0x4000885")]
	[FieldOffset(Offset = "0x28")]
	public int version;

	[Token(Token = "0x4000886")]
	[FieldOffset(Offset = "0x2C")]
	public bool NeverDestroy;

	[Token(Token = "0x4000887")]
	[FieldOffset(Offset = "0x2D")]
	public bool UserAgreesToHaveItOnTheScene;

	[Token(Token = "0x4000888")]
	[FieldOffset(Offset = "0x2E")]
	public bool UserAgreesToHaveItInsideThePluginsFolder;

	[Token(Token = "0x4000889")]
	[FieldOffset(Offset = "0x2F")]
	public bool GoogleLiveSyncIsUptoDate;

	[Token(Token = "0x400088A")]
	[FieldOffset(Offset = "0x30")]
	public List<Object> Assets;

	[Token(Token = "0x400088B")]
	[FieldOffset(Offset = "0x38")]
	public string Google_WebServiceURL;

	[Token(Token = "0x400088C")]
	[FieldOffset(Offset = "0x40")]
	public string Google_SpreadsheetKey;

	[Token(Token = "0x400088D")]
	[FieldOffset(Offset = "0x48")]
	public string Google_SpreadsheetName;

	[Token(Token = "0x400088E")]
	[FieldOffset(Offset = "0x50")]
	public string Google_LastUpdatedVersion;

	[Token(Token = "0x400088F")]
	[FieldOffset(Offset = "0x58")]
	public LanguageSourceData.eGoogleUpdateFrequency GoogleUpdateFrequency;

	[Token(Token = "0x4000890")]
	[FieldOffset(Offset = "0x5C")]
	public float GoogleUpdateDelay;

	[Token(Token = "0x4000891")]
	[FieldOffset(Offset = "0x60")]
	[CompilerGenerated]
	private fnOnSourceUpdated m_Event_OnSourceUpdateFromGoogle;

	[Token(Token = "0x4000892")]
	[FieldOffset(Offset = "0x68")]
	public List<LanguageData> mLanguages;

	[Token(Token = "0x4000893")]
	[FieldOffset(Offset = "0x70")]
	public bool IgnoreDeviceLanguage;

	[Token(Token = "0x4000894")]
	[FieldOffset(Offset = "0x74")]
	public LanguageSourceData.eAllowUnloadLanguages _AllowUnloadingLanguages;

	[Token(Token = "0x4000895")]
	[FieldOffset(Offset = "0x78")]
	public List<TermData> mTerms;

	[Token(Token = "0x4000896")]
	[FieldOffset(Offset = "0x80")]
	public bool CaseInsensitiveTerms;

	[Token(Token = "0x4000897")]
	[FieldOffset(Offset = "0x84")]
	public LanguageSourceData.MissingTranslationAction OnMissingTranslation;

	[Token(Token = "0x4000898")]
	[FieldOffset(Offset = "0x88")]
	public string mTerm_AppName;

	[Token(Token = "0x17000087")]
	public LanguageSourceData SourceData
	{
		[Token(Token = "0x6000A21")]
		[Address(RVA = "0x24A4088", Offset = "0x24A0088", VA = "0x24A4088", Slot = "6")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000A22")]
		[Address(RVA = "0x24A4094", Offset = "0x24A0094", VA = "0x24A4094", Slot = "7")]
		set
		{
		}
	}

	[Token(Token = "0x14000009")]
	public event fnOnSourceUpdated Event_OnSourceUpdateFromGoogle
	{
		[Token(Token = "0x6000A23")]
		[Address(RVA = "0x24A40A0", Offset = "0x24A00A0", VA = "0x24A40A0")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000A24")]
		[Address(RVA = "0x24A4144", Offset = "0x24A0144", VA = "0x24A4144")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x6000A25")]
	[Address(RVA = "0x24A41E8", Offset = "0x24A01E8", VA = "0x24A41E8")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000A26")]
	[Address(RVA = "0x24A4284", Offset = "0x24A0284", VA = "0x24A4284")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000A27")]
	[Address(RVA = "0x24A4304", Offset = "0x24A0304", VA = "0x24A4304")]
	public string GetSourceName()
	{
		return null;
	}

	[Token(Token = "0x6000A28")]
	[Address(RVA = "0x24A4420", Offset = "0x24A0420", VA = "0x24A4420", Slot = "4")]
	public void OnBeforeSerialize()
	{
	}

	[Token(Token = "0x6000A29")]
	[Address(RVA = "0x24A4430", Offset = "0x24A0430", VA = "0x24A4430", Slot = "5")]
	public void OnAfterDeserialize()
	{
	}

	[Token(Token = "0x6000A2A")]
	[Address(RVA = "0x24A4AD4", Offset = "0x24A0AD4", VA = "0x24A4AD4")]
	public LanguageSource()
	{
	}
}
