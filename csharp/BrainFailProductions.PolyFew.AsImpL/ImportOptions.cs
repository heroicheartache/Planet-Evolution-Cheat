using System;
using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFew.AsImpL;

[Serializable]
[Token(Token = "0x20000FB")]
public class ImportOptions
{
	[Token(Token = "0x40005E8")]
	[FieldOffset(Offset = "0x10")]
	public bool zUp;

	[Token(Token = "0x40005E9")]
	[FieldOffset(Offset = "0x11")]
	public bool litDiffuse;

	[Token(Token = "0x40005EA")]
	[FieldOffset(Offset = "0x12")]
	public bool convertToDoubleSided;

	[Token(Token = "0x40005EB")]
	[FieldOffset(Offset = "0x14")]
	public float modelScaling;

	[Token(Token = "0x40005EC")]
	[FieldOffset(Offset = "0x18")]
	public bool reuseLoaded;

	[Token(Token = "0x40005ED")]
	[FieldOffset(Offset = "0x19")]
	public bool inheritLayer;

	[Token(Token = "0x40005EE")]
	[FieldOffset(Offset = "0x1A")]
	public bool buildColliders;

	[Token(Token = "0x40005EF")]
	[FieldOffset(Offset = "0x1B")]
	public bool colliderConvex;

	[Token(Token = "0x40005F0")]
	[FieldOffset(Offset = "0x1C")]
	public bool colliderTrigger;

	[Token(Token = "0x40005F1")]
	[FieldOffset(Offset = "0x1D")]
	public bool use32bitIndices;

	[Token(Token = "0x40005F2")]
	[FieldOffset(Offset = "0x1E")]
	public bool hideWhileLoading;

	[Token(Token = "0x40005F3")]
	[FieldOffset(Offset = "0x20")]
	public Vector3 localPosition;

	[Token(Token = "0x40005F4")]
	[FieldOffset(Offset = "0x2C")]
	public Vector3 localEulerAngles;

	[Token(Token = "0x40005F5")]
	[FieldOffset(Offset = "0x38")]
	public Vector3 localScale;

	[Token(Token = "0x60007A1")]
	[Address(RVA = "0x246D74C", Offset = "0x246974C", VA = "0x246D74C")]
	public ImportOptions()
	{
	}
}
