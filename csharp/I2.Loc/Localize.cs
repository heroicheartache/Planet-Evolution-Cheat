using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace I2.Loc;

[Token(Token = "0x2000183")]
public class Localize : MonoBehaviour
{
	[Token(Token = "0x2000184")]
	public enum TermModification
	{
		[Token(Token = "0x40008FD")]
		DontModify,
		[Token(Token = "0x40008FE")]
		ToUpper,
		[Token(Token = "0x40008FF")]
		ToLower,
		[Token(Token = "0x4000900")]
		ToUpperFirst,
		[Token(Token = "0x4000901")]
		ToTitle
	}

	[Token(Token = "0x40008DC")]
	[FieldOffset(Offset = "0x20")]
	public string mTerm;

	[Token(Token = "0x40008DD")]
	[FieldOffset(Offset = "0x28")]
	public string mTermSecondary;

	[NonSerialized]
	[Token(Token = "0x40008DE")]
	[FieldOffset(Offset = "0x30")]
	public string FinalTerm;

	[NonSerialized]
	[Token(Token = "0x40008DF")]
	[FieldOffset(Offset = "0x38")]
	public string FinalSecondaryTerm;

	[Token(Token = "0x40008E0")]
	[FieldOffset(Offset = "0x40")]
	public TermModification PrimaryTermModifier;

	[Token(Token = "0x40008E1")]
	[FieldOffset(Offset = "0x44")]
	public TermModification SecondaryTermModifier;

	[Token(Token = "0x40008E2")]
	[FieldOffset(Offset = "0x48")]
	public string TermPrefix;

	[Token(Token = "0x40008E3")]
	[FieldOffset(Offset = "0x50")]
	public string TermSuffix;

	[Token(Token = "0x40008E4")]
	[FieldOffset(Offset = "0x58")]
	public bool LocalizeOnAwake;

	[Token(Token = "0x40008E5")]
	[FieldOffset(Offset = "0x60")]
	private string LastLocalizedLanguage;

	[Token(Token = "0x40008E6")]
	[FieldOffset(Offset = "0x68")]
	public bool IgnoreRTL;

	[Token(Token = "0x40008E7")]
	[FieldOffset(Offset = "0x6C")]
	public int MaxCharactersInRTL;

	[Token(Token = "0x40008E8")]
	[FieldOffset(Offset = "0x70")]
	public bool IgnoreNumbersInRTL;

	[Token(Token = "0x40008E9")]
	[FieldOffset(Offset = "0x71")]
	public bool CorrectAlignmentForRTL;

	[Token(Token = "0x40008EA")]
	[FieldOffset(Offset = "0x72")]
	public bool AddSpacesToJoinedLanguages;

	[Token(Token = "0x40008EB")]
	[FieldOffset(Offset = "0x73")]
	public bool AllowLocalizedParameters;

	[Token(Token = "0x40008EC")]
	[FieldOffset(Offset = "0x74")]
	public bool AllowParameters;

	[Token(Token = "0x40008ED")]
	[FieldOffset(Offset = "0x78")]
	public List<UnityEngine.Object> TranslatedObjects;

	[NonSerialized]
	[Token(Token = "0x40008EE")]
	[FieldOffset(Offset = "0x80")]
	public Dictionary<string, UnityEngine.Object> mAssetDictionary;

	[Token(Token = "0x40008EF")]
	[FieldOffset(Offset = "0x88")]
	public UnityEvent LocalizeEvent;

	[Token(Token = "0x40008F0")]
	[FieldOffset(Offset = "0x0")]
	public static string MainTranslation;

	[Token(Token = "0x40008F1")]
	[FieldOffset(Offset = "0x8")]
	public static string SecondaryTranslation;

	[Token(Token = "0x40008F2")]
	[FieldOffset(Offset = "0x10")]
	public static string CallBackTerm;

	[Token(Token = "0x40008F3")]
	[FieldOffset(Offset = "0x18")]
	public static string CallBackSecondaryTerm;

	[Token(Token = "0x40008F4")]
	[FieldOffset(Offset = "0x20")]
	public static Localize CurrentLocalizeComponent;

	[Token(Token = "0x40008F5")]
	[FieldOffset(Offset = "0x90")]
	public bool AlwaysForceLocalize;

