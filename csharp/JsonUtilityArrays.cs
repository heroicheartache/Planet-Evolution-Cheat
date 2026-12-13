using System;
using Il2CppDummyDll;

[Token(Token = "0x2000069")]
public static class JsonUtilityArrays
{
	[Serializable]
	[Token(Token = "0x200006A")]
	private class Wrapper<T>
	{
		[Token(Token = "0x400029A")]
		[FieldOffset(Offset = "0x0")]
		public T[] Items;

		[Token(Token = "0x6000480")]
		public Wrapper()
		{
		}
	}

	[Token(Token = "0x600047D")]
	public static T[] FromJson<T>(string json)
	{
		return null;
	}

	[Token(Token = "0x600047E")]
	public static string ToJson<T>(T[] array)
	{
		return null;
	}

	[Token(Token = "0x600047F")]
	public static string ToJson<T>(T[] array, bool prettyPrint)
	{
		return null;
	}
}
