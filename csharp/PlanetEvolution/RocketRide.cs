using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x200023F")]
public class RocketRide : MonoBehaviour
{
	[Token(Token = "0x2000240")]
	private enum RideState
	{
		[Token(Token = "0x4000D58")]
		Accelerating,
		[Token(Token = "0x4000D59")]
		Holding,
		[Token(Token = "0x4000D5A")]
		Decelerating,
		[Token(Token = "0x4000D5B")]
		StandingStill
	}

	[Token(Token = "0x4000D49")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform rotatingPole;

	[Token(Token = "0x4000D4A")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Transform rocketCableTop;

	[Token(Token = "0x4000D4B")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private float accelerationTime;

	[Token(Token = "0x4000D4C")]
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	private float holdTime;

	[Token(Token = "0x4000D4D")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float decelerationTime;

	[Token(Token = "0x4000D4E")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	private float standStillTime;

	[Token(Token = "0x4000D4F")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private float maxRotationSpeed;

	[Token(Token = "0x4000D50")]
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	private Vector3 poleRotationAxis;

	[Token(Token = "0x4000D51")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private float maxRocketZRotation;

	[Token(Token = "0x4000D52")]
	[FieldOffset(Offset = "0x54")]
	[SerializeField]
	private float rocketTiltSmoothness;

	[Token(Token = "0x4000D53")]
	[FieldOffset(Offset = "0x58")]
	private Quaternion cjq;

	[Token(Token = "0x4000D54")]
	[FieldOffset(Offset = "0x68")]
	private float cjr;

	[Token(Token = "0x4000D55")]
	[FieldOffset(Offset = "0x6C")]
	private float cjs;

	[Token(Token = "0x4000D56")]
	[FieldOffset(Offset = "0x70")]
	private RideState cjt;

	[Token(Token = "0x6000FFF")]
	[Address(RVA = "0x2201DE8", Offset = "0x21FDDE8", VA = "0x2201DE8")]
	private void Start()
	{
	}

	[Token(Token = "0x6001000")]
	[Address(RVA = "0x2201E74", Offset = "0x21FDE74", VA = "0x2201E74")]
	private void Update()
	{
	}

	[Token(Token = "0x6001001")]
	[Address(RVA = "0x2201EBC", Offset = "0x21FDEBC", VA = "0x2201EBC")]
	private void hf()
	{
	}

	[Token(Token = "0x6001002")]
	[Address(RVA = "0x22023A8", Offset = "0x21FE3A8", VA = "0x22023A8")]
	private void hg(RideState a)
	{
	}

	[Token(Token = "0x6001003")]
	[Address(RVA = "0x2202038", Offset = "0x21FE038", VA = "0x2202038")]
	private void hh()
	{
	}

	[Token(Token = "0x6001004")]
	[Address(RVA = "0x22021D4", Offset = "0x21FE1D4", VA = "0x22021D4")]
	private void hi()
	{
	}

	[Token(Token = "0x6001005")]
	[Address(RVA = "0x22023B8", Offset = "0x21FE3B8", VA = "0x22023B8")]
	public RocketRide()
	{
	}
}
