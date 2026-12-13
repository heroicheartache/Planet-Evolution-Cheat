using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x2000232")]
public class AirplaneRide : MonoBehaviour
{
	[Token(Token = "0x2000233")]
	private enum State
	{
		[Token(Token = "0x4000CB6")]
		Accelerating,
		[Token(Token = "0x4000CB7")]
		Holding,
		[Token(Token = "0x4000CB8")]
		Decelerating,
		[Token(Token = "0x4000CB9")]
		StandingStill
	}

	[Token(Token = "0x4000CA3")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform rotatingParent;

	[Token(Token = "0x4000CA4")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Transform[] arms;

	[Token(Token = "0x4000CA5")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private float maxRotationSpeed;

	[Token(Token = "0x4000CA6")]
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	private float accelerationTime;

	[Token(Token = "0x4000CA7")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float holdTime;

	[Token(Token = "0x4000CA8")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	private float decelerationTime;

	[Token(Token = "0x4000CA9")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private float standStillTime;

	[Token(Token = "0x4000CAA")]
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	private float maxArmAngle;

	[Token(Token = "0x4000CAB")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private float minChangeInterval;

	[Token(Token = "0x4000CAC")]
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	private float maxChangeInterval;

	[Token(Token = "0x4000CAD")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private float armMoveSmoothness;

	[Token(Token = "0x4000CAE")]
	[FieldOffset(Offset = "0x54")]
	private float chy;

	[Token(Token = "0x4000CAF")]
	[FieldOffset(Offset = "0x58")]
	private float chz;

	[Token(Token = "0x4000CB0")]
	[FieldOffset(Offset = "0x5C")]
	private float cia;

	[Token(Token = "0x4000CB1")]
	[FieldOffset(Offset = "0x60")]
	private float[] cib;

	[Token(Token = "0x4000CB2")]
	[FieldOffset(Offset = "0x68")]
	private float[] cic;

	[Token(Token = "0x4000CB3")]
	[FieldOffset(Offset = "0x70")]
	private float[] cid;

	[Token(Token = "0x4000CB4")]
	[FieldOffset(Offset = "0x78")]
	private State cie;

	[Token(Token = "0x6000FC8")]
	[Address(RVA = "0x21FEDEC", Offset = "0x21FADEC", VA = "0x21FEDEC")]
	private void Start()
	{
	}

	[Token(Token = "0x6000FC9")]
	[Address(RVA = "0x21FEFF8", Offset = "0x21FAFF8", VA = "0x21FEFF8")]
	private void Update()
	{
	}

	[Token(Token = "0x6000FCA")]
	[Address(RVA = "0x21FF040", Offset = "0x21FB040", VA = "0x21FF040")]
	private void fw(float a)
	{
	}

	[Token(Token = "0x6000FCB")]
	[Address(RVA = "0x21FF23C", Offset = "0x21FB23C", VA = "0x21FF23C")]
	private void fx(float a)
	{
	}

	[Token(Token = "0x6000FCC")]
	[Address(RVA = "0x21FF274", Offset = "0x21FB274", VA = "0x21FF274")]
	private void fy(float a)
	{
	}

	[Token(Token = "0x6000FCD")]
	[Address(RVA = "0x21FEEF8", Offset = "0x21FAEF8", VA = "0x21FEEF8")]
	private void fz(int a)
	{
	}

	[Token(Token = "0x6000FCE")]
	[Address(RVA = "0x21FF45C", Offset = "0x21FB45C", VA = "0x21FF45C")]
	private void ga(State a)
	{
	}

	[Token(Token = "0x6000FCF")]
	[Address(RVA = "0x21FF46C", Offset = "0x21FB46C", VA = "0x21FF46C")]
	public AirplaneRide()
	{
	}
}
