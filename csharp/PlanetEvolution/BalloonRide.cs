using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x2000234")]
public class BalloonRide : MonoBehaviour
{
	[Token(Token = "0x2000235")]
	private enum State
	{
		[Token(Token = "0x4000CCE")]
		Accelerating,
		[Token(Token = "0x4000CCF")]
		Holding,
		[Token(Token = "0x4000CD0")]
		Decelerating,
		[Token(Token = "0x4000CD1")]
		StandingStill
	}

	[Token(Token = "0x4000CBA")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform rotatingParent;

	[Token(Token = "0x4000CBB")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Transform[] balloons;

	[Token(Token = "0x4000CBC")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private float maxRotationSpeed;

	[Token(Token = "0x4000CBD")]
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	private float accelerationTime;

	[Token(Token = "0x4000CBE")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float holdTime;

	[Token(Token = "0x4000CBF")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	private float decelerationTime;

	[Token(Token = "0x4000CC0")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private float standStillTime;

	[Token(Token = "0x4000CC1")]
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	private float maxOutwardXAngle;

	[Token(Token = "0x4000CC2")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private float tiltSmoothness;

	[Token(Token = "0x4000CC3")]
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	private float swingAmount;

	[Token(Token = "0x4000CC4")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private float swingSpeed;

	[Token(Token = "0x4000CC5")]
	[FieldOffset(Offset = "0x54")]
	[SerializeField]
	private float randomSwingSpeedOffset;

	[Token(Token = "0x4000CC6")]
	[FieldOffset(Offset = "0x58")]
	private float cif;

	[Token(Token = "0x4000CC7")]
	[FieldOffset(Offset = "0x5C")]
	private float cig;

	[Token(Token = "0x4000CC8")]
	[FieldOffset(Offset = "0x60")]
	private Quaternion[] cih;

	[Token(Token = "0x4000CC9")]
	[FieldOffset(Offset = "0x68")]
	private float[] cii;

	[Token(Token = "0x4000CCA")]
	[FieldOffset(Offset = "0x70")]
	private float[] cij;

	[Token(Token = "0x4000CCB")]
	[FieldOffset(Offset = "0x78")]
	private float[] cik;

	[Token(Token = "0x4000CCC")]
	[FieldOffset(Offset = "0x80")]
	private State cil;

	[Token(Token = "0x6000FD0")]
	[Address(RVA = "0x21FF494", Offset = "0x21FB494", VA = "0x21FF494")]
	private void Start()
	{
	}

	[Token(Token = "0x6000FD1")]
	[Address(RVA = "0x21FF6BC", Offset = "0x21FB6BC", VA = "0x21FF6BC")]
	private void Update()
	{
	}

	[Token(Token = "0x6000FD2")]
	[Address(RVA = "0x21FF704", Offset = "0x21FB704", VA = "0x21FF704")]
	private void gb(float a)
	{
	}

	[Token(Token = "0x6000FD3")]
	[Address(RVA = "0x21FF84C", Offset = "0x21FB84C", VA = "0x21FF84C")]
	private void gc(float a)
	{
	}

	[Token(Token = "0x6000FD4")]
	[Address(RVA = "0x21FF884", Offset = "0x21FB884", VA = "0x21FF884")]
	private void gd(float a)
	{
	}

	[Token(Token = "0x6000FD5")]
	[Address(RVA = "0x21FFAE4", Offset = "0x21FBAE4", VA = "0x21FFAE4")]
	private void ge(State a)
	{
	}

	[Token(Token = "0x6000FD6")]
	[Address(RVA = "0x21FFAF4", Offset = "0x21FBAF4", VA = "0x21FFAF4")]
	public BalloonRide()
	{
	}
}
