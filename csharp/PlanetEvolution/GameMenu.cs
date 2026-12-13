using System;
using System.Runtime.CompilerServices;
using DanielLochner.Assets.SimpleScrollSnap;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PlanetEvolution;

[Token(Token = "0x20002B6")]
public class GameMenu : MonoBehaviour
{
	[Token(Token = "0x20002B7")]
	public enum GameMenuTabTypes
	{
		[Token(Token = "0x40010C2")]
		UPGRADES,
		[Token(Token = "0x40010C3")]
		BOOSTER,
		[Token(Token = "0x40010C4")]
		IAP_SHOP,
		[Token(Token = "0x40010C5")]
		LEADERBOARD,
		[Token(Token = "0x40010C6")]
		MATTER
	}

	[Token(Token = "0x4001089")]
	private const int dbl = 4;

	[Token(Token = "0x400108A")]
	private const int dbm = 0;

	[Token(Token = "0x400108B")]
	[FieldOffset(Offset = "0x20")]
	public SimpleScrollSnap MenuScrollRect;

	[Token(Token = "0x400108C")]
	[FieldOffset(Offset = "0x28")]
	public RectTransform MenuScrollRectContentRectTransform;

	[Token(Token = "0x400108D")]
	[FieldOffset(Offset = "0x30")]
	public RectTransform[] MenuPanelsRectTransforms;

	[Token(Token = "0x400108E")]
	[FieldOffset(Offset = "0x38")]
	public RectTransform[] MenuButtonsIconsRectTransforms;

	[Token(Token = "0x400108F")]
	[FieldOffset(Offset = "0x40")]
	public Vector3 MenuButtonsDefaultScale;

	[Token(Token = "0x4001090")]
	[FieldOffset(Offset = "0x4C")]
	public Vector3 MenuButtonsSelectedFinalScale;

	[Token(Token = "0x4001091")]
	[FieldOffset(Offset = "0x58")]
	public RectTransform[] MenuButtonsParentRectTransforms;

	[Token(Token = "0x4001092")]
	[FieldOffset(Offset = "0x60")]
	public Image[] MenuButtonsBackgroundsImages;

	[Token(Token = "0x4001093")]
	[FieldOffset(Offset = "0x68")]
	public TextMeshProUGUI[] MenuButtonsTextMeshProUGUIs;

	[Token(Token = "0x4001094")]
	[FieldOffset(Offset = "0x70")]
	public Color[] MenuButtonsColors;

	[Token(Token = "0x4001095")]
	[FieldOffset(Offset = "0x78")]
	public RectTransform[] MenuButtonsBordersRectTransforms;

	[Token(Token = "0x4001096")]
	[FieldOffset(Offset = "0x80")]
	public RectTransform[] MenuButtonsAttentionRectTransforms;

	[Token(Token = "0x4001097")]
	[FieldOffset(Offset = "0x88")]
	public RectTransform[] MenuButtonAttentionScalingParentRectTransforms;

	[Token(Token = "0x4001098")]
	[FieldOffset(Offset = "0x90")]
	public RectTransform PullParentRectTransform;

	[Token(Token = "0x4001099")]
	[FieldOffset(Offset = "0x98")]
	public CanvasGroup MenuCanvasGroup;

	[Token(Token = "0x400109A")]
	[FieldOffset(Offset = "0xA0")]
	public RectTransform PullBarArrowRectTransform;

	[Token(Token = "0x400109B")]
	[FieldOffset(Offset = "0xA8")]
	public RectTransform PullBarRaycastRectTransform1;

	[Token(Token = "0x400109C")]
	[FieldOffset(Offset = "0xB0")]
	public RectTransform PullBarRaycastRectTransform2;

	[Token(Token = "0x400109D")]
	[FieldOffset(Offset = "0xB8")]
	public RectTransform WorldMapGameMenuOpenPositionHelperRectTransform;

