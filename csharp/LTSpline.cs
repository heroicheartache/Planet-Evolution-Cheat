using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000063")]
public class LTSpline
{
	[Token(Token = "0x4000269")]
	[FieldOffset(Offset = "0x0")]
	public static int DISTANCE_COUNT;

	[Token(Token = "0x400026A")]
	[FieldOffset(Offset = "0x4")]
	public static int SUBLINE_COUNT;

	[Token(Token = "0x400026B")]
	[FieldOffset(Offset = "0x10")]
	public float distance;

	[Token(Token = "0x400026C")]
	[FieldOffset(Offset = "0x14")]
	public bool constantSpeed;

	[Token(Token = "0x400026D")]
	[FieldOffset(Offset = "0x18")]
	public Vector3[] pts;

	[NonSerialized]
	[Token(Token = "0x400026E")]
	[FieldOffset(Offset = "0x20")]
	public Vector3[] ptsAdj;

	[Token(Token = "0x400026F")]
	[FieldOffset(Offset = "0x28")]
	public int ptsAdjLength;

	[Token(Token = "0x4000270")]
	[FieldOffset(Offset = "0x2C")]
	public bool orientToPath;

	[Token(Token = "0x4000271")]
	[FieldOffset(Offset = "0x2D")]
	public bool orientToPath2d;

	[Token(Token = "0x4000272")]
	[FieldOffset(Offset = "0x30")]
	private int numSections;

	[Token(Token = "0x4000273")]
	[FieldOffset(Offset = "0x34")]
	private int currPt;

	[Token(Token = "0x60003D6")]
	[Address(RVA = "0x22DA068", Offset = "0x22D6068", VA = "0x22DA068")]
	public LTSpline(Vector3[] pts)
	{
	}

	[Token(Token = "0x60003D7")]
	[Address(RVA = "0x22E29FC", Offset = "0x22DE9FC", VA = "0x22E29FC")]
	public LTSpline(Vector3[] pts, bool constantSpeed)
	{
	}

	[Token(Token = "0x60003D8")]
	[Address(RVA = "0x22E2638", Offset = "0x22DE638", VA = "0x22E2638")]
	private void init(Vector3[] pts, bool constantSpeed)
	{
	}

	[Token(Token = "0x60003D9")]
	[Address(RVA = "0x22E2C3C", Offset = "0x22DEC3C", VA = "0x22E2C3C")]
	public Vector3 map(float u)
	{
		return default;
	}

	[Token(Token = "0x60003DA")]
	[Address(RVA = "0x22E2A44", Offset = "0x22DEA44", VA = "0x22E2A44")]
	public Vector3 interp(float t)
	{
		return default;
	}

	[Token(Token = "0x60003DB")]
	[Address(RVA = "0x22E2D30", Offset = "0x22DED30", VA = "0x22E2D30")]
	public float ratioAtPoint(Vector3 pt)
	{
		return default;
	}

	[Token(Token = "0x60003DC")]
	[Address(RVA = "0x22E2E64", Offset = "0x22DEE64", VA = "0x22E2E64")]
	public Vector3 point(float ratio)
	{
		return default;
	}

	[Token(Token = "0x60003DD")]
	[Address(RVA = "0x22E2E84", Offset = "0x22DEE84", VA = "0x22E2E84")]
	public void place2d(Transform transform, float ratio)
	{
	}

	[Token(Token = "0x60003DE")]
	[Address(RVA = "0x22E2F40", Offset = "0x22DEF40", VA = "0x22E2F40")]
	public void placeLocal2d(Transform transform, float ratio)
	{
	}

	[Token(Token = "0x60003DF")]
	[Address(RVA = "0x22E3084", Offset = "0x22DF084", VA = "0x22E3084")]
	public void place(Transform transform, float ratio)
	{
	}

	[Token(Token = "0x60003E0")]
	[Address(RVA = "0x22E30F8", Offset = "0x22DF0F8", VA = "0x22E30F8")]
	public void place(Transform transform, float ratio, Vector3 worldUp)
	{
	}

	[Token(Token = "0x60003E1")]
	[Address(RVA = "0x22E31A0", Offset = "0x22DF1A0", VA = "0x22E31A0")]
	public void placeLocal(Transform transform, float ratio)
	{
	}

	[Token(Token = "0x60003E2")]
	[Address(RVA = "0x22E3214", Offset = "0x22DF214", VA = "0x22E3214")]
	public void placeLocal(Transform transform, float ratio, Vector3 worldUp)
	{
	}

	[Token(Token = "0x60003E3")]
	[Address(RVA = "0x22E32E0", Offset = "0x22DF2E0", VA = "0x22E32E0")]
	public void gizmoDraw(float t = -1f)
	{
	}

	[Token(Token = "0x60003E4")]
	[Address(RVA = "0x22E339C", Offset = "0x22DF39C", VA = "0x22E339C")]
	public void drawGizmo(Color color)
	{
	}

	[Token(Token = "0x60003E5")]
	[Address(RVA = "0x22E34F4", Offset = "0x22DF4F4", VA = "0x22E34F4")]
	public static void drawGizmo(Transform[] arr, Color color)
	{
	}

	[Token(Token = "0x60003E6")]
	[Address(RVA = "0x22E372C", Offset = "0x22DF72C", VA = "0x22E372C")]
	public static void drawLine(Transform[] arr, float width, Color color)
	{
	}

	[Token(Token = "0x60003E7")]
	[Address(RVA = "0x22E3744", Offset = "0x22DF744", VA = "0x22E3744")]
	public void drawLinesGLLines(Material outlineMaterial, Color color, float width)
	{
	}

	[Token(Token = "0x60003E8")]
	[Address(RVA = "0x22E3918", Offset = "0x22DF918", VA = "0x22E3918")]
	public Vector3[] generateVectors()
	{
		return null;
	}
}
