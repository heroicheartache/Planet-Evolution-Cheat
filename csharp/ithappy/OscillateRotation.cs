using Il2CppDummyDll;
using UnityEngine;

namespace ithappy;

[Token(Token = "0x2000146")]
public class OscillateRotation : MonoBehaviour
{
	[Token(Token = "0x40007ED")]
	[FieldOffset(Offset = "0x20")]
	public Vector3 rotationAxis;

	[Token(Token = "0x40007EE")]
	[FieldOffset(Offset = "0x2C")]
	public float rotationAngle;

	[Token(Token = "0x40007EF")]
	[FieldOffset(Offset = "0x30")]
	public float duration;

	[Token(Token = "0x40007F0")]
	[FieldOffset(Offset = "0x34")]
	public bool useRandomDelay;

	[Token(Token = "0x40007F1")]
	[FieldOffset(Offset = "0x38")]
	public float maxRandomDelay;

	[Token(Token = "0x40007F2")]
	[FieldOffset(Offset = "0x3C")]
	private Quaternion startRotation;

	[Token(Token = "0x40007F3")]
	[FieldOffset(Offset = "0x4C")]
	private float timeElapsed;

	[Token(Token = "0x40007F4")]
	[FieldOffset(Offset = "0x50")]
	private bool isReversing;

	[Token(Token = "0x40007F5")]
	[FieldOffset(Offset = "0x54")]
	private float randomDelay;

	[Token(Token = "0x600094A")]
	[Address(RVA = "0x248FCF8", Offset = "0x248BCF8", VA = "0x248FCF8")]
	private void Start()
	{
	}

	[Token(Token = "0x600094B")]
	[Address(RVA = "0x248FD4C", Offset = "0x248BD4C", VA = "0x248FD4C")]
	private void Update()
	{
	}

	[Token(Token = "0x600094C")]
	[Address(RVA = "0x248FF30", Offset = "0x248BF30", VA = "0x248FF30")]
	private float EaseInOut(float t)
	{
		return default;
	}

	[Token(Token = "0x600094D")]
	[Address(RVA = "0x248FF8C", Offset = "0x248BF8C", VA = "0x248FF8C")]
	public OscillateRotation()
	{
	}
}