	[Token(Token = "0x400109E")]
	[FieldOffset(Offset = "0xC0")]
	public RectTransform AdBoosterGameMenuOpenPositionHelperRectTransform;

	[Token(Token = "0x400109F")]
	[FieldOffset(Offset = "0xC8")]
	public RectTransform WorldMapGameMenuClosedPositionHelperRectTransform;

	[Token(Token = "0x40010A0")]
	[FieldOffset(Offset = "0xD0")]
	public RectTransform AdBoosterGameMenuClosedPositionHelperRectTransform;

	[Token(Token = "0x40010A1")]
	[FieldOffset(Offset = "0xD8")]
	public RectTransform WorldMapButtonRectTransform;

	[Token(Token = "0x40010A2")]
	[FieldOffset(Offset = "0xE0")]
	public RectTransform AdBoosterButtonRectTransform;

	[Token(Token = "0x40010A3")]
	[FieldOffset(Offset = "0xE8")]
	public RectTransform AdBoosterActiveParent;

	[Token(Token = "0x40010A4")]
	[FieldOffset(Offset = "0xF0")]
	public RectTransform MainButtonsInitialPositionHelper;

	[Token(Token = "0x40010A5")]
	[FieldOffset(Offset = "0xF8")]
	private Vector3 dbn;

	[Token(Token = "0x40010A6")]
	[FieldOffset(Offset = "0x104")]
	private Vector3 dbo;

	[Token(Token = "0x40010A7")]
	[FieldOffset(Offset = "0x110")]
	public TextMeshProUGUI AdBoosterButton2xText;

	[Token(Token = "0x40010A8")]
	[FieldOffset(Offset = "0x118")]
	public RectTransform OverButtonBackgroundRectTransform;

	[Token(Token = "0x40010A9")]
	[FieldOffset(Offset = "0x120")]
	public Image AdBoosterAdIconImage;

	[Token(Token = "0x40010AA")]
	[FieldOffset(Offset = "0x128")]
	public Image AdBoosterIconBacgroundImage;

	[Token(Token = "0x40010AB")]
	[FieldOffset(Offset = "0x130")]
	public Sprite[] AdBoosterButtonSprites;

	[Token(Token = "0x40010AC")]
	[FieldOffset(Offset = "0x138")]
	public Color[] AdBoosterIconBackgroundColors;

	[Token(Token = "0x40010AD")]
	[FieldOffset(Offset = "0x140")]
	public Image ShopButtonOfferAttentionBackgroundImage;

	[Token(Token = "0x40010AE")]
	[FieldOffset(Offset = "0x148")]
	public Image ShopButtonAttentionBackgroundImage;

	[Token(Token = "0x40010AF")]
	[FieldOffset(Offset = "0x150")]
	public RectTransform[] ButtonAttentionScalingParentRectTransforms;

	[Token(Token = "0x40010B0")]
	[FieldOffset(Offset = "0x158")]
	public UIGlitterEffect[] AdTicketsGlitterEffects;

	[Token(Token = "0x40010B1")]
	[FieldOffset(Offset = "0x160")]
	[SerializeField]
	private int PullParentPulledOutPositionY;

	[Token(Token = "0x40010B2")]
	[FieldOffset(Offset = "0x168")]
	[CompilerGenerated]
	private EventHandler<bool> m_dbp;

	[Token(Token = "0x40010B6")]
	[FieldOffset(Offset = "0x178")]
	[CompilerGenerated]
	private EventHandler<GameMenuTabTypes> m_dbt;

	[Token(Token = "0x40010B8")]
	[FieldOffset(Offset = "0x184")]
	private bool dbv;

	[Token(Token = "0x40010B9")]
	[FieldOffset(Offset = "0x188")]
	private float dbw;

	[Token(Token = "0x40010BA")]
	[FieldOffset(Offset = "0x18C")]
	private float dbx;

