using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlanetEvolution;

[Token(Token = "0x20002DE")]
public class CrossPromoPopup : AbstractPopup
{
	[Token(Token = "0x20002DF")]
	private enum CrossPromoGameTypes
	{
		[Token(Token = "0x40011FA")]
		LEEK_FACTORY_TYCOON,
		[Token(Token = "0x40011FB")]
		GRIM_DEFENDER,
		[Token(Token = "0x40011FC")]
		TAP_TAP_GOOSE
	}

	[Token(Token = "0x40011F0")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private ScrollRect VerticalScrollView;

	[Token(Token = "0x40011F1")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private ScrollRect[] ScreenshotScrollViews;

	[Token(Token = "0x40011F2")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Color ScreenshotDotInActiveColor;

	[Token(Token = "0x40011F3")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private Image[] LeekScreenshotsDots;

	[Token(Token = "0x40011F4")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private Image[] GDScreenshotsDots;

	[Token(Token = "0x40011F5")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private Image[] GooseScreenshotsDots;

	[Token(Token = "0x40011F6")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private TextMeshProUGUI[] LocalizedTexts;

	[Token(Token = "0x40011F7")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private Sprite AppStoreBadgeTexture;

	[Token(Token = "0x40011F8")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private Image[] StoreBadgeImages;

	[Token(Token = "0x60018E9")]
	[Address(RVA = "0x22BA438", Offset = "0x22B6438", VA = "0x22BA438", Slot = "8")]
	public override PopupTypes bqb()
	{
		return default;
	}

	[Token(Token = "0x60018EA")]
	[Address(RVA = "0x22BA444", Offset = "0x22B6444", VA = "0x22BA444", Slot = "5")]
	internal override void Show(PopupArgs popupArgs)
	{
	}

	[Token(Token = "0x60018EB")]
	[Address(RVA = "0x22BA568", Offset = "0x22B6568", VA = "0x22BA568", Slot = "6")]
	internal override void Hide()
	{
	}

	[Token(Token = "0x60018EC")]
	[Address(RVA = "0x22BA60C", Offset = "0x22B660C", VA = "0x22BA60C", Slot = "7")]
	public override void OnButtonPressed(string buttonName)
	{
	}

	[Token(Token = "0x60018ED")]
	[Address(RVA = "0x22BA8C0", Offset = "0x22B68C0", VA = "0x22BA8C0")]
	private void bqd(CrossPromoGameTypes a)
	{
	}

	[Token(Token = "0x60018EE")]
	[Address(RVA = "0x22BAA10", Offset = "0x22B6A10", VA = "0x22BAA10")]
	public void OnLeekScreenshotScrollViewValueChanged(Vector2 value)
	{
	}

	[Token(Token = "0x60018EF")]
	[Address(RVA = "0x22BABF8", Offset = "0x22B6BF8", VA = "0x22BABF8")]
	public void OnGDSScreenshotScrollViewValueChanged(Vector2 value)
	{
	}

	[Token(Token = "0x60018F0")]
	[Address(RVA = "0x22BADE0", Offset = "0x22B6DE0", VA = "0x22BADE0")]
	public void OnGooseScreenshotScrollViewValueChanged(Vector2 value)
	{
	}

	[Token(Token = "0x60018F1")]
	[Address(RVA = "0x22BAFC8", Offset = "0x22B6FC8", VA = "0x22BAFC8")]
	public void OnLocalizeCallback()
	{
	}

	[Token(Token = "0x60018F2")]
	[Address(RVA = "0x22BB130", Offset = "0x22B7130", VA = "0x22BB130")]
	public CrossPromoPopup()
	{
	}
}