	[Token(Token = "0x40008F6")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	public EventCallback LocalizeCallBack;

	[Token(Token = "0x40008F7")]
	[FieldOffset(Offset = "0xA0")]
	public bool mGUI_ShowReferences;

	[Token(Token = "0x40008F8")]
	[FieldOffset(Offset = "0xA1")]
	public bool mGUI_ShowTems;

	[Token(Token = "0x40008F9")]
	[FieldOffset(Offset = "0xA2")]
	public bool mGUI_ShowCallback;

	[Token(Token = "0x40008FA")]
	[FieldOffset(Offset = "0xA8")]
	public ILocalizeTarget mLocalizeTarget;

	[Token(Token = "0x40008FB")]
	[FieldOffset(Offset = "0xB0")]
	public string mLocalizeTargetName;

	[Token(Token = "0x1700008D")]
	public string Term
	{
		[Token(Token = "0x6000A9C")]
		[Address(RVA = "0x24AE9C4", Offset = "0x24AA9C4", VA = "0x24AE9C4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000A9D")]
		[Address(RVA = "0x24AE9D0", Offset = "0x24AA9D0", VA = "0x24AE9D0")]
		set
		{
		}
	}

	[Token(Token = "0x1700008E")]
	public string SecondaryTerm
	{
		[Token(Token = "0x6000A9E")]
		[Address(RVA = "0x24AEA1C", Offset = "0x24AAA1C", VA = "0x24AEA1C")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000A9F")]
		[Address(RVA = "0x24AEA28", Offset = "0x24AAA28", VA = "0x24AEA28")]
		set
		{
		}
	}

	[Token(Token = "0x6000AA0")]
	[Address(RVA = "0x24AEA88", Offset = "0x24AAA88", VA = "0x24AEA88")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000AA1")]
	[Address(RVA = "0x24AFB20", Offset = "0x24ABB20", VA = "0x24AFB20")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000AA2")]
	[Address(RVA = "0x24AFB2C", Offset = "0x24ABB2C", VA = "0x24AFB2C")]
	public bool HasCallback()
	{
		return default;
	}

	[Token(Token = "0x6000AA3")]
	[Address(RVA = "0x24AF288", Offset = "0x24AB288", VA = "0x24AF288")]
	public void OnLocalize(bool Force = false)
	{
	}

	[Token(Token = "0x6000AA4")]
	[Address(RVA = "0x24AEDFC", Offset = "0x24AADFC", VA = "0x24AEDFC")]
	public bool FindTarget()
	{
		return default;
	}

	[Token(Token = "0x6000AA5")]
	[Address(RVA = "0x24AFB7C", Offset = "0x24ABB7C", VA = "0x24AFB7C")]
	public void GetFinalTerms(out string primaryTerm, out string secondaryTerm)
	{
	}

	[Token(Token = "0x6000AA6")]
	[Address(RVA = "0x24B0290", Offset = "0x24AC290", VA = "0x24B0290")]
	public string GetMainTargetsText()
	{
		return null;
	}

	[Token(Token = "0x6000AA7")]
	[Address(RVA = "0x24B0360", Offset = "0x24AC360", VA = "0x24B0360")]
	public void SetFinalTerms(string Main, string Secondary, out string primaryTerm, out string secondaryTerm, bool RemoveNonASCII)
	{
	}

	[Token(Token = "0x6000AA8")]
	[Address(RVA = "0x24AE9D8", Offset = "0x24AA9D8", VA = "0x24AE9D8")]
	public void SetTerm(string primary)
	{
	}

	[Token(Token = "0x6000AA9")]
	[Address(RVA = "0x24AEA38", Offset = "0x24AAA38", VA = "0x24AEA38")]
	public void SetTerm(string primary, string secondary)
	{
	}

	[Token(Token = "0x6000AAA")]
	internal T GetSecondaryTranslatedObj<T>(ref string mainTranslation, ref string secondaryTranslation) where T : UnityEngine.Object
	{
		return null;
	}

	[Token(Token = "0x6000AAB")]
	[Address(RVA = "0x24AEAC8", Offset = "0x24AAAC8", VA = "0x24AEAC8")]
	public void UpdateAssetDictionary()
	{
	}

	[Token(Token = "0x6000AAC")]
	internal T GetObject<T>(string Translation) where T : UnityEngine.Object
	{
		return null;
	}

	[Token(Token = "0x6000AAD")]
	private T GetTranslatedObject<T>(string Translation) where T : UnityEngine.Object
	{
		return null;
	}

	[Token(Token = "0x6000AAE")]
	[Address(RVA = "0x24B03A4", Offset = "0x24AC3A4", VA = "0x24B03A4")]
	private void DeserializeTranslation(string translation, out string value, out string secondary)
	{
	}

	[Token(Token = "0x6000AAF")]
	public T FindTranslatedObject<T>(string value) where T : UnityEngine.Object
	{
		return null;
	}

	[Token(Token = "0x6000AB0")]
	[Address(RVA = "0x24B0478", Offset = "0x24AC478", VA = "0x24B0478")]
	public bool HasTranslatedObject(UnityEngine.Object Obj)
	{
		return default;
	}

	[Token(Token = "0x6000AB1")]
	[Address(RVA = "0x24B0508", Offset = "0x24AC508", VA = "0x24B0508")]
	public void AddTranslatedObject(UnityEngine.Object Obj)
	{
	}

	[Token(Token = "0x6000AB2")]
	[Address(RVA = "0x24B05F0", Offset = "0x24AC5F0", VA = "0x24B05F0")]
	public void SetGlobalLanguage(string Language)
	{
	}

	[Token(Token = "0x6000AB3")]
	[Address(RVA = "0x24B0728", Offset = "0x24AC728", VA = "0x24B0728")]
	public Localize()
	{
	}
}
