using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x200006D")]
public class SingleScreenShotData
{
	[Token(Token = "0x40002AE")]
	[FieldOffset(Offset = "0x10")]
	public ScreenShotLanguageTextPair[] ScreenShotLanguageTextPairs;

	[Token(Token = "0x40002AF")]
	[FieldOffset(Offset = "0x18")]
	public Sprite[] FullHDSprites;

	[Token(Token = "0x40002B0")]
	[FieldOffset(Offset = "0x20")]
	public Sprite[] iPadSprites;

	[Token(Token = "0x40002B1")]
	[FieldOffset(Offset = "0x28")]
	public Sprite[] iPhoneXSprites;

	[Token(Token = "0x6000484")]
	[Address(RVA = "0x242D5A0", Offset = "0x24295A0", VA = "0x242D5A0")]
	public SingleScreenShotData()
	{
	}
}
