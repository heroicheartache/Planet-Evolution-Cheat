using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200000B")]
public class LightRotation : MonoBehaviour
{
	[Token(Token = "0x400001C")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Vector3 rotation;

	[Token(Token = "0x600000F")]
	[Address(RVA = "0x21AA6A8", Offset = "0x21A66A8", VA = "0x21AA6A8")]
	private void Update()
	{
	}

	[Token(Token = "0x6000010")]
	[Address(RVA = "0x21AA710", Offset = "0x21A6710", VA = "0x21AA710")]
	public LightRotation()
	{
	}
}
