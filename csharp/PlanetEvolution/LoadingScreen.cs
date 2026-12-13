using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlanetEvolution;

[Token(Token = "0x2000278")]
public class LoadingScreen : MonoBehaviour
{
	[Token(Token = "0x4000ED1")]
	private const float crj = 0.5f;

	[Token(Token = "0x4000ED2")]
	private const float crk = 2f;

	[Token(Token = "0x4000ED3")]
	private const float crl = 0.5f;

	[Token(Token = "0x4000ED4")]
	private const float crm = 0.8f;

	[Token(Token = "0x4000ED5")]
	internal const float crn = 10f;

	[Token(Token = "0x4000ED6")]
	[FieldOffset(Offset = "0x0")]
	private static bool cro;

	[Token(Token = "0x4000ED7")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject OnlyMobileParent;

	[Token(Token = "0x4000ED8")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Image BackgroundBlack;

	[Token(Token = "0x4000ED9")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private TextMeshProUGUI GeneratingPlanetText;

	[Token(Token = "0x4000EDA")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Image[] CogImages;

	[Token(Token = "0x4000EDB")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Image BackgroundImage;

	[Token(Token = "0x4000EDC")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Image PlanetImage;

	[Token(Token = "0x4000EDD")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private Sprite[] PlanetSprites;

	[Token(Token = "0x4000EDE")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private Image LoadingBarImageBackground;

	[Token(Token = "0x4000EDF")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private Image LoadingBarFillImage;

	[Token(Token = "0x4000EE0")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private TextMeshProUGUI LoadingBarProgressText;

	[Token(Token = "0x4000EE1")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private Vector3[] PlanetImagePositions;

	[Token(Token = "0x4000EE2")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private Vector3[] PlanetImageScales;

	[Token(Token = "0x4000EE3")]
	[FieldOffset(Offset = "0x80")]
	private float crp;

	[Token(Token = "0x4000EE4")]
	[FieldOffset(Offset = "0x84")]
	private float crq;

	[Token(Token = "0x4000EE5")]
	[FieldOffset(Offset = "0x88")]
	private float crr;

	[Token(Token = "0x4000EE6")]
	[FieldOffset(Offset = "0x8C")]
	private float crs;

	[Token(Token = "0x4000EE7")]
	[FieldOffset(Offset = "0x90")]
	private bool crt;

	[Token(Token = "0x4000EE8")]
	[FieldOffset(Offset = "0x94")]
	private float cru;

	[Token(Token = "0x4000EE9")]
	[FieldOffset(Offset = "0x98")]
	private float crv;

	[Token(Token = "0x4000EEA")]
	[FieldOffset(Offset = "0x9C")]
	private float crw;

	[Token(Token = "0x4000EEB")]
	[FieldOffset(Offset = "0xA0")]
	private Vector2 crx;

	[Token(Token = "0x4000EEC")]
	[FieldOffset(Offset = "0xA8")]
	private Vector2 cry;

	[Token(Token = "0x4000EED")]
	[FieldOffset(Offset = "0xB0")]
	private bool crz;

	[Token(Token = "0x60014E3")]
	[Address(RVA = "0x224FDB0", Offset = "0x224BDB0", VA = "0x224FDB0")]
	internal void zc()
	{
	}

	[Token(Token = "0x60014E4")]
	[Address(RVA = "0x2250158", Offset = "0x224C158", VA = "0x2250158")]
	private void Update()
	{
	}

	[Token(Token = "0x60014E5")]
	[Address(RVA = "0x2250734", Offset = "0x224C734", VA = "0x2250734")]
	private void zd(object a, float b)
	{
	}

	[Token(Token = "0x60014E6")]
	[Address(RVA = "0x2250540", Offset = "0x224C540", VA = "0x2250540")]
	private void ze()
	{
	}

	[Token(Token = "0x60014E7")]
	[Address(RVA = "0x225096C", Offset = "0x224C96C", VA = "0x225096C")]
	public LoadingScreen()
	{
	}

	[Token(Token = "0x60014E9")]
	[Address(RVA = "0x22509E0", Offset = "0x224C9E0", VA = "0x22509E0")]
	[CompilerGenerated]
	private void zf(float a)
	{
	}

	[Token(Token = "0x60014EA")]
	[Address(RVA = "0x2250B04", Offset = "0x224CB04", VA = "0x2250B04")]
	[CompilerGenerated]
	private void zg(float a)
	{
	}

	[Token(Token = "0x60014EB")]
	[Address(RVA = "0x2250BB8", Offset = "0x224CBB8", VA = "0x2250BB8")]
	[CompilerGenerated]
	private void zh()
	{
	}
}
