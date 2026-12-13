using System;
using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFew;

[Serializable]
[Token(Token = "0x20000DC")]
public class ToleranceSphere : ScriptableObject
{
	[Token(Token = "0x4000545")]
	[FieldOffset(Offset = "0x18")]
	public Vector3 worldPosition;

	[Token(Token = "0x4000546")]
	[FieldOffset(Offset = "0x24")]
	public float diameter;

	[Token(Token = "0x4000547")]
	[FieldOffset(Offset = "0x28")]
	public Color color;

	[Token(Token = "0x4000548")]
	[FieldOffset(Offset = "0x38")]
	public float preservationStrength;

	[Token(Token = "0x4000549")]
	[FieldOffset(Offset = "0x3C")]
	public bool isHidden;

	[Token(Token = "0x6000737")]
	[Address(RVA = "0x2460834", Offset = "0x245C834", VA = "0x2460834")]
	public ToleranceSphere(Vector3 worldPosition, float diameter, Color color, float preservationStrength, bool isHidden = false)
	{
	}

	[Token(Token = "0x6000738")]
	[Address(RVA = "0x24608C0", Offset = "0x245C8C0", VA = "0x24608C0")]
	public void SetProperties(ToleranceSphereJson tSphereJson)
	{
	}

	[Token(Token = "0x6000739")]
	[Address(RVA = "0x2460908", Offset = "0x245C908", VA = "0x2460908")]
	public void SetProperties(Vector3 worldPosition, float diameter, Color color, float preservationStrength, bool isHidden = false)
	{
	}
}
