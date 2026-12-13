using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200003C")]
public class ExampleSpline : MonoBehaviour
{
	[Token(Token = "0x40000F4")]
	[FieldOffset(Offset = "0x20")]
	public Transform[] trans;

	[Token(Token = "0x40000F5")]
	[FieldOffset(Offset = "0x28")]
	private LTSpline spline;

	[Token(Token = "0x40000F6")]
	[FieldOffset(Offset = "0x30")]
	private GameObject ltLogo;

	[Token(Token = "0x40000F7")]
	[FieldOffset(Offset = "0x38")]
	private GameObject ltLogo2;

	[Token(Token = "0x40000F8")]
	[FieldOffset(Offset = "0x40")]
	private float iter;

	[Token(Token = "0x60000C1")]
	[Address(RVA = "0x21BAB10", Offset = "0x21B6B10", VA = "0x21BAB10")]
	private void Start()
	{
	}

	[Token(Token = "0x60000C2")]
	[Address(RVA = "0x21BAE60", Offset = "0x21B6E60", VA = "0x21BAE60")]
	private void Update()
	{
	}

	[Token(Token = "0x60000C3")]
	[Address(RVA = "0x21BAEF8", Offset = "0x21B6EF8", VA = "0x21BAEF8")]
	private void OnDrawGizmos()
	{
	}

	[Token(Token = "0x60000C4")]
	[Address(RVA = "0x21BAF14", Offset = "0x21B6F14", VA = "0x21BAF14")]
	public ExampleSpline()
	{
	}
}
