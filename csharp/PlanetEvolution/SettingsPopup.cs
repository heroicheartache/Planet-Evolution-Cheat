using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlanetEvolution;

[Token(Token = "0x20002F1")]
public class SettingsPopup : AbstractPopup
{
	[Token(Token = "0x400123E")]
	[FieldOffset(Offset = "0x30")]
	public TMP_InputField PlayerNameInputField;

	[Token(Token = "0x400123F")]
	[FieldOffset(Offset = "0x38")]
	public RectTransform PlayerNameLoadingRectTransform;

	[Token(Token = "0x4001240")]
	[FieldOffset(Offset = "0x40")]
	public RectTransform PlayerNameCompletedRectTransform;

	[Token(Token = "0x4001241")]
	[FieldOffset(Offset = "0x48")]
	public RectTransform PlayerNameErrorRectTransform;

	[Token(Token = "0x4001242")]
	[FieldOffset(Offset = "0x50")]
	public RectTransform IOSCenterPartContainerRectTransform;

	[Token(Token = "0x4001243")]
	[FieldOffset(Offset = "0x58")]
	public RectTransform PrivacyPolicyButtonRectTransform;

	[Token(Token = "0x4001244")]
	[FieldOffset(Offset = "0x60")]
	public RectTransform RecoveryTransferButtonRectTransform;

	[Token(Token = "0x4001245")]
	[FieldOffset(Offset = "0x68")]
	public Slider PlanetRotationSpeedSlider;

	[Token(Token = "0x4001246")]
	[FieldOffset(Offset = "0x70")]
	public TextMeshProUGUI PlanetRotationSpeedPercentageText;

	[Token(Token = "0x4001247")]
	[FieldOffset(Offset = "0x78")]
	private bool dgw;

	[Token(Token = "0x4001248")]
	[FieldOffset(Offset = "0x80")]
	public Toggle PlanetFallingObjectsToggle;

	[Token(Token = "0x4001249")]
	[FieldOffset(Offset = "0x88")]
	public Toggle PlanetLasersToggle;

	[Token(Token = "0x400124A")]
	[FieldOffset(Offset = "0x90")]
	public Toggle PowerSavingModeToggle;

	[Token(Token = "0x400124B")]
	[FieldOffset(Offset = "0x98")]
	public Image MusicImage;

	[Token(Token = "0x400124C")]
	[FieldOffset(Offset = "0xA0")]
	public GameObject MusicDisabledGameObject;

	[Token(Token = "0x400124D")]
	[FieldOffset(Offset = "0xA8")]
	public Image SoundImage;

	[Token(Token = "0x400124E")]
	[FieldOffset(Offset = "0xB0")]
	public GameObject SoundDisabledGameObject;

	[Token(Token = "0x400124F")]
	[FieldOffset(Offset = "0xB8")]
	public Image HapticImage;

	[Token(Token = "0x4001250")]
	[FieldOffset(Offset = "0xC0")]
	public GameObject HapticDisabledGameObject;

	[Token(Token = "0x4001251")]
	[FieldOffset(Offset = "0xC8")]
	public TMP_Dropdown LanguageDropdown;

	[Token(Token = "0x4001252")]
	[FieldOffset(Offset = "0xD0")]
	public TextMeshProUGUI PlayerPublicUIDText;

	[Token(Token = "0x4001253")]
	[FieldOffset(Offset = "0xD8")]
	public TextMeshProUGUI GameVersionText;

	[Token(Token = "0x4001254")]
	[FieldOffset(Offset = "0xE0")]
	public Font DefaultFont;

	[Token(Token = "0x4001255")]
	[FieldOffset(Offset = "0xE8")]
	public TMP_FontAsset[] FontAssets;

	[Token(Token = "0x4001256")]
	[FieldOffset(Offset = "0xF0")]
	[CompilerGenerated]
	private EventHandler<string> m_dgx;

	[Token(Token = "0x4001257")]
	[FieldOffset(Offset = "0xF8")]
	private int dgy;

	[Token(Token = "0x4001258")]
	[FieldOffset(Offset = "0xFC")]
	private bool dgz;

