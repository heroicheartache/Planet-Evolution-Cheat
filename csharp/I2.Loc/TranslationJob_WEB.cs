using System.Collections.Generic;
using Il2CppDummyDll;

namespace I2.Loc;

[Token(Token = "0x2000172")]
public class TranslationJob_WEB : TranslationJob_WWW
{
	[Token(Token = "0x4000871")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<string, TranslationQuery> _requests;

	[Token(Token = "0x4000872")]
	[FieldOffset(Offset = "0x28")]
	private GoogleTranslation.fnOnTranslationReady _OnTranslationReady;

	[Token(Token = "0x4000873")]
	[FieldOffset(Offset = "0x30")]
	public string mErrorMessage;

	[Token(Token = "0x4000874")]
	[FieldOffset(Offset = "0x38")]
	private string mCurrentBatch_ToLanguageCode;

	[Token(Token = "0x4000875")]
	[FieldOffset(Offset = "0x40")]
	private string mCurrentBatch_FromLanguageCode;

	[Token(Token = "0x4000876")]
	[FieldOffset(Offset = "0x48")]
	private List<string> mCurrentBatch_Text;

	[Token(Token = "0x4000877")]
	[FieldOffset(Offset = "0x50")]
	private List<KeyValuePair<string, string>> mQueries;

	[Token(Token = "0x6000A0F")]
	[Address(RVA = "0x24A2F64", Offset = "0x249EF64", VA = "0x24A2F64")]
	public TranslationJob_WEB(Dictionary<string, TranslationQuery> requests, GoogleTranslation.fnOnTranslationReady OnTranslationReady)
	{
	}

	[Token(Token = "0x6000A10")]
	[Address(RVA = "0x24A2FA4", Offset = "0x249EFA4", VA = "0x24A2FA4")]
	private void FindAllQueries()
	{
	}

	[Token(Token = "0x6000A11")]
	[Address(RVA = "0x24A336C", Offset = "0x249F36C", VA = "0x24A336C")]
	private void ExecuteNextBatch()
	{
	}

	[Token(Token = "0x6000A12")]
	[Address(RVA = "0x24A3730", Offset = "0x249F730", VA = "0x24A3730", Slot = "5")]
	public override eJobState GetState()
	{
		return default;
	}

	[Token(Token = "0x6000A13")]
	[Address(RVA = "0x24A37D8", Offset = "0x249F7D8", VA = "0x24A37D8")]
	public void ProcessResult(byte[] bytes, string errorMsg)
	{
	}

	[Token(Token = "0x6000A14")]
	[Address(RVA = "0x24A3920", Offset = "0x249F920", VA = "0x24A3920")]
	private string ParseTranslationResult(string html, string OriginalText)
	{
		return null;
	}
}
