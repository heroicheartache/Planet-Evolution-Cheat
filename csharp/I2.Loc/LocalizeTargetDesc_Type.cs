using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x2000197")]
public class LocalizeTargetDesc_Type<T, G> : LocalizeTargetDesc<G> where T : Object where G : LocalizeTarget<T>
{
	[Token(Token = "0x6000B3F")]
	public override bool CanLocalize(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B40")]
	public override ILocalizeTarget CreateTarget(Localize cmp)
	{
		return null;
	}

	[Token(Token = "0x6000B41")]
	public LocalizeTargetDesc_Type()
	{
	}
}
