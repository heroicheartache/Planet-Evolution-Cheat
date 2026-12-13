using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200001F")]
public class RotateSimple : MonoBehaviour
{
	[Token(Token = "0x4000076")]
	[FieldOffset(Offset = "0x20")]
	public bool randomizeAxisOnStart;

	[Token(Token = "0x4000077")]
	[FieldOffset(Offset = "0x24")]
	public Vector3 axis;

	[Token(Token = "0x4000078")]
	[FieldOffset(Offset = "0x30")]
	public float speed;

	[Token(Token = "0x6000056")]
	[Address(RVA = "0x21B04AC", Offset = "0x21AC4AC", VA = "0x21B04AC")]
	private void Start()
	{
	}

	[Token(Token = "0x6000057")]
	[Address(RVA = "0x21B04C0", Offset = "0x21AC4C0", VA = "0x21B04C0")]
	public void RandomizeAxis()
	{
	}

	[Token(Token = "0x6000058")]
	[Address(RVA = "0x21B05F0", Offset = "0x21AC5F0", VA = "0x21B05F0")]
	private void Update()
	{
	}

	[Token(Token = "0x6000059")]
	[Address(RVA = "0x21B070C", Offset = "0x21AC70C", VA = "0x21B070C")]
	public RotateSimple()
	{
	}
}
