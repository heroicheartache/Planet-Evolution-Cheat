using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x20002BC")]
public class cz : MonoBehaviour
{
	[Token(Token = "0x40010D5")]
	private const float dci = 0.1f;

	[Token(Token = "0x40010D6")]
	[FieldOffset(Offset = "0x20")]
	private float dcj;

	[Token(Token = "0x40010D7")]
	[FieldOffset(Offset = "0x28")]
	public RectTransform ScrollRectContentRectTransform;

	[Token(Token = "0x40010D8")]
	[FieldOffset(Offset = "0x30")]
	public TextMeshProUGUI StarterPackPremiumCurrencyText;

	[Token(Token = "0x40010D9")]
	[FieldOffset(Offset = "0x38")]
	public TextMeshProUGUI[] PremiumCurrencyCountTexts;

	[Token(Token = "0x40010DA")]
	[FieldOffset(Offset = "0x40")]
	public Image StarterPackBackgroundImage;

	[Token(Token = "0x40010DB")]
	[FieldOffset(Offset = "0x48")]
	public Image StarterPackArrowImage;

	[Token(Token = "0x40010DC")]
	[FieldOffset(Offset = "0x50")]
	public GameObject[] AdFreeIconGameObjects;

	[Token(Token = "0x40010DD")]
	[FieldOffset(Offset = "0x58")]
	public RectTransform[] BlackHolesQuantityRectTransforms;

	[Token(Token = "0x40010DE")]
	[FieldOffset(Offset = "0x60")]
	public Image ShopButtonOfferAttentionImage;

	[Token(Token = "0x40010DF")]
	[FieldOffset(Offset = "0x68")]
	public RectTransform StarterPackRectTransform;

	[Token(Token = "0x40010E0")]
	[FieldOffset(Offset = "0x70")]
	public RectTransform BlackHolesRectTransform;

	[Token(Token = "0x40010E1")]
	[FieldOffset(Offset = "0x78")]
	public RectTransform SpecialOffer1RectTransform;

	[Token(Token = "0x40010E2")]
	[FieldOffset(Offset = "0x80")]
	public RectTransform SpecialOffer1HourGlassRectTransform;

	[Token(Token = "0x40010E3")]
	[FieldOffset(Offset = "0x88")]
	public TextMeshProUGUI SpecialOffer1TimerText;

	[Token(Token = "0x40010E4")]
	[FieldOffset(Offset = "0x90")]
	public Image SpecialOffer1PurchasedBackgroundImage;

	[Token(Token = "0x40010E5")]
	[FieldOffset(Offset = "0x98")]
	public Image SpecialOffer1PurchasedArrowImage;

	[Token(Token = "0x40010E6")]
	[FieldOffset(Offset = "0xA0")]
	public RectTransform[] BlackHolesParentRectTransforms;

	[Token(Token = "0x40010E7")]
	[FieldOffset(Offset = "0xA8")]
	public RectTransform IAPContentRectTransform;

	[Token(Token = "0x40010E8")]
	[FieldOffset(Offset = "0xB0")]
	public RectTransform BlackHolesSBackgroundRectTransform;

	[Token(Token = "0x40010E9")]
	[FieldOffset(Offset = "0xB8")]
	public RectTransform BlackHolesSBackgroundFrameRectTransform;

	[Token(Token = "0x40010EA")]
	[FieldOffset(Offset = "0xC0")]
	public RectTransform BlackHolesSQuantityBackgroundRectTransform;

	[Token(Token = "0x40010EB")]
	[FieldOffset(Offset = "0xC8")]
	public RectTransform BlackHolesSPurchaseButtonBackgroundRectTransform;

	[Token(Token = "0x40010EC")]
	[FieldOffset(Offset = "0xD0")]
	public RectTransform BlackHolesSPurchaseButtonRectTransform;

	[Token(Token = "0x40010ED")]
	[FieldOffset(Offset = "0xD8")]
	public RectTransform BlackHolesXXLBackgroundRectTransform;

	[Token(Token = "0x40010EE")]
	[FieldOffset(Offset = "0xE0")]
	public RectTransform BlackHolesXXLBackgroundFrameRectTransform;

	[Token(Token = "0x40010EF")]
	[FieldOffset(Offset = "0xE8")]
	public RectTransform BlackHolesXXLQuantityBackgroundRectTransform;

	[Token(Token = "0x40010F0")]
	[FieldOffset(Offset = "0xF0")]
	public RectTransform BlackHolesXXLPurchaseButtonBackgroundRectTransform;

