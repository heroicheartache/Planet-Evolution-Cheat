using System.Collections.Generic;
using Il2CppDummyDll;

namespace I2.Loc;

[Token(Token = "0x2000171")]
public class TranslationJob_POST : TranslationJob_WWW
{
	[Token(Token = "0x400086F")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<string, TranslationQuery> _requests;

	[Token(Token = "0x4000870")]
	[FieldOffset(Offset = "0x28")]
	private GoogleTranslation.fnOnTranslationReady _OnTranslationReady;

	[Token(Token = "0x6000A0C")]
	[Address(RVA = "0x24A2A3C", Offset = "0x249EA3C", VA = "0x24A2A3C")]
	public TranslationJob_POST(Dictionary<string, TranslationQuery> requests, GoogleTranslation.fnOnTranslationReady OnTranslationReady)
	{
	}

	[Token(Token = "0x6000A0D")]
	[Address(RVA = "0x24A2DE0", Offset = "0x249EDE0", VA = "0x24A2DE0", Slot = "5")]
	public override eJobState GetState()
	{
		return default;
	}

	[Token(Token = "0x6000A0E")]
	[Address(RVA = "0x24A2E74", Offset = "0x249EE74", VA = "0x24A2E74")]
	public void ProcessResult(byte[] bytes, string errorMsg)
	{
	}
}
