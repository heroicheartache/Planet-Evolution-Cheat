using System;
using Il2CppDummyDll;

namespace I2.Loc;

[Serializable]
[Token(Token = "0x2000175")]
public class LanguageData
{
	[Token(Token = "0x4000880")]
	[FieldOffset(Offset = "0x10")]
	public string Name;

	[Token(Token = "0x4000881")]
	[FieldOffset(Offset = "0x18")]
	public string Code;

	[Token(Token = "0x4000882")]
	[FieldOffset(Offset = "0x20")]
	public byte Flags;

	[NonSerialized]
	[Token(Token = "0x4000883")]
	[FieldOffset(Offset = "0x21")]
	public bool Compressed;

	[Token(Token = "0x6000A1A")]
	[Address(RVA = "0x24A3FDC", Offset = "0x249FFDC", VA = "0x24A3FDC")]
	public bool IsEnabled()
	{
		return default;
	}

	[Token(Token = "0x6000A1B")]
	[Address(RVA = "0x24A3FF0", Offset = "0x249FFF0", VA = "0x24A3FF0")]
	public void SetEnabled(bool bEnabled)
	{
	}

	[Token(Token = "0x6000A1C")]
	[Address(RVA = "0x24A400C", Offset = "0x24A000C", VA = "0x24A400C")]
	public bool IsLoaded()
	{
		return default;
	}

	[Token(Token = "0x6000A1D")]
	[Address(RVA = "0x24A4020", Offset = "0x24A0020", VA = "0x24A4020")]
	public bool CanBeUnloaded()
	{
		return default;
	}

	[Token(Token = "0x6000A1E")]
	[Address(RVA = "0x24A4034", Offset = "0x24A0034", VA = "0x24A4034")]
	public void SetLoaded(bool loaded)
	{
	}

	[Token(Token = "0x6000A1F")]
	[Address(RVA = "0x24A4058", Offset = "0x24A0058", VA = "0x24A4058")]
	public void SetCanBeUnLoaded(bool allowUnloading)
	{
	}

	[Token(Token = "0x6000A20")]
	[Address(RVA = "0x24A407C", Offset = "0x24A007C", VA = "0x24A407C")]
	public LanguageData()
	{
	}
}
