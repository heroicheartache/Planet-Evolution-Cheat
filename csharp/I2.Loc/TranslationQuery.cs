using Il2CppDummyDll;

namespace I2.Loc;

[Token(Token = "0x200016B")]
public struct TranslationQuery
{
	[Token(Token = "0x4000859")]
	[FieldOffset(Offset = "0x0")]
	public string OrigText;

	[Token(Token = "0x400085A")]
	[FieldOffset(Offset = "0x8")]
	public string Text;

	[Token(Token = "0x400085B")]
	[FieldOffset(Offset = "0x10")]
	public string LanguageCode;

	[Token(Token = "0x400085C")]
	[FieldOffset(Offset = "0x18")]
	public string[] TargetLanguagesCode;

	[Token(Token = "0x400085D")]
	[FieldOffset(Offset = "0x20")]
	public string[] Results;

	[Token(Token = "0x400085E")]
	[FieldOffset(Offset = "0x28")]
	public string[] Tags;
}
