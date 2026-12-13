using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000315")]
public class dv : MonoBehaviour
{
	[Token(Token = "0x400133C")]
	[FieldOffset(Offset = "0x20")]
	public GameObject[] Prefabs;

	[Token(Token = "0x400133D")]
	[FieldOffset(Offset = "0x28")]
	public float Radius;

	[Token(Token = "0x400133E")]
	[FieldOffset(Offset = "0x2C")]
	public int MinCount;

	[Token(Token = "0x400133F")]
	[FieldOffset(Offset = "0x30")]
	public int MaxCount;

	[Token(Token = "0x4001340")]
	[FieldOffset(Offset = "0x34")]
	public float OverlapFactor;

	[Token(Token = "0x4001341")]
	[FieldOffset(Offset = "0x38")]
	public int MaxPlacementAttempts;

	[Token(Token = "0x4001342")]
	[FieldOffset(Offset = "0x3C")]
	public float MinScale;

	[Token(Token = "0x4001343")]
	[FieldOffset(Offset = "0x40")]
	public float MaxScale;

	[Token(Token = "0x4001344")]
	[FieldOffset(Offset = "0x48")]
	public string SaveFolder;

	[Token(Token = "0x4001345")]
	[FieldOffset(Offset = "0x50")]
	public string PrefabName;

	[Token(Token = "0x4001346")]
	[FieldOffset(Offset = "0x58")]
	[HideInInspector]
	public GameObject CurrentPreview;

	[Token(Token = "0x6001A88")]
	[Address(RVA = "0x22F5020", Offset = "0x22F1020", VA = "0x22F5020")]
	public dv()
	{
	}
}
