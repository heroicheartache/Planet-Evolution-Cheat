using System;
using Il2CppDummyDll;

namespace I2.Loc;

[Token(Token = "0x2000196")]
public abstract class LocalizeTargetDesc<T> : ILocalizeTargetDescriptor where T : ILocalizeTarget
{
	[Token(Token = "0x6000B3C")]
	public override ILocalizeTarget CreateTarget(Localize cmp)
	{
		return null;
	}

	[Token(Token = "0x6000B3D")]
	public override Type GetTargetType()
	{
		return null;
	}

	[Token(Token = "0x6000B3E")]
	protected LocalizeTargetDesc()
	{
	}
}
