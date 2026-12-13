using Il2CppDummyDll;
using TMPro;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x2000199")]
public class LocalizeTarget_TextMeshPro_UGUI : LocalizeTarget<TextMeshProUGUI>
{
	[Token(Token = "0x4000931")]
	[FieldOffset(Offset = "0x20")]
	public TextAlignmentOptions mAlignment_RTL;

	[Token(Token = "0x4000932")]
	[FieldOffset(Offset = "0x24")]
	public TextAlignmentOptions mAlignment_LTR;

	[Token(Token = "0x4000933")]
	[FieldOffset(Offset = "0x28")]
	public bool mAlignmentWasRTL;

	[Token(Token = "0x4000934")]
	[FieldOffset(Offset = "0x29")]
	public bool mInitializeAlignment;

	[Token(Token = "0x6000B50")]
	[Address(RVA = "0x21D0374", Offset = "0x21CC374", VA = "0x21D0374")]
	static LocalizeTarget_TextMeshPro_UGUI()
	{
	}

	[Token(Token = "0x6000B51")]
	[Address(RVA = "0x21D037C", Offset = "0x21CC37C", VA = "0x21D037C")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void AutoRegister()
	{
	}

	[Token(Token = "0x6000B52")]
	[Address(RVA = "0x21D0460", Offset = "0x21CC460", VA = "0x21D0460", Slot = "10")]
	public override eTermType GetPrimaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B53")]
	[Address(RVA = "0x21D046C", Offset = "0x21CC46C", VA = "0x21D046C", Slot = "11")]
	public override eTermType GetSecondaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B54")]
	[Address(RVA = "0x21D0478", Offset = "0x21CC478", VA = "0x21D0478", Slot = "7")]
	public override bool CanUseSecondaryTerm()
	{
		return default;
	}

	[Token(Token = "0x6000B55")]
	[Address(RVA = "0x21D0484", Offset = "0x21CC484", VA = "0x21D0484", Slot = "8")]
	public override bool AllowMainTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000B56")]
	[Address(RVA = "0x21D0490", Offset = "0x21CC490", VA = "0x21D0490", Slot = "9")]
	public override bool AllowSecondTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000B57")]
	[Address(RVA = "0x21D049C", Offset = "0x21CC49C", VA = "0x21D049C", Slot = "5")]
	public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
	{
	}

	[Token(Token = "0x6000B58")]
	[Address(RVA = "0x21D05A4", Offset = "0x21CC5A4", VA = "0x21D05A4", Slot = "6")]
	public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
	{
	}

	[Token(Token = "0x6000B59")]
	[Address(RVA = "0x21D0A60", Offset = "0x21CCA60", VA = "0x21D0A60")]
	public LocalizeTarget_TextMeshPro_UGUI()
	{
	}
}
