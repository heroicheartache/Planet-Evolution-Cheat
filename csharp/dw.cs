using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000319")]
public class dw : MonoBehaviour
{
	[Token(Token = "0x400135D")]
	[FieldOffset(Offset = "0x20")]
	public Transform RotationTransform;

	[Token(Token = "0x400135E")]
	[FieldOffset(Offset = "0x28")]
	public Vector3 RotationAxis;

	[Token(Token = "0x400135F")]
	[FieldOffset(Offset = "0x34")]
	public float Speed;

	[Token(Token = "0x6001AA4")]
	[Address(RVA = "0x22F5D6C", Offset = "0x22F1D6C", VA = "0x22F5D6C")]
	public dw()
	{
	}

	[Token(Token = "0x6001AA5")]
	[Address(RVA = "0x22F5D78", Offset = "0x22F1D78", VA = "0x22F5D78")]
	private void Update()
	{
	}
}
