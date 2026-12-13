using HexasphereGrid;
using Il2CppDummyDll;
using UnityEngine;

namespace HexasphereGrid_Demos;

[Token(Token = "0x200021D")]
public class Demo3 : MonoBehaviour
{
	[Token(Token = "0x4000BE1")]
	[FieldOffset(Offset = "0x20")]
	public Texture2D heightMap;

	[Token(Token = "0x4000BE2")]
	[FieldOffset(Offset = "0x28")]
	public Texture2D waterMask;

	[Token(Token = "0x4000BE3")]
	[FieldOffset(Offset = "0x30")]
	private Vector3 epicenter;

	[Token(Token = "0x4000BE4")]
	[FieldOffset(Offset = "0x40")]
	private Hexasphere hexa;

	[Token(Token = "0x4000BE5")]
	[FieldOffset(Offset = "0x48")]
	private float lastQuakeTime;

	[Token(Token = "0x6000EED")]
	[Address(RVA = "0x21EE590", Offset = "0x21EA590", VA = "0x21EE590")]
	private void Start()
	{
	}

	[Token(Token = "0x6000EEE")]
	[Address(RVA = "0x21EE614", Offset = "0x21EA614", VA = "0x21EE614")]
	private void Update()
	{
	}

	[Token(Token = "0x6000EEF")]
	[Address(RVA = "0x21EE76C", Offset = "0x21EA76C", VA = "0x21EE76C")]
	private void NewQuake()
	{
	}

	[Token(Token = "0x6000EF0")]
	[Address(RVA = "0x21EE7D0", Offset = "0x21EA7D0", VA = "0x21EE7D0")]
	public Demo3()
	{
	}
}
