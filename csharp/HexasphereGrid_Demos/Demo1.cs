using HexasphereGrid;
using Il2CppDummyDll;
using UnityEngine;

namespace HexasphereGrid_Demos;

[Token(Token = "0x2000218")]
public class Demo1 : MonoBehaviour
{
	[Token(Token = "0x2000219")]
	private enum DEMO_MODE
	{
		[Token(Token = "0x4000BCD")]
		Idle,
		[Token(Token = "0x4000BCE")]
		Paint,
		[Token(Token = "0x4000BCF")]
		PathFind_StartTile,
		[Token(Token = "0x4000BD0")]
		PathFind_EndTile
	}

	[Token(Token = "0x4000BBC")]
	[FieldOffset(Offset = "0x20")]
	public Texture2D paintTexture;

	[Token(Token = "0x4000BBD")]
	[FieldOffset(Offset = "0x28")]
	public Texture2D heightMap;

	[Token(Token = "0x4000BBE")]
	[FieldOffset(Offset = "0x30")]
	public Texture2D waterMask;

	[Token(Token = "0x4000BBF")]
	[FieldOffset(Offset = "0x38")]
	public GameObject spawnObject;

	[Token(Token = "0x4000BC0")]
	[FieldOffset(Offset = "0x40")]
	public GameObject prefabCapsule;

	[Token(Token = "0x4000BC1")]
	[FieldOffset(Offset = "0x48")]
	private DEMO_MODE selectMode;

	[Token(Token = "0x4000BC2")]
	[FieldOffset(Offset = "0x50")]
	private Hexasphere hexa;

	[Token(Token = "0x4000BC3")]
	[FieldOffset(Offset = "0x58")]
	private int divisions;

	[Token(Token = "0x4000BC4")]
	[FieldOffset(Offset = "0x5C")]
	private bool paintInColor;

	[Token(Token = "0x4000BC5")]
	[FieldOffset(Offset = "0x60")]
	private string divisionsText;

	[Token(Token = "0x4000BC6")]
	[FieldOffset(Offset = "0x68")]
	private int selectedTile;

	[Token(Token = "0x4000BC7")]
	[FieldOffset(Offset = "0x70")]
	private GUIStyle labelStyle;

	[Token(Token = "0x4000BC8")]
	[FieldOffset(Offset = "0x78")]
	private int animateTileIndex;

	[Token(Token = "0x4000BC9")]
	[FieldOffset(Offset = "0x80")]
	public Sprite sprite;

	[Token(Token = "0x4000BCA")]
	[FieldOffset(Offset = "0x88")]
	private GameObject capsule;

	[Token(Token = "0x4000BCB")]
	[FieldOffset(Offset = "0x90")]
	private bool avoidGUI;

	[Token(Token = "0x6000ECE")]
	[Address(RVA = "0x21EBAC4", Offset = "0x21E7AC4", VA = "0x21EBAC4")]
	private void Start()
	{
	}

	[Token(Token = "0x6000ECF")]
	[Address(RVA = "0x21EBF28", Offset = "0x21E7F28", VA = "0x21EBF28")]
	private void OnGUI()
	{
	}

	[Token(Token = "0x6000ED0")]
	[Address(RVA = "0x21ECABC", Offset = "0x21E8ABC", VA = "0x21ECABC")]
	private void RandomColors()
	{
	}

	[Token(Token = "0x6000ED1")]
	[Address(RVA = "0x21ECC00", Offset = "0x21E8C00", VA = "0x21ECC00")]
	private void RandomExtrusion()
	{
	}

	[Token(Token = "0x6000ED2")]
	[Address(RVA = "0x21ED848", Offset = "0x21E9848", VA = "0x21ED848")]
	private void Update()
	{
	}

	[Token(Token = "0x6000ED3")]
	[Address(RVA = "0x21ECD60", Offset = "0x21E8D60", VA = "0x21ECD60")]
	private void RandomObstacles()
	{
	}

	[Token(Token = "0x6000ED4")]
	[Address(RVA = "0x21ECE44", Offset = "0x21E8E44", VA = "0x21ECE44")]
	private void ClearTiles()
	{
	}

	[Token(Token = "0x6000ED5")]
	[Address(RVA = "0x21ECE70", Offset = "0x21E8E70", VA = "0x21ECE70")]
	private void RandomPath()
	{
	}

	[Token(Token = "0x6000ED6")]
	[Address(RVA = "0x21ED9A4", Offset = "0x21E99A4", VA = "0x21ED9A4")]
	private void TileClick(int tileIndex)
	{
	}

	[Token(Token = "0x6000ED7")]
	[Address(RVA = "0x21EDB30", Offset = "0x21E9B30", VA = "0x21EDB30")]
	private void TileMouseOver(int tileIndex)
	{
	}

	[Token(Token = "0x6000ED8")]
	[Address(RVA = "0x21ECFB8", Offset = "0x21E8FB8", VA = "0x21ECFB8")]
	private void SpawnObjects()
	{
	}

	[Token(Token = "0x6000ED9")]
	[Address(RVA = "0x21ED2AC", Offset = "0x21E92AC", VA = "0x21ED2AC")]
	private void SpawnTexts()
	{
	}

	[Token(Token = "0x6000EDA")]
	[Address(RVA = "0x21ED4E8", Offset = "0x21E94E8", VA = "0x21ED4E8")]
	private void ParentSprite()
	{
	}

	[Token(Token = "0x6000EDB")]
	[Address(RVA = "0x21ED658", Offset = "0x21E9658", VA = "0x21ED658")]
	private void SpawnCapsule()
	{
	}

	[Token(Token = "0x6000EDC")]
	[Address(RVA = "0x21EDC40", Offset = "0x21E9C40", VA = "0x21EDC40")]
	public Demo1()
	{
	}
}
