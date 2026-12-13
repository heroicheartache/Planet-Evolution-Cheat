using System;
using Il2CppDummyDll;
using UnityEngine;

namespace HexasphereGrid;

[Serializable]
[Token(Token = "0x200020F")]
public struct TileSaveData
{
	[Token(Token = "0x4000B98")]
	[FieldOffset(Offset = "0x0")]
	public int tileIndex;

	[Token(Token = "0x4000B99")]
	[FieldOffset(Offset = "0x4")]
	public Color color;

	[Token(Token = "0x4000B9A")]
	[FieldOffset(Offset = "0x14")]
	public int textureIndex;

	[Token(Token = "0x4000B9B")]
	[FieldOffset(Offset = "0x18")]
	public string tag;

	[Token(Token = "0x4000B9C")]
	[FieldOffset(Offset = "0x20")]
	public int tagInt;
}
