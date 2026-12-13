using System;
using Il2CppDummyDll;

[Serializable]
[Token(Token = "0x200008A")]
internal class CustomRule
{
	[Token(Token = "0x4000313")]
	[FieldOffset(Offset = "0x10")]
	public string channel;

	[Token(Token = "0x4000314")]
	[FieldOffset(Offset = "0x18")]
	public string sub_channel;

	[Token(Token = "0x60005E6")]
	[Address(RVA = "0x243ED40", Offset = "0x243AD40", VA = "0x243ED40")]
	public CustomRule()
	{
	}
}
