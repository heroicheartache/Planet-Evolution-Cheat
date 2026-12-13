using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x2000038")]
public class GeneralUISpace : MonoBehaviour
{
	[Token(Token = "0x40000DD")]
	[FieldOffset(Offset = "0x20")]
	public RectTransform mainWindow;

	[Token(Token = "0x40000DE")]
	[FieldOffset(Offset = "0x28")]
	public RectTransform mainParagraphText;

	[Token(Token = "0x40000DF")]
	[FieldOffset(Offset = "0x30")]
	public RectTransform mainTitleText;

	[Token(Token = "0x40000E0")]
	[FieldOffset(Offset = "0x38")]
	public RectTransform mainButton1;

	[Token(Token = "0x40000E1")]
	[FieldOffset(Offset = "0x40")]
	public RectTransform mainButton2;

	[Token(Token = "0x40000E2")]
	[FieldOffset(Offset = "0x48")]
	public RectTransform pauseRing1;

	[Token(Token = "0x40000E3")]
	[FieldOffset(Offset = "0x50")]
	public RectTransform pauseRing2;

	[Token(Token = "0x40000E4")]
	[FieldOffset(Offset = "0x58")]
	public RectTransform pauseWindow;

	[Token(Token = "0x40000E5")]
	[FieldOffset(Offset = "0x60")]
	public RectTransform chatWindow;

	[Token(Token = "0x40000E6")]
	[FieldOffset(Offset = "0x68")]
	public RectTransform chatRect;

	[Token(Token = "0x40000E7")]
	[FieldOffset(Offset = "0x70")]
	public Sprite[] chatSprites;

	[Token(Token = "0x40000E8")]
	[FieldOffset(Offset = "0x78")]
	public RectTransform chatBar1;

	[Token(Token = "0x40000E9")]
	[FieldOffset(Offset = "0x80")]
	public RectTransform chatBar2;

	[Token(Token = "0x40000EA")]
	[FieldOffset(Offset = "0x88")]
	public Text chatText;

	[Token(Token = "0x40000EB")]
	[FieldOffset(Offset = "0x90")]
	public RectTransform rawImageRect;

	[Token(Token = "0x60000B6")]
	[Address(RVA = "0x21B94F4", Offset = "0x21B54F4", VA = "0x21B94F4")]
	private void Start()
	{
	}

	[Token(Token = "0x60000B7")]
	[Address(RVA = "0x21B9D68", Offset = "0x21B5D68", VA = "0x21B9D68")]
	public GeneralUISpace()
	{
	}
}
