using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x200019D")]
public class LocalizeTarget_UnityStandard_MeshRenderer : LocalizeTarget<MeshRenderer>
{
	[Token(Token = "0x6000B71")]
	[Address(RVA = "0x21D1248", Offset = "0x21CD248", VA = "0x21D1248")]
	static LocalizeTarget_UnityStandard_MeshRenderer()
	{
	}

	[Token(Token = "0x6000B72")]
	[Address(RVA = "0x21D1250", Offset = "0x21CD250", VA = "0x21D1250")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void AutoRegister()
	{
	}

	[Token(Token = "0x6000B73")]
	[Address(RVA = "0x21D1334", Offset = "0x21CD334", VA = "0x21D1334", Slot = "10")]
	public override eTermType GetPrimaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B74")]
	[Address(RVA = "0x21D1340", Offset = "0x21CD340", VA = "0x21D1340", Slot = "11")]
	public override eTermType GetSecondaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B75")]
	[Address(RVA = "0x21D134C", Offset = "0x21CD34C", VA = "0x21D134C", Slot = "7")]
	public override bool CanUseSecondaryTerm()
	{
		return default;
	}

	[Token(Token = "0x6000B76")]
	[Address(RVA = "0x21D1358", Offset = "0x21CD358", VA = "0x21D1358", Slot = "8")]
	public override bool AllowMainTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000B77")]
	[Address(RVA = "0x21D1364", Offset = "0x21CD364", VA = "0x21D1364", Slot = "9")]
	public override bool AllowSecondTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000B78")]
	[Address(RVA = "0x21D1370", Offset = "0x21CD370", VA = "0x21D1370", Slot = "5")]
	public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
	{
	}

	[Token(Token = "0x6000B79")]
	[Address(RVA = "0x21D1554", Offset = "0x21CD554", VA = "0x21D1554", Slot = "6")]
	public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
	{
	}

	[Token(Token = "0x6000B7A")]
	[Address(RVA = "0x21D1728", Offset = "0x21CD728", VA = "0x21D1728")]
	public LocalizeTarget_UnityStandard_MeshRenderer()
	{
	}
}
