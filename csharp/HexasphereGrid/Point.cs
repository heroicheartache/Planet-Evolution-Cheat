using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace HexasphereGrid;

[Token(Token = "0x200020B")]
public class Point : IEqualityComparer<Point>, IEquatable<Point>
{
	[Token(Token = "0x4000B66")]
	[FieldOffset(Offset = "0x10")]
	public float x;

	[Token(Token = "0x4000B67")]
	[FieldOffset(Offset = "0x14")]
	public float y;

	[Token(Token = "0x4000B68")]
	[FieldOffset(Offset = "0x18")]
	public float z;

	[Token(Token = "0x4000B69")]
	[FieldOffset(Offset = "0x1C")]
	private float _elevation;

	[Token(Token = "0x4000B6A")]
	[FieldOffset(Offset = "0x20")]
	private Vector3 _projectedVector3;

	[Token(Token = "0x4000B6B")]
	[FieldOffset(Offset = "0x2C")]
	private bool _projectedVector3Computed;

	[Token(Token = "0x4000B6C")]
	[FieldOffset(Offset = "0x30")]
	public Triangle[] triangles;

	[Token(Token = "0x4000B6D")]
	[FieldOffset(Offset = "0x38")]
	public int triangleCount;

	[Token(Token = "0x4000B6E")]
	[FieldOffset(Offset = "0x40")]
	public Tile tile;

	[Token(Token = "0x4000B6F")]
	[FieldOffset(Offset = "0x48")]
	private int hashCode;

	[Token(Token = "0x4000B70")]
	[FieldOffset(Offset = "0x0")]
	public static int flag;

	[Token(Token = "0x1700019D")]
	public float elevation
	{
		[Token(Token = "0x6000E98")]
		[Address(RVA = "0x21E8FC8", Offset = "0x21E4FC8", VA = "0x21E8FC8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E99")]
		[Address(RVA = "0x21E8FD4", Offset = "0x21E4FD4", VA = "0x21E8FD4")]
		set
		{
		}
	}

	[Token(Token = "0x1700019E")]
	public Vector3 projectedVector3
	{
		[Token(Token = "0x6000E9A")]
		[Address(RVA = "0x21E8FF4", Offset = "0x21E4FF4", VA = "0x21E8FF4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000E9B")]
	[Address(RVA = "0x21E90FC", Offset = "0x21E50FC", VA = "0x21E90FC")]
	public Point(float x, float y, float z)
	{
	}

	[Token(Token = "0x6000E9C")]
	[Address(RVA = "0x21E9140", Offset = "0x21E5140", VA = "0x21E9140")]
	public List<Point> Subdivide(Point point, int count, GetCachedPointDelegate checkPoint)
	{
		return null;
	}

	[Token(Token = "0x6000E9D")]
	[Address(RVA = "0x21E9024", Offset = "0x21E5024", VA = "0x21E9024")]
	public void ComputeProjectedVertex()
	{
	}

	[Token(Token = "0x6000E9E")]
	[Address(RVA = "0x21E93E4", Offset = "0x21E53E4", VA = "0x21E93E4")]
	public Vector3 GetVertexWithoutLength()
	{
		return default;
	}

	[Token(Token = "0x6000E9F")]
	[Address(RVA = "0x21E9498", Offset = "0x21E5498", VA = "0x21E9498")]
	public void RegisterTriangle(Triangle triangle)
	{
	}

	[Token(Token = "0x6000EA0")]
	[Address(RVA = "0x21E956C", Offset = "0x21E556C", VA = "0x21E956C")]
	public int GetOrderedTriangles(Triangle[] tempTriangles)
	{
		return default;
	}

	[Token(Token = "0x6000EA1")]
	[Address(RVA = "0x21E9770", Offset = "0x21E5770", VA = "0x21E9770", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6000EA2")]
	[Address(RVA = "0x21E9928", Offset = "0x21E5928", VA = "0x21E9928", Slot = "0")]
	public override bool Equals(object obj)
	{
		return default;
	}

	[Token(Token = "0x6000EA3")]
	[Address(RVA = "0x21E99DC", Offset = "0x21E59DC", VA = "0x21E99DC", Slot = "6")]
	public bool Equals(Point p2)
	{
		return default;
	}

	[Token(Token = "0x6000EA4")]
	[Address(RVA = "0x21E9A2C", Offset = "0x21E5A2C", VA = "0x21E9A2C", Slot = "4")]
	public bool Equals(Point p1, Point p2)
	{
		return default;
	}

	[Token(Token = "0x6000EA5")]
	[Address(RVA = "0x21E9A84", Offset = "0x21E5A84", VA = "0x21E9A84", Slot = "2")]
	public override int GetHashCode()
	{
		return default;
	}

	[Token(Token = "0x6000EA6")]
	[Address(RVA = "0x21E9AE4", Offset = "0x21E5AE4", VA = "0x21E9AE4", Slot = "5")]
	public int GetHashCode(Point p)
	{
		return default;
	}

	[Token(Token = "0x6000EA7")]
	[Address(RVA = "0x21E9B58", Offset = "0x21E5B58", VA = "0x21E9B58")]
	public static explicit operator Vector3(Point point)
	{
		return default;
	}

	[Token(Token = "0x6000EA8")]
	[Address(RVA = "0x21E9B78", Offset = "0x21E5B78", VA = "0x21E9B78")]
	public static Point operator *(Point point, float v)
	{
		return null;
	}

	[Token(Token = "0x6000EA9")]
	[Address(RVA = "0x21E9C14", Offset = "0x21E5C14", VA = "0x21E9C14")]
	public static float SqrDistance(Point p1, Point p2)
	{
		return default;
	}

	[Token(Token = "0x6000EAA")]
	[Address(RVA = "0x21E9C5C", Offset = "0x21E5C5C", VA = "0x21E9C5C")]
	public static Point Average(Point p1, Point p2)
	{
		return null;
	}

	[Token(Token = "0x6000EAB")]
	[Address(RVA = "0x21E9D0C", Offset = "0x21E5D0C", VA = "0x21E9D0C")]
	public static float Distance(Point p1, Point p2)
	{
		return default;
	}

	[Token(Token = "0x6000EAC")]
	[Address(RVA = "0x21E9DB0", Offset = "0x21E5DB0", VA = "0x21E9DB0")]
	public void ClampDistance(Point center, float factor)
	{
	}

	[Token(Token = "0x6000EAD")]
	[Address(RVA = "0x21E9DFC", Offset = "0x21E5DFC", VA = "0x21E9DFC")]
	public void Add(Point p)
	{
	}

	[Token(Token = "0x6000EAE")]
	[Address(RVA = "0x21E9E38", Offset = "0x21E5E38", VA = "0x21E9E38")]
	public void DivideBy(float d)
	{
	}
}
