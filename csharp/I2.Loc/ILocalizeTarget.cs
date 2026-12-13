using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x2000193")]
public abstract class ILocalizeTarget : ScriptableObject
{
	[Token(Token = "0x6000B2D")]
	public abstract bool IsValid(Localize cmp);

	[Token(Token = "0x6000B2E")]
	public abstract void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm);

	[Token(Token = "0x6000B2F")]
	public abstract void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation);

	[Token(Token = "0x6000B30")]
	public abstract bool CanUseSecondaryTerm();

	[Token(Token = "0x6000B31")]
	public abstract bool AllowMainTermToBeRTL();

	[Token(Token = "0x6000B32")]
	public abstract bool AllowSecondTermToBeRTL();

	[Token(Token = "0x6000B33")]
	public abstract eTermType GetPrimaryTermType(Localize cmp);

	[Token(Token = "0x6000B34")]
	public abstract eTermType GetSecondaryTermType(Localize cmp);

	[Token(Token = "0x6000B35")]
	[Address(RVA = "0x21CF52C", Offset = "0x21CB52C", VA = "0x21CF52C")]
	protected ILocalizeTarget()
	{
	}
}
