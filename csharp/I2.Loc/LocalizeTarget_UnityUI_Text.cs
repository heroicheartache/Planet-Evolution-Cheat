using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace I2.Loc;

[Token(Token = "0x20001A5")]
public class LocalizeTarget_UnityUI_Text : LocalizeTarget<Text>
{
	[Token(Token = "0x4000939")]
	[FieldOffset(Offset = "0x20")]
	private TextAnchor mAlignment_RTL;

	[Token(Token = "0x400093A")]
	[FieldOffset(Offset = "0x24")]
	private TextAnchor mAlignment_LTR;

	[Token(Token = "0x400093B")]
	[FieldOffset(Offset = "0x28")]
	private bool mAlignmentWasRTL;

	[Token(Token = "0x400093C")]
	[FieldOffset(Offset = "0x29")]
	private bool mInitializeAlignment;

	[Token(Token = "0x6000BBB")]
	[Address(RVA = "0x21D312C", Offset = "0x21CF12C", VA = "0x21D312C")]
	static LocalizeTarget_UnityUI_Text()
	{
	}

	[Token(Token = "0x6000BBC")]
	[Address(RVA = "0x21D3134", Offset = "0x21CF134", VA = "0x21D3134")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void AutoRegister()
	{
	}

	[Token(Token = "0x6000BBD")]
	[Address(RVA = "0x21D3218", Offset = "0x21CF218", VA = "0x21D3218", Slot = "10")]
	public override eTermType GetPrimaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000BBE")]
	[Address(RVA = "0x21D3224", Offset = "0x21CF224", VA = "0x21D3224", Slot = "11")]
	public override eTermType GetSecondaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000BBF")]
	[Address(RVA = "0x21D3230", Offset = "0x21CF230", VA = "0x21D3230", Slot = "7")]
	public override bool CanUseSecondaryTerm()
	{
		return default;
	}

	[Token(Token = "0x6000BC0")]
	[Address(RVA = "0x21D323C", Offset = "0x21CF23C", VA = "0x21D323C", Slot = "8")]
	public override bool AllowMainTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000BC1")]
	[Address(RVA = "0x21D3248", Offset = "0x21CF248", VA = "0x21D3248", Slot = "9")]
	public override bool AllowSecondTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000BC2")]
	[Address(RVA = "0x21D3254", Offset = "0x21CF254", VA = "0x21D3254", Slot = "5")]
	public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
	{
	}

	[Token(Token = "0x6000BC3")]
	[Address(RVA = "0x21D336C", Offset = "0x21CF36C", VA = "0x21D336C", Slot = "6")]
	public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
	{
	}

	[Token(Token = "0x6000BC4")]
	[Address(RVA = "0x21D361C", Offset = "0x21CF61C", VA = "0x21D361C")]
	private void InitAlignment(bool isRTL, TextAnchor alignment, out TextAnchor alignLTR, out TextAnchor alignRTL)
	{
	}

	[Token(Token = "0x6000BC5")]
	[Address(RVA = "0x21D36F8", Offset = "0x21CF6F8", VA = "0x21D36F8")]
	public LocalizeTarget_UnityUI_Text()
	{
	}
}
