using System.Collections.Generic;
using Il2CppDummyDll;

namespace I2.Loc;

[Token(Token = "0x200016F")]
public class TranslationJob_GET : TranslationJob_WWW
{
	[Token(Token = "0x4000865")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<string, TranslationQuery> _requests;

	[Token(Token = "0x4000866")]
	[FieldOffset(Offset = "0x28")]
	private GoogleTranslation.fnOnTranslationReady _OnTranslationReady;

	[Token(Token = "0x4000867")]
	[FieldOffset(Offset = "0x30")]
	private List<string> mQueries;

	[Token(Token = "0x4000868")]
	[FieldOffset(Offset = "0x38")]
	public string mErrorMessage;

	[Token(Token = "0x6000A05")]
	[Address(RVA = "0x24A26A0", Offset = "0x249E6A0", VA = "0x24A26A0")]
	public TranslationJob_GET(Dictionary<string, TranslationQuery> requests, GoogleTranslation.fnOnTranslationReady OnTranslationReady)
	{
	}

	[Token(Token = "0x6000A06")]
	[Address(RVA = "0x24A2738", Offset = "0x249E738", VA = "0x24A2738")]
	private void ExecuteNextQuery()
	{
	}

	[Token(Token = "0x6000A07")]
	[Address(RVA = "0x24A2888", Offset = "0x249E888", VA = "0x24A2888", Slot = "5")]
	public override eJobState GetState()
	{
		return default;
	}

	[Token(Token = "0x6000A08")]
	[Address(RVA = "0x24A2930", Offset = "0x249E930", VA = "0x24A2930")]
	public void ProcessResult(byte[] bytes, string errorMsg)
	{
	}
}
