using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x200023D")]
public class PendulumRide : MonoBehaviour
{
	[Token(Token = "0x200023E")]
	private enum State
	{
		[Token(Token = "0x4000D45")]
		BuildUp,
		[Token(Token = "0x4000D46")]
		Holding,
		[Token(Token = "0x4000D47")]
		SlowingDown,
		[Token(Token = "0x4000D48")]
		StandingStill
	}

	[Token(Token = "0x4000D33")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform swingArm;

	[Token(Token = "0x4000D34")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Transform gondola;

	[Token(Token = "0x4000D35")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private float maxSwingAngle;

	[Token(Token = "0x4000D36")]
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	private float swingFrequency;

	[Token(Token = "0x4000D37")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float buildUpTime;

	[Token(Token = "0x4000D38")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	private float holdSwingTime;

	[Token(Token = "0x4000D39")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private float slowDownTime;

	[Token(Token = "0x4000D3A")]
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	private float standStillTime;

	[Token(Token = "0x4000D3B")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private float minGondolaSpeed;

	[Token(Token = "0x4000D3C")]
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	private float maxGondolaSpeed;

	[Token(Token = "0x4000D3D")]
	[FieldOffset(Offset = "0x50")]
	private Quaternion cjj;

	[Token(Token = "0x4000D3E")]
	[FieldOffset(Offset = "0x60")]
	private float cjk;

	[Token(Token = "0x4000D3F")]
	[FieldOffset(Offset = "0x64")]
	private float cjl;

	[Token(Token = "0x4000D40")]
	[FieldOffset(Offset = "0x68")]
	private float cjm;

	[Token(Token = "0x4000D41")]
	[FieldOffset(Offset = "0x6C")]
	private float cjn;

	[Token(Token = "0x4000D42")]
	[FieldOffset(Offset = "0x70")]
	private float cjo;

	[Token(Token = "0x4000D43")]
	[FieldOffset(Offset = "0x74")]
	private State cjp;

	[Token(Token = "0x6000FF7")]
	[Address(RVA = "0x220183C", Offset = "0x21FD83C", VA = "0x220183C")]
	private void Start()
	{
	}

	[Token(Token = "0x6000FF8")]
	[Address(RVA = "0x2201928", Offset = "0x21FD928", VA = "0x2201928")]
	private void Update()
	{
	}

	[Token(Token = "0x6000FF9")]
	[Address(RVA = "0x22018CC", Offset = "0x21FD8CC", VA = "0x22018CC")]
	private void ha()
	{
	}

	[Token(Token = "0x6000FFA")]
	[Address(RVA = "0x220196C", Offset = "0x21FD96C", VA = "0x220196C")]
	private void hb(float a)
	{
	}

	[Token(Token = "0x6000FFB")]
	[Address(RVA = "0x2201B94", Offset = "0x21FDB94", VA = "0x2201B94")]
	private void hc()
	{
	}

	[Token(Token = "0x6000FFC")]
	[Address(RVA = "0x2201CF8", Offset = "0x21FDCF8", VA = "0x2201CF8")]
	private void hd(float a)
	{
	}

	[Token(Token = "0x6000FFD")]
	[Address(RVA = "0x2201DB8", Offset = "0x21FDDB8", VA = "0x2201DB8")]
	private void he(State a)
	{
	}

	[Token(Token = "0x6000FFE")]
	[Address(RVA = "0x2201DC8", Offset = "0x21FDDC8", VA = "0x2201DC8")]
	public PendulumRide()
	{
	}
}
