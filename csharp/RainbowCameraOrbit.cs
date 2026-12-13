using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000020")]
public class RainbowCameraOrbit : MonoBehaviour
{
	[Token(Token = "0x4000079")]
	[FieldOffset(Offset = "0x20")]
	public Transform target;

	[Token(Token = "0x400007A")]
	[FieldOffset(Offset = "0x28")]
	public float distance;

	[Token(Token = "0x400007B")]
	[FieldOffset(Offset = "0x2C")]
	public float xSpeed;

	[Token(Token = "0x400007C")]
	[FieldOffset(Offset = "0x30")]
	public float ySpeed;

	[Token(Token = "0x400007D")]
	[FieldOffset(Offset = "0x34")]
	public float yMinLimit;

	[Token(Token = "0x400007E")]
	[FieldOffset(Offset = "0x38")]
	public float yMaxLimit;

	[Token(Token = "0x400007F")]
	[FieldOffset(Offset = "0x3C")]
	public float distanceMin;

	[Token(Token = "0x4000080")]
	[FieldOffset(Offset = "0x40")]
	public float distanceMax;

	[Token(Token = "0x4000081")]
	[FieldOffset(Offset = "0x44")]
	public float smoothTime;

	[Token(Token = "0x4000082")]
	[FieldOffset(Offset = "0x48")]
	private float rotationYAxis;

	[Token(Token = "0x4000083")]
	[FieldOffset(Offset = "0x4C")]
	private float rotationXAxis;

	[Token(Token = "0x4000084")]
	[FieldOffset(Offset = "0x50")]
	private float velocityX;

	[Token(Token = "0x4000085")]
	[FieldOffset(Offset = "0x54")]
	private float velocityY;

	[Token(Token = "0x600005A")]
	[Address(RVA = "0x21B0720", Offset = "0x21AC720", VA = "0x21B0720")]
	private void Start()
	{
	}

	[Token(Token = "0x600005B")]
	[Address(RVA = "0x21B07F8", Offset = "0x21AC7F8", VA = "0x21B07F8")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x600005C")]
	[Address(RVA = "0x21B0BAC", Offset = "0x21ACBAC", VA = "0x21B0BAC")]
	public static float ClampAngle(float angle, float min, float max)
	{
		return default;
	}

	[Token(Token = "0x600005D")]
	[Address(RVA = "0x21B0BEC", Offset = "0x21ACBEC", VA = "0x21B0BEC")]
	public RainbowCameraOrbit()
	{
	}
}
