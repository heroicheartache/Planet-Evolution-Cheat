using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace I2.Loc;

[Token(Token = "0x2000161")]
public class SpecializationManager : BaseSpecializationManager
{
	[Token(Token = "0x4000842")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static SpecializationManager Singleton;

	[Token(Token = "0x60009BA")]
	[Address(RVA = "0x2495EA4", Offset = "0x2491EA4", VA = "0x2495EA4")]
	private SpecializationManager()
	{
	}

	[Token(Token = "0x60009BB")]
	[Address(RVA = "0x2495ED0", Offset = "0x2491ED0", VA = "0x2495ED0")]
	public static string GetSpecializedText(string text, [Optional] string specialization)
	{
		return null;
	}

	[Token(Token = "0x60009BC")]
	[Address(RVA = "0x2496118", Offset = "0x2492118", VA = "0x2496118")]
	public static string SetSpecializedText(string text, string newText, string specialization)
	{
		return null;
	}

	[Token(Token = "0x60009BD")]
	[Address(RVA = "0x2496534", Offset = "0x2492534", VA = "0x2496534")]
	public static string SetSpecializedText(Dictionary<string, string> specializations)
	{
		return null;
	}

	[Token(Token = "0x60009BE")]
	[Address(RVA = "0x2496274", Offset = "0x2492274", VA = "0x2496274")]
	public static Dictionary<string, string> GetSpecializations(string text, [Optional] Dictionary<string, string> buffer)
	{
		return null;
	}

	[Token(Token = "0x60009BF")]
	[Address(RVA = "0x2496834", Offset = "0x2492834", VA = "0x2496834")]
	public static void AppendSpecializations(string text, [Optional] List<string> list)
	{
	}
}
