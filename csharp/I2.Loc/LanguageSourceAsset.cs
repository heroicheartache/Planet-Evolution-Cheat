using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x2000178")]
[CreateAssetMenu(fileName = "I2Languages", menuName = "I2 Localization/LanguageSource", order = 1)]
public class LanguageSourceAsset : ScriptableObject, ILanguageSource
{
	[Token(Token = "0x4000899")]
	[FieldOffset(Offset = "0x18")]
	public LanguageSourceData mSource;

	[Token(Token = "0x17000088")]
	public LanguageSourceData SourceData
	{
		[Token(Token = "0x6000A2F")]
		[Address(RVA = "0x24A4DD4", Offset = "0x24A0DD4", VA = "0x24A4DD4", Slot = "4")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000A30")]
		[Address(RVA = "0x24A4DE0", Offset = "0x24A0DE0", VA = "0x24A4DE0", Slot = "5")]
		set
		{
		}
	}

	[Token(Token = "0x6000A31")]
	[Address(RVA = "0x24A4DEC", Offset = "0x24A0DEC", VA = "0x24A4DEC")]
	public LanguageSourceAsset()
	{
	}
}
