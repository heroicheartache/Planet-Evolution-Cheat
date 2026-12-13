using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x20001A0")]
public class LocalizeTarget_UnityStandard_SpriteRenderer : LocalizeTarget<SpriteRenderer>
{
	[Token(Token = "0x6000B89")]
	[Address(RVA = "0x21D1D38", Offset = "0x21CDD38", VA = "0x21D1D38")]
	static LocalizeTarget_UnityStandard_SpriteRenderer()
	{
	}

	[Token(Token = "0x6000B8A")]
	[Address(RVA = "0x21D1D40", Offset = "0x21CDD40", VA = "0x21D1D40")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void AutoRegister()
	{
	}

	[Token(Token = "0x6000B8B")]
	[Address(RVA = "0x21D1E24", Offset = "0x21CDE24", VA = "0x21D1E24", Slot = "10")]
	public override eTermType GetPrimaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B8C")]
	[Address(RVA = "0x21D1E30", Offset = "0x21CDE30", VA = "0x21D1E30", Slot = "11")]
	public override eTermType GetSecondaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B8D")]
	[Address(RVA = "0x21D1E3C", Offset = "0x21CDE3C", VA = "0x21D1E3C", Slot = "7")]
	public override bool CanUseSecondaryTerm()
	{
		return default;
	}

	[Token(Token = "0x6000B8E")]
	[Address(RVA = "0x21D1E48", Offset = "0x21CDE48", VA = "0x21D1E48", Slot = "8")]
	public override bool AllowMainTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000B8F")]
	[Address(RVA = "0x21D1E54", Offset = "0x21CDE54", VA = "0x21D1E54", Slot = "9")]
	public override bool AllowSecondTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000B90")]
	[Address(RVA = "0x21D1E60", Offset = "0x21CDE60", VA = "0x21D1E60", Slot = "5")]
	public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
	{
	}

	[Token(Token = "0x6000B91")]
	[Address(RVA = "0x21D1F28", Offset = "0x21CDF28", VA = "0x21D1F28", Slot = "6")]
	public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
	{
	}

	[Token(Token = "0x6000B92")]
	[Address(RVA = "0x21D2030", Offset = "0x21CE030", VA = "0x21D2030")]
	public LocalizeTarget_UnityStandard_SpriteRenderer()
	{
	}
}
