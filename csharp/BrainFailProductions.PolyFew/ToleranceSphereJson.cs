using System;
using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFew;

[Serializable]
[Token(Token = "0x20000DD")]
public class ToleranceSphereJson
{
	[Token(Token = "0x400054A")]
	[FieldOffset(Offset = "0x10")]
	public Vector3 worldPosition;

	[Token(Token = "0x400054B")]
	[FieldOffset(Offset = "0x1C")]
	public float diameter;

	[Token(Token = "0x400054C")]
	[FieldOffset(Offset = "0x20")]
	public Color color;

	[Token(Token = "0x400054D")]
	[FieldOffset(Offset = "0x30")]
	public float preservationStrength;

	[Token(Token = "0x400054E")]
	[FieldOffset(Offset = "0x34")]
	public bool isHidden;

	[Token(Token = "0x600073A")]
	[Address(RVA = "0x246092C", Offset = "0x245C92C", VA = "0x246092C")]
	public ToleranceSphereJson(Vector3 worldPosition, float diameter, Color color, float preservationStrength, bool isHidden = false)
	{
	}

	[Token(Token = "0x600073B")]
	[Address(RVA = "0x24609B8", Offset = "0x245C9B8", VA = "0x24609B8")]
	public ToleranceSphereJson(ToleranceSphere toleranceSphere)
	{
	}

	[Token(Token = "0x600073C")]
	[Address(RVA = "0x2460B08", Offset = "0x245CB08", VA = "0x2460B08")]
	public void SetProperties(Vector3 worldPosition, float diameter, Color color, float preservationStrength, bool isHidden = false)
	{
	}

	[Token(Token = "0x600073D")]
	[Address(RVA = "0x2460A58", Offset = "0x245CA58", VA = "0x2460A58")]
	public void DumpFromToleranceSphere(ToleranceSphere toleranceSphere)
	{
	}

	[Token(Token = "0x600073E")]
	[Address(RVA = "0x2460B2C", Offset = "0x245CB2C", VA = "0x2460B2C")]
	public void DumpToToleranceSphere(ref ToleranceSphere toleranceSphere)
	{
	}
}
