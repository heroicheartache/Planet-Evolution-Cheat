using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200003F")]
public class PathSplinePerformance : MonoBehaviour
{
	[Token(Token = "0x400010E")]
	[FieldOffset(Offset = "0x20")]
	public GameObject trackTrailRenderers;

	[Token(Token = "0x400010F")]
	[FieldOffset(Offset = "0x28")]
	public GameObject car;

	[Token(Token = "0x4000110")]
	[FieldOffset(Offset = "0x30")]
	public GameObject carInternal;

	[Token(Token = "0x4000111")]
	[FieldOffset(Offset = "0x38")]
	public float circleLength;

	[Token(Token = "0x4000112")]
	[FieldOffset(Offset = "0x3C")]
	public float randomRange;

	[Token(Token = "0x4000113")]
	[FieldOffset(Offset = "0x40")]
	public int trackNodes;

	[Token(Token = "0x4000114")]
	[FieldOffset(Offset = "0x44")]
	public float carSpeed;

	[Token(Token = "0x4000115")]
	[FieldOffset(Offset = "0x48")]
	public float tracerSpeed;

	[Token(Token = "0x4000116")]
	[FieldOffset(Offset = "0x50")]
	private LTSpline track;

	[Token(Token = "0x4000117")]
	[FieldOffset(Offset = "0x58")]
	private int trackIter;

	[Token(Token = "0x4000118")]
	[FieldOffset(Offset = "0x5C")]
	private float carAdd;

	[Token(Token = "0x4000119")]
	[FieldOffset(Offset = "0x60")]
	private float trackPosition;

	[Token(Token = "0x60000D0")]
	[Address(RVA = "0x21BBE18", Offset = "0x21B7E18", VA = "0x21BBE18")]
	private void Start()
	{
	}

	[Token(Token = "0x60000D1")]
	[Address(RVA = "0x21BC330", Offset = "0x21B8330", VA = "0x21BC330")]
	private void Update()
	{
	}

	[Token(Token = "0x60000D2")]
	[Address(RVA = "0x21BCA34", Offset = "0x21B8A34", VA = "0x21BCA34")]
	private void OnDrawGizmos()
	{
	}

	[Token(Token = "0x60000D3")]
	[Address(RVA = "0x21BC498", Offset = "0x21B8498", VA = "0x21BC498")]
	private void playSwish()
	{
	}

	[Token(Token = "0x60000D4")]
	[Address(RVA = "0x21BCA5C", Offset = "0x21B8A5C", VA = "0x21BCA5C")]
	public PathSplinePerformance()
	{
	}
}
