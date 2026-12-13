using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x2000323")]
[CreateAssetMenu(fileName = "New Planet Settings", menuName = "ScriptableObjects/PlanetSettings", order = 0)]
public class PlanetSettings : ScriptableObject
{
	[Token(Token = "0x40013BB")]
	[FieldOffset(Offset = "0x18")]
	public SettingsTypes SettingsType;

	[Token(Token = "0x40013BC")]
	[FieldOffset(Offset = "0x20")]
	public Material HexaSphereWaterMaterial;

	[Token(Token = "0x40013BD")]
	[FieldOffset(Offset = "0x28")]
	public Color HexaSphereDefaultColor;

	[Token(Token = "0x40013BE")]
	[FieldOffset(Offset = "0x38")]
	public Color[] HexaSphereWaterEdgeColors;

	[Token(Token = "0x40013BF")]
	[FieldOffset(Offset = "0x40")]
	public Texture2DArray HexaSphereTextureArray;

	[Token(Token = "0x40013C0")]
	[FieldOffset(Offset = "0x48")]
	public WindShaderMaterialContainer[] WindShaderMaterialsContainers;

	[Token(Token = "0x40013C1")]
	[FieldOffset(Offset = "0x50")]
	public int GroundCount;

	[Token(Token = "0x40013C2")]
	[FieldOffset(Offset = "0x54")]
	public int GroundMinSizeTileSteps;

	[Token(Token = "0x40013C3")]
	[FieldOffset(Offset = "0x58")]
	public int GroundMaxSizeTileSteps;

	[Token(Token = "0x40013C4")]
	[FieldOffset(Offset = "0x60")]
	public Color[] GroundColors;

	[Token(Token = "0x40013C5")]
	[FieldOffset(Offset = "0x68")]
	public float GroundElevationMin;

	[Token(Token = "0x40013C6")]
	[FieldOffset(Offset = "0x6C")]
	public float GroundElevationMax;

	[Token(Token = "0x40013C7")]
	[FieldOffset(Offset = "0x70")]
	public bool IsolatedGrounds;

	[Token(Token = "0x40013C8")]
	[FieldOffset(Offset = "0x74")]
	[Range(0f, 1f)]
	public float IsolatedGroundsChance;

	[Token(Token = "0x40013C9")]
	[FieldOffset(Offset = "0x78")]
	[Range(0f, 1f)]
	public float MinGroundPercentage;

	[Token(Token = "0x40013CA")]
	[FieldOffset(Offset = "0x7C")]
	[Range(0f, 1f)]
	public float MaxGroundPercentage;

	[Token(Token = "0x40013CB")]
	[FieldOffset(Offset = "0x80")]
	public bool IsolatedWaterAreas;

	[Token(Token = "0x40013CC")]
	[FieldOffset(Offset = "0x88")]
	public WaterAreaData[] WaterAreas;

	[Token(Token = "0x40013CD")]
	[FieldOffset(Offset = "0x90")]
	[Range(0f, 1f)]
	public float MinGroundDecorationPercentage;

	[Token(Token = "0x40013CE")]
	[FieldOffset(Offset = "0x94")]
	[Range(0f, 1f)]
	public float MaxGroundDecorationPercentage;

	[Token(Token = "0x40013CF")]
	[FieldOffset(Offset = "0x98")]
	public PrioritizedDecorationPrefabContainer[] PrioritizedGroundDecorationPrefabContainers;

	[Token(Token = "0x40013D0")]
	[FieldOffset(Offset = "0xA0")]
	public DecorationTierContainer[] GroundDecorationContainers;

	[Token(Token = "0x40013D1")]
	[FieldOffset(Offset = "0xA8")]
	[Range(0f, 1f)]
	public float WindShaderChance;

	[Token(Token = "0x40013D2")]
	[FieldOffset(Offset = "0xAC")]
	[Range(0f, 1f)]
	public float MinWaterDecorationPercentage;

	[Token(Token = "0x40013D3")]
	[FieldOffset(Offset = "0xB0")]
	[Range(0f, 1f)]
	public float MaxWaterDecorationPercentage;

	[Token(Token = "0x40013D4")]
	[FieldOffset(Offset = "0xB8")]
	public PrioritizedDecorationPrefabContainer[] PrioritizedWaterDecorationPrefabContainers;

	[Token(Token = "0x40013D5")]
	[FieldOffset(Offset = "0xC0")]
	public DecorationTierContainer[] WaterDecorationContainers;

	[Token(Token = "0x40013D6")]
	[FieldOffset(Offset = "0xC8")]
	public FantasyAnimalContainer[] FantasyAnimalContainers;

	[Token(Token = "0x40013D7")]
	[FieldOffset(Offset = "0xD0")]
	public FantasyAnimalContainer[] FantasyWaterAnimalContainers;

	[Token(Token = "0x40013D8")]
	[FieldOffset(Offset = "0xD8")]
	public int MinRoadsCount;

	[Token(Token = "0x40013D9")]
	[FieldOffset(Offset = "0xDC")]
	public int MaxRoadsCount;

	[Token(Token = "0x40013DA")]
	[FieldOffset(Offset = "0xE0")]
	public DecorationPrefabContainer[] RoadTilesDecorationPrefabContainers;

	[Token(Token = "0x40013DB")]
	[FieldOffset(Offset = "0xE8")]
	public float WaterLocalScale;

	[Token(Token = "0x6001AF5")]
	[Address(RVA = "0x2301784", Offset = "0x22FD784", VA = "0x2301784")]
	public PlanetSettings()
	{
	}
}
