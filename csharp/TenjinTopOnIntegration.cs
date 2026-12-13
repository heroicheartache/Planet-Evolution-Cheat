using System;
using Il2CppDummyDll;

[Token(Token = "0x200008F")]
public class TenjinTopOnIntegration
{
	[Token(Token = "0x4000346")]
	[FieldOffset(Offset = "0x0")]
	private static bool _subscribed;

	[Token(Token = "0x60005F4")]
	[Address(RVA = "0x243F190", Offset = "0x243B190", VA = "0x243F190")]
	public TenjinTopOnIntegration()
	{
	}

	[Token(Token = "0x60005F5")]
	[Address(RVA = "0x243F19C", Offset = "0x243B19C", VA = "0x243F19C")]
	public static void ListenForImpressions(Action<string> callback)
	{
	}
}
