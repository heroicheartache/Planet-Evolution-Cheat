using System;
using System.Runtime.CompilerServices;
using CodeStage.AntiCheat.ObscuredTypes;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PlanetEvolution;

[Token(Token = "0x2000302")]
public class WorldMapUI : MonoBehaviour
{
	[Token(Token = "0x40012C3")]
	internal const int djf = 8;

	[Token(Token = "0x40012C4")]
	private const float djg = 1f;

	[Token(Token = "0x40012C5")]
	[FieldOffset(Offset = "0x0")]
	private static float[] djh;

	[Token(Token = "0x40012C6")]
	[FieldOffset(Offset = "0x20")]
	[CompilerGenerated]
	private EventHandler<bool> m_dji;

	[Token(Token = "0x40012C7")]
	[FieldOffset(Offset = "0x28")]
	[CompilerGenerated]
	private EventHandler<int> m_djj;

	[Token(Token = "0x40012C9")]
	[FieldOffset(Offset = "0x38")]
	public RectTransform WorldMapRectTransform;

	[Token(Token = "0x40012CA")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private ScrollRect TheScrollRect;

	[Token(Token = "0x40012CB")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private RectTransform PullParentRectTransform;

	[Token(Token = "0x40012CC")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private int PullParentPulledOutPositionX;

	[Token(Token = "0x40012CD")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private Image BackgroundImage;

	[Token(Token = "0x40012CE")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private Image ScoreBackgroundImage;

	[Token(Token = "0x40012CF")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private Image BottomBorderLine;

	[Token(Token = "0x40012D0")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private RectTransform[] ContentItems;

	[Token(Token = "0x40012D1")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private RectTransform[] PlanetRectTransforms;

	[Token(Token = "0x40012D2")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private float[] PlanetIncomeTextsYOffsets;

	[Token(Token = "0x40012D3")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	private Image[] GrayPlanetImages;

	[Token(Token = "0x40012D4")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	private Image[] ColoredPlanetImages;

	[Token(Token = "0x40012D5")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	private PathArrowsContainer[] PathArrowsContainers;

	[Token(Token = "0x40012D6")]
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	private Color[] PathArrowColors;

	[Token(Token = "0x40012D7")]
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	private GameObject[] UnlockParents;

	[Token(Token = "0x40012D8")]
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	private GameObject[] LockGameObjects;

	[Token(Token = "0x40012D9")]
	[FieldOffset(Offset = "0xB8")]
	[SerializeField]
	private Image[] UnlockButtonImages;

	[Token(Token = "0x40012DA")]
	[FieldOffset(Offset = "0xC0")]
	[SerializeField]
	private Color[] UnlockButtonColors;

	[Token(Token = "0x40012DB")]
	[FieldOffset(Offset = "0xC8")]
	[SerializeField]
	private TextMeshProUGUI[] UnlockButtonPricesTexts;

	[Token(Token = "0x40012DC")]
	[FieldOffset(Offset = "0xD0")]
	[SerializeField]
	private RectTransform[] GravityEarningsParentRectTransforms;

	[Token(Token = "0x40012DD")]
	[FieldOffset(Offset = "0xD8")]
	[SerializeField]
	private TextMeshProUGUI[] PlanetsGravityPerSecondTexts;

	[Token(Token = "0x40012DE")]
	[FieldOffset(Offset = "0xE0")]
	[SerializeField]
	private Button[] EnterWorldButtonGameObjects;

	[Token(Token = "0x40012DF")]
	[FieldOffset(Offset = "0xE8")]
	[SerializeField]
	private GameObject[] ActiveBannerRectTransforms;

	[Token(Token = "0x40012E0")]
	[FieldOffset(Offset = "0xF0")]
	[SerializeField]
	private RectTransform[] Planet_0_RenderTextureRectTransforms;

	[Token(Token = "0x40012E1")]
	[FieldOffset(Offset = "0xF8")]
	[SerializeField]
	private RectTransform[] Planet_1_RenderTextureRectTransforms;

	[Token(Token = "0x40012E2")]
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	private RectTransform[] Planet_2_RenderTextureRectTransforms;

	[Token(Token = "0x40012E3")]
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	private RectTransform[] Planet_3_RenderTextureRectTransforms;

	[Token(Token = "0x40012E4")]
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	private RectTransform[] Planet_4_RenderTextureRectTransforms;

	[Token(Token = "0x40012E5")]
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	private RectTransform[] Planet_5_RenderTextureRectTransforms;

	[Token(Token = "0x40012E6")]
	[FieldOffset(Offset = "0x120")]
	[SerializeField]
	private RectTransform[] Planet_6_RenderTextureRectTransforms;

	[Token(Token = "0x40012E7")]
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	private RawImage[] MaterialBeam_0_RawImages;

	[Token(Token = "0x40012E8")]
	[FieldOffset(Offset = "0x130")]
	[SerializeField]
	private RawImage[] MaterialBeam_1_RawImages;

	[Token(Token = "0x40012E9")]
	[FieldOffset(Offset = "0x138")]
	[SerializeField]
	private RawImage[] MaterialBeam_2_RawImages;

	[Token(Token = "0x40012EA")]
	[FieldOffset(Offset = "0x140")]
	[SerializeField]
	private RawImage[] MaterialBeam_3_RawImages;

	[Token(Token = "0x40012EB")]
	[FieldOffset(Offset = "0x148")]
	[SerializeField]
	private RawImage[] MaterialBeam_4_RawImages;

	[Token(Token = "0x40012EC")]
	[FieldOffset(Offset = "0x150")]
	[SerializeField]
	private RawImage[] MaterialBeam_5_RawImages;

	[Token(Token = "0x40012ED")]
	[FieldOffset(Offset = "0x158")]
	[SerializeField]
	private RawImage[] MaterialBeam_6_RawImages;

	[Token(Token = "0x40012EE")]
	[FieldOffset(Offset = "0x160")]
	[SerializeField]
	private RenderTexture[] Default_RenderTextures;

	[Token(Token = "0x40012EF")]
	[FieldOffset(Offset = "0x8")]
	private static RenderTexture[] djl;

	[Token(Token = "0x40012F0")]
	[FieldOffset(Offset = "0x168")]
	[SerializeField]
	private TextMeshProUGUI[] AdditionalBlackHolesTexts;

	[Token(Token = "0x40012F1")]
	[FieldOffset(Offset = "0x170")]
	private bool djm;

	[Token(Token = "0x40012F2")]
	[FieldOffset(Offset = "0x174")]
	private ObscuredInt djn;

	[Token(Token = "0x40012F3")]
	[FieldOffset(Offset = "0x184")]
	private bool djo;

	[Token(Token = "0x40012F4")]
	[FieldOffset(Offset = "0x188")]
	private float djp;

	[Token(Token = "0x40012F5")]
	[FieldOffset(Offset = "0x18C")]
	private float djq;

	[Token(Token = "0x40012F6")]
	[FieldOffset(Offset = "0x190")]
	private readonly float[] djr;

	[Token(Token = "0x40012F7")]
	[FieldOffset(Offset = "0x198")]
	private int djs;

	[Token(Token = "0x40012F8")]
	[FieldOffset(Offset = "0x19C")]
	private int djt;

	[Token(Token = "0x40012F9")]
	[FieldOffset(Offset = "0x1A0")]
	private bool dju;

	[Token(Token = "0x40012FA")]
	[FieldOffset(Offset = "0x1A1")]
	private bool djv;

	[Token(Token = "0x17000205")]
	internal bool djk
	{
		[Token(Token = "0x60019EB")]
		[Address(RVA = "0x22E4AB0", Offset = "0x22E0AB0", VA = "0x22E4AB0")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x60019EC")]
		[Address(RVA = "0x22E4ABC", Offset = "0x22E0ABC", VA = "0x22E4ABC")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x14000041")]
	internal event EventHandler<bool> dji
	{
		[Token(Token = "0x60019E7")]
		[Address(RVA = "0x22E47D0", Offset = "0x22E07D0", VA = "0x22E47D0")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60019E8")]
		[Address(RVA = "0x22E4888", Offset = "0x22E0888", VA = "0x22E4888")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000042")]
	internal event EventHandler<int> djj
	{
		[Token(Token = "0x60019E9")]
		[Address(RVA = "0x22E4940", Offset = "0x22E0940", VA = "0x22E4940")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60019EA")]
		[Address(RVA = "0x22E49F8", Offset = "0x22E09F8", VA = "0x22E49F8")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x60019ED")]
	[Address(RVA = "0x22E4AC8", Offset = "0x22E0AC8", VA = "0x22E4AC8")]
	internal void btm()
	{
	}

	[Token(Token = "0x60019EE")]
	[Address(RVA = "0x22E6A70", Offset = "0x22E2A70", VA = "0x22E6A70")]
	private void btn(object a, EventArgs b)
	{
	}

	[Token(Token = "0x60019EF")]
	[Address(RVA = "0x22E6ECC", Offset = "0x22E2ECC", VA = "0x22E6ECC")]
	private void bto(object a, float b)
	{
	}

	[Token(Token = "0x60019F0")]
	[Address(RVA = "0x22E6C10", Offset = "0x22E2C10", VA = "0x22E6C10")]
	internal void btp()
	{
	}

	[Token(Token = "0x60019F1")]
	[Address(RVA = "0x22E7150", Offset = "0x22E3150", VA = "0x22E7150")]
	private void btq(object a, EventArgs b)
	{
	}

	[Token(Token = "0x60019F2")]
	[Address(RVA = "0x22E71C4", Offset = "0x22E31C4", VA = "0x22E71C4")]
	private void btr(object a, double b)
	{
	}

	[Token(Token = "0x60019F3")]
	[Address(RVA = "0x22E7334", Offset = "0x22E3334", VA = "0x22E7334")]
	private void bts(object a, UpgradePurchasedEventArgs b)
	{
	}

	[Token(Token = "0x60019F4")]
	[Address(RVA = "0x22E7358", Offset = "0x22E3358", VA = "0x22E7358")]
	private void btt(object a, float b)
	{
	}

	[Token(Token = "0x60019F5")]
	[Address(RVA = "0x22E74C0", Offset = "0x22E34C0", VA = "0x22E74C0")]
	internal void btu(bool a)
	{
	}

	[Token(Token = "0x60019F6")]
	[Address(RVA = "0x22E74C8", Offset = "0x22E34C8", VA = "0x22E74C8")]
	public void OnButtonPressed(string buttonName)
	{
	}

	[Token(Token = "0x60019F7")]
	[Address(RVA = "0x22E81A8", Offset = "0x22E41A8", VA = "0x22E81A8")]
	private void btv(int a)
	{
	}

	[Token(Token = "0x60019F8")]
	[Address(RVA = "0x22E7A48", Offset = "0x22E3A48", VA = "0x22E7A48")]
	private void btw(int a)
	{
	}

	[Token(Token = "0x60019F9")]
	[Address(RVA = "0x22E8324", Offset = "0x22E4324", VA = "0x22E8324")]
	public void Show()
	{
	}

	[Token(Token = "0x60019FA")]
	[Address(RVA = "0x22E8780", Offset = "0x22E4780", VA = "0x22E8780")]
	public void Hide()
	{
	}

	[Token(Token = "0x60019FB")]
	[Address(RVA = "0x22E87B0", Offset = "0x22E47B0", VA = "0x22E87B0")]
	public void OnPullButtonPointerDown(BaseEventData eventData)
	{
	}

	[Token(Token = "0x60019FC")]
	[Address(RVA = "0x22E8870", Offset = "0x22E4870", VA = "0x22E8870")]
	public void OnPullButtonDrag(BaseEventData eventData)
	{
	}

	[Token(Token = "0x60019FD")]
	[Address(RVA = "0x22E8A20", Offset = "0x22E4A20", VA = "0x22E8A20")]
	public void OnPullButtonPointerUp(BaseEventData eventData)
	{
	}

	[Token(Token = "0x60019FE")]
	[Address(RVA = "0x22E8500", Offset = "0x22E4500", VA = "0x22E8500")]
	internal void btx(bool a)
	{
	}

	[Token(Token = "0x60019FF")]
	[Address(RVA = "0x22E5730", Offset = "0x22E1730", VA = "0x22E5730")]
	private void bty(bool a = false)
	{
	}

	[Token(Token = "0x6001A00")]
	[Address(RVA = "0x22E9098", Offset = "0x22E5098", VA = "0x22E9098")]
	private void btz(object a, UpgradePurchasedEventArgs b)
	{
	}

	[Token(Token = "0x6001A01")]
	[Address(RVA = "0x22E90A0", Offset = "0x22E50A0", VA = "0x22E90A0")]
	private void bua(object a, UpgradePurchasedEventArgs b)
	{
	}

	[Token(Token = "0x6001A02")]
	[Address(RVA = "0x22E8EBC", Offset = "0x22E4EBC", VA = "0x22E8EBC")]
	private void bub(RectTransform[] a)
	{
	}

	[Token(Token = "0x6001A03")]
	[Address(RVA = "0x22E5C10", Offset = "0x22E1C10", VA = "0x22E5C10")]
	private void buc()
	{
	}

	[Token(Token = "0x6001A04")]
	[Address(RVA = "0x22E89A4", Offset = "0x22E49A4", VA = "0x22E89A4")]
	private void bud(float a)
	{
	}

	[Token(Token = "0x6001A05")]
	[Address(RVA = "0x22E8E60", Offset = "0x22E4E60", VA = "0x22E8E60")]
	private void bue()
	{
	}

	[Token(Token = "0x6001A06")]
	[Address(RVA = "0x22E8CF0", Offset = "0x22E4CF0", VA = "0x22E8CF0")]
	private bool buf(float a)
	{
		return default;
	}

	[Token(Token = "0x6001A07")]
	[Address(RVA = "0x22E9740", Offset = "0x22E5740", VA = "0x22E9740")]
	public WorldMapUI()
	{
	}

	[Token(Token = "0x6001A09")]
	[Address(RVA = "0x22E9844", Offset = "0x22E5844", VA = "0x22E9844")]
	[CompilerGenerated]
	private void bug(object a, bool b)
	{
	}
}
