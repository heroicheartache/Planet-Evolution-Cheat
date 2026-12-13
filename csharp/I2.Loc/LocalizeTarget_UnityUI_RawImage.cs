using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace I2.Loc;

[Token(Token = "0x20001A4")]
public class LocalizeTarget_UnityUI_RawImage : LocalizeTarget<RawImage>
{
	[Token(Token = "0x6000BB1")]
	[Address(RVA = "0x21D2DC0", Offset = "0x21CEDC0", VA = "0x21D2DC0")]
	static LocalizeTarget_UnityUI_RawImage()
	{
	}

	[Token(Token = "0x6000BB2")]
	[Address(RVA = "0x21D2DC8", Offset = "0x21CEDC8", VA = "0x21D2DC8")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void AutoRegister()
	{
	}

	[Token(Token = "0x6000BB3")]
	[Address(RVA = "0x21D2EAC", Offset = "0x21CEEAC", VA = "0x21D2EAC", Slot = "10")]
	public override eTermType GetPrimaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000BB4")]
	[Address(RVA = "0x21D2EB8", Offset = "0x21CEEB8", VA = "0x21D2EB8", Slot = "11")]
	public override eTermType GetSecondaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000BB5")]
	[Address(RVA = "0x21D2EC4", Offset = "0x21CEEC4", VA = "0x21D2EC4", Slot = "7")]
	public override bool CanUseSecondaryTerm()
	{
		return default;
	}

	[Token(Token = "0x6000BB6")]
	[Address(RVA = "0x21D2ED0", Offset = "0x21CEED0", VA = "0x21D2ED0", Slot = "8")]
	public override bool AllowMainTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000BB7")]
	[Address(RVA = "0x21D2EDC", Offset = "0x21CEEDC", VA = "0x21D2EDC", Slot = "9")]
	public override bool AllowSecondTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000BB8")]
	[Address(RVA = "0x21D2EE8", Offset = "0x21CEEE8", VA = "0x21D2EE8", Slot = "5")]
	public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
	{
	}

	[Token(Token = "0x6000BB9")]
	[Address(RVA = "0x21D2FE0", Offset = "0x21CEFE0", VA = "0x21D2FE0", Slot = "6")]
	public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
	{
	}

	[Token(Token = "0x6000BBA")]
	[Address(RVA = "0x21D30DC", Offset = "0x21CF0DC", VA = "0x21D30DC")]
	public LocalizeTarget_UnityUI_RawImage()
	{
	}
}
