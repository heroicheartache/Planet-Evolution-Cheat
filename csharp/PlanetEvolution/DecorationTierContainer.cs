using System;
using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x2000325")]
public struct DecorationTierContainer
{
	[Token(Token = "0x40013E5")]
	[FieldOffset(Offset = "0x0")]
	public int Group;

	[Token(Token = "0x40013E6")]
	[FieldOffset(Offset = "0x4")]
	public int Tier;

	[Token(Token = "0x40013E7")]
	[FieldOffset(Offset = "0x8")]
	public DecorationPrefabContainer[] DecorationPrefabContainers;

	[Token(Token = "0x40013E8")]
	[FieldOffset(Offset = "0x10")]
	public bool IgnoreDecorationPrefabsSpawnChance;

	[Token(Token = "0x40013E9")]
	[FieldOffset(Offset = "0x14")]
	[Range(0f, 1f)]
	public float SpawnChance;
}
