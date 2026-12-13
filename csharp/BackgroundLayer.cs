using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000006")]
public class BackgroundLayer
{
	[Token(Token = "0x4000006")]
	[FieldOffset(Offset = "0x10")]
	public string name;

	[Token(Token = "0x4000007")]
	[FieldOffset(Offset = "0x18")]
	public GameObject layerObject;

	[Token(Token = "0x4000008")]
	[FieldOffset(Offset = "0x20")]
	[Range(0.1f, 100f)]
	public float parallaxScale;

	[Token(Token = "0x6000005")]
	[Address(RVA = "0x21A9D34", Offset = "0x21A5D34", VA = "0x21A9D34")]
	public BackgroundLayer()
	{
	}
}
