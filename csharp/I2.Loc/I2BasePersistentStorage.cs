using Il2CppDummyDll;

namespace I2.Loc;

[Token(Token = "0x200015E")]
public abstract class I2BasePersistentStorage
{
	[Token(Token = "0x60009A8")]
	[Address(RVA = "0x249498C", Offset = "0x249098C", VA = "0x249498C", Slot = "4")]
	public virtual void SetSetting_String(string key, string value)
	{
	}

	[Token(Token = "0x60009A9")]
	[Address(RVA = "0x2494C98", Offset = "0x2490C98", VA = "0x2494C98", Slot = "5")]
	public virtual string GetSetting_String(string key, string defaultValue)
	{
		return null;
	}

	[Token(Token = "0x60009AA")]
	[Address(RVA = "0x2494F9C", Offset = "0x2490F9C", VA = "0x2494F9C", Slot = "6")]
	public virtual void DeleteSetting(string key)
	{
	}

	[Token(Token = "0x60009AB")]
	[Address(RVA = "0x2495258", Offset = "0x2491258", VA = "0x2495258", Slot = "7")]
	public virtual void ForceSaveSettings()
	{
	}

	[Token(Token = "0x60009AC")]
	[Address(RVA = "0x2495264", Offset = "0x2491264", VA = "0x2495264", Slot = "8")]
	public virtual bool HasSetting(string key)
	{
		return default;
	}

	[Token(Token = "0x60009AD")]
	[Address(RVA = "0x2495274", Offset = "0x2491274", VA = "0x2495274", Slot = "9")]
	public virtual bool CanAccessFiles()
	{
		return default;
	}

	[Token(Token = "0x60009AE")]
	[Address(RVA = "0x2495280", Offset = "0x2491280", VA = "0x2495280")]
	private string UpdateFilename(PersistentStorage.eFileType fileType, string fileName)
	{
		return null;
	}

	[Token(Token = "0x60009AF")]
	[Address(RVA = "0x249539C", Offset = "0x249139C", VA = "0x249539C", Slot = "10")]
	public virtual bool SaveFile(PersistentStorage.eFileType fileType, string fileName, string data, bool logExceptions = true)
	{
		return default;
	}

	[Token(Token = "0x60009B0")]
	[Address(RVA = "0x2495528", Offset = "0x2491528", VA = "0x2495528", Slot = "11")]
	public virtual string LoadFile(PersistentStorage.eFileType fileType, string fileName, bool logExceptions = true)
	{
		return null;
	}

	[Token(Token = "0x60009B1")]
	[Address(RVA = "0x24956A8", Offset = "0x24916A8", VA = "0x24956A8", Slot = "12")]
	public virtual bool DeleteFile(PersistentStorage.eFileType fileType, string fileName, bool logExceptions = true)
	{
		return default;
	}

	[Token(Token = "0x60009B2")]
	[Address(RVA = "0x249581C", Offset = "0x249181C", VA = "0x249581C", Slot = "13")]
	public virtual bool HasFile(PersistentStorage.eFileType fileType, string fileName, bool logExceptions = true)
	{
		return default;
	}

	[Token(Token = "0x60009B3")]
	[Address(RVA = "0x2495990", Offset = "0x2491990", VA = "0x2495990")]
	protected I2BasePersistentStorage()
	{
	}
}
