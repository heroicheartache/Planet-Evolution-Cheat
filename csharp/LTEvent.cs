using Il2CppDummyDll;

[Token(Token = "0x2000065")]
public class LTEvent
{
	[Token(Token = "0x4000289")]
	[FieldOffset(Offset = "0x10")]
	public int id;

	[Token(Token = "0x400028A")]
	[FieldOffset(Offset = "0x18")]
	public object data;

	[Token(Token = "0x6000407")]
	[Address(RVA = "0x24283D8", Offset = "0x24243D8", VA = "0x24283D8")]
	public LTEvent(int id, object data)
	{
	}
}
