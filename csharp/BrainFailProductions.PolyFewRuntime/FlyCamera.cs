using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFewRuntime;

[Token(Token = "0x20000C3")]
public class FlyCamera : MonoBehaviour
{
	[Token(Token = "0x40004A7")]
	[FieldOffset(Offset = "0x20")]
	public Transform target;

	[Token(Token = "0x40004A8")]
	[FieldOffset(Offset = "0x28")]
	public float distance;

	[Token(Token = "0x40004A9")]
	[FieldOffset(Offset = "0x2C")]
	public float xSpeed;

	[Token(Token = "0x40004AA")]
	[FieldOffset(Offset = "0x30")]
	public float ySpeed;

	[Token(Token = "0x40004AB")]
	[FieldOffset(Offset = "0x34")]
	public float panSpeed;

	[Token(Token = "0x40004AC")]
	[FieldOffset(Offset = "0x38")]
	public float yMinLimit;

	[Token(Token = "0x40004AD")]
	[FieldOffset(Offset = "0x3C")]
	public float yMaxLimit;

	[Token(Token = "0x40004AE")]
	[FieldOffset(Offset = "0x40")]
	public float distanceMin;

	[Token(Token = "0x40004AF")]
	[FieldOffset(Offset = "0x44")]
	public float distanceMax;

	[Token(Token = "0x40004B0")]
	[FieldOffset(Offset = "0x48")]
	private Rigidbody rigidbody;

	[Token(Token = "0x40004B1")]
	[FieldOffset(Offset = "0x50")]
	private float x;

	[Token(Token = "0x40004B2")]
	[FieldOffset(Offset = "0x54")]
	private float y;

	[Token(Token = "0x40004B3")]
	[FieldOffset(Offset = "0x0")]
	public static bool deactivated;

	[Token(Token = "0x60006C0")]
	[Address(RVA = "0x245B2D0", Offset = "0x24572D0", VA = "0x245B2D0")]
	private void Start()
	{
	}

	[Token(Token = "0x60006C1")]
	[Address(RVA = "0x245B3A8", Offset = "0x24573A8", VA = "0x245B3A8")]
	private void Update()
	{
	}

	[Token(Token = "0x60006C2")]
	[Address(RVA = "0x245B6FC", Offset = "0x24576FC", VA = "0x245B6FC")]
	public static float ClampAngle(float angle, float min, float max)
	{
		return default;
	}

	[Token(Token = "0x60006C3")]
	[Address(RVA = "0x245B73C", Offset = "0x245773C", VA = "0x245B73C")]
	public FlyCamera()
	{
	}
}
