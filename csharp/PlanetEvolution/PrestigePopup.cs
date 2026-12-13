using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlanetEvolution;

[Token(Token = "0x20002EA")]
public class PrestigePopup : AbstractPopup
{
	[Token(Token = "0x4001221")]
	[FieldOffset(Offset = "0x30")]
	public TextMeshProUGUI StartFreshText;

	[Token(Token = "0x4001222")]
	[FieldOffset(Offset = "0x38")]
	public TextMeshProUGUI CurrentPrestigedTimesText;

	[Token(Token = "0x4001223")]
	[FieldOffset(Offset = "0x40")]
	public TextMeshProUGUI CurrentPrestigeMultiplierValueText;

	[Token(Token = "0x4001224")]
	[FieldOffset(Offset = "0x48")]
	public TextMeshProUGUI AfterResetMultiplierValueText;

	[Token(Token = "0x4001225")]
	[FieldOffset(Offset = "0x50")]
	public TextMeshProUGUI PrestigeNowButtonPCCountText;

	[Token(Token = "0x4001226")]
	[FieldOffset(Offset = "0x58")]
	public RectTransform MultiplierBackgroundRectTransform;

	[Token(Token = "0x4001227")]
	[FieldOffset(Offset = "0x60")]
	public Image PrestigeNowButtonImage;

	[Token(Token = "0x4001228")]
	[FieldOffset(Offset = "0x68")]
	public Color[] PrestigeNowButtonColors;

	[Token(Token = "0x4001229")]
	[FieldOffset(Offset = "0x70")]
	private bool dgp;

	[Token(Token = "0x6001923")]
	[Address(RVA = "0x22BEA60", Offset = "0x22BAA60", VA = "0x22BEA60", Slot = "5")]
	internal override void Show(PopupArgs popupArgs)
	{
	}

	[Token(Token = "0x6001924")]
	[Address(RVA = "0x22BF26C", Offset = "0x22BB26C", VA = "0x22BF26C", Slot = "8")]
	public override PopupTypes bqb()
	{
		return default;
	}

	[Token(Token = "0x6001925")]
	[Address(RVA = "0x22BF278", Offset = "0x22BB278", VA = "0x22BF278", Slot = "7")]
	public override void OnButtonPressed(string buttonName)
	{
	}

	[Token(Token = "0x6001926")]
	[Address(RVA = "0x22BF574", Offset = "0x22BB574", VA = "0x22BF574")]
	public PrestigePopup()
	{
	}
}
