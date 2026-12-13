using System.Collections.Generic;
using Il2CppDummyDll;

namespace HexasphereGrid;

[Token(Token = "0x2000209")]
internal class PQInt
{
	[Token(Token = "0x4000B5C")]
	[FieldOffset(Offset = "0x10")]
	private int[] tiles;

	[Token(Token = "0x4000B5D")]
	[FieldOffset(Offset = "0x18")]
	private IComparer<int> mComparer;

	[Token(Token = "0x4000B5E")]
	[FieldOffset(Offset = "0x20")]
	public int tilesCount;

	[Token(Token = "0x1700019C")]
	public IComparer<int> comparer
	{
		[Token(Token = "0x6000E8F")]
		[Address(RVA = "0x21E8A4C", Offset = "0x21E4A4C", VA = "0x21E8A4C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000E90")]
	[Address(RVA = "0x21E8A58", Offset = "0x21E4A58", VA = "0x21E8A58")]
	public PQInt(IComparer<int> comparer, int capacity)
	{
	}

	[Token(Token = "0x6000E91")]
	[Address(RVA = "0x21E8AD4", Offset = "0x21E4AD4", VA = "0x21E8AD4")]
	private void Swap(int i, int j)
	{
	}

	[Token(Token = "0x6000E92")]
	[Address(RVA = "0x21E8B20", Offset = "0x21E4B20", VA = "0x21E8B20")]
	private int Compare(int i, int j)
	{
		return default;
	}

	[Token(Token = "0x6000E93")]
	[Address(RVA = "0x21E8C10", Offset = "0x21E4C10", VA = "0x21E8C10")]
	public int Pop()
	{
		return default;
	}

	[Token(Token = "0x6000E94")]
	[Address(RVA = "0x21E8D00", Offset = "0x21E4D00", VA = "0x21E8D00")]
	public int Push(int item)
	{
		return default;
	}

	[Token(Token = "0x6000E95")]
	[Address(RVA = "0x21E8DB0", Offset = "0x21E4DB0", VA = "0x21E8DB0")]
	public void Clear()
	{
	}
}
