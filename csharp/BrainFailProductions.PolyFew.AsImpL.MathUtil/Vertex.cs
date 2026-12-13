using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFew.AsImpL.MathUtil;

[Token(Token = "0x2000129")]
public class Vertex
{
	[Token(Token = "0x4000737")]
	[FieldOffset(Offset = "0x10")]
	private Vertex prevVertex;

	[Token(Token = "0x4000738")]
	[FieldOffset(Offset = "0x18")]
	private Vertex nextVertex;

	[Token(Token = "0x4000739")]
	[FieldOffset(Offset = "0x20")]
	private float triangleArea;

	[Token(Token = "0x400073A")]
	[FieldOffset(Offset = "0x24")]
	private bool triangleHasChanged;

	[Token(Token = "0x17000072")]
	public Vector3 Position
	{
		[Token(Token = "0x6000876")]
		[Address(RVA = "0x2480D90", Offset = "0x247CD90", VA = "0x2480D90")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x6000877")]
		[Address(RVA = "0x2480DA0", Offset = "0x247CDA0", VA = "0x2480DA0")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000073")]
	public int OriginalIndex
	{
		[Token(Token = "0x6000878")]
		[Address(RVA = "0x2480DB0", Offset = "0x247CDB0", VA = "0x2480DB0")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x6000879")]
		[Address(RVA = "0x2480DBC", Offset = "0x247CDBC", VA = "0x2480DBC")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000074")]
	public Vertex PreviousVertex
	{
		[Token(Token = "0x600087A")]
		[Address(RVA = "0x2480DC8", Offset = "0x247CDC8", VA = "0x2480DC8")]
		get
		{
			return null;
		}
		[Token(Token = "0x600087B")]
		[Address(RVA = "0x2480DD4", Offset = "0x247CDD4", VA = "0x2480DD4")]
		set
		{
		}
	}

	[Token(Token = "0x17000075")]
	public Vertex NextVertex
	{
		[Token(Token = "0x600087C")]
		[Address(RVA = "0x2480DF0", Offset = "0x247CDF0", VA = "0x2480DF0")]
		get
		{
			return null;
		}
		[Token(Token = "0x600087D")]
		[Address(RVA = "0x2480DFC", Offset = "0x247CDFC", VA = "0x2480DFC")]
		set
		{
		}
	}

	[Token(Token = "0x17000076")]
	public float TriangleArea
	{
		[Token(Token = "0x600087E")]
		[Address(RVA = "0x2480E18", Offset = "0x247CE18", VA = "0x2480E18")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600087F")]
	[Address(RVA = "0x2480F64", Offset = "0x247CF64", VA = "0x2480F64")]
	public Vertex(int originalIndex, Vector3 position)
	{
	}

	[Token(Token = "0x6000880")]
	[Address(RVA = "0x2480FB8", Offset = "0x247CFB8", VA = "0x2480FB8")]
	public Vector2 GetPosOnPlane(Vector3 planeNormal)
	{
		return default;
	}

	[Token(Token = "0x6000881")]
	[Address(RVA = "0x2480E44", Offset = "0x247CE44", VA = "0x2480E44")]
	private void ComputeTriangleArea()
	{
	}
}
