using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000014")]
public class MB_SwapShirts : MonoBehaviour
{
	[Token(Token = "0x400005B")]
	[FieldOffset(Offset = "0x20")]
	public MB3_MeshBaker meshBaker;

	[Token(Token = "0x400005C")]
	[FieldOffset(Offset = "0x28")]
	public Renderer[] clothingAndBodyPartsBareTorso;

	[Token(Token = "0x400005D")]
	[FieldOffset(Offset = "0x30")]
	public Renderer[] clothingAndBodyPartsBareTorsoDamagedArm;

	[Token(Token = "0x400005E")]
	[FieldOffset(Offset = "0x38")]
	public Renderer[] clothingAndBodyPartsHoodie;

	[Token(Token = "0x6000032")]
	[Address(RVA = "0x21ADAB0", Offset = "0x21A9AB0", VA = "0x21ADAB0")]
	private void Start()
	{
	}

	[Token(Token = "0x6000033")]
	[Address(RVA = "0x21ADBC4", Offset = "0x21A9BC4", VA = "0x21ADBC4")]
	private void OnGUI()
	{
	}

	[Token(Token = "0x6000034")]
	[Address(RVA = "0x21ADDE8", Offset = "0x21A9DE8", VA = "0x21ADDE8")]
	private void ChangeOutfit(Renderer[] outfit)
	{
	}

	[Token(Token = "0x6000035")]
	[Address(RVA = "0x21AE3E8", Offset = "0x21AA3E8", VA = "0x21AE3E8")]
	public MB_SwapShirts()
	{
	}
}
