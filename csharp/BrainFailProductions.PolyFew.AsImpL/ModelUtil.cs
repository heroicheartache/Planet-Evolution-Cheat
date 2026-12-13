using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFew.AsImpL;

[Token(Token = "0x20000F5")]
public class ModelUtil
{
	[Token(Token = "0x20000F6")]
	public enum MtlBlendMode
	{
		[Token(Token = "0x40005CC")]
		OPAQUE,
		[Token(Token = "0x40005CD")]
		CUTOUT,
		[Token(Token = "0x40005CE")]
		FADE,
		[Token(Token = "0x40005CF")]
		TRANSPARENT
	}

	[Token(Token = "0x6000789")]
	[Address(RVA = "0x2468F18", Offset = "0x2464F18", VA = "0x2468F18")]
	public static void SetupMaterialWithBlendMode(Material mtl, MtlBlendMode mode)
	{
	}

	[Token(Token = "0x600078A")]
	[Address(RVA = "0x24693C0", Offset = "0x24653C0", VA = "0x24693C0")]
	public static bool ScanTransparentPixels(Texture2D texture, ref MtlBlendMode mode)
	{
		return default;
	}

	[Token(Token = "0x600078B")]
	[Address(RVA = "0x246957C", Offset = "0x246557C", VA = "0x246957C")]
	public static void DetectMtlBlendFadeOrCutout(float alpha, ref MtlBlendMode mode, ref bool noDoubt)
	{
	}

	[Token(Token = "0x600078C")]
	[Address(RVA = "0x24695CC", Offset = "0x24655CC", VA = "0x24695CC")]
	public static Texture2D HeightToNormalMap(Texture2D bumpMap, float amount = 1f)
	{
		return null;
	}

	[Token(Token = "0x600078D")]
	[Address(RVA = "0x24699D0", Offset = "0x24659D0", VA = "0x24699D0")]
	private static int WrapInt(int pos, int boundary)
	{
		return default;
	}

	[Token(Token = "0x600078E")]
	[Address(RVA = "0x24699EC", Offset = "0x24659EC", VA = "0x24699EC")]
	public ModelUtil()
	{
	}
}
