using Il2CppDummyDll;

namespace I2.Loc.SimpleJSON;

[Token(Token = "0x20001FE")]
internal class JSONLazyCreator : JSONNode
{
	[Token(Token = "0x4000A89")]
	[FieldOffset(Offset = "0x10")]
	private JSONNode m_Node;

	[Token(Token = "0x4000A8A")]
	[FieldOffset(Offset = "0x18")]
	private string m_Key;

	[Token(Token = "0x17000155")]
	public override JSONNode this[int aIndex]
	{
		[Token(Token = "0x6000D59")]
		[Address(RVA = "0x21E7AB4", Offset = "0x21E3AB4", VA = "0x21E7AB4", Slot = "5")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000D5A")]
		[Address(RVA = "0x21E7B18", Offset = "0x21E3B18", VA = "0x21E7B18", Slot = "6")]
		set
		{
		}
	}

	[Token(Token = "0x17000156")]
	public override JSONNode this[string aKey]
	{
		[Token(Token = "0x6000D5B")]
		[Address(RVA = "0x21E7BA0", Offset = "0x21E3BA0", VA = "0x21E7BA0", Slot = "7")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000D5C")]
		[Address(RVA = "0x21E7C10", Offset = "0x21E3C10", VA = "0x21E7C10", Slot = "8")]
		set
		{
		}
	}

	[Token(Token = "0x17000157")]
	public override int AsInt
	{
		[Token(Token = "0x6000D65")]
		[Address(RVA = "0x21E7EB0", Offset = "0x21E3EB0", VA = "0x21E7EB0", Slot = "18")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000D66")]
		[Address(RVA = "0x21E7F34", Offset = "0x21E3F34", VA = "0x21E7F34", Slot = "19")]
		set
		{
		}
	}

	[Token(Token = "0x17000158")]
	public override float AsFloat
	{
		[Token(Token = "0x6000D67")]
		[Address(RVA = "0x21E7FBC", Offset = "0x21E3FBC", VA = "0x21E7FBC", Slot = "20")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000D68")]
		[Address(RVA = "0x21E8040", Offset = "0x21E4040", VA = "0x21E8040", Slot = "21")]
		set
		{
		}
	}

	[Token(Token = "0x17000159")]
	public override double AsDouble
	{
		[Token(Token = "0x6000D69")]
		[Address(RVA = "0x21E80C8", Offset = "0x21E40C8", VA = "0x21E80C8", Slot = "22")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000D6A")]
		[Address(RVA = "0x21E814C", Offset = "0x21E414C", VA = "0x21E814C", Slot = "23")]
		set
		{
		}
	}

	[Token(Token = "0x1700015A")]
	public override bool AsBool
	{
		[Token(Token = "0x6000D6B")]
		[Address(RVA = "0x21E81D4", Offset = "0x21E41D4", VA = "0x21E81D4", Slot = "24")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000D6C")]
		[Address(RVA = "0x21E8258", Offset = "0x21E4258", VA = "0x21E8258", Slot = "25")]
		set
		{
		}
	}

	[Token(Token = "0x1700015B")]
	public override JSONArray AsArray
	{
		[Token(Token = "0x6000D6D")]
		[Address(RVA = "0x21E82E0", Offset = "0x21E42E0", VA = "0x21E82E0", Slot = "26")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700015C")]
	public override JSONClass AsObject
	{
		[Token(Token = "0x6000D6E")]
		[Address(RVA = "0x21E8348", Offset = "0x21E4348", VA = "0x21E8348", Slot = "27")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000D56")]
	[Address(RVA = "0x21E4C48", Offset = "0x21E0C48", VA = "0x21E4C48")]
	public JSONLazyCreator(JSONNode aNode)
	{
	}

	[Token(Token = "0x6000D57")]
	[Address(RVA = "0x21E5E30", Offset = "0x21E1E30", VA = "0x21E5E30")]
	public JSONLazyCreator(JSONNode aNode, string aKey)
	{
	}

	[Token(Token = "0x6000D58")]
	[Address(RVA = "0x21E7A58", Offset = "0x21E3A58", VA = "0x21E7A58")]
	private void Set(JSONNode aVal)
	{
	}

	[Token(Token = "0x6000D5D")]
	[Address(RVA = "0x21E7CA0", Offset = "0x21E3CA0", VA = "0x21E7CA0", Slot = "12")]
	public override void Add(JSONNode aItem)
	{
	}

	[Token(Token = "0x6000D5E")]
	[Address(RVA = "0x21E7D28", Offset = "0x21E3D28", VA = "0x21E7D28", Slot = "4")]
	public override void Add(string aKey, JSONNode aItem)
	{
	}

	[Token(Token = "0x6000D5F")]
	[Address(RVA = "0x21E7DB8", Offset = "0x21E3DB8", VA = "0x21E7DB8")]
	public static bool operator ==(JSONLazyCreator a, object b)
	{
		return default;
	}

	[Token(Token = "0x6000D60")]
	[Address(RVA = "0x21E7DCC", Offset = "0x21E3DCC", VA = "0x21E7DCC")]
	public static bool operator !=(JSONLazyCreator a, object b)
	{
		return default;
	}

	[Token(Token = "0x6000D61")]
	[Address(RVA = "0x21E7DE0", Offset = "0x21E3DE0", VA = "0x21E7DE0", Slot = "0")]
	public override bool Equals(object obj)
	{
		return default;
	}

	[Token(Token = "0x6000D62")]
	[Address(RVA = "0x21E7DF4", Offset = "0x21E3DF4", VA = "0x21E7DF4", Slot = "2")]
	public override int GetHashCode()
	{
		return default;
	}

	[Token(Token = "0x6000D63")]
	[Address(RVA = "0x21E7E00", Offset = "0x21E3E00", VA = "0x21E7E00", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6000D64")]
	[Address(RVA = "0x21E7E58", Offset = "0x21E3E58", VA = "0x21E7E58", Slot = "17")]
	public override string ToString(string aPrefix)
	{
		return null;
	}
}
