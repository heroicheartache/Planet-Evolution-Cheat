using Crystal;
using Il2CppDummyDll;
using PlanetEvolution;
using Unity.Usercentrics;
using UnityEngine;
using UnityEngine.Rendering.Universal;

[Token(Token = "0x2000274")]
public class by : MonoBehaviour
{
	[Token(Token = "0x4000E77")]
	[FieldOffset(Offset = "0x0")]
	internal static by cqc;

	[Token(Token = "0x4000E78")]
	[FieldOffset(Offset = "0x20")]
	public LoadingScreen TheLoadingScreen;

	[Token(Token = "0x4000E79")]
	[FieldOffset(Offset = "0x28")]
	public PlanetGenerator ThePlanetGenerator;

	[Token(Token = "0x4000E7A")]
	[FieldOffset(Offset = "0x30")]
	public bh ThePopupsManager;

	[Token(Token = "0x4000E7B")]
	[FieldOffset(Offset = "0x38")]
	public bk TheTutorialManager;

	[Token(Token = "0x4000E7C")]
	[FieldOffset(Offset = "0x40")]
	public DropsManager TheDropsManager;

	[Token(Token = "0x4000E7D")]
	[FieldOffset(Offset = "0x48")]
	public MatterBeamsManager TheMatterBeamsManager;

	[Token(Token = "0x4000E7E")]
	[FieldOffset(Offset = "0x50")]
	public s TheGameHandler;

	[Token(Token = "0x4000E7F")]
	[FieldOffset(Offset = "0x58")]
	public CameraHandler TheCameraHandler;

	[Token(Token = "0x4000E80")]
	[FieldOffset(Offset = "0x60")]
	public Camera TheMainCamera;

	[Token(Token = "0x4000E81")]
	[FieldOffset(Offset = "0x68")]
	public Canvas TheBackgroundCanvas;

	[Token(Token = "0x4000E82")]
	[FieldOffset(Offset = "0x70")]
	public Canvas TheMainCanvas;

	[Token(Token = "0x4000E83")]
	[FieldOffset(Offset = "0x78")]
	public Canvas TheBottomMenuCanvas;

	[Token(Token = "0x4000E84")]
	[FieldOffset(Offset = "0x80")]
	public RectTransform TheBottomMenuCanvasRectTransform;

	[Token(Token = "0x4000E85")]
	[FieldOffset(Offset = "0x88")]
	public SafeArea MainCanvasSafeArea;

	[Token(Token = "0x4000E86")]
	[FieldOffset(Offset = "0x90")]
	public SafeArea BottomCanvasSafeArea;

	[Token(Token = "0x4000E87")]
	[FieldOffset(Offset = "0x98")]
	public RectTransform MainCanvasSafeAreaRectTransform;

	[Token(Token = "0x4000E88")]
	[FieldOffset(Offset = "0xA0")]
	public RectTransform BottomMenuCanvasSafeAreaRectTransform;

	[Token(Token = "0x4000E89")]
	[FieldOffset(Offset = "0xA8")]
	public UpgradesGravityObjectsSystem TheUpgradesGravityObjectsSystem;

	[Token(Token = "0x4000E8A")]
	[FieldOffset(Offset = "0xB0")]
	public co TheAudioSystem;

	[Token(Token = "0x4000E8B")]
	[FieldOffset(Offset = "0xB8")]
	public GameMenu TheGameMenu;

	[Token(Token = "0x4000E8C")]
	[FieldOffset(Offset = "0xC0")]
	public di TheScoreSystemUI;

	[Token(Token = "0x4000E8D")]
	[FieldOffset(Offset = "0xC8")]
	public dl TheUpgradesSystemUI;

	[Token(Token = "0x4000E8E")]
	[FieldOffset(Offset = "0xD0")]
	public de TheLiveRankingBannerUI;

	[Token(Token = "0x4000E8F")]
	[FieldOffset(Offset = "0xD8")]
	public cx TheBuffsSystemUI;

	[Token(Token = "0x4000E90")]
	[FieldOffset(Offset = "0xE0")]
	public cz TheIAPShopUI;

	[Token(Token = "0x4000E91")]
	[FieldOffset(Offset = "0xE8")]
	public cw TheBoosterUI;

	[Token(Token = "0x4000E92")]
	[FieldOffset(Offset = "0xF0")]
	public cg TheParallaxBackground;

	[Token(Token = "0x4000E93")]
	[FieldOffset(Offset = "0xF8")]
	public WorldMapUI TheWorldMapUI;

	[Token(Token = "0x4000E94")]
	[FieldOffset(Offset = "0x100")]
	public Leaderboard TheLeaderboard;

	[Token(Token = "0x4000E95")]
	[FieldOffset(Offset = "0x108")]
	public IAPLoadingUI TheIAPLoadingUI;

	[Token(Token = "0x4000E96")]
	[FieldOffset(Offset = "0x110")]
	public UpgradesShopIconsContainer TheUpgradesShopIconsContainer;

	[Token(Token = "0x4000E97")]
	[FieldOffset(Offset = "0x118")]
	public df TheMatterSystemUI;

	[Token(Token = "0x4000E98")]
	[FieldOffset(Offset = "0x120")]
	public Material GravityCoinMaterial;

	[Token(Token = "0x4000E99")]
	[FieldOffset(Offset = "0x128")]
	public Material ShopButtonActiveOfferMaterial;

	[Token(Token = "0x4000E9A")]
	[FieldOffset(Offset = "0x130")]
	public ck TheIncreaseScoreTextPool;

	[Token(Token = "0x4000E9B")]
	[FieldOffset(Offset = "0x138")]
	public cl TheWaterImpactPool;

	[Token(Token = "0x4000E9C")]
	[FieldOffset(Offset = "0x140")]
	public cl TheGroundImpactPool;

	[Token(Token = "0x4000E9D")]
	[FieldOffset(Offset = "0x148")]
	public ck TheIncreaseScoreTextWorldMapPool;

	[Token(Token = "0x4000E9E")]
	[FieldOffset(Offset = "0x150")]
	public UniversalRenderPipelineAsset TheUniversalRenderPipelineAsset;

	[Token(Token = "0x170001DB")]
	public Usercentrics drm
	{
		[Token(Token = "0x60014B5")]
		[Address(RVA = "0x224B5FC", Offset = "0x22475FC", VA = "0x224B5FC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60014B4")]
	[Address(RVA = "0x224B5A8", Offset = "0x22475A8", VA = "0x224B5A8")]
	private void Awake()
	{
	}

	[Token(Token = "0x60014B6")]
	[Address(RVA = "0x224B64C", Offset = "0x224764C", VA = "0x224B64C")]
	private void ljz()
	{
	}

	[Token(Token = "0x60014B7")]
	[Address(RVA = "0x224B6A0", Offset = "0x22476A0", VA = "0x224B6A0")]
	private void hkj()
	{
	}

	[Token(Token = "0x60014B8")]
	[Address(RVA = "0x224B6F4", Offset = "0x22476F4", VA = "0x224B6F4")]
	public by()
	{
	}
}
