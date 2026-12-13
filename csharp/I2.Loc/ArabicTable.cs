using System.Collections.Generic;
using Il2CppDummyDll;

namespace I2.Loc;

[Token(Token = "0x20001BA")]
internal class ArabicTable
{
	[Token(Token = "0x40009BE")]
	[FieldOffset(Offset = "0x0")]
	private static List<ArabicMapping> mapList;

	[Token(Token = "0x40009BF")]
	[FieldOffset(Offset = "0x8")]
	private static ArabicTable arabicMapper;

	[Token(Token = "0x1700009A")]
	internal static ArabicTable ArabicMapper
	{
		[Token(Token = "0x6000C06")]
		[Address(RVA = "0x21D8C88", Offset = "0x21D4C88", VA = "0x21D8C88")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000C05")]
	[Address(RVA = "0x21D767C", Offset = "0x21D367C", VA = "0x21D767C")]
	private ArabicTable()
	{
	}

	[Token(Token = "0x6000C07")]
	[Address(RVA = "0x21D8CF8", Offset = "0x21D4CF8", VA = "0x21D8CF8")]
	internal int Convert(int toBeConverted)
	{
		return default;
	}
}
