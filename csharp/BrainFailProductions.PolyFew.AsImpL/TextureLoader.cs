using System.IO;
using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFew.AsImpL;

[Token(Token = "0x200011B")]
public class TextureLoader : MonoBehaviour
{
	[Token(Token = "0x200011C")]
	private class TgaHeader
	{
		[Token(Token = "0x40006E0")]
		[FieldOffset(Offset = "0x10")]
		public byte identSize;

		[Token(Token = "0x40006E1")]
		[FieldOffset(Offset = "0x11")]
		public byte colorMapType;

		[Token(Token = "0x40006E2")]
		[FieldOffset(Offset = "0x12")]
		public byte imageType;

		[Token(Token = "0x40006E3")]
		[FieldOffset(Offset = "0x14")]
		public ushort colorMapStart;

		[Token(Token = "0x40006E4")]
		[FieldOffset(Offset = "0x16")]
		public ushort colorMapLength;

		[Token(Token = "0x40006E5")]
		[FieldOffset(Offset = "0x18")]
		public byte colorMapBits;

		[Token(Token = "0x40006E6")]
		[FieldOffset(Offset = "0x1A")]
		public ushort xStart;

		[Token(Token = "0x40006E7")]
		[FieldOffset(Offset = "0x1C")]
		public ushort ySstart;

		[Token(Token = "0x40006E8")]
		[FieldOffset(Offset = "0x1E")]
		public ushort width;

		[Token(Token = "0x40006E9")]
		[FieldOffset(Offset = "0x20")]
		public ushort height;

		[Token(Token = "0x40006EA")]
		[FieldOffset(Offset = "0x22")]
		public byte bits;

		[Token(Token = "0x40006EB")]
		[FieldOffset(Offset = "0x23")]
		public byte descriptor;

		[Token(Token = "0x6000848")]
		[Address(RVA = "0x247DA20", Offset = "0x2479A20", VA = "0x247DA20")]
		public TgaHeader()
		{
		}
	}

	[Token(Token = "0x6000841")]
	[Address(RVA = "0x247C8F4", Offset = "0x24788F4", VA = "0x247C8F4")]
	public static Texture2D LoadTextureFromUrl(string url)
	{
		return null;
	}

	[Token(Token = "0x6000842")]
	[Address(RVA = "0x247C9D0", Offset = "0x24789D0", VA = "0x247C9D0")]
	public static Texture2D LoadTexture(string fileName)
	{
		return null;
	}

	[Token(Token = "0x6000843")]
	[Address(RVA = "0x247CF48", Offset = "0x2478F48", VA = "0x247CF48")]
	public static Texture2D LoadTGA(string fileName)
	{
		return null;
	}

	[Token(Token = "0x6000844")]
	[Address(RVA = "0x247CBEC", Offset = "0x2478BEC", VA = "0x247CBEC")]
	public static Texture2D LoadDDSManual(string ddsPath)
	{
		return null;
	}

	[Token(Token = "0x6000845")]
	[Address(RVA = "0x247D074", Offset = "0x2479074", VA = "0x247D074")]
	public static Texture2D LoadTGA(Stream TGAStream)
	{
		return null;
	}

	[Token(Token = "0x6000846")]
	[Address(RVA = "0x247D5F4", Offset = "0x24795F4", VA = "0x247D5F4")]
	private static TgaHeader LoadTgaHeader(BinaryReader r)
	{
		return null;
	}

	[Token(Token = "0x6000847")]
	[Address(RVA = "0x247DA2C", Offset = "0x2479A2C", VA = "0x247DA2C")]
	public TextureLoader()
	{
	}
}
