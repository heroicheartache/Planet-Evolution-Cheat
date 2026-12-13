using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFew.AsImpL;

[Token(Token = "0x20000F4")]
public class MaterialData
{
	[Token(Token = "0x40005BA")]
	[FieldOffset(Offset = "0x10")]
	public string materialName;

	[Token(Token = "0x40005BB")]
	[FieldOffset(Offset = "0x18")]
	public Color ambientColor;

	[Token(Token = "0x40005BC")]
	[FieldOffset(Offset = "0x28")]
	public Color diffuseColor;

	[Token(Token = "0x40005BD")]
	[FieldOffset(Offset = "0x38")]
	public Color specularColor;

	[Token(Token = "0x40005BE")]
	[FieldOffset(Offset = "0x48")]
	public Color emissiveColor;

	[Token(Token = "0x40005BF")]
	[FieldOffset(Offset = "0x58")]
	public float shininess;

	[Token(Token = "0x40005C0")]
	[FieldOffset(Offset = "0x5C")]
	public float overallAlpha;

	[Token(Token = "0x40005C1")]
	[FieldOffset(Offset = "0x60")]
	public int illumType;

	[Token(Token = "0x40005C2")]
	[FieldOffset(Offset = "0x64")]
	public bool hasReflectionTex;

	[Token(Token = "0x40005C3")]
	[FieldOffset(Offset = "0x68")]
	public string diffuseTexPath;

	[Token(Token = "0x40005C4")]
	[FieldOffset(Offset = "0x70")]
	public Texture2D diffuseTex;

	[Token(Token = "0x40005C5")]
	[FieldOffset(Offset = "0x78")]
	public string bumpTexPath;

	[Token(Token = "0x40005C6")]
	[FieldOffset(Offset = "0x80")]
	public Texture2D bumpTex;

	[Token(Token = "0x40005C7")]
	[FieldOffset(Offset = "0x88")]
	public string specularTexPath;

	[Token(Token = "0x40005C8")]
	[FieldOffset(Offset = "0x90")]
	public Texture2D specularTex;

	[Token(Token = "0x40005C9")]
	[FieldOffset(Offset = "0x98")]
	public string opacityTexPath;

	[Token(Token = "0x40005CA")]
	[FieldOffset(Offset = "0xA0")]
	public Texture2D opacityTex;

	[Token(Token = "0x6000788")]
	[Address(RVA = "0x2468F04", Offset = "0x2464F04", VA = "0x2468F04")]
	public MaterialData()
	{
	}
}
