using System;
using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x2000327")]
public struct DecorationPrefabContainer
{
	[Token(Token = "0x40013EF")]
	[FieldOffset(Offset = "0x0")]
	[Range(0f, 1f)]
	public float SpawnChance;

	[Token(Token = "0x40013F0")]
	[FieldOffset(Offset = "0x8")]
	public DecorationObject DecorationObject;
}
