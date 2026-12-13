using System;
using Il2CppDummyDll;

namespace I2.Loc;

[Token(Token = "0x2000195")]
public abstract class ILocalizeTargetDescriptor
{
	[Token(Token = "0x400092B")]
	[FieldOffset(Offset = "0x10")]
	public string Name;

	[Token(Token = "0x400092C")]
	[FieldOffset(Offset = "0x18")]
	public int Priority;

	[Token(Token = "0x6000B38")]
	public abstract bool CanLocalize(Localize cmp);

	[Token(Token = "0x6000B39")]
	public abstract ILocalizeTarget CreateTarget(Localize cmp);

	[Token(Token = "0x6000B3A")]
	public abstract Type GetTargetType();

	[Token(Token = "0x6000B3B")]
	[Address(RVA = "0x21CF538", Offset = "0x21CB538", VA = "0x21CF538")]
	protected ILocalizeTargetDescriptor()
	{
	}
}
