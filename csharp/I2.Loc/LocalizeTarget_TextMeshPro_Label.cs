using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x2000198")]
public class LocalizeTarget_TextMeshPro_Label : LocalizeTarget<TextMeshPro>
{
	[Token(Token = "0x400092D")]
	[FieldOffset(Offset = "0x20")]
	private TextAlignmentOptions mAlignment_RTL;

	[Token(Token = "0x400092E")]
	[FieldOffset(Offset = "0x24")]
	private TextAlignmentOptions mAlignment_LTR;

	[Token(Token = "0x400092F")]
	[FieldOffset(Offset = "0x28")]
	private bool mAlignmentWasRTL;

	[Token(Token = "0x4000930")]
	[FieldOffset(Offset = "0x29")]
	private bool mInitializeAlignment;

	[Token(Token = "0x6000B42")]
	[Address(RVA = "0x21CF544", Offset = "0x21CB544", VA = "0x21CF544")]
	static LocalizeTarget_TextMeshPro_Label()
	{
	}

	[Token(Token = "0x6000B43")]
	[Address(RVA = "0x21CF54C", Offset = "0x21CB54C", VA = "0x21CF54C")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void AutoRegister()
	{
	}

	[Token(Token = "0x6000B44")]
	[Address(RVA = "0x21CF630", Offset = "0x21CB630", VA = "0x21CF630", Slot = "10")]
	public override eTermType GetPrimaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B45")]
	[Address(RVA = "0x21CF63C", Offset = "0x21CB63C", VA = "0x21CF63C", Slot = "11")]
	public override eTermType GetSecondaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B46")]
	[Address(RVA = "0x21CF648", Offset = "0x21CB648", VA = "0x21CF648", Slot = "7")]
	public override bool CanUseSecondaryTerm()
	{
		return default;
	}

	[Token(Token = "0x6000B47")]
	[Address(RVA = "0x21CF654", Offset = "0x21CB654", VA = "0x21CF654", Slot = "8")]
	public override bool AllowMainTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000B48")]
	[Address(RVA = "0x21CF660", Offset = "0x21CB660", VA = "0x21CF660", Slot = "9")]
	public override bool AllowSecondTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000B49")]
	[Address(RVA = "0x21CF66C", Offset = "0x21CB66C", VA = "0x21CF66C", Slot = "5")]
	public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
	{
	}

	[Token(Token = "0x6000B4A")]
	[Address(RVA = "0x21CF774", Offset = "0x21CB774", VA = "0x21CF774", Slot = "6")]
	public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
	{
	}

	[Token(Token = "0x6000B4B")]
	[Address(RVA = "0x21CFD04", Offset = "0x21CBD04", VA = "0x21CFD04")]
	internal static TMP_FontAsset GetTMPFontFromMaterial(Localize cmp, string matName)
	{
		return null;
	}

	[Token(Token = "0x6000B4C")]
	[Address(RVA = "0x21CFF90", Offset = "0x21CBF90", VA = "0x21CFF90")]
	internal static void InitAlignment_TMPro(bool isRTL, TextAlignmentOptions alignment, out TextAlignmentOptions alignLTR, out TextAlignmentOptions alignRTL)
	{
	}

	[Token(Token = "0x6000B4D")]
	[Address(RVA = "0x21CFC1C", Offset = "0x21CBC1C", VA = "0x21CFC1C")]
	internal static void SetFont(TMP_Text label, TMP_FontAsset newFont)
	{
	}

	[Token(Token = "0x6000B4E")]
	[Address(RVA = "0x21CFE88", Offset = "0x21CBE88", VA = "0x21CFE88")]
	internal static void SetMaterial(TMP_Text label, Material newMat)
	{
	}

	[Token(Token = "0x6000B4F")]
	[Address(RVA = "0x21D0310", Offset = "0x21CC310", VA = "0x21D0310")]
	public LocalizeTarget_TextMeshPro_Label()
	{
	}
}
