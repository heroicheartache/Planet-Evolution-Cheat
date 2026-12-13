using Il2CppDummyDll;

namespace I2.Loc;

[Token(Token = "0x20001C3")]
public class StringObfucator
{
	[Token(Token = "0x40009C9")]
	[FieldOffset(Offset = "0x0")]
	public static char[] StringObfuscatorPassword;

	[Token(Token = "0x6000C2B")]
	[Address(RVA = "0x21DADB0", Offset = "0x21D6DB0", VA = "0x21DADB0")]
	public static string Encode(string NormalString)
	{
		return null;
	}

	[Token(Token = "0x6000C2C")]
	[Address(RVA = "0x21DB0B8", Offset = "0x21D70B8", VA = "0x21DB0B8")]
	public static string Decode(string ObfucatedString)
	{
		return null;
	}

	[Token(Token = "0x6000C2D")]
	[Address(RVA = "0x21DB02C", Offset = "0x21D702C", VA = "0x21DB02C")]
	private static string ToBase64(string regularString)
	{
		return null;
	}

	[Token(Token = "0x6000C2E")]
	[Address(RVA = "0x21DB198", Offset = "0x21D7198", VA = "0x21DB198")]
	private static string FromBase64(string base64string)
	{
		return null;
	}

	[Token(Token = "0x6000C2F")]
	[Address(RVA = "0x21DAE90", Offset = "0x21D6E90", VA = "0x21DAE90")]
	private static string XoREncode(string NormalString)
	{
		return null;
	}

	[Token(Token = "0x6000C30")]
	[Address(RVA = "0x21DB22C", Offset = "0x21D722C", VA = "0x21DB22C")]
	public StringObfucator()
	{
	}
}
