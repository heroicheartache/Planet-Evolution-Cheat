using Il2CppDummyDll;

namespace I2.Loc;

[Token(Token = "0x20001BB")]
internal class TashkeelLocation
{
	[Token(Token = "0x40009C0")]
	[FieldOffset(Offset = "0x10")]
	public char tashkeel;

	[Token(Token = "0x40009C1")]
	[FieldOffset(Offset = "0x14")]
	public int position;

	[Token(Token = "0x6000C08")]
	[Address(RVA = "0x21D8E58", Offset = "0x21D4E58", VA = "0x21D8E58")]
	public TashkeelLocation(char tashkeel, int position)
	{
	}
}
