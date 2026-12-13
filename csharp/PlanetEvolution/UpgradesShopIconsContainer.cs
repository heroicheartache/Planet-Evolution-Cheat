using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x2000300")]
public class UpgradesShopIconsContainer : MonoBehaviour
{
	[Token(Token = "0x40012A7")]
	[FieldOffset(Offset = "0x20")]
	private Dictionary<int, RectTransform> dim;

	[Token(Token = "0x40012A8")]
	[FieldOffset(Offset = "0x28")]
	private RectTransform din;

	[Token(Token = "0x40012A9")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private RectTransform[] IconPrefabs;

	[Token(Token = "0x60019AF")]
	[Address(RVA = "0x22CAD0C", Offset = "0x22C6D0C", VA = "0x22CAD0C")]
	private void Awake()
	{
	}

	[Token(Token = "0x60019B0")]
	[Address(RVA = "0x22C8AF8", Offset = "0x22C4AF8", VA = "0x22C8AF8")]
	internal RectTransform bsn(int a, RectTransform b)
	{
		return null;
	}

	[Token(Token = "0x60019B1")]
	[Address(RVA = "0x22CAE2C", Offset = "0x22C6E2C", VA = "0x22CAE2C")]
	public UpgradesShopIconsContainer()
	{
	}
}
