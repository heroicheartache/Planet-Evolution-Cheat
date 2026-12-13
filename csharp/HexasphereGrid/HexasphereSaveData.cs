using System;
using Il2CppDummyDll;

namespace HexasphereGrid;

[Serializable]
[Token(Token = "0x2000210")]
public class HexasphereSaveData
{
	[Token(Token = "0x4000B9D")]
	[FieldOffset(Offset = "0x10")]
	public TileSaveData[] tiles;

	[Token(Token = "0x6000EBB")]
	[Address(RVA = "0x21EAD14", Offset = "0x21E6D14", VA = "0x21EAD14")]
	public HexasphereSaveData()
	{
	}
}
