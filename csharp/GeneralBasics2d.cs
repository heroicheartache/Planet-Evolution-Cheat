using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200002C")]
public class GeneralBasics2d : MonoBehaviour
{
	[Token(Token = "0x40000BE")]
	[FieldOffset(Offset = "0x20")]
	public Texture2D dudeTexture;

	[Token(Token = "0x40000BF")]
	[FieldOffset(Offset = "0x28")]
	public GameObject prefabParticles;

	[Token(Token = "0x600008B")]
	[Address(RVA = "0x21B5B70", Offset = "0x21B1B70", VA = "0x21B5B70")]
	private void Start()
	{
	}

	[Token(Token = "0x600008C")]
	[Address(RVA = "0x21B5ED4", Offset = "0x21B1ED4", VA = "0x21B5ED4")]
	private GameObject createSpriteDude(string name, Vector3 pos, bool hasParticles = true)
	{
		return null;
	}

	[Token(Token = "0x600008D")]
	[Address(RVA = "0x21B6188", Offset = "0x21B2188", VA = "0x21B6188")]
	private void advancedExamples()
	{
	}

	[Token(Token = "0x600008E")]
	[Address(RVA = "0x21B6274", Offset = "0x21B2274", VA = "0x21B6274")]
	public GeneralBasics2d()
	{
	}
}
