using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200003D")]
public class PathSpline2d : MonoBehaviour
{
	[Token(Token = "0x40000F9")]
	[FieldOffset(Offset = "0x20")]
	public Transform[] cubes;

	[Token(Token = "0x40000FA")]
	[FieldOffset(Offset = "0x28")]
	public GameObject dude1;

	[Token(Token = "0x40000FB")]
	[FieldOffset(Offset = "0x30")]
	public GameObject dude2;

	[Token(Token = "0x40000FC")]
	[FieldOffset(Offset = "0x38")]
	private LTSpline visualizePath;

	[Token(Token = "0x60000C5")]
	[Address(RVA = "0x21BAF20", Offset = "0x21B6F20", VA = "0x21BAF20")]
	private void Start()
	{
	}

	[Token(Token = "0x60000C6")]
	[Address(RVA = "0x21BB158", Offset = "0x21B7158", VA = "0x21BB158")]
	private void OnDrawGizmos()
	{
	}

	[Token(Token = "0x60000C7")]
	[Address(RVA = "0x21BB1A4", Offset = "0x21B71A4", VA = "0x21BB1A4")]
	public PathSpline2d()
	{
	}
}
