using System;
using Il2CppDummyDll;

namespace I2.Loc;

[Token(Token = "0x200016C")]
public class TranslationJob : IDisposable
{
	[Token(Token = "0x200016D")]
	public enum eJobState
	{
		[Token(Token = "0x4000861")]
		Running,
		[Token(Token = "0x4000862")]
		Succeeded,
		[Token(Token = "0x4000863")]
		Failed
	}

	[Token(Token = "0x400085F")]
	[FieldOffset(Offset = "0x10")]
	public eJobState mJobState;

	[Token(Token = "0x6000A00")]
	[Address(RVA = "0x24A2648", Offset = "0x249E648", VA = "0x24A2648", Slot = "5")]
	public virtual eJobState GetState()
	{
		return default;
	}

	[Token(Token = "0x6000A01")]
	[Address(RVA = "0x24A2654", Offset = "0x249E654", VA = "0x24A2654", Slot = "6")]
	public virtual void Dispose()
	{
	}

	[Token(Token = "0x6000A02")]
	[Address(RVA = "0x24A265C", Offset = "0x249E65C", VA = "0x24A265C")]
	public TranslationJob()
	{
	}
}
