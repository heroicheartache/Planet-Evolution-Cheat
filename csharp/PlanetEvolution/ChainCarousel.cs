using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x2000236")]
public class ChainCarousel : MonoBehaviour
{
	[Token(Token = "0x2000237")]
	private enum State
	{
		[Token(Token = "0x4000CE7")]
		Accelerating,
		[Token(Token = "0x4000CE8")]
		Holding,
		[Token(Token = "0x4000CE9")]
		Decelerating,
		[Token(Token = "0x4000CEA")]
		StandingStill
	}

	[Token(Token = "0x4000CD2")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform centerPole;

	[Token(Token = "0x4000CD3")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Transform topDisc;

	[Token(Token = "0x4000CD4")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Transform[] seats;

	[Token(Token = "0x4000CD5")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float discSpeed;

	[Token(Token = "0x4000CD6")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	private float poleSpeedMultiplier;

	[Token(Token = "0x4000CD7")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private float maxSeatZRotation;

	[Token(Token = "0x4000CD8")]
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	private float tiltSmoothness;

	[Token(Token = "0x4000CD9")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private float swingAmount;

	[Token(Token = "0x4000CDA")]
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	private float swingSpeed;

	[Token(Token = "0x4000CDB")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private float randomSpeedOffset;

	[Token(Token = "0x4000CDC")]
	[FieldOffset(Offset = "0x54")]
	[SerializeField]
	private float accelerationTime;

	[Token(Token = "0x4000CDD")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private float holdTime;

	[Token(Token = "0x4000CDE")]
	[FieldOffset(Offset = "0x5C")]
	[SerializeField]
	private float decelerationTime;

	[Token(Token = "0x4000CDF")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private float standStillTime;

	[Token(Token = "0x4000CE0")]
	[FieldOffset(Offset = "0x68")]
	private Quaternion[] cim;

	[Token(Token = "0x4000CE1")]
	[FieldOffset(Offset = "0x70")]
	private float[] cin;

	[Token(Token = "0x4000CE2")]
	[FieldOffset(Offset = "0x78")]
	private float[] cio;

	[Token(Token = "0x4000CE3")]
	[FieldOffset(Offset = "0x80")]
	private float cip;

	[Token(Token = "0x4000CE4")]
	[FieldOffset(Offset = "0x84")]
	private float ciq;

	[Token(Token = "0x4000CE5")]
	[FieldOffset(Offset = "0x88")]
	private State cir;

	[Token(Token = "0x6000FD7")]
	[Address(RVA = "0x21FFB20", Offset = "0x21FBB20", VA = "0x21FFB20")]
	private void Start()
	{
	}

	[Token(Token = "0x6000FD8")]
	[Address(RVA = "0x21FFD00", Offset = "0x21FBD00", VA = "0x21FFD00")]
	private void Update()
	{
	}

	[Token(Token = "0x6000FD9")]
	[Address(RVA = "0x21FFD48", Offset = "0x21FBD48", VA = "0x21FFD48")]
	private void gf()
	{
	}

	[Token(Token = "0x6000FDA")]
	[Address(RVA = "0x21FFEC4", Offset = "0x21FBEC4", VA = "0x21FFEC4")]
	private void gg()
	{
	}

	[Token(Token = "0x6000FDB")]
	[Address(RVA = "0x21FFFE0", Offset = "0x21FBFE0", VA = "0x21FFFE0")]
	private void gh()
	{
	}

	[Token(Token = "0x6000FDC")]
	[Address(RVA = "0x22002AC", Offset = "0x21FC2AC", VA = "0x22002AC")]
	private void gi(State a)
	{
	}

	[Token(Token = "0x6000FDD")]
	[Address(RVA = "0x22002BC", Offset = "0x21FC2BC", VA = "0x22002BC")]
	public ChainCarousel()
	{
	}
}
