using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace HexasphereGrid;

[Token(Token = "0x200020E")]
public class Tile
{
	[Token(Token = "0x4000B77")]
	[FieldOffset(Offset = "0x10")]
	public int index;

	[Token(Token = "0x4000B78")]
	[FieldOffset(Offset = "0x18")]
	public Point[] vertexPoints;

	[Token(Token = "0x4000B79")]
	[FieldOffset(Offset = "0x20")]
	public Point centerPoint;

	[Token(Token = "0x4000B7A")]
	[FieldOffset(Offset = "0x28")]
	public Vector3 center;

	[Token(Token = "0x4000B7B")]
	[FieldOffset(Offset = "0x34")]
	public int borders;

	[Token(Token = "0x4000B7C")]
	[FieldOffset(Offset = "0x38")]
	public bool isWater;

	[Token(Token = "0x4000B7D")]
	[FieldOffset(Offset = "0x39")]
	public bool canCross;

	[Token(Token = "0x4000B7E")]
	[FieldOffset(Offset = "0x3C")]
	public int group;

	[Token(Token = "0x4000B7F")]
	[FieldOffset(Offset = "0x40")]
	public float rotation;

	[Token(Token = "0x4000B80")]
	[FieldOffset(Offset = "0x48")]
	public Renderer renderer;

	[Token(Token = "0x4000B81")]
	[FieldOffset(Offset = "0x50")]
	public Material customMat;

	[Token(Token = "0x4000B82")]
	[FieldOffset(Offset = "0x58")]
	public Material tempMat;

	[Token(Token = "0x4000B83")]
	[FieldOffset(Offset = "0x60")]
	public float extrudeAmount;

	[Token(Token = "0x4000B84")]
	[FieldOffset(Offset = "0x64")]
	public int uvShadedChunkIndex;

	[Token(Token = "0x4000B85")]
	[FieldOffset(Offset = "0x68")]
	public int uvShadedChunkStart;

	[Token(Token = "0x4000B86")]
	[FieldOffset(Offset = "0x6C")]
	public int uvShadedChunkLength;

	[Token(Token = "0x4000B87")]
	[FieldOffset(Offset = "0x70")]
	public int uvWireChunkIndex;

	[Token(Token = "0x4000B88")]
	[FieldOffset(Offset = "0x74")]
	public int uvWireChunkStart;

	[Token(Token = "0x4000B89")]
	[FieldOffset(Offset = "0x78")]
	public int uvWireChunkLength;

	[Token(Token = "0x4000B8A")]
	[FieldOffset(Offset = "0x7C")]
	public float heightMapValue;

	[Token(Token = "0x4000B8B")]
	[FieldOffset(Offset = "0x80")]
	public string tag;

	[Token(Token = "0x4000B8C")]
	[FieldOffset(Offset = "0x88")]
	public int tagInt;

	[Token(Token = "0x4000B8D")]
	[FieldOffset(Offset = "0x8C")]
	public bool visible;

	[Token(Token = "0x4000B8E")]
	[FieldOffset(Offset = "0x90")]
	public float crossCost;

	[Token(Token = "0x4000B8F")]
	[FieldOffset(Offset = "0x94")]
	public float computedCrossCost;

	[Token(Token = "0x4000B90")]
	[FieldOffset(Offset = "0x98")]
	private Vector3[] _vertices;

	[Token(Token = "0x4000B91")]
	[FieldOffset(Offset = "0xA0")]
	private bool _verticesComputed;

	[Token(Token = "0x4000B92")]
	[FieldOffset(Offset = "0xA8")]
	private Tile[] _neighbours;

	[Token(Token = "0x4000B93")]
	[FieldOffset(Offset = "0xB0")]
	private int[] _neighboursIndices;

	[Token(Token = "0x4000B94")]
	[FieldOffset(Offset = "0xB8")]
	private bool _neighboursComputed;

	[Token(Token = "0x4000B95")]
	[FieldOffset(Offset = "0x0")]
	private static Triangle[] tempTriangles;

	[Token(Token = "0x4000B96")]
	[FieldOffset(Offset = "0x8")]
	private static List<int> tempInt;

	[Token(Token = "0x4000B97")]
	[FieldOffset(Offset = "0x10")]
	private static List<Tile> temp;

	[Token(Token = "0x1700019F")]
	public Vector3[] vertices
	{
		[Token(Token = "0x6000EB3")]
		[Address(RVA = "0x21EA1AC", Offset = "0x21E61AC", VA = "0x21EA1AC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001A0")]
	public Vector3 polygonCenter
	{
		[Token(Token = "0x6000EB4")]
		[Address(RVA = "0x21EA2E0", Offset = "0x21E62E0", VA = "0x21EA2E0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001A1")]
	public Tile[] neighbours
	{
		[Token(Token = "0x6000EB5")]
		[Address(RVA = "0x21EA394", Offset = "0x21E6394", VA = "0x21EA394")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001A2")]
	public int[] neighboursIndices
	{
		[Token(Token = "0x6000EB6")]
		[Address(RVA = "0x21EA6E0", Offset = "0x21E66E0", VA = "0x21EA6E0")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000EB7")]
	[Address(RVA = "0x21EA70C", Offset = "0x21E670C", VA = "0x21EA70C")]
	public Tile(Point centerPoint, int index)
	{
	}

	[Token(Token = "0x6000EB8")]
	[Address(RVA = "0x21EA3C0", Offset = "0x21E63C0", VA = "0x21EA3C0")]
	private void ComputeNeighbours()
	{
	}

	[Token(Token = "0x6000EB9")]
	[Address(RVA = "0x21EA1D8", Offset = "0x21E61D8", VA = "0x21EA1D8")]
	public void ComputeVertices()
	{
	}
}
