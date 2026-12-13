using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x200019C")]
public class LocalizeTarget_UnityStandard_Child : LocalizeTarget<GameObject>
{
	[Token(Token = "0x6000B66")]
	[Address(RVA = "0x21D0F2C", Offset = "0x21CCF2C", VA = "0x21D0F2C")]
	static LocalizeTarget_UnityStandard_Child()
	{
	}

	[Token(Token = "0x6000B67")]
	[Address(RVA = "0x21D0F34", Offset = "0x21CCF34", VA = "0x21D0F34")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void AutoRegister()
	{
	}

	[Token(Token = "0x6000B68")]
	[Address(RVA = "0x21D0FF8", Offset = "0x21CCFF8", VA = "0x21D0FF8", Slot = "4")]
	public override bool IsValid(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B69")]
	[Address(RVA = "0x21D1034", Offset = "0x21CD034", VA = "0x21D1034", Slot = "10")]
	public override eTermType GetPrimaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B6A")]
	[Address(RVA = "0x21D1040", Offset = "0x21CD040", VA = "0x21D1040", Slot = "11")]
	public override eTermType GetSecondaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B6B")]
	[Address(RVA = "0x21D104C", Offset = "0x21CD04C", VA = "0x21D104C", Slot = "7")]
	public override bool CanUseSecondaryTerm()
	{
		return default;
	}

	[Token(Token = "0x6000B6C")]
	[Address(RVA = "0x21D1058", Offset = "0x21CD058", VA = "0x21D1058", Slot = "8")]
	public override bool AllowMainTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000B6D")]
	[Address(RVA = "0x21D1064", Offset = "0x21CD064", VA = "0x21D1064", Slot = "9")]
	public override bool AllowSecondTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000B6E")]
	[Address(RVA = "0x21D1070", Offset = "0x21CD070", VA = "0x21D1070", Slot = "5")]
	public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
	{
	}

	[Token(Token = "0x6000B6F")]
	[Address(RVA = "0x21D10B0", Offset = "0x21CD0B0", VA = "0x21D10B0", Slot = "6")]
	public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
	{
	}

	[Token(Token = "0x6000B70")]
	[Address(RVA = "0x21D11F8", Offset = "0x21CD1F8", VA = "0x21D11F8")]
	public LocalizeTarget_UnityStandard_Child()
	{
	}
}
