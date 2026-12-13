using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace HexasphereGrid;

[Token(Token = "0x200020D")]
public class TextureScaler
{
	[Token(Token = "0x6000EB0")]
	[Address(RVA = "0x21E9F70", Offset = "0x21E5F70", VA = "0x21E9F70")]
	public static void Scale(Texture2D tex, int width, int height, [Optional][MetadataOffset(Offset = "0x5B9025")] FilterMode mode)
	{
	}

	[Token(Token = "0x6000EB1")]
	[Address(RVA = "0x21EA074", Offset = "0x21E6074", VA = "0x21EA074")]
	private static void _gpu_scale(Texture2D src, int width, int height, FilterMode fmode)
	{
	}

	[Token(Token = "0x6000EB2")]
	[Address(RVA = "0x21EA1A0", Offset = "0x21E61A0", VA = "0x21EA1A0")]
	public TextureScaler()
	{
	}
}
