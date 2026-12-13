using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000035")]
public class GeneralSequencer : MonoBehaviour
{
	[Token(Token = "0x40000D6")]
	[FieldOffset(Offset = "0x20")]
	public GameObject avatar1;

	[Token(Token = "0x40000D7")]
	[FieldOffset(Offset = "0x28")]
	public GameObject star;

	[Token(Token = "0x40000D8")]
	[FieldOffset(Offset = "0x30")]
	public GameObject dustCloudPrefab;

	[Token(Token = "0x40000D9")]
	[FieldOffset(Offset = "0x38")]
	public float speedScale;

	[Token(Token = "0x60000AB")]
	[Address(RVA = "0x21B86E4", Offset = "0x21B46E4", VA = "0x21B86E4")]
	public void Start()
	{
	}

	[Token(Token = "0x60000AC")]
	[Address(RVA = "0x21B8960", Offset = "0x21B4960", VA = "0x21B8960")]
	public GeneralSequencer()
	{
	}
}
