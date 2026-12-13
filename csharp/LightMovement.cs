using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200000A")]
public class LightMovement : MonoBehaviour
{
	[Token(Token = "0x4000019")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private float speed;

	[Token(Token = "0x400001A")]
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	private Vector3 offset;

	[Token(Token = "0x400001B")]
	[FieldOffset(Offset = "0x30")]
	private Vector3 startPos;

	[Token(Token = "0x600000C")]
	[Address(RVA = "0x21AA568", Offset = "0x21A6568", VA = "0x21AA568")]
	private void Awake()
	{
	}

	[Token(Token = "0x600000D")]
	[Address(RVA = "0x21AA5A0", Offset = "0x21A65A0", VA = "0x21AA5A0")]
	private void Update()
	{
	}

	[Token(Token = "0x600000E")]
	[Address(RVA = "0x21AA69C", Offset = "0x21A669C", VA = "0x21AA69C")]
	public LightMovement()
	{
	}
}
