using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000040")]
public class PathSplineTrack : MonoBehaviour
{
	[Token(Token = "0x400011A")]
	[FieldOffset(Offset = "0x20")]
	public GameObject car;

	[Token(Token = "0x400011B")]
	[FieldOffset(Offset = "0x28")]
	public GameObject carInternal;

	[Token(Token = "0x400011C")]
	[FieldOffset(Offset = "0x30")]
	public GameObject trackTrailRenderers;

	[Token(Token = "0x400011D")]
	[FieldOffset(Offset = "0x38")]
	public Transform[] trackOnePoints;

	[Token(Token = "0x400011E")]
	[FieldOffset(Offset = "0x40")]
	private LTSpline track;

	[Token(Token = "0x400011F")]
	[FieldOffset(Offset = "0x48")]
	private int trackIter;

	[Token(Token = "0x4000120")]
	[FieldOffset(Offset = "0x4C")]
	private float trackPosition;

	[Token(Token = "0x60000D5")]
	[Address(RVA = "0x21BCA90", Offset = "0x21B8A90", VA = "0x21BCA90")]
	private void Start()
	{
	}

	[Token(Token = "0x60000D6")]
	[Address(RVA = "0x21BCD2C", Offset = "0x21B8D2C", VA = "0x21BCD2C")]
	private void Update()
	{
	}

	[Token(Token = "0x60000D7")]
	[Address(RVA = "0x21BD278", Offset = "0x21B9278", VA = "0x21BD278")]
	private void OnDrawGizmos()
	{
	}

	[Token(Token = "0x60000D8")]
	[Address(RVA = "0x21BCEA8", Offset = "0x21B8EA8", VA = "0x21BCEA8")]
	private void playSwish()
	{
	}

	[Token(Token = "0x60000D9")]
	[Address(RVA = "0x21BD2EC", Offset = "0x21B92EC", VA = "0x21BD2EC")]
	public PathSplineTrack()
	{
	}
}
