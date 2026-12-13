using Il2CppDummyDll;
using UnityEngine;

namespace ithappy;

[Token(Token = "0x2000145")]
public class OscillatePosition : MonoBehaviour
{
	[Token(Token = "0x40007E4")]
	[FieldOffset(Offset = "0x20")]
	public Vector3 moveAxis;

	[Token(Token = "0x40007E5")]
	[FieldOffset(Offset = "0x2C")]
	public float moveDistance;

	[Token(Token = "0x40007E6")]
	[FieldOffset(Offset = "0x30")]
	public float duration;

	[Token(Token = "0x40007E7")]
	[FieldOffset(Offset = "0x34")]
	public bool useRandomDelay;

	[Token(Token = "0x40007E8")]
	[FieldOffset(Offset = "0x38")]
	public float maxRandomDelay;

	[Token(Token = "0x40007E9")]
	[FieldOffset(Offset = "0x3C")]
	private Vector3 startPosition;

	[Token(Token = "0x40007EA")]
	[FieldOffset(Offset = "0x48")]
	private float timeElapsed;

	[Token(Token = "0x40007EB")]
	[FieldOffset(Offset = "0x4C")]
	private bool isReversing;

	[Token(Token = "0x40007EC")]
	[FieldOffset(Offset = "0x50")]
	private float randomDelay;

	[Token(Token = "0x6000946")]
	[Address(RVA = "0x248F9C0", Offset = "0x248B9C0", VA = "0x248F9C0")]
	private void Start()
	{
	}

	[Token(Token = "0x6000947")]
	[Address(RVA = "0x248FA14", Offset = "0x248BA14", VA = "0x248FA14")]
	private void Update()
	{
	}

	[Token(Token = "0x6000948")]
	[Address(RVA = "0x248FC24", Offset = "0x248BC24", VA = "0x248FC24")]
	private float EaseInOut(float t)
	{
		return default;
	}

	[Token(Token = "0x6000949")]
	[Address(RVA = "0x248FC80", Offset = "0x248BC80", VA = "0x248FC80")]
	public OscillatePosition()
	{
	}
}
