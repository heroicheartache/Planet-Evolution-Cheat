using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x200023B")]
public class LoopingRide : MonoBehaviour
{
	[Token(Token = "0x200023C")]
	private enum State
	{
		[Token(Token = "0x4000D2E")]
		SwingBuildUp,
		[Token(Token = "0x4000D2F")]
		BuildUpLoop,
		[Token(Token = "0x4000D30")]
		FullLooping,
		[Token(Token = "0x4000D31")]
		SwingingOut,
		[Token(Token = "0x4000D32")]
		StandingStill
	}

	[Token(Token = "0x4000D09")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform rotatingParent;

	[Token(Token = "0x4000D0A")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Vector3 rotationAxis;

	[Token(Token = "0x4000D0B")]
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	private float swingMotorForce;

	[Token(Token = "0x4000D0C")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float buildUpMotorForce;

	[Token(Token = "0x4000D0D")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	private float loopMotorForce;

	[Token(Token = "0x4000D0E")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private float gravityForce;

	[Token(Token = "0x4000D0F")]
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	private float drag;

	[Token(Token = "0x4000D10")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private float swingingOutDragAddedPerDirectionChange;

	[Token(Token = "0x4000D11")]
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	private float downhillGravityMultiplier;

	[Token(Token = "0x4000D12")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private float uphillGravityMultiplier;

	[Token(Token = "0x4000D13")]
	[FieldOffset(Offset = "0x54")]
	[SerializeField]
	private float startSpeed;

	[Token(Token = "0x4000D14")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private float maxSpeed;

	[Token(Token = "0x4000D15")]
	[FieldOffset(Offset = "0x5C")]
	[SerializeField]
	private float minBuildUpStartSpeed;

	[Token(Token = "0x4000D16")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private float targetLoopSpeed;

	[Token(Token = "0x4000D17")]
	[FieldOffset(Offset = "0x64")]
	[SerializeField]
	private float loopSpeedTolerance;

	[Token(Token = "0x4000D18")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private float buildUpStartAngleWindow;

	[Token(Token = "0x4000D19")]
	[FieldOffset(Offset = "0x6C")]
	[SerializeField]
	private float backwardLimitStartAngle;

	[Token(Token = "0x4000D1A")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private float maxBackwardAngle;

	[Token(Token = "0x4000D1B")]
	[FieldOffset(Offset = "0x74")]
	[SerializeField]
	private float backwardSpeedSafety;

	[Token(Token = "0x4000D1C")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private int minFullLoops;

	[Token(Token = "0x4000D1D")]
	[FieldOffset(Offset = "0x7C")]
	[SerializeField]
	private int maxFullLoops;

	[Token(Token = "0x4000D1E")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private float stopThresholdSpeed;

	[Token(Token = "0x4000D1F")]
	[FieldOffset(Offset = "0x84")]
	[SerializeField]
	private float stopAngleThreshold;

	[Token(Token = "0x4000D20")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	private float standStillTime;

	[Token(Token = "0x4000D21")]
	[FieldOffset(Offset = "0x8C")]
	[SerializeField]
	private float returnToZeroSpeed;

	[Token(Token = "0x4000D22")]
	[FieldOffset(Offset = "0x90")]
	private float ciz;

	[Token(Token = "0x4000D23")]
	[FieldOffset(Offset = "0x94")]
	private float cja;

	[Token(Token = "0x4000D24")]
	[FieldOffset(Offset = "0x98")]
	private float cjb;

	[Token(Token = "0x4000D25")]
	[FieldOffset(Offset = "0x9C")]
	private int cjc;

	[Token(Token = "0x4000D26")]
	[FieldOffset(Offset = "0xA0")]
	private int cjd;

	[Token(Token = "0x4000D27")]
	[FieldOffset(Offset = "0xA4")]
	private int cje;

	[Token(Token = "0x4000D28")]
	[FieldOffset(Offset = "0xA8")]
	private float cjf;

	[Token(Token = "0x4000D29")]
	[FieldOffset(Offset = "0xAC")]
	private float cjg;

	[Token(Token = "0x4000D2A")]
	[FieldOffset(Offset = "0xB0")]
	private float cjh;

	[Token(Token = "0x4000D2B")]
	[FieldOffset(Offset = "0xB4")]
	private bool cji;

	[Token(Token = "0x4000D2C")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private State state;

	[Token(Token = "0x6000FEC")]
	[Address(RVA = "0x2200D74", Offset = "0x21FCD74", VA = "0x2200D74")]
	private void Start()
	{
	}

	[Token(Token = "0x6000FED")]
	[Address(RVA = "0x2200E0C", Offset = "0x21FCE0C", VA = "0x2200E0C")]
	private void Update()
	{
	}

	[Token(Token = "0x6000FEE")]
	[Address(RVA = "0x2200DC0", Offset = "0x21FCDC0", VA = "0x2200DC0")]
	private void gs()
	{
	}

	[Token(Token = "0x6000FEF")]
	[Address(RVA = "0x2200E58", Offset = "0x21FCE58", VA = "0x2200E58")]
	private void gt(float a)
	{
	}

	[Token(Token = "0x6000FF0")]
	[Address(RVA = "0x2201184", Offset = "0x21FD184", VA = "0x2201184")]
	private void gu(float a)
	{
	}

	[Token(Token = "0x6000FF1")]
	[Address(RVA = "0x22015EC", Offset = "0x21FD5EC", VA = "0x22015EC")]
	private void gv()
	{
	}

	[Token(Token = "0x6000FF2")]
	[Address(RVA = "0x22016F8", Offset = "0x21FD6F8", VA = "0x22016F8")]
	private float gw(float a, float b)
	{
		return default;
	}

	[Token(Token = "0x6000FF3")]
	[Address(RVA = "0x22012F4", Offset = "0x21FD2F4", VA = "0x22012F4")]
	private void gx()
	{
	}

	[Token(Token = "0x6000FF4")]
	[Address(RVA = "0x220141C", Offset = "0x21FD41C", VA = "0x220141C")]
	private void gy()
	{
	}

	[Token(Token = "0x6000FF5")]
	[Address(RVA = "0x2201590", Offset = "0x21FD590", VA = "0x2201590")]
	private float gz(float a)
	{
		return default;
	}

	[Token(Token = "0x6000FF6")]
	[Address(RVA = "0x2201780", Offset = "0x21FD780", VA = "0x2201780")]
	public LoopingRide()
	{
	}
}
