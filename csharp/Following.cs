using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000028")]
public class Following : MonoBehaviour
{
	[Token(Token = "0x400009E")]
	[FieldOffset(Offset = "0x20")]
	public Transform planet;

	[Token(Token = "0x400009F")]
	[FieldOffset(Offset = "0x28")]
	public Transform followArrow;

	[Token(Token = "0x40000A0")]
	[FieldOffset(Offset = "0x30")]
	public Transform dude1;

	[Token(Token = "0x40000A1")]
	[FieldOffset(Offset = "0x38")]
	public Transform dude2;

	[Token(Token = "0x40000A2")]
	[FieldOffset(Offset = "0x40")]
	public Transform dude3;

	[Token(Token = "0x40000A3")]
	[FieldOffset(Offset = "0x48")]
	public Transform dude4;

	[Token(Token = "0x40000A4")]
	[FieldOffset(Offset = "0x50")]
	public Transform dude5;

	[Token(Token = "0x40000A5")]
	[FieldOffset(Offset = "0x58")]
	public Transform dude1Title;

	[Token(Token = "0x40000A6")]
	[FieldOffset(Offset = "0x60")]
	public Transform dude2Title;

	[Token(Token = "0x40000A7")]
	[FieldOffset(Offset = "0x68")]
	public Transform dude3Title;

	[Token(Token = "0x40000A8")]
	[FieldOffset(Offset = "0x70")]
	public Transform dude4Title;

	[Token(Token = "0x40000A9")]
	[FieldOffset(Offset = "0x78")]
	public Transform dude5Title;

	[Token(Token = "0x40000AA")]
	[FieldOffset(Offset = "0x80")]
	private Color dude1ColorVelocity;

	[Token(Token = "0x40000AB")]
	[FieldOffset(Offset = "0x90")]
	private Vector3 velocityPos;

	[Token(Token = "0x40000AC")]
	[FieldOffset(Offset = "0x9C")]
	private float fromY;

	[Token(Token = "0x40000AD")]
	[FieldOffset(Offset = "0xA0")]
	private float velocityY;

	[Token(Token = "0x40000AE")]
	[FieldOffset(Offset = "0xA4")]
	private Vector3 fromVec3;

	[Token(Token = "0x40000AF")]
	[FieldOffset(Offset = "0xB0")]
	private Vector3 velocityVec3;

	[Token(Token = "0x40000B0")]
	[FieldOffset(Offset = "0xBC")]
	private Color fromColor;

	[Token(Token = "0x40000B1")]
	[FieldOffset(Offset = "0xCC")]
	private Color velocityColor;

	[Token(Token = "0x600007D")]
	[Address(RVA = "0x21B3B40", Offset = "0x21AFB40", VA = "0x21B3B40")]
	private void Start()
	{
	}

	[Token(Token = "0x600007E")]
	[Address(RVA = "0x21B4078", Offset = "0x21B0078", VA = "0x21B4078")]
	private void Update()
	{
	}

	[Token(Token = "0x600007F")]
	[Address(RVA = "0x21B435C", Offset = "0x21B035C", VA = "0x21B435C")]
	private void moveArrow()
	{
	}

	[Token(Token = "0x6000080")]
	[Address(RVA = "0x21B44C4", Offset = "0x21B04C4", VA = "0x21B44C4")]
	public Following()
	{
	}
}
