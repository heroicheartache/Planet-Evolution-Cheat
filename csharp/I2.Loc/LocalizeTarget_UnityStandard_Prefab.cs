using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x200019F")]
public class LocalizeTarget_UnityStandard_Prefab : LocalizeTarget<GameObject>
{
	[Token(Token = "0x6000B7D")]
	[Address(RVA = "0x21D17D4", Offset = "0x21CD7D4", VA = "0x21D17D4")]
	static LocalizeTarget_UnityStandard_Prefab()
	{
	}

	[Token(Token = "0x6000B7E")]
	[Address(RVA = "0x21D17DC", Offset = "0x21CD7DC", VA = "0x21D17DC")]
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void AutoRegister()
	{
	}

	[Token(Token = "0x6000B7F")]
	[Address(RVA = "0x21D18A0", Offset = "0x21CD8A0", VA = "0x21D18A0", Slot = "4")]
	public override bool IsValid(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B80")]
	[Address(RVA = "0x21D18AC", Offset = "0x21CD8AC", VA = "0x21D18AC", Slot = "10")]
	public override eTermType GetPrimaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B81")]
	[Address(RVA = "0x21D18B8", Offset = "0x21CD8B8", VA = "0x21D18B8", Slot = "11")]
	public override eTermType GetSecondaryTermType(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B82")]
	[Address(RVA = "0x21D18C4", Offset = "0x21CD8C4", VA = "0x21D18C4", Slot = "7")]
	public override bool CanUseSecondaryTerm()
	{
		return default;
	}

	[Token(Token = "0x6000B83")]
	[Address(RVA = "0x21D18D0", Offset = "0x21CD8D0", VA = "0x21D18D0", Slot = "8")]
	public override bool AllowMainTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000B84")]
	[Address(RVA = "0x21D18DC", Offset = "0x21CD8DC", VA = "0x21D18DC", Slot = "9")]
	public override bool AllowSecondTermToBeRTL()
	{
		return default;
	}

	[Token(Token = "0x6000B85")]
	[Address(RVA = "0x21D18E8", Offset = "0x21CD8E8", VA = "0x21D18E8", Slot = "5")]
	public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
	{
	}

	[Token(Token = "0x6000B86")]
	[Address(RVA = "0x21D1928", Offset = "0x21CD928", VA = "0x21D1928", Slot = "6")]
	public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
	{
	}

	[Token(Token = "0x6000B87")]
	[Address(RVA = "0x21D1B3C", Offset = "0x21CDB3C", VA = "0x21D1B3C")]
	private Transform InstantiateNewPrefab(Localize cmp, string mainTranslation)
	{
		return null;
	}

	[Token(Token = "0x6000B88")]
	[Address(RVA = "0x21D1CE8", Offset = "0x21CDCE8", VA = "0x21D1CE8")]
	public LocalizeTarget_UnityStandard_Prefab()
	{
	}
}
