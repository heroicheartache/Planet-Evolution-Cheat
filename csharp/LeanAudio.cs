using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000051")]
public class LeanAudio
{
	[Token(Token = "0x40001A6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static float MIN_FREQEUNCY_PERIOD;

	[Token(Token = "0x40001A7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
	public static int PROCESSING_ITERATIONS_MAX;

	[Token(Token = "0x40001A8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	public static float[] generatedWaveDistances;

	[Token(Token = "0x40001A9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	public static int generatedWaveDistancesCount;

	[Token(Token = "0x40001AA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private static float[] longList;

	[Token(Token = "0x60002AD")]
	[Address(RVA = "0x22D21C8", Offset = "0x22CE1C8", VA = "0x22D21C8")]
	public static LeanAudioOptions options()
	{
		return null;
	}

	[Token(Token = "0x60002AE")]
	[Address(RVA = "0x22D22F8", Offset = "0x22CE2F8", VA = "0x22D22F8")]
	public static LeanAudioStream createAudioStream(AnimationCurve volume, AnimationCurve frequency, [Optional] LeanAudioOptions options)
	{
		return null;
	}

	[Token(Token = "0x60002AF")]
	[Address(RVA = "0x22D2C58", Offset = "0x22CEC58", VA = "0x22D2C58")]
	public static AudioClip createAudio(AnimationCurve volume, AnimationCurve frequency, [Optional] LeanAudioOptions options)
	{
		return null;
	}

	[Token(Token = "0x60002B0")]
	[Address(RVA = "0x22D23C8", Offset = "0x22CE3C8", VA = "0x22D23C8")]
	private static int createAudioWave(AnimationCurve volume, AnimationCurve frequency, LeanAudioOptions options)
	{
		return default;
	}

	[Token(Token = "0x60002B1")]
	[Address(RVA = "0x22D2750", Offset = "0x22CE750", VA = "0x22D2750")]
	private static AudioClip createAudioFromWave(int waveLength, LeanAudioOptions options)
	{
		return null;
	}

	[Token(Token = "0x60002B2")]
	[Address(RVA = "0x22D2D1C", Offset = "0x22CED1C", VA = "0x22D2D1C")]
	private static void OnAudioSetPosition(int newPosition)
	{
	}

	[Token(Token = "0x60002B3")]
	[Address(RVA = "0x22D2D24", Offset = "0x22CED24", VA = "0x22D2D24")]
	public static AudioClip generateAudioFromCurve(AnimationCurve curve, int frequencyRate = 44100)
	{
		return null;
	}

	[Token(Token = "0x60002B4")]
	[Address(RVA = "0x22D2EB8", Offset = "0x22CEEB8", VA = "0x22D2EB8")]
	public static AudioSource play(AudioClip audio, float volume)
	{
		return null;
	}

	[Token(Token = "0x60002B5")]
	[Address(RVA = "0x22D30C4", Offset = "0x22CF0C4", VA = "0x22D30C4")]
	public static AudioSource play(AudioClip audio)
	{
		return null;
	}

	[Token(Token = "0x60002B6")]
	[Address(RVA = "0x22D3174", Offset = "0x22CF174", VA = "0x22D3174")]
	public static AudioSource play(AudioClip audio, Vector3 pos)
	{
		return null;
	}

	[Token(Token = "0x60002B7")]
	[Address(RVA = "0x22D31F8", Offset = "0x22CF1F8", VA = "0x22D31F8")]
	public static AudioSource play(AudioClip audio, Vector3 pos, float volume)
	{
		return null;
	}

	[Token(Token = "0x60002B8")]
	[Address(RVA = "0x22D2F8C", Offset = "0x22CEF8C", VA = "0x22D2F8C")]
	public static AudioSource playClipAt(AudioClip clip, Vector3 pos)
	{
		return null;
	}

	[Token(Token = "0x60002B9")]
	[Address(RVA = "0x22D32B0", Offset = "0x22CF2B0", VA = "0x22D32B0")]
	public static void printOutAudioClip(AudioClip audioClip, ref AnimationCurve curve, float scaleX = 1f)
	{
	}

	[Token(Token = "0x60002BA")]
	[Address(RVA = "0x22D3444", Offset = "0x22CF444", VA = "0x22D3444")]
	public LeanAudio()
	{
	}
}
