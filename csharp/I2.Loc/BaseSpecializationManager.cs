using System.Collections.Generic;
using Il2CppDummyDll;

namespace I2.Loc;

[Token(Token = "0x2000160")]
public class BaseSpecializationManager
{
	[Token(Token = "0x4000840")]
	[FieldOffset(Offset = "0x10")]
	public string[] mSpecializations;

	[Token(Token = "0x4000841")]
	[FieldOffset(Offset = "0x18")]
	public Dictionary<string, string> mSpecializationsFallbacks;

	[Token(Token = "0x60009B5")]
	[Address(RVA = "0x249599C", Offset = "0x249199C", VA = "0x249599C", Slot = "4")]
	public virtual void InitializeSpecializations()
	{
	}

	[Token(Token = "0x60009B6")]
	[Address(RVA = "0x2495D54", Offset = "0x2491D54", VA = "0x2495D54", Slot = "5")]
	public virtual string GetCurrentSpecialization()
	{
		return null;
	}

	[Token(Token = "0x60009B7")]
	[Address(RVA = "0x2495DC8", Offset = "0x2491DC8", VA = "0x2495DC8")]
	private bool IsTouchInputSupported()
	{
		return default;
	}

	[Token(Token = "0x60009B8")]
	[Address(RVA = "0x2495DD4", Offset = "0x2491DD4", VA = "0x2495DD4", Slot = "6")]
	public virtual string GetFallbackSpecialization(string specialization)
	{
		return null;
	}

	[Token(Token = "0x60009B9")]
	[Address(RVA = "0x2495E98", Offset = "0x2491E98", VA = "0x2495E98")]
	public BaseSpecializationManager()
	{
	}
}
