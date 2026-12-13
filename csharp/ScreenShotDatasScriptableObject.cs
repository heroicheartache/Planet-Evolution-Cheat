using Il2CppDummyDll;
using TMPro;
using UnityEngine;

[Token(Token = "0x200006C")]
[CreateAssetMenu(fileName = "New ScreenShotDatas", menuName = "ScriptableObjects/ScreenShotDatas", order = 1)]
public class ScreenShotDatasScriptableObject : ScriptableObject
{
	[Token(Token = "0x400029F")]
	[FieldOffset(Offset = "0x18")]
	public SingleScreenShotData[] SingleScreenShotDatas;

	[Token(Token = "0x40002A0")]
	[FieldOffset(Offset = "0x20")]
	public TMP_FontAsset DefaultFont;

	[Token(Token = "0x40002A1")]
	[FieldOffset(Offset = "0x28")]
	public TMP_FontAsset RussiaFont;

	[Token(Token = "0x40002A2")]
	[FieldOffset(Offset = "0x30")]
	public TMP_FontAsset JapaneseFont;

	[Token(Token = "0x40002A3")]
	[FieldOffset(Offset = "0x38")]
	public TMP_FontAsset SimplifiedChineseFont;

	[Token(Token = "0x40002A4")]
	[FieldOffset(Offset = "0x40")]
	public TMP_FontAsset TraditionalChineseFont;

	[Token(Token = "0x40002A5")]
	[FieldOffset(Offset = "0x48")]
	public TMP_FontAsset VietnameseFont;

	[Token(Token = "0x40002A6")]
	[FieldOffset(Offset = "0x50")]
	public TMP_FontAsset KoreanFont;

	[Token(Token = "0x40002A7")]
	[FieldOffset(Offset = "0x58")]
	public Material DefaultFontMaterial;

	[Token(Token = "0x40002A8")]
	[FieldOffset(Offset = "0x60")]
	public Material RussiaFontMaterial;

	[Token(Token = "0x40002A9")]
	[FieldOffset(Offset = "0x68")]
	public Material JapaneseFontMaterial;

	[Token(Token = "0x40002AA")]
	[FieldOffset(Offset = "0x70")]
	public Material SimplifiedChineseFontMaterial;

	[Token(Token = "0x40002AB")]
	[FieldOffset(Offset = "0x78")]
	public Material TraditionalChineseFontMaterial;

	[Token(Token = "0x40002AC")]
	[FieldOffset(Offset = "0x80")]
	public Material VietnameseFontMaterial;

	[Token(Token = "0x40002AD")]
	[FieldOffset(Offset = "0x88")]
	public Material KoreanFontMaterial;

	[Token(Token = "0x6000483")]
	[Address(RVA = "0x242D594", Offset = "0x2429594", VA = "0x242D594")]
	public ScreenShotDatasScriptableObject()
	{
	}
}
