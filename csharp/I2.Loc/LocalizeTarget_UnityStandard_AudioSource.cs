using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x200019A")]
public class LocalizeTarget_UnityStandard_AudioSource : LocalizeTarget<AudioSource>
{
	[Token(Token = "0x6000B5A")]
	[Address(RVA = "0x21D0AC4", Offset = "0x21CCAC4", VA = "0x21D0AC4")]
	static LocalizeTarget_UnityStandard_AudioSource()
	{
	}

	[Token(Token = "0x6000B5B")]
	[Address(RVA = "0x21D0ACC", Offset = "0x21CCACC", VA = "0x21D0ACC")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void AutoRegister()
	{
	}

	[Token(Token = "0x6000B5C")]
	[Address(RVA = "0x21D0BB0", Offset = "0x21CCBB0", VA = "0x21D0BB0", Slot = "10")]
	public override eTermType GetPrimaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B5D")]
	[Address(RVA = "0x21D0BBC", Offset = "0x21CCBBC", VA = "0x21D0BBC", Slot = "11")]
	public override eTermType GetSecondaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B5E")]
	[Address(RVA = "0x21D0BC8", Offset = "0x21CCBC8", VA = "0x21D0BC8", Slot = "7")]
	public override bool CanUseSecondaryTerm()
	{
		return default;
	}

	[Token(Token = "0x6000B5F")]
	[Address(RVA = "0x21D0BD4", Offset = "0x21CCBD4", VA = "0x21D0BD4", Slot = "8")]
	public override bool AllowMainTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000B60")]
	[Address(RVA = "0x21D0BE0", Offset = "0x21CCBE0", VA = "0x21D0BE0", Slot = "9")]
	public override bool AllowSecondTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000B61")]
	[Address(RVA = "0x21D0BEC", Offset = "0x21CCBEC", VA = "0x21D0BEC", Slot = "5")]
	public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
	{
	}

	[Token(Token = "0x6000B62")]
	[Address(RVA = "0x21D0CB0", Offset = "0x21CCCB0", VA = "0x21D0CB0", Slot = "6")]
	public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
	{
	}

	[Token(Token = "0x6000B63")]
	[Address(RVA = "0x21D0E50", Offset = "0x21CCE50", VA = "0x21D0E50")]
	public LocalizeTarget_UnityStandard_AudioSource()
	{
	}
}
