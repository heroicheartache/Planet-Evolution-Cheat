using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000050")]
public class LeanAudioStream
{
	[Token(Token = "0x40001A3")]
	[FieldOffset(Offset = "0x10")]
	public int position;

	[Token(Token = "0x40001A4")]
	[FieldOffset(Offset = "0x18")]
	public AudioClip audioClip;

	[Token(Token = "0x40001A5")]
	[FieldOffset(Offset = "0x20")]
	public float[] audioArr;

	[Token(Token = "0x60002AA")]
	[Address(RVA = "0x22D2118", Offset = "0x22CE118", VA = "0x22D2118")]
	public LeanAudioStream(float[] audioArr)
	{
	}

	[Token(Token = "0x60002AB")]
	[Address(RVA = "0x22D2148", Offset = "0x22CE148", VA = "0x22D2148")]
	public void OnAudioRead(float[] data)
	{
	}

	[Token(Token = "0x60002AC")]
	[Address(RVA = "0x22D21BC", Offset = "0x22CE1BC", VA = "0x22D21BC")]
	public void OnAudioSetPosition(int newPosition)
	{
	}
}
