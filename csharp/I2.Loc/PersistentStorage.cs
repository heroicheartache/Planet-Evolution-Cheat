using Il2CppDummyDll;

namespace I2.Loc;

[Token(Token = "0x200015C")]
public static class PersistentStorage
{
	[Token(Token = "0x200015D")]
	public enum eFileType
	{
		[Token(Token = "0x400083C")]
		Raw,
		[Token(Token = "0x400083D")]
		Persistent,
		[Token(Token = "0x400083E")]
		Temporal,
		[Token(Token = "0x400083F")]
		Streaming
	}

	[Token(Token = "0x400083A")]
	[FieldOffset(Offset = "0x0")]
	private static I2CustomPersistentStorage mStorage;

	[Token(Token = "0x600099E")]
	[Address(RVA = "0x2494244", Offset = "0x2490244", VA = "0x2494244")]
	public static void SetSetting_String(string key, string value)
	{
	}

	[Token(Token = "0x600099F")]
	[Address(RVA = "0x249430C", Offset = "0x249030C", VA = "0x249430C")]
	public static string GetSetting_String(string key, string defaultValue)
	{
		return null;
	}

	[Token(Token = "0x60009A0")]
	[Address(RVA = "0x24943C8", Offset = "0x24903C8", VA = "0x24943C8")]
	public static void DeleteSetting(string key)
	{
	}

	[Token(Token = "0x60009A1")]
	[Address(RVA = "0x2494474", Offset = "0x2490474", VA = "0x2494474")]
	public static bool HasSetting(string key)
	{
		return default;
	}

	[Token(Token = "0x60009A2")]
	[Address(RVA = "0x2494520", Offset = "0x2490520", VA = "0x2494520")]
	public static void ForceSaveSettings()
	{
	}

	[Token(Token = "0x60009A3")]
	[Address(RVA = "0x24945C4", Offset = "0x24905C4", VA = "0x24945C4")]
	public static bool CanAccessFiles()
	{
		return default;
	}

	[Token(Token = "0x60009A4")]
	[Address(RVA = "0x2494668", Offset = "0x2490668", VA = "0x2494668")]
	public static bool SaveFile(eFileType fileType, string fileName, string data, bool logExceptions = true)
	{
		return default;
	}

	[Token(Token = "0x60009A5")]
	[Address(RVA = "0x249473C", Offset = "0x249073C", VA = "0x249473C")]
	public static string LoadFile(eFileType fileType, string fileName, bool logExceptions = true)
	{
		return null;
	}

	[Token(Token = "0x60009A6")]
	[Address(RVA = "0x2494800", Offset = "0x2490800", VA = "0x2494800")]
	public static bool DeleteFile(eFileType fileType, string fileName, bool logExceptions = true)
	{
		return default;
	}

	[Token(Token = "0x60009A7")]
	[Address(RVA = "0x24948C4", Offset = "0x24908C4", VA = "0x24948C4")]
	public static bool HasFile(eFileType fileType, string fileName, bool logExceptions = true)
	{
		return default;
	}
}
