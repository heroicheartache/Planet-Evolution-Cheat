using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x20001A1")]
public class LocalizeTarget_UnityStandard_TextMesh : LocalizeTarget<TextMesh>
{
	[Token(Token = "0x4000935")]
	[FieldOffset(Offset = "0x20")]
	private TextAlignment mAlignment_RTL;

	[Token(Token = "0x4000936")]
	[FieldOffset(Offset = "0x24")]
	private TextAlignment mAlignment_LTR;

	[Token(Token = "0x4000937")]
	[FieldOffset(Offset = "0x28")]
	private bool mAlignmentWasRTL;

	[Token(Token = "0x4000938")]
	[FieldOffset(Offset = "0x29")]
	private bool mInitializeAlignment;

	[Token(Token = "0x6000B93")]
	[Address(RVA = "0x21D2080", Offset = "0x21CE080", VA = "0x21D2080")]
	static LocalizeTarget_UnityStandard_TextMesh()
	{
	}

	[Token(Token = "0x6000B94")]
	[Address(RVA = "0x21D2088", Offset = "0x21CE088", VA = "0x21D2088")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void AutoRegister()
	{
	}

	[Token(Token = "0x6000B95")]
	[Address(RVA = "0x21D216C", Offset = "0x21CE16C", VA = "0x21D216C", Slot = "10")]
	public override eTermType GetPrimaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B96")]
	[Address(RVA = "0x21D2178", Offset = "0x21CE178", VA = "0x21D2178", Slot = "11")]
	public override eTermType GetSecondaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B97")]
	[Address(RVA = "0x21D2184", Offset = "0x21CE184", VA = "0x21D2184", Slot = "7")]
	public override bool CanUseSecondaryTerm()
	{
		return default;
	}

	[Token(Token = "0x6000B98")]
	[Address(RVA = "0x21D2190", Offset = "0x21CE190", VA = "0x21D2190", Slot = "8")]
	public override bool AllowMainTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000B99")]
	[Address(RVA = "0x21D219C", Offset = "0x21CE19C", VA = "0x21D219C", Slot = "9")]
	public override bool AllowSecondTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000B9A")]
	[Address(RVA = "0x21D21A8", Offset = "0x21CE1A8", VA = "0x21D21A8", Slot = "5")]
	public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
	{
	}

	[Token(Token = "0x6000B9B")]
	[Address(RVA = "0x21D22CC", Offset = "0x21CE2CC", VA = "0x21D22CC", Slot = "6")]
	public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
	{
	}

	[Token(Token = "0x6000B9C")]
	[Address(RVA = "0x21D2580", Offset = "0x21CE580", VA = "0x21D2580")]
	public LocalizeTarget_UnityStandard_TextMesh()
	{
	}
}