	[Token(Token = "0x40010BB")]
	[FieldOffset(Offset = "0x190")]
	private readonly float[] dby;

	[Token(Token = "0x40010BC")]
	[FieldOffset(Offset = "0x198")]
	private bool dbz;

	[Token(Token = "0x40010BD")]
	[FieldOffset(Offset = "0x199")]
	private bool dca;

	[Token(Token = "0x40010BE")]
	[FieldOffset(Offset = "0x19C")]
	private int dcb;

	[Token(Token = "0x40010BF")]
	[FieldOffset(Offset = "0x1A0")]
	private int dcc;

	[Token(Token = "0x40010C0")]
	[FieldOffset(Offset = "0x1A4")]
	private int dcd;

	[Token(Token = "0x170001F9")]
	internal bool dbq
	{
		[Token(Token = "0x60017B0")]
		[Address(RVA = "0x22945E8", Offset = "0x22905E8", VA = "0x22945E8")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x60017B1")]
		[Address(RVA = "0x22945F4", Offset = "0x22905F4", VA = "0x22945F4")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x170001FA")]
	internal bool dbr
	{
		[Token(Token = "0x60017B2")]
		[Address(RVA = "0x2294600", Offset = "0x2290600", VA = "0x2294600")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x60017B3")]
		[Address(RVA = "0x229460C", Offset = "0x229060C", VA = "0x229460C")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x170001FB")]
	internal bool dbs
	{
		[Token(Token = "0x60017B4")]
		[Address(RVA = "0x2294618", Offset = "0x2290618", VA = "0x2294618")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x60017B5")]
		[Address(RVA = "0x2294624", Offset = "0x2290624", VA = "0x2294624")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x170001FC")]
	internal GameMenuTabTypes dbu
	{
		[Token(Token = "0x60017B8")]
		[Address(RVA = "0x22947A0", Offset = "0x22907A0", VA = "0x22947A0")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x60017B9")]
		[Address(RVA = "0x22947AC", Offset = "0x22907AC", VA = "0x22947AC")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x1400003C")]
	internal event EventHandler<bool> dbp
	{
		[Token(Token = "0x60017AE")]
		[Address(RVA = "0x2294478", Offset = "0x2290478", VA = "0x2294478")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60017AF")]
		[Address(RVA = "0x2294530", Offset = "0x2290530", VA = "0x2294530")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x1400003D")]
	internal event EventHandler<GameMenuTabTypes> dbt
	{
		[Token(Token = "0x60017B6")]
		[Address(RVA = "0x2294630", Offset = "0x2290630", VA = "0x2294630")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60017B7")]
		[Address(RVA = "0x22946E8", Offset = "0x22906E8", VA = "0x22946E8")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x60017BA")]
	[Address(RVA = "0x22947B8", Offset = "0x22907B8", VA = "0x22947B8")]
	private void Awake()
	{
	}

	[Token(Token = "0x60017BB")]
	[Address(RVA = "0x2294850", Offset = "0x2290850", VA = "0x2294850")]
	private void Start()
	{
	}

	[Token(Token = "0x60017BC")]
	[Address(RVA = "0x22966C4", Offset = "0x22926C4", VA = "0x22966C4")]
	private void blg(object a, Rect b)
	{
	}

	[Token(Token = "0x60017BD")]
	[Address(RVA = "0x2296974", Offset = "0x2292974", VA = "0x2296974")]
	private void blh(object a, EventArgs b)
	{
	}

	[Token(Token = "0x60017BE")]
	[Address(RVA = "0x2296984", Offset = "0x2292984", VA = "0x2296984")]
	public void OnMenuButtonPressed(int index)
	{
	}

	[Token(Token = "0x60017BF")]
	[Address(RVA = "0x2296A7C", Offset = "0x2292A7C", VA = "0x2296A7C")]
	public void OnPullButtonPointerDown(BaseEventData eventData)
	{
	}

	[Token(Token = "0x60017C0")]
	[Address(RVA = "0x2296B3C", Offset = "0x2292B3C", VA = "0x2296B3C")]
	public void OnPullButtonDrag(BaseEventData eventData)
	{
	}

	[Token(Token = "0x60017C1")]
	[Address(RVA = "0x2296D1C", Offset = "0x2292D1C", VA = "0x2296D1C")]
	public void OnPullButtonPointerUp(BaseEventData eventData)
	{
	}

	[Token(Token = "0x60017C2")]
	[Address(RVA = "0x22970BC", Offset = "0x22930BC", VA = "0x22970BC")]
	internal void bli(bool a)
	{
	}

	[Token(Token = "0x60017C3")]
	[Address(RVA = "0x2294C4C", Offset = "0x2290C4C", VA = "0x2294C4C")]
	public void OnMenuRectTransformPositionChanged(Vector2 pos)
	{
	}

	[Token(Token = "0x60017C4")]
	[Address(RVA = "0x2297580", Offset = "0x2293580", VA = "0x2297580")]
	public void OnMenuPanelSelected(int centeredPanel)
	{
	}

	[Token(Token = "0x60017C5")]
	[Address(RVA = "0x22892FC", Offset = "0x22852FC", VA = "0x22892FC")]
	internal void blj(GameMenuTabTypes a)
	{
	}

	[Token(Token = "0x60017C6")]
	[Address(RVA = "0x229689C", Offset = "0x229289C", VA = "0x229689C")]
	internal void blk(float a)
	{
	}

	[Token(Token = "0x60017C7")]
	[Address(RVA = "0x22976F4", Offset = "0x22936F4", VA = "0x22976F4")]
	internal void bll(bool a, bool b)
	{
	}

	[Token(Token = "0x60017C8")]
	[Address(RVA = "0x2297908", Offset = "0x2293908", VA = "0x2297908")]
	internal void blm()
	{
	}

	[Token(Token = "0x60017C9")]
	[Address(RVA = "0x2297A6C", Offset = "0x2293A6C", VA = "0x2297A6C")]
	private void bln(object a, bool b)
	{
	}

	[Token(Token = "0x60017CA")]
	[Address(RVA = "0x2295504", Offset = "0x2291504", VA = "0x2295504")]
	private void blo()
	{
	}

	[Token(Token = "0x60017CB")]
	[Address(RVA = "0x2297ADC", Offset = "0x2293ADC", VA = "0x2297ADC")]
	private int blp(GameMenuTabTypes a)
	{
		return default;
	}

	[Token(Token = "0x60017CC")]
	[Address(RVA = "0x2296A00", Offset = "0x2292A00", VA = "0x2296A00")]
	private int blq(int a)
	{
		return default;
	}

	[Token(Token = "0x60017CD")]
	[Address(RVA = "0x229766C", Offset = "0x229366C", VA = "0x229766C")]
	private GameMenuTabTypes blr(int a)
	{
		return default;
	}

	[Token(Token = "0x60017CE")]
	[Address(RVA = "0x2296CA0", Offset = "0x2292CA0", VA = "0x2296CA0")]
	private void bls(float a)
	{
	}

	[Token(Token = "0x60017CF")]
	[Address(RVA = "0x2297524", Offset = "0x2293524", VA = "0x2297524")]
	private void blt()
	{
	}

	[Token(Token = "0x60017D0")]
	[Address(RVA = "0x22973B4", Offset = "0x22933B4", VA = "0x22973B4")]
	private bool blu(float a)
	{
		return default;
	}

	[Token(Token = "0x60017D1")]
	[Address(RVA = "0x228926C", Offset = "0x228526C", VA = "0x228926C")]
	internal void blv(bool a)
	{
	}

	[Token(Token = "0x60017D2")]
	[Address(RVA = "0x2297B7C", Offset = "0x2293B7C", VA = "0x2297B7C")]
	public GameMenu()
	{
	}
}