	[Token(Token = "0x14000040")]
	internal event EventHandler<string> dgx
	{
		[Token(Token = "0x6001940")]
		[Address(RVA = "0x22C0908", Offset = "0x22BC908", VA = "0x22C0908")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6001941")]
		[Address(RVA = "0x22C09C0", Offset = "0x22BC9C0", VA = "0x22C09C0")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x6001942")]
	[Address(RVA = "0x22C0A78", Offset = "0x22BCA78", VA = "0x22C0A78", Slot = "4")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6001943")]
	[Address(RVA = "0x22C12A0", Offset = "0x22BD2A0", VA = "0x22C12A0")]
	private void bqx(object a, EventArgs b)
	{
	}

	[Token(Token = "0x6001944")]
	[Address(RVA = "0x22C135C", Offset = "0x22BD35C", VA = "0x22C135C")]
	private void bqy(object a, bool b)
	{
	}

	[Token(Token = "0x6001945")]
	[Address(RVA = "0x22C1410", Offset = "0x22BD410", VA = "0x22C1410", Slot = "5")]
	internal override void Show(PopupArgs popupArgs)
	{
	}

	[Token(Token = "0x6001946")]
	[Address(RVA = "0x22C14AC", Offset = "0x22BD4AC", VA = "0x22C14AC", Slot = "6")]
	internal override void Hide()
	{
	}

	[Token(Token = "0x6001947")]
	[Address(RVA = "0x22C1560", Offset = "0x22BD560", VA = "0x22C1560", Slot = "8")]
	public override PopupTypes bqb()
	{
		return default;
	}

	[Token(Token = "0x6001948")]
	[Address(RVA = "0x22C156C", Offset = "0x22BD56C", VA = "0x22C156C")]
	private char bqz(char a)
	{
		return default;
	}

	[Token(Token = "0x6001949")]
	[Address(RVA = "0x22C1608", Offset = "0x22BD608", VA = "0x22C1608")]
	private void bra(string a)
	{
	}

	[Token(Token = "0x600194A")]
	[Address(RVA = "0x22C1DA4", Offset = "0x22BDDA4", VA = "0x22C1DA4")]
	private void brb(float a)
	{
	}

	[Token(Token = "0x600194B")]
	[Address(RVA = "0x22C1EB4", Offset = "0x22BDEB4", VA = "0x22C1EB4")]
	private void brc(bool a)
	{
	}

	[Token(Token = "0x600194C")]
	[Address(RVA = "0x22C1FC4", Offset = "0x22BDFC4", VA = "0x22C1FC4")]
	private void brd(bool a)
	{
	}

	[Token(Token = "0x600194D")]
	[Address(RVA = "0x22C20D4", Offset = "0x22BE0D4", VA = "0x22C20D4")]
	private void bre(bool a)
	{
	}

	[Token(Token = "0x600194E")]
	[Address(RVA = "0x22C1B50", Offset = "0x22BDB50", VA = "0x22C1B50")]
	private void brf(bool a)
	{
	}

	[Token(Token = "0x600194F")]
	[Address(RVA = "0x22C2220", Offset = "0x22BE220", VA = "0x22C2220")]
	public void brg(int a)
	{
	}

	[Token(Token = "0x6001950")]
	[Address(RVA = "0x22C2484", Offset = "0x22BE484", VA = "0x22C2484")]
	internal void brh(string a)
	{
	}

	[Token(Token = "0x6001951")]
	[Address(RVA = "0x22C24BC", Offset = "0x22BE4BC", VA = "0x22C24BC", Slot = "7")]
	public override void OnButtonPressed(string buttonName)
	{
	}

	[Token(Token = "0x6001952")]
	[Address(RVA = "0x22C2870", Offset = "0x22BE870", VA = "0x22C2870")]
	private void bri(RectTransform a, int b)
	{
	}

	[Token(Token = "0x6001953")]
	[Address(RVA = "0x22C29F8", Offset = "0x22BE9F8", VA = "0x22C29F8")]
	public void OnLanguageDropdownOpen(RectTransform dropdownRectTransform)
	{
	}

	[Token(Token = "0x6001954")]
	[Address(RVA = "0x22C2A60", Offset = "0x22BEA60", VA = "0x22C2A60")]
	public SettingsPopup()
	{
	}

	[Token(Token = "0x6001955")]
	[Address(RVA = "0x22C2A80", Offset = "0x22BEA80", VA = "0x22C2A80")]
	[CompilerGenerated]
	private char brj(string a, int b, char c)
	{
		return default;
	}
}