	[Token(Token = "0x40010F1")]
	[FieldOffset(Offset = "0xF8")]
	public RectTransform BlackHolesXXLPurchaseButtonRectTransform;

	[Token(Token = "0x40010F2")]
	[FieldOffset(Offset = "0x100")]
	public RectTransform BlackHolesXXLValueNumbersPositionParentRectTransform;

	[Token(Token = "0x40010F3")]
	[FieldOffset(Offset = "0x108")]
	public RectTransform BlackHolesXXLNoAdsContainerButtonRectTransform;

	[Token(Token = "0x40010F4")]
	[FieldOffset(Offset = "0x110")]
	public RectTransform BlackHolesMNoAdsIAPContainer;

	[Token(Token = "0x40010F5")]
	[FieldOffset(Offset = "0x118")]
	public RectTransform BlackHolesMGoldenFrame;

	[Token(Token = "0x40010F6")]
	[FieldOffset(Offset = "0x120")]
	public RectTransform AdTicketsParentRectTransform;

	[Token(Token = "0x40010F7")]
	[FieldOffset(Offset = "0x128")]
	public RectTransform AdTicketsLabelHeaderTextRectTransform;

	[Token(Token = "0x40010F8")]
	[FieldOffset(Offset = "0x130")]
	public RectTransform AdTicketsLabelIconRectTransform;

	[Token(Token = "0x40010F9")]
	[FieldOffset(Offset = "0x138")]
	private bool dck;

	[Token(Token = "0x40010FA")]
	[FieldOffset(Offset = "0x139")]
	private bool dcl;

	[Token(Token = "0x40010FB")]
	[FieldOffset(Offset = "0x140")]
	private DateTime dcm;

	[Token(Token = "0x40010FC")]
	[FieldOffset(Offset = "0x148")]
	private int dcn;

	[Token(Token = "0x40010FE")]
	[FieldOffset(Offset = "0x14D")]
	private bool dcp;

	[Token(Token = "0x40010FF")]
	[FieldOffset(Offset = "0x150")]
	private float dcq;

	[Token(Token = "0x4001100")]
	[FieldOffset(Offset = "0x158")]
	private long dcr;

	[Token(Token = "0x4001101")]
	[FieldOffset(Offset = "0x160")]
	private int dcs;

	[Token(Token = "0x4001102")]
	[FieldOffset(Offset = "0x164")]
	private int dct;

	[Token(Token = "0x4001103")]
	[FieldOffset(Offset = "0x168")]
	private bool dcu;

