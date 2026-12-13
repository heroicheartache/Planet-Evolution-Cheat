using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000009")]
public class PlayerMoving : MonoBehaviour
{
	[Token(Token = "0x4000011")]
	[FieldOffset(Offset = "0x20")]
	public ControlMode controlMode;

	[Token(Token = "0x4000012")]
	[FieldOffset(Offset = "0x24")]
	public float maxSpeed;

	[Token(Token = "0x4000013")]
	[FieldOffset(Offset = "0x28")]
	public float acceleration;

	[Token(Token = "0x4000014")]
	[FieldOffset(Offset = "0x2C")]
	public float rotationSpeed;

	[Token(Token = "0x4000015")]
	[FieldOffset(Offset = "0x30")]
	public bool attachCamera;

	[Token(Token = "0x4000016")]
	[FieldOffset(Offset = "0x31")]
	public bool rotateCameraWithPlayer;

	[Token(Token = "0x4000017")]
	[FieldOffset(Offset = "0x38")]
	private Transform mainCamera;

	[Token(Token = "0x4000018")]
	[FieldOffset(Offset = "0x40")]
	private float speed;

	[Token(Token = "0x6000009")]
	[Address(RVA = "0x21AA1DC", Offset = "0x21A61DC", VA = "0x21AA1DC")]
	private void Start()
	{
	}

	[Token(Token = "0x600000A")]
	[Address(RVA = "0x21AA210", Offset = "0x21A6210", VA = "0x21AA210")]
	private void Update()
	{
	}

	[Token(Token = "0x600000B")]
	[Address(RVA = "0x21AA55C", Offset = "0x21A655C", VA = "0x21AA55C")]
	public PlayerMoving()
	{
	}
}
