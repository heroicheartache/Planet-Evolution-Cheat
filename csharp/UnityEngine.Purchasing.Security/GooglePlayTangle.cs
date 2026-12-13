using Il2CppDummyDll;

namespace UnityEngine.Purchasing.Security;

[Token(Token = "0x2000223")]
public class GooglePlayTangle
{
	[Token(Token = "0x4000BFD")]
	[FieldOffset(Offset = "0x0")]
	private static byte[] data;

	[Token(Token = "0x4000BFE")]
	[FieldOffset(Offset = "0x8")]
	private static int[] order;

	[Token(Token = "0x4000BFF")]
	[FieldOffset(Offset = "0x10")]
	private static int key;

	[Token(Token = "0x4000C00")]
	[FieldOffset(Offset = "0x14")]
	public static readonly bool IsPopulated;

	[Token(Token = "0x6000F0A")]
	[Address(RVA = "0x21F013C", Offset = "0x21EC13C", VA = "0x21F013C")]
	public static byte[] Data()
	{
		return null;
	}

	[Token(Token = "0x6000F0B")]
	[Address(RVA = "0x21F01D4", Offset = "0x21EC1D4", VA = "0x21F01D4")]
	public GooglePlayTangle()
	{
	}
}
