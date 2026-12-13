using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace I2.Loc;

[Token(Token = "0x20001A3")]
public class LocalizeTarget_UnityUI_Image : LocalizeTarget<Image>
{
	[Token(Token = "0x6000BA7")]
	[Address(RVA = "0x21D2928", Offset = "0x21CE928", VA = "0x21D2928")]
	static LocalizeTarget_UnityUI_Image()
	{
	}

	[Token(Token = "0x6000BA8")]
	[Address(RVA = "0x21D2930", Offset = "0x21CE930", VA = "0x21D2930")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void AutoRegister()
	{
	}

	[Token(Token = "0x6000BA9")]
	[Address(RVA = "0x21D2A14", Offset = "0x21CEA14", VA = "0x21D2A14", Slot = "7")]
	public override bool CanUseSecondaryTerm()
	{
		return default;
	}

	[Token(Token = "0x6000BAA")]
	[Address(RVA = "0x21D2A20", Offset = "0x21CEA20", VA = "0x21D2A20", Slot = "8")]
	public override bool AllowMainTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000BAB")]
	[Address(RVA = "0x21D2A2C", Offset = "0x21CEA2C", VA = "0x21D2A2C", Slot = "9")]
	public override bool AllowSecondTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000BAC")]
	[Address(RVA = "0x21D2A38", Offset = "0x21CEA38", VA = "0x21D2A38", Slot = "10")]
	public override eTermType GetPrimaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000BAD")]
	[Address(RVA = "0x21D2AC0", Offset = "0x21CEAC0", VA = "0x21D2AC0", Slot = "11")]
	public override eTermType GetSecondaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000BAE")]
	[Address(RVA = "0x21D2ACC", Offset = "0x21CEACC", VA = "0x21D2ACC", Slot = "5")]
	public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
	{
	}

	[Token(Token = "0x6000BAF")]
	[Address(RVA = "0x21D2C74", Offset = "0x21CEC74", VA = "0x21D2C74", Slot = "6")]
	public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
	{
	}

	[Token(Token = "0x6000BB0")]
	[Address(RVA = "0x21D2D70", Offset = "0x21CED70", VA = "0x21D2D70")]
	public LocalizeTarget_UnityUI_Image()
	{
	}
}
