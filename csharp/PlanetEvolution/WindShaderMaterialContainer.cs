using System;
using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x2000328")]
public struct WindShaderMaterialContainer
{
	[Token(Token = "0x40013F1")]
	[FieldOffset(Offset = "0x0")]
	public int AssetGroupIndex;

	[Token(Token = "0x40013F2")]
	[FieldOffset(Offset = "0x8")]
	public Material[] WindShaderMaterialsInstances;
}
