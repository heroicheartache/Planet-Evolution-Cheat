using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000018")]
public class MB_Example : MonoBehaviour
{
	[Token(Token = "0x4000066")]
	[FieldOffset(Offset = "0x20")]
	public MB3_MeshBaker meshbaker;

	[Token(Token = "0x4000067")]
	[FieldOffset(Offset = "0x28")]
	public GameObject[] objsToCombine;

	[Token(Token = "0x6000043")]
	[Address(RVA = "0x21AED04", Offset = "0x21AAD04", VA = "0x21AED04")]
	private void Start()
	{
	}

	[Token(Token = "0x6000044")]
	[Address(RVA = "0x21AED5C", Offset = "0x21AAD5C", VA = "0x21AED5C")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000045")]
	[Address(RVA = "0x21AEDE4", Offset = "0x21AADE4", VA = "0x21AEDE4")]
	private void OnGUI()
	{
	}

	[Token(Token = "0x6000046")]
	[Address(RVA = "0x21AEEB8", Offset = "0x21AAEB8", VA = "0x21AEEB8")]
	public MB_Example()
	{
	}
}
