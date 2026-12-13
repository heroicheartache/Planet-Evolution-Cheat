using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x200028A")]
internal class AspectRatioDependentSettings
{
	[Token(Token = "0x4000F4D")]
	[FieldOffset(Offset = "0x10")]
	public float AspectRatio;

	[Token(Token = "0x4000F4E")]
	[FieldOffset(Offset = "0x14")]
	public float PlanetHelperAnchoredPosition;

	[Token(Token = "0x4000F4F")]
	[FieldOffset(Offset = "0x18")]
	public float PlanetPositionZ;

	[Token(Token = "0x4000F50")]
	[FieldOffset(Offset = "0x1C")]
	public float PlanetGenerationFlySyncOffsetZ;

	[Token(Token = "0x4000F51")]
	[FieldOffset(Offset = "0x20")]
	public float ShadowDistanceMax;

	[Token(Token = "0x6001572")]
	[Address(RVA = "0x225C820", Offset = "0x2258820", VA = "0x225C820")]
	public AspectRatioDependentSettings()
	{
	}
}
