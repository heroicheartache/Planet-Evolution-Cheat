using System;
using Il2CppDummyDll;

namespace I2.Loc;

[Serializable]
[Token(Token = "0x20001B5")]
public struct LocalizedString
{
	[Token(Token = "0x4000963")]
	[FieldOffset(Offset = "0x0")]
	public string mTerm;

	[Token(Token = "0x4000964")]
	[FieldOffset(Offset = "0x8")]
	public bool mRTL_IgnoreArabicFix;

	[Token(Token = "0x4000965")]
	[FieldOffset(Offset = "0xC")]
	public int mRTL_MaxLineLength;

	[Token(Token = "0x4000966")]
	[FieldOffset(Offset = "0x10")]
	public bool mRTL_ConvertNumbers;

	[Token(Token = "0x4000967")]
	[FieldOffset(Offset = "0x11")]
	public bool m_DontLocalizeParameters;

	[Token(Token = "0x6000BFC")]
	[Address(RVA = "0x21D604C", Offset = "0x21D204C", VA = "0x21D604C")]
	public static implicit operator string(LocalizedString s)
	{
		return null;
	}

	[Token(Token = "0x6000BFD")]
	[Address(RVA = "0x21D6120", Offset = "0x21D2120", VA = "0x21D6120")]
	public static implicit operator LocalizedString(string term)
	{
		return default;
	}

	[Token(Token = "0x6000BFE")]
	[Address(RVA = "0x21D6130", Offset = "0x21D2130", VA = "0x21D6130")]
	public LocalizedString(LocalizedString str)
	{
	}

	[Token(Token = "0x6000BFF")]
	[Address(RVA = "0x21D6054", Offset = "0x21D2054", VA = "0x21D6054", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
