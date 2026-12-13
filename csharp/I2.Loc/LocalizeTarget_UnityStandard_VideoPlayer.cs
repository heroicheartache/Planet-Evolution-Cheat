using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Video;

namespace I2.Loc;

[Token(Token = "0x20001A2")]
public class LocalizeTarget_UnityStandard_VideoPlayer : LocalizeTarget<VideoPlayer>
{
	[Token(Token = "0x6000B9D")]
	[Address(RVA = "0x21D25E0", Offset = "0x21CE5E0", VA = "0x21D25E0")]
	static LocalizeTarget_UnityStandard_VideoPlayer()
	{
	}

	[Token(Token = "0x6000B9E")]
	[Address(RVA = "0x21D25E8", Offset = "0x21CE5E8", VA = "0x21D25E8")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void AutoRegister()
	{
	}

	[Token(Token = "0x6000B9F")]
	[Address(RVA = "0x21D26CC", Offset = "0x21CE6CC", VA = "0x21D26CC", Slot = "10")]
	public override eTermType GetPrimaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000BA0")]
	[Address(RVA = "0x21D26D8", Offset = "0x21CE6D8", VA = "0x21D26D8", Slot = "11")]
	public override eTermType GetSecondaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000BA1")]
	[Address(RVA = "0x21D26E4", Offset = "0x21CE6E4", VA = "0x21D26E4", Slot = "7")]
	public override bool CanUseSecondaryTerm()
	{
		return default;
	}

	[Token(Token = "0x6000BA2")]
	[Address(RVA = "0x21D26F0", Offset = "0x21CE6F0", VA = "0x21D26F0", Slot = "8")]
	public override bool AllowMainTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000BA3")]
	[Address(RVA = "0x21D26FC", Offset = "0x21CE6FC", VA = "0x21D26FC", Slot = "9")]
	public override bool AllowSecondTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000BA4")]
	[Address(RVA = "0x21D2708", Offset = "0x21CE708", VA = "0x21D2708", Slot = "5")]
	public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
	{
	}

	[Token(Token = "0x6000BA5")]
	[Address(RVA = "0x21D27D0", Offset = "0x21CE7D0", VA = "0x21D27D0", Slot = "6")]
	public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
	{
	}

	[Token(Token = "0x6000BA6")]
	[Address(RVA = "0x21D28D8", Offset = "0x21CE8D8", VA = "0x21D28D8")]
	public LocalizeTarget_UnityStandard_VideoPlayer()
	{
	}
}
