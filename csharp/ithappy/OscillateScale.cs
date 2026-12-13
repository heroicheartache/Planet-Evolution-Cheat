using Il2CppDummyDll;
using UnityEngine;

namespace ithappy;

[Token(Token = "0x2000147")]
public class OscillateScale : MonoBehaviour
{
	[Token(Token = "0x40007F6")]
	[FieldOffset(Offset = "0x20")]
	public Vector3 scaleAxis;

	[Token(Token = "0x40007F7")]
	[FieldOffset(Offset = "0x2C")]
	public float scaleFactor;

	[Token(Token = "0x40007F8")]
	[FieldOffset(Offset = "0x30")]
	public float duration;

	[Token(Token = "0x40007F9")]
	[FieldOffset(Offset = "0x34")]
	public bool useRandomDelay;

	[Token(Token = "0x40007FA")]
	[FieldOffset(Offset = "0x38")]
	public float maxRandomDelay;

	[Token(Token = "0x40007FB")]
	[FieldOffset(Offset = "0x3C")]
	private Vector3 startScale;

	[Token(Token = "0x40007FC")]
	[FieldOffset(Offset = "0x48")]
	private float timeElapsed;

	[Token(Token = "0x40007FD")]
	[FieldOffset(Offset = "0x4C")]
	private bool isReversing;

	[Token(Token = "0x40007FE")]
	[FieldOffset(Offset = "0x50")]
	private float randomDelay;

	[Token(Token = "0x600094E")]
	[Address(RVA = "0x2490008", Offset = "0x248C008", VA = "0x2490008")]
	private void Start()
	{
	}

	[Token(Token = "0x600094F")]
	[Address(RVA = "0x249005C", Offset = "0x248C05C", VA = "0x249005C")]
	private void Update()
	{
	}

	[Token(Token = "0x6000950")]
	[Address(RVA = "0x2490278", Offset = "0x248C278", VA = "0x2490278")]
	private float EaseInOut(float t)
	{
		return default;
	}

	[Token(Token = "0x6000951")]
	[Address(RVA = "0x24902D4", Offset = "0x248C2D4", VA = "0x24902D4")]
	public OscillateScale()
	{
	}
}
