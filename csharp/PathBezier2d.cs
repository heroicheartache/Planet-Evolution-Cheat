using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200003B")]
public class PathBezier2d : MonoBehaviour
{
	[Token(Token = "0x40000F0")]
	[FieldOffset(Offset = "0x20")]
	public Transform[] cubes;

	[Token(Token = "0x40000F1")]
	[FieldOffset(Offset = "0x28")]
	public GameObject dude1;

	[Token(Token = "0x40000F2")]
	[FieldOffset(Offset = "0x30")]
	public GameObject dude2;

	[Token(Token = "0x40000F3")]
	[FieldOffset(Offset = "0x38")]
	private LTBezierPath visualizePath;

	[Token(Token = "0x60000BE")]
	[Address(RVA = "0x21BA8D8", Offset = "0x21B68D8", VA = "0x21BA8D8")]
	private void Start()
	{
	}

	[Token(Token = "0x60000BF")]
	[Address(RVA = "0x21BAAB8", Offset = "0x21B6AB8", VA = "0x21BAAB8")]
	private void OnDrawGizmos()
	{
	}

	[Token(Token = "0x60000C0")]
	[Address(RVA = "0x21BAB04", Offset = "0x21B6B04", VA = "0x21BAB04")]
	public PathBezier2d()
	{
	}
}
