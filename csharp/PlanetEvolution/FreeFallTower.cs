using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x2000239")]
public class FreeFallTower : MonoBehaviour
{
	[Token(Token = "0x200023A")]
	private enum State
	{
		[Token(Token = "0x4000D05")]
		StayDown,
		[Token(Token = "0x4000D06")]
		DriveUp,
		[Token(Token = "0x4000D07")]
		StayUp,
		[Token(Token = "0x4000D08")]
		FallDown
	}

	[Token(Token = "0x4000CF3")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform gondolaTransform;

	[Token(Token = "0x4000CF4")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private float height;

	[Token(Token = "0x4000CF5")]
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	private float driveUpTime;

	[Token(Token = "0x4000CF6")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private float stayUpTime;

	[Token(Token = "0x4000CF7")]
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	private float fallDownTime;

	[Token(Token = "0x4000CF8")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float stayDownTime;

	[Token(Token = "0x4000CF9")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	[Range(1f, 3f)]
	private float fallAcceleration;

	[Token(Token = "0x4000CFA")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Range(0.1f, 0.95f)]
	private float brakeStart;

	[Token(Token = "0x4000CFB")]
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	[Range(1.1f, 6f)]
	private float brakeStrength;

	[Token(Token = "0x4000CFC")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Vector3 rotationAxis;

	[Token(Token = "0x4000CFD")]
	[FieldOffset(Offset = "0x54")]
	[SerializeField]
	private float rotationSpeed;

	[Token(Token = "0x4000CFE")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private AnimationCurve fallCurve;

	[Token(Token = "0x4000CFF")]
	[FieldOffset(Offset = "0x60")]
	private State ciu;

	[Token(Token = "0x4000D00")]
	[FieldOffset(Offset = "0x64")]
	private Vector3 civ;

	[Token(Token = "0x4000D01")]
	[FieldOffset(Offset = "0x70")]
	private Vector3 ciw;

	[Token(Token = "0x4000D02")]
	[FieldOffset(Offset = "0x7C")]
	private float cix;

	[Token(Token = "0x4000D03")]
	[FieldOffset(Offset = "0x80")]
	private int ciy;

	[Token(Token = "0x6000FE4")]
	[Address(RVA = "0x22006A0", Offset = "0x21FC6A0", VA = "0x22006A0")]
	private void Start()
	{
	}

	[Token(Token = "0x6000FE5")]
	[Address(RVA = "0x2200830", Offset = "0x21FC830", VA = "0x2200830")]
	private void Update()
	{
	}

	[Token(Token = "0x6000FE6")]
	[Address(RVA = "0x2200AFC", Offset = "0x21FCAFC", VA = "0x2200AFC")]
	private void gm(Vector3 a, Vector3 b, float c)
	{
	}

	[Token(Token = "0x6000FE7")]
	[Address(RVA = "0x2200B58", Offset = "0x21FCB58", VA = "0x2200B58")]
	private void gn(float a)
	{
	}

	[Token(Token = "0x6000FE8")]
	[Address(RVA = "0x2200AC4", Offset = "0x21FCAC4", VA = "0x2200AC4")]
	private float gp(float a)
	{
		return default;
	}

	[Token(Token = "0x6000FE9")]
	[Address(RVA = "0x2200CAC", Offset = "0x21FCCAC", VA = "0x2200CAC")]
	private float gq(float a)
	{
		return default;
	}

	[Token(Token = "0x6000FEA")]
	[Address(RVA = "0x2200A70", Offset = "0x21FCA70", VA = "0x2200A70")]
	private void gr(float a, State b)
	{
	}

	[Token(Token = "0x6000FEB")]
	[Address(RVA = "0x2200CE4", Offset = "0x21FCCE4", VA = "0x2200CE4")]
	public FreeFallTower()
	{
	}
}
