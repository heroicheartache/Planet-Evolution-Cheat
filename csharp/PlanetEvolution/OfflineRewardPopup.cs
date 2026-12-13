using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlanetEvolution;

[Token(Token = "0x20002E5")]
public class OfflineRewardPopup : AbstractPopup
{
	[Token(Token = "0x20002E6")]
	public class OfflineRewardPopupArgs : PopupArgs
	{
		[Token(Token = "0x4001219")]
		[FieldOffset(Offset = "0x10")]
		public TimeSpan OfflineTime;

		[Token(Token = "0x6001916")]
		[Address(RVA = "0x22BE228", Offset = "0x22BA228", VA = "0x22BE228")]
		public OfflineRewardPopupArgs()
		{
		}
	}

	[Token(Token = "0x400120E")]
	[FieldOffset(Offset = "0x30")]
	public TextMeshProUGUI YouWereAwayText;

	[Token(Token = "0x400120F")]
	[FieldOffset(Offset = "0x38")]
	public GameObject StarterPackOfflineBonusGameObject;

	[Token(Token = "0x4001210")]
	[FieldOffset(Offset = "0x40")]
	public TextMeshProUGUI GravityRewardText;

	[Token(Token = "0x4001211")]
	[FieldOffset(Offset = "0x48")]
	public Color[] AdButtonColors;

	[Token(Token = "0x4001212")]
	[FieldOffset(Offset = "0x50")]
	public Image AdButtonImage;

	[Token(Token = "0x4001213")]
	[FieldOffset(Offset = "0x58")]
	public TextMeshProUGUI AdButtonMultiplicatorText;

	[Token(Token = "0x4001214")]
	[FieldOffset(Offset = "0x60")]
	public Color[] PCButtonColors;

	[Token(Token = "0x4001215")]
	[FieldOffset(Offset = "0x68")]
	public Image PCButtonImage;

	[Token(Token = "0x4001216")]
	[FieldOffset(Offset = "0x70")]
	public TextMeshProUGUI PCButtonPCCountText;

	[Token(Token = "0x4001217")]
	[FieldOffset(Offset = "0x78")]
	public TextMeshProUGUI PCButtonMultiplicatorText;

	[Token(Token = "0x4001218")]
	[FieldOffset(Offset = "0x80")]
	private ObscuredDouble dgo;

	[Token(Token = "0x6001910")]
	[Address(RVA = "0x22BCBB0", Offset = "0x22B8BB0", VA = "0x22BCBB0", Slot = "5")]
	internal override void Show(PopupArgs popupArgs)
	{
	}

	[Token(Token = "0x6001911")]
	[Address(RVA = "0x22BD920", Offset = "0x22B9920", VA = "0x22BD920", Slot = "6")]
	internal override void Hide()
	{
	}

	[Token(Token = "0x6001912")]
	[Address(RVA = "0x22BD9B0", Offset = "0x22B99B0", VA = "0x22BD9B0", Slot = "7")]
	public override void OnButtonPressed(string buttonName)
	{
	}

	[Token(Token = "0x6001913")]
	[Address(RVA = "0x22BE174", Offset = "0x22BA174", VA = "0x22BE174", Slot = "8")]
	public override PopupTypes bqb()
	{
		return default;
	}

	[Token(Token = "0x6001914")]
	[Address(RVA = "0x22BE180", Offset = "0x22BA180", VA = "0x22BE180")]
	private void bqn(bool a)
	{
	}

	[Token(Token = "0x6001915")]
	[Address(RVA = "0x22BE20C", Offset = "0x22BA20C", VA = "0x22BE20C")]
	public OfflineRewardPopup()
	{
	}
}
