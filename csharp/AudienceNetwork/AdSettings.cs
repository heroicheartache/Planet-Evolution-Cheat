using Il2CppDummyDll;

namespace AudienceNetwork;

[Token(Token = "0x2000099")]
public static class AdSettings
{
	[Token(Token = "0x600061A")]
	[Address(RVA = "0x2440B94", Offset = "0x243CB94", VA = "0x2440B94")]
	public static void SetDataProcessingOptions(string[] dataProcessingOptions)
	{
	}

	[Token(Token = "0x600061B")]
	[Address(RVA = "0x2440CB4", Offset = "0x243CCB4", VA = "0x2440CB4")]
	public static void SetDataProcessingOptions(string[] dataProcessingOptions, int country, int state)
	{
	}
}
