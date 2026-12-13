using Il2CppDummyDll;
using UnityEngine.Networking;

namespace I2.Loc;

[Token(Token = "0x200016E")]
public class TranslationJob_WWW : TranslationJob
{
	[Token(Token = "0x4000864")]
	[FieldOffset(Offset = "0x18")]
	public UnityWebRequest www;

	[Token(Token = "0x6000A03")]
	[Address(RVA = "0x24A2668", Offset = "0x249E668", VA = "0x24A2668", Slot = "6")]
	public override void Dispose()
	{
	}

	[Token(Token = "0x6000A04")]
	[Address(RVA = "0x24A2694", Offset = "0x249E694", VA = "0x24A2694")]
	public TranslationJob_WWW()
	{
	}
}
