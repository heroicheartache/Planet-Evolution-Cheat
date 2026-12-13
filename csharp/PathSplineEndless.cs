using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200003E")]
public class PathSplineEndless : MonoBehaviour
{
	[Token(Token = "0x40000FD")]
	[FieldOffset(Offset = "0x20")]
	public GameObject trackTrailRenderers;

	[Token(Token = "0x40000FE")]
	[FieldOffset(Offset = "0x28")]
	public GameObject car;

	[Token(Token = "0x40000FF")]
	[FieldOffset(Offset = "0x30")]
	public GameObject carInternal;

	[Token(Token = "0x4000100")]
	[FieldOffset(Offset = "0x38")]
	public GameObject[] cubes;

	[Token(Token = "0x4000101")]
	[FieldOffset(Offset = "0x40")]
	private int cubesIter;

	[Token(Token = "0x4000102")]
	[FieldOffset(Offset = "0x48")]
	public GameObject[] trees;

	[Token(Token = "0x4000103")]
	[FieldOffset(Offset = "0x50")]
	private int treesIter;

	[Token(Token = "0x4000104")]
	[FieldOffset(Offset = "0x54")]
	public float randomIterWidth;

	[Token(Token = "0x4000105")]
	[FieldOffset(Offset = "0x58")]
	private LTSpline track;

	[Token(Token = "0x4000106")]
	[FieldOffset(Offset = "0x60")]
	private List<Vector3> trackPts;

	[Token(Token = "0x4000107")]
	[FieldOffset(Offset = "0x68")]
	private int zIter;

	[Token(Token = "0x4000108")]
	[FieldOffset(Offset = "0x6C")]
	private float carIter;

	[Token(Token = "0x4000109")]
	[FieldOffset(Offset = "0x70")]
	private float carAdd;

	[Token(Token = "0x400010A")]
	[FieldOffset(Offset = "0x74")]
	private int trackMaxItems;

	[Token(Token = "0x400010B")]
	[FieldOffset(Offset = "0x78")]
	private int trackIter;

	[Token(Token = "0x400010C")]
	[FieldOffset(Offset = "0x7C")]
	private float pushTrackAhead;

	[Token(Token = "0x400010D")]
	[FieldOffset(Offset = "0x80")]
	private float randomIter;

	[Token(Token = "0x60000C8")]
	[Address(RVA = "0x21BB1B0", Offset = "0x21B71B0", VA = "0x21BB1B0")]
	private void Start()
	{
	}

	[Token(Token = "0x60000C9")]
	[Address(RVA = "0x21BB648", Offset = "0x21B7648", VA = "0x21BB648")]
	private void Update()
	{
	}

	[Token(Token = "0x60000CA")]
	[Address(RVA = "0x21BBC30", Offset = "0x21B7C30", VA = "0x21BBC30")]
	private GameObject objectQueue(GameObject[] arr, ref int lastIter)
	{
		return null;
	}

	[Token(Token = "0x60000CB")]
	[Address(RVA = "0x21BB2BC", Offset = "0x21B72BC", VA = "0x21BB2BC")]
	private void addRandomTrackPoint()
	{
	}

	[Token(Token = "0x60000CC")]
	[Address(RVA = "0x21BB568", Offset = "0x21B7568", VA = "0x21BB568")]
	private void refreshSpline()
	{
	}

	[Token(Token = "0x60000CD")]
	[Address(RVA = "0x21BB860", Offset = "0x21B7860", VA = "0x21BB860")]
	private void playSwish()
	{
	}

	[Token(Token = "0x60000CE")]
	[Address(RVA = "0x21BBD70", Offset = "0x21B7D70", VA = "0x21BBD70")]
	public PathSplineEndless()
	{
	}
}
