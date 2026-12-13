using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x2000288")]
public class Planet : MonoBehaviour
{
	[Token(Token = "0x4000F2C")]
	private const float csx = 0.93f;

	[Token(Token = "0x4000F2D")]
	private const float csy = 0.05f;

	[Token(Token = "0x4000F2E")]
	private const int csz = 5;

	[Token(Token = "0x4000F2F")]
	[FieldOffset(Offset = "0x20")]
	internal float cta;

	[Token(Token = "0x4000F31")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	internal ch mPlanetRotation;

	[Token(Token = "0x4000F32")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	internal AspectRatioDependentSettings[] AspectRatioDependentSettings;

	[Token(Token = "0x4000F33")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	internal AspectRatioDependentSettings[] AspectRatioDependentAdBannerSettings;

	[Token(Token = "0x4000F34")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private RectTransform PlanetPositionHelperRectTransform;

	[Token(Token = "0x4000F35")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private float PlanetPositionYMin;

	[Token(Token = "0x4000F36")]
	[FieldOffset(Offset = "0x54")]
	[SerializeField]
	private float PlanetPositionYMax;

	[Token(Token = "0x4000F37")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private ParticleSystem mTabsGlowRingParticleSystem;

	[Token(Token = "0x4000F38")]
	[FieldOffset(Offset = "0x60")]
	private ParticleSystem.EmissionModule ctc;

	[Token(Token = "0x4000F39")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private ParticleSystem mUpgradesGravityParticleSystem;

	[Token(Token = "0x4000F3A")]
	[FieldOffset(Offset = "0x70")]
	private ParticleSystem.EmissionModule ctd;

	[Token(Token = "0x4000F3B")]
	[FieldOffset(Offset = "0x78")]
	private Transform cte;

	[Token(Token = "0x4000F3C")]
	[FieldOffset(Offset = "0x80")]
	private Transform ctf;

	[Token(Token = "0x4000F3D")]
	[FieldOffset(Offset = "0x88")]
	private int ctg;

	[Token(Token = "0x4000F3E")]
	[FieldOffset(Offset = "0x8C")]
	private float cth;

	[Token(Token = "0x4000F3F")]
	[FieldOffset(Offset = "0x90")]
	private float cti;

	[Token(Token = "0x4000F40")]
	[FieldOffset(Offset = "0x94")]
	private float ctj;

	[Token(Token = "0x4000F41")]
	[FieldOffset(Offset = "0x98")]
	private bool ctk;

	[Token(Token = "0x4000F42")]
	[FieldOffset(Offset = "0x99")]
	private bool ctl;

	[Token(Token = "0x4000F43")]
	[FieldOffset(Offset = "0x9C")]
	private float ctm;

	[Token(Token = "0x4000F44")]
	[FieldOffset(Offset = "0xA0")]
	private int ctn;

	[Token(Token = "0x4000F45")]
	[FieldOffset(Offset = "0xA4")]
	private float cto;

	[Token(Token = "0x4000F46")]
	[FieldOffset(Offset = "0xA8")]
	private float ctp;

	[Token(Token = "0x4000F47")]
	[FieldOffset(Offset = "0xAC")]
	private bool ctq;

	[Token(Token = "0x170001E4")]
	public float drn
	{
		[Token(Token = "0x6001560")]
		[Address(RVA = "0x225AEBC", Offset = "0x2256EBC", VA = "0x225AEBC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001E5")]
	internal Transform ctb
	{
		[Token(Token = "0x6001561")]
		[Address(RVA = "0x225AEF0", Offset = "0x2256EF0", VA = "0x225AEF0")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x6001562")]
		[Address(RVA = "0x225AEFC", Offset = "0x2256EFC", VA = "0x225AEFC")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x6001563")]
	[Address(RVA = "0x225AF08", Offset = "0x2256F08", VA = "0x225AF08")]
	internal void bas()
	{
	}

	[Token(Token = "0x6001564")]
	[Address(RVA = "0x225B344", Offset = "0x2257344", VA = "0x225B344")]
	private void bat(object a, float b)
	{
	}

	[Token(Token = "0x6001565")]
	[Address(RVA = "0x225B774", Offset = "0x2257774", VA = "0x225B774")]
	private void bau(object a, InputEventArgs b)
	{
	}

	[Token(Token = "0x6001566")]
	[Address(RVA = "0x225B980", Offset = "0x2257980", VA = "0x225B980")]
	private void bav(object a, UpgradePurchasedEventArgs b)
	{
	}

	[Token(Token = "0x6001567")]
	[Address(RVA = "0x225B9DC", Offset = "0x22579DC", VA = "0x225B9DC")]
	internal void baw(float a)
	{
	}

	[Token(Token = "0x6001568")]
	[Address(RVA = "0x225B9E8", Offset = "0x22579E8", VA = "0x225B9E8")]
	private void bax(object a, bool b)
	{
	}

	[Token(Token = "0x6001569")]
	[Address(RVA = "0x225C108", Offset = "0x2258108", VA = "0x225C108")]
	private void bay(object a, Rect b)
	{
	}

	[Token(Token = "0x600156A")]
	[Address(RVA = "0x225C3E8", Offset = "0x22583E8", VA = "0x225C3E8")]
	internal float baz()
	{
		return default;
	}

	[Token(Token = "0x600156B")]
	[Address(RVA = "0x225BE50", Offset = "0x2257E50", VA = "0x225BE50")]
	internal void bba(float a, out AspectRatioDependentSettings b, out AspectRatioDependentSettings c)
	{
	}

	[Token(Token = "0x600156C")]
	[Address(RVA = "0x225C408", Offset = "0x2258408", VA = "0x225C408")]
	internal void bbb()
	{
	}

	[Token(Token = "0x600156D")]
	[Address(RVA = "0x225C69C", Offset = "0x225869C", VA = "0x225C69C")]
	public Planet()
	{
	}

	[Token(Token = "0x600156E")]
	[Address(RVA = "0x225C6BC", Offset = "0x22586BC", VA = "0x225C6BC")]
	[CompilerGenerated]
	private void bbc(object a, EventArgs b)
	{
	}
}
