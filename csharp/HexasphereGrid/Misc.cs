using Il2CppDummyDll;
using UnityEngine;

namespace HexasphereGrid;

[Token(Token = "0x200020A")]
public static class Misc
{
	[Token(Token = "0x4000B5F")]
	[FieldOffset(Offset = "0x0")]
	public static Vector3 Vector4zero;

	[Token(Token = "0x4000B60")]
	[FieldOffset(Offset = "0xC")]
	public static Vector3 Vector3one;

	[Token(Token = "0x4000B61")]
	[FieldOffset(Offset = "0x18")]
	public static Vector3 Vector3zero;

	[Token(Token = "0x4000B62")]
	[FieldOffset(Offset = "0x24")]
	public static Vector3 Vector3up;

	[Token(Token = "0x4000B63")]
	[FieldOffset(Offset = "0x30")]
	public static Vector2 Vector2one;

	[Token(Token = "0x4000B64")]
	[FieldOffset(Offset = "0x38")]
	public static Vector2 Vector2zero;

	[Token(Token = "0x4000B65")]
	[FieldOffset(Offset = "0x40")]
	public static Color32 Color32White;

	[Token(Token = "0x6000E96")]
	[Address(RVA = "0x21E8DBC", Offset = "0x21E4DBC", VA = "0x21E8DBC")]
	public static float Vector3SqrDistance(Vector3 a, Vector3 b)
	{
		return default;
	}
}