	[Token(Token = "0x170001FD")]
	internal bool dco
	{
		[Token(Token = "0x60017FF")]
		[Address(RVA = "0x229F138", Offset = "0x229B138", VA = "0x229F138")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x60017ED")]
		[Address(RVA = "0x229BF80", Offset = "0x2297F80", VA = "0x229BF80")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x60017E1")]
	[Address(RVA = "0x2298804", Offset = "0x2294804", VA = "0x2298804")]
	private void nxs()
	{
	}

	[Token(Token = "0x60017E2")]
	[Address(RVA = "0x2298BAC", Offset = "0x2294BAC", VA = "0x2298BAC")]
	internal void nap(bool a)
	{
	}

	[Token(Token = "0x60017E3")]
	[Address(RVA = "0x2298FC8", Offset = "0x2294FC8", VA = "0x2298FC8")]
	internal void bmh(cs.SpecialOfferTypes a)
	{
	}

	[Token(Token = "0x60017E4")]
	[Address(RVA = "0x2299654", Offset = "0x2295654", VA = "0x2299654")]
	[CompilerGenerated]
	private void bmm()
	{
	}

	[Token(Token = "0x60017E5")]
	[Address(RVA = "0x229971C", Offset = "0x229571C", VA = "0x229971C")]
	internal void bmd()
	{
	}

	[Token(Token = "0x60017E6")]
	[Address(RVA = "0x229A498", Offset = "0x2296498", VA = "0x229A498")]
	internal void oht(cs.SpecialOfferTypes a)
	{
	}

	[Token(Token = "0x60017E7")]
	[Address(RVA = "0x229A73C", Offset = "0x229673C", VA = "0x229A73C")]
	internal void gct()
	{
	}

	[Token(Token = "0x60017E8")]
	[Address(RVA = "0x229AF00", Offset = "0x2296F00", VA = "0x229AF00")]
	internal void dmv(cs.SpecialOfferTypes a)
	{
	}

	[Token(Token = "0x60017E9")]
	[Address(RVA = "0x229B1A4", Offset = "0x22971A4", VA = "0x229B1A4")]
	internal void lqw(bool a)
	{
	}

	[Token(Token = "0x60017EA")]
	[Address(RVA = "0x229B438", Offset = "0x2297438", VA = "0x229B438")]
	internal void bmg(cs.SpecialOfferTypes a, long b)
	{
	}

	[Token(Token = "0x60017EB")]
	[Address(RVA = "0x229BF6C", Offset = "0x2297F6C", VA = "0x229BF6C")]
	[CompilerGenerated]
	private void bmj(object a, bool b)
	{
	}

	[Token(Token = "0x60017EC")]
	[Address(RVA = "0x229BF78", Offset = "0x2297F78", VA = "0x229BF78")]
	[CompilerGenerated]
	private void bmk(object a, EventArgs b)
	{
	}

	[Token(Token = "0x60017EE")]
	[Address(RVA = "0x229BF8C", Offset = "0x2297F8C", VA = "0x229BF8C")]
	internal void fzd(bool a)
	{
	}

	[Token(Token = "0x60017EF")]
	[Address(RVA = "0x229C3A8", Offset = "0x22983A8", VA = "0x229C3A8")]
	public cz()
	{
	}

	[Token(Token = "0x60017F0")]
	[Address(RVA = "0x229C3BC", Offset = "0x22983BC", VA = "0x229C3BC")]
	[CompilerGenerated]
	private void bmn()
	{
	}

	[Token(Token = "0x60017F1")]
	[Address(RVA = "0x229C58C", Offset = "0x229858C", VA = "0x229C58C")]
	[CompilerGenerated]
	private void bml()
	{
	}

	[Token(Token = "0x60017F2")]
	[Address(RVA = "0x229C788", Offset = "0x2298788", VA = "0x229C788")]
	private void lkn()
	{
	}

	[Token(Token = "0x60017F3")]
	[Address(RVA = "0x229CB30", Offset = "0x2298B30", VA = "0x229CB30")]
	internal void keq()
	{
	}

	[Token(Token = "0x60017F4")]
	[Address(RVA = "0x229A128", Offset = "0x2296128", VA = "0x229A128")]
	private void bmi()
	{
	}

	[Token(Token = "0x60017F5")]
	[Address(RVA = "0x229D2F4", Offset = "0x22992F4", VA = "0x229D2F4")]
	[CompilerGenerated]
	private void bmo()
	{
	}

	[Token(Token = "0x60017F6")]
	[Address(RVA = "0x229BBD8", Offset = "0x2297BD8", VA = "0x229BBD8")]
	private void Update()
	{
	}

	[Token(Token = "0x60017F7")]
	[Address(RVA = "0x2299250", Offset = "0x2295250", VA = "0x2299250")]
	internal void bmf(bool a)
	{
	}

	[Token(Token = "0x60017F8")]
	[Address(RVA = "0x229D3B4", Offset = "0x22993B4", VA = "0x229D3B4")]
	private void gyp()
	{
	}

	[Token(Token = "0x60017F9")]
	[Address(RVA = "0x229D75C", Offset = "0x229975C", VA = "0x229D75C")]
	internal void ibh()
	{
	}

	[Token(Token = "0x60017FA")]
	[Address(RVA = "0x229DF20", Offset = "0x2299F20", VA = "0x229DF20")]
	internal void kge(bool a)
	{
	}

	[Token(Token = "0x60017FB")]
	[Address(RVA = "0x229E1B4", Offset = "0x229A1B4", VA = "0x229E1B4")]
	internal void mom(bool a)
	{
	}

	[Token(Token = "0x60017FC")]
	[Address(RVA = "0x229E5CC", Offset = "0x229A5CC", VA = "0x229E5CC")]
	private void ldy()
	{
	}

	[Token(Token = "0x60017FD")]
	[Address(RVA = "0x229E974", Offset = "0x229A974", VA = "0x229E974")]
	internal void mfj()
	{
	}

	[Token(Token = "0x60017FE")]
	[Address(RVA = "0x2299EB4", Offset = "0x2295EB4", VA = "0x2299EB4")]
	internal void bme(bool a)
	{
	}

	[Token(Token = "0x6001800")]
	[Address(RVA = "0x229F144", Offset = "0x229B144", VA = "0x229F144")]
	internal void dio(bool a)
	{
	}

	[Token(Token = "0x6001801")]
	[Address(RVA = "0x229F55C", Offset = "0x229B55C", VA = "0x229F55C")]
	private void lax()
	{
	}
}
