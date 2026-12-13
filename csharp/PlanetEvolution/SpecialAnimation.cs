using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x2000231")]
public struct SpecialAnimation
{
	[Token(Token = "0x4000C9C")]
	[FieldOffset(Offset = "0x0")]
	public string AnimationName;

	[Token(Token = "0x4000C9D")]
	[FieldOffset(Offset = "0x8")]
	public bool IsTrigger;

	[Token(Token = "0x4000C9E")]
	[FieldOffset(Offset = "0xC")]
	public float Chance;

	[Token(Token = "0x4000C9F")]
	[FieldOffset(Offset = "0x10")]
	public bool Loop;

	[Token(Token = "0x4000CA0")]
	[FieldOffset(Offset = "0x14")]
	public float MinTime;

	[Token(Token = "0x4000CA1")]
	[FieldOffset(Offset = "0x18")]
	public float MaxTime;

	[Token(Token = "0x4000CA2")]
	[FieldOffset(Offset = "0x1C")]
	public float ExitTime;
}
