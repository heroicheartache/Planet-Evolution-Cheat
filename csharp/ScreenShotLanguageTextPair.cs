using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x200006E")]
public class ScreenShotLanguageTextPair
{
	[Token(Token = "0x40002B2")]
	[FieldOffset(Offset = "0x10")]
	public string LanguageName;

	[Token(Token = "0x40002B3")]
	[FieldOffset(Offset = "0x18")]
	public string Text1;

	[Token(Token = "0x40002B4")]
	[FieldOffset(Offset = "0x20")]
	public string Text2;

	[Token(Token = "0x6000485")]
	[Address(RVA = "0x242D5AC", Offset = "0x24295AC", VA = "0x242D5AC")]
	public ScreenShotLanguageTextPair()
	{
	}
}
