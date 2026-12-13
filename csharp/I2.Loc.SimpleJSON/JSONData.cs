using System.IO;
using Il2CppDummyDll;

namespace I2.Loc.SimpleJSON;

[Token(Token = "0x20001FD")]
public class JSONData : JSONNode
{
	[Token(Token = "0x4000A88")]
	[FieldOffset(Offset = "0x10")]
	private string m_Data;

	[Token(Token = "0x17000154")]
	public override string Value
	{
		[Token(Token = "0x6000D4C")]
		[Address(RVA = "0x21E7630", Offset = "0x21E3630", VA = "0x21E7630", Slot = "9")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000D4D")]
		[Address(RVA = "0x21E763C", Offset = "0x21E363C", VA = "0x21E763C", Slot = "10")]
		set
		{
		}
	}

	[Token(Token = "0x6000D4E")]
	[Address(RVA = "0x21E2774", Offset = "0x21DE774", VA = "0x21E2774")]
	public JSONData(string aData)
	{
	}

	[Token(Token = "0x6000D4F")]
	[Address(RVA = "0x21E3E70", Offset = "0x21DFE70", VA = "0x21E3E70")]
	public JSONData(float aData)
	{
	}

	[Token(Token = "0x6000D50")]
	[Address(RVA = "0x21E3DF0", Offset = "0x21DFDF0", VA = "0x21E3DF0")]
	public JSONData(double aData)
	{
	}

	[Token(Token = "0x6000D51")]
	[Address(RVA = "0x21E3E30", Offset = "0x21DFE30", VA = "0x21E3E30")]
	public JSONData(bool aData)
	{
	}

	[Token(Token = "0x6000D52")]
	[Address(RVA = "0x21E3DB0", Offset = "0x21DFDB0", VA = "0x21E3DB0")]
	public JSONData(int aData)
	{
	}

	[Token(Token = "0x6000D53")]
	[Address(RVA = "0x21E7648", Offset = "0x21E3648", VA = "0x21E7648", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6000D54")]
	[Address(RVA = "0x21E76D4", Offset = "0x21E36D4", VA = "0x21E76D4", Slot = "17")]
	public override string ToString(string aPrefix)
	{
		return null;
	}

	[Token(Token = "0x6000D55")]
	[Address(RVA = "0x21E7760", Offset = "0x21E3760", VA = "0x21E7760", Slot = "28")]
	public override void Serialize(BinaryWriter aWriter)
	{
	}
}
