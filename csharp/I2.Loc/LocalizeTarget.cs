using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x2000194")]
public abstract class LocalizeTarget<T> : ILocalizeTarget where T : Object
{
	[Token(Token = "0x400092A")]
	[FieldOffset(Offset = "0x0")]
	public T mTarget;

	[Token(Token = "0x6000B36")]
	public override bool IsValid(Localize cmp)
	{
		return default;
	}

	[Token(Token = "0x6000B37")]
	protected LocalizeTarget()
	{
	}
}
