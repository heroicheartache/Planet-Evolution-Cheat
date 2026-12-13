using HexasphereGrid;
using Il2CppDummyDll;
using UnityEngine;

namespace HexasphereGrid_Demos;

[Token(Token = "0x200021E")]
public class Demo5 : MonoBehaviour
{
	[Token(Token = "0x4000BE6")]
	[FieldOffset(Offset = "0x20")]
	public Texture2D heightMap;

	[Token(Token = "0x4000BE7")]
	[FieldOffset(Offset = "0x28")]
	public Texture2D worldColors;

	[Token(Token = "0x4000BE8")]
	[FieldOffset(Offset = "0x30")]
	public float rotationSpeed;

	[Token(Token = "0x4000BE9")]
	[FieldOffset(Offset = "0x38")]
	private Hexasphere hexa;

	[Token(Token = "0x6000EF1")]
	[Address(RVA = "0x21EE7DC", Offset = "0x21EA7DC", VA = "0x21EE7DC")]
	private void Start()
	{
	}

	[Token(Token = "0x6000EF2")]
	[Address(RVA = "0x21EE87C", Offset = "0x21EA87C", VA = "0x21EE87C")]
	private void Update()
	{
	}

	[Token(Token = "0x6000EF3")]
	[Address(RVA = "0x21EE920", Offset = "0x21EA920", VA = "0x21EE920")]
	public Demo5()
	{
	}
}
