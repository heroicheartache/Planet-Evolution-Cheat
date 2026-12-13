using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000061")]
public class LTBezier
{
	[Token(Token = "0x400025A")]
	[FieldOffset(Offset = "0x10")]
	public float length;

	[Token(Token = "0x400025B")]
	[FieldOffset(Offset = "0x14")]
	private Vector3 a;

	[Token(Token = "0x400025C")]
	[FieldOffset(Offset = "0x20")]
	private Vector3 aa;

	[Token(Token = "0x400025D")]
	[FieldOffset(Offset = "0x2C")]
	private Vector3 bb;

	[Token(Token = "0x400025E")]
	[FieldOffset(Offset = "0x38")]
	private Vector3 cc;

	[Token(Token = "0x400025F")]
	[FieldOffset(Offset = "0x44")]
	private float len;

	[Token(Token = "0x4000260")]
	[FieldOffset(Offset = "0x48")]
	private float[] arcLengths;

	[Token(Token = "0x60003C5")]
	[Address(RVA = "0x22E1A70", Offset = "0x22DDA70", VA = "0x22E1A70")]
	public LTBezier(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float precision)
	{
	}

	[Token(Token = "0x60003C6")]
	[Address(RVA = "0x22E1D50", Offset = "0x22DDD50", VA = "0x22E1D50")]
	private float map(float u)
	{
		return default;
	}

	[Token(Token = "0x60003C7")]
	[Address(RVA = "0x22E1CF4", Offset = "0x22DDCF4", VA = "0x22E1CF4")]
	private Vector3 bezierPoint(float t)
	{
		return default;
	}

	[Token(Token = "0x60003C8")]
	[Address(RVA = "0x22E1E6C", Offset = "0x22DDE6C", VA = "0x22E1E6C")]
	public Vector3 point(float t)
	{
		return default;
	}
}
