using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000052")]
public class LeanAudioOptions
{
	[Token(Token = "0x2000053")]
	public enum LeanAudioWaveStyle
	{
		[Token(Token = "0x40001B4")]
		Sine,
		[Token(Token = "0x40001B5")]
		Square,
		[Token(Token = "0x40001B6")]
		Sawtooth,
		[Token(Token = "0x40001B7")]
		Noise
	}

	[Token(Token = "0x40001AB")]
	[FieldOffset(Offset = "0x10")]
	public LeanAudioWaveStyle waveStyle;

	[Token(Token = "0x40001AC")]
	[FieldOffset(Offset = "0x18")]
	public Vector3[] vibrato;

	[Token(Token = "0x40001AD")]
	[FieldOffset(Offset = "0x20")]
	public Vector3[] modulation;

	[Token(Token = "0x40001AE")]
	[FieldOffset(Offset = "0x28")]
	public int frequencyRate;

	[Token(Token = "0x40001AF")]
	[FieldOffset(Offset = "0x2C")]
	public float waveNoiseScale;

	[Token(Token = "0x40001B0")]
	[FieldOffset(Offset = "0x30")]
	public float waveNoiseInfluence;

	[Token(Token = "0x40001B1")]
	[FieldOffset(Offset = "0x34")]
	public bool useSetData;

	[Token(Token = "0x40001B2")]
	[FieldOffset(Offset = "0x38")]
	public LeanAudioStream stream;

	[Token(Token = "0x60002BC")]
	[Address(RVA = "0x22D22D0", Offset = "0x22CE2D0", VA = "0x22D22D0")]
	public LeanAudioOptions()
	{
	}

	[Token(Token = "0x60002BD")]
	[Address(RVA = "0x22D34B0", Offset = "0x22CF4B0", VA = "0x22D34B0")]
	public LeanAudioOptions setFrequency(int frequencyRate)
	{
		return null;
	}

	[Token(Token = "0x60002BE")]
	[Address(RVA = "0x22D34BC", Offset = "0x22CF4BC", VA = "0x22D34BC")]
	public LeanAudioOptions setVibrato(Vector3[] vibrato)
	{
		return null;
	}

	[Token(Token = "0x60002BF")]
	[Address(RVA = "0x22D34C8", Offset = "0x22CF4C8", VA = "0x22D34C8")]
	public LeanAudioOptions setWaveSine()
	{
		return null;
	}

	[Token(Token = "0x60002C0")]
	[Address(RVA = "0x22D34D4", Offset = "0x22CF4D4", VA = "0x22D34D4")]
	public LeanAudioOptions setWaveSquare()
	{
		return null;
	}

	[Token(Token = "0x60002C1")]
	[Address(RVA = "0x22D34E4", Offset = "0x22CF4E4", VA = "0x22D34E4")]
	public LeanAudioOptions setWaveSawtooth()
	{
		return null;
	}

	[Token(Token = "0x60002C2")]
	[Address(RVA = "0x22D34F4", Offset = "0x22CF4F4", VA = "0x22D34F4")]
	public LeanAudioOptions setWaveNoise()
	{
		return null;
	}

	[Token(Token = "0x60002C3")]
	[Address(RVA = "0x22D3504", Offset = "0x22CF504", VA = "0x22D3504")]
	public LeanAudioOptions setWaveStyle(LeanAudioWaveStyle style)
	{
		return null;
	}

	[Token(Token = "0x60002C4")]
	[Address(RVA = "0x22D3510", Offset = "0x22CF510", VA = "0x22D3510")]
	public LeanAudioOptions setWaveNoiseScale(float waveScale)
	{
		return null;
	}

	[Token(Token = "0x60002C5")]
	[Address(RVA = "0x22D351C", Offset = "0x22CF51C", VA = "0x22D351C")]
	public LeanAudioOptions setWaveNoiseInfluence(float influence)
	{
		return null;
	}
}
