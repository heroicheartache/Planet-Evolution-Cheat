using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x2000159")]
public class RealTimeTranslation : MonoBehaviour
{
	[Token(Token = "0x4000837")]
	[FieldOffset(Offset = "0x20")]
	private string OriginalText;

	[Token(Token = "0x4000838")]
	[FieldOffset(Offset = "0x28")]
	private string TranslatedText;

	[Token(Token = "0x4000839")]
	[FieldOffset(Offset = "0x30")]
	private bool IsTranslating;

	[Token(Token = "0x600098D")]
	[Address(RVA = "0x249314C", Offset = "0x248F14C", VA = "0x249314C")]
	public void OnGUI()
	{
	}

	[Token(Token = "0x600098E")]
	[Address(RVA = "0x2493670", Offset = "0x248F670", VA = "0x2493670")]
	public void StartTranslating(string fromCode, string toCode)
	{
	}

	[Token(Token = "0x600098F")]
	[Address(RVA = "0x2493918", Offset = "0x248F918", VA = "0x2493918")]
	private void OnTranslationReady(string Translation, string errorMsg)
	{
	}

	[Token(Token = "0x6000990")]
	[Address(RVA = "0x24939A8", Offset = "0x248F9A8", VA = "0x24939A8")]
	public void ExampleMultiTranslations_Blocking()
	{
	}

	[Token(Token = "0x6000991")]
	[Address(RVA = "0x2493744", Offset = "0x248F744", VA = "0x2493744")]
	public void ExampleMultiTranslations_Async()
	{
	}

	[Token(Token = "0x6000992")]
	[Address(RVA = "0x2493C78", Offset = "0x248FC78", VA = "0x2493C78")]
	private void OnMultitranslationReady(Dictionary<string, TranslationQuery> dict, string errorMsg)
	{
	}

	[Token(Token = "0x6000993")]
	[Address(RVA = "0x2493ECC", Offset = "0x248FECC", VA = "0x2493ECC")]
	public bool IsWaitingForTranslation()
	{
		return default;
	}

	[Token(Token = "0x6000994")]
	[Address(RVA = "0x2493ED8", Offset = "0x248FED8", VA = "0x2493ED8")]
	public string GetTranslatedText()
	{
		return null;
	}

	[Token(Token = "0x6000995")]
	[Address(RVA = "0x2493EE4", Offset = "0x248FEE4", VA = "0x2493EE4")]
	public void SetOriginalText(string text)
	{
	}

	[Token(Token = "0x6000996")]
	[Address(RVA = "0x2493EF0", Offset = "0x248FEF0", VA = "0x2493EF0")]
	public RealTimeTranslation()
	{
	}
}
