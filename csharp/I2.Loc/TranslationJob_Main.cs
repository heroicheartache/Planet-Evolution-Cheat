using System.Collections.Generic;
using Il2CppDummyDll;

namespace I2.Loc;

[Token(Token = "0x2000170")]
public class TranslationJob_Main : TranslationJob
{
	[Token(Token = "0x4000869")]
	[FieldOffset(Offset = "0x18")]
	private TranslationJob_WEB mWeb;

	[Token(Token = "0x400086A")]
	[FieldOffset(Offset = "0x20")]
	private TranslationJob_POST mPost;

	[Token(Token = "0x400086B")]
	[FieldOffset(Offset = "0x28")]
	private TranslationJob_GET mGet;

	[Token(Token = "0x400086C")]
	[FieldOffset(Offset = "0x30")]
	private Dictionary<string, TranslationQuery> _requests;

	[Token(Token = "0x400086D")]
	[FieldOffset(Offset = "0x38")]
	private GoogleTranslation.fnOnTranslationReady _OnTranslationReady;

	[Token(Token = "0x400086E")]
	[FieldOffset(Offset = "0x40")]
	public string mErrorMessage;

	[Token(Token = "0x6000A09")]
	[Address(RVA = "0x249F74C", Offset = "0x249B74C", VA = "0x249F74C")]
	public TranslationJob_Main(Dictionary<string, TranslationQuery> requests, GoogleTranslation.fnOnTranslationReady OnTranslationReady)
	{
	}

	[Token(Token = "0x6000A0A")]
	[Address(RVA = "0x24A2BD4", Offset = "0x249EBD4", VA = "0x24A2BD4", Slot = "5")]
	public override eJobState GetState()
	{
		return default;
	}

	[Token(Token = "0x6000A0B")]
	[Address(RVA = "0x24A2D90", Offset = "0x249ED90", VA = "0x24A2D90", Slot = "6")]
	public override void Dispose()
	{
	}
}
