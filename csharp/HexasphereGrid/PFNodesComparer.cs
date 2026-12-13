using System.Collections.Generic;
using Il2CppDummyDll;

namespace HexasphereGrid;

[Token(Token = "0x2000208")]
internal class PFNodesComparer : IComparer<int>
{
	[Token(Token = "0x4000B5B")]
	[FieldOffset(Offset = "0x10")]
	private PFNodeFast[] m;

	[Token(Token = "0x6000E8C")]
	[Address(RVA = "0x21E89A4", Offset = "0x21E49A4", VA = "0x21E89A4")]
	public PFNodesComparer(PFNodeFast[] nodes)
	{
	}

	[Token(Token = "0x6000E8D")]
	[Address(RVA = "0x21E89D4", Offset = "0x21E49D4", VA = "0x21E89D4", Slot = "4")]
	public int Compare(int a, int b)
	{
		return default;
	}

	[Token(Token = "0x6000E8E")]
	[Address(RVA = "0x21E8A40", Offset = "0x21E4A40", VA = "0x21E8A40")]
	public void SetMatrix(PFNodeFast[] nodes)
	{
	}
}
