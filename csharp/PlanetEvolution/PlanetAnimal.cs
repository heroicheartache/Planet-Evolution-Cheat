using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x200022F")]
public class PlanetAnimal : MonoBehaviour
{
	[Token(Token = "0x2000230")]
	private enum States
	{
		[Token(Token = "0x4000C99")]
		IDLE,
		[Token(Token = "0x4000C9A")]
		WALKING,
		[Token(Token = "0x4000C9B")]
		SPECIAL
	}

	[Token(Token = "0x4000C5A")]
	private const float cgj = 1E-05f;

	[Token(Token = "0x4000C5B")]
	private const int cgk = 12;

	[Token(Token = "0x4000C5C")]
	private const int cgl = 16;

	[Token(Token = "0x4000C5D")]
	private const float cgm = 270f;

	[Token(Token = "0x4000C5E")]
	private const float cgn = 360f;

	[Token(Token = "0x4000C5F")]
	private const float cgo = 0.01f;

	[Token(Token = "0x4000C60")]
	private const float cgp = 0.015f;

	[Token(Token = "0x4000C61")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	protected Animator mAnimator;

	[Token(Token = "0x4000C62")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	protected Transform mTransform;

	[Token(Token = "0x4000C63")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	protected DecorationObject mDecorationObject;

	[Token(Token = "0x4000C64")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	protected AudioClip mSpawnSound;

	[Token(Token = "0x4000C65")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	protected string WalkingAnimationName;

	[Token(Token = "0x4000C66")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	protected string RunningAnimationName;

	[Token(Token = "0x4000C67")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	protected float RunningChance;

	[Token(Token = "0x4000C68")]
	[FieldOffset(Offset = "0x54")]
	[SerializeField]
	protected float IdleTimeMin;

	[Token(Token = "0x4000C69")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	protected float IdleTimeMax;

	[Token(Token = "0x4000C6A")]
	[FieldOffset(Offset = "0x5C")]
	[SerializeField]
	protected float WalkingSpeedMin;

	[Token(Token = "0x4000C6B")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	protected float WalkingSpeedMax;

	[Token(Token = "0x4000C6C")]
	[FieldOffset(Offset = "0x64")]
	[SerializeField]
	protected float RunningSpeedMin;

	[Token(Token = "0x4000C6D")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	protected float RunningSpeedMax;

	[Token(Token = "0x4000C6E")]
	[FieldOffset(Offset = "0x6C")]
	[SerializeField]
	protected float FlyingSpeedMin;

	[Token(Token = "0x4000C6F")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	protected float FlyingSpeedMax;

	[Token(Token = "0x4000C70")]
	[FieldOffset(Offset = "0x74")]
	[SerializeField]
	protected float WalkingAnimDefaultSpeed;

	[Token(Token = "0x4000C71")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	protected float RunningAnimDefaultSpeed;

	[Token(Token = "0x4000C72")]
	[FieldOffset(Offset = "0x7C")]
	[SerializeField]
	protected float FlyingAnimDefaultSpeed;

	[Token(Token = "0x4000C73")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	protected string FlyingAnimationName;

	[Token(Token = "0x4000C74")]
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	protected float FlyingChance;

	[Token(Token = "0x4000C75")]
	[FieldOffset(Offset = "0x8C")]
	[SerializeField]
	protected float FlyingExtraYOffset;

	[Token(Token = "0x4000C76")]
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	protected float SpecialAnimationTotalChance;

	[Token(Token = "0x4000C77")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	protected SpecialAnimation[] SpecialAnimations;

	[Token(Token = "0x4000C78")]
	[FieldOffset(Offset = "0xA0")]
	private States cgq;

	[Token(Token = "0x4000C79")]
	[FieldOffset(Offset = "0xA4")]
	private float cgr;

	[Token(Token = "0x4000C7A")]
	[FieldOffset(Offset = "0xA8")]
	private float cgs;

	[Token(Token = "0x4000C7B")]
	[FieldOffset(Offset = "0xB0")]
	private string cgt;

	[Token(Token = "0x4000C7C")]
	[FieldOffset(Offset = "0xB8")]
	private bool cgu;

	[Token(Token = "0x4000C7D")]
	[FieldOffset(Offset = "0xB9")]
	private bool cgv;

	[Token(Token = "0x4000C7E")]
	[FieldOffset(Offset = "0xBC")]
	private float cgw;

	[Token(Token = "0x4000C7F")]
	[FieldOffset(Offset = "0xC0")]
	private float cgx;

	[Token(Token = "0x4000C80")]
	[FieldOffset(Offset = "0xC4")]
	private int cgy;

	[Token(Token = "0x4000C81")]
	[FieldOffset(Offset = "0xC8")]
	private List<int> cgz;

	[Token(Token = "0x4000C82")]
	[FieldOffset(Offset = "0xD0")]
	private float chc;

	[Token(Token = "0x4000C83")]
	[FieldOffset(Offset = "0xD8")]
	private List<Vector3> chd;

	[Token(Token = "0x4000C84")]
	[FieldOffset(Offset = "0xE0")]
	private List<float> che;

	[Token(Token = "0x4000C85")]
	[FieldOffset(Offset = "0xE8")]
	private float chf;

	[Token(Token = "0x4000C86")]
	[FieldOffset(Offset = "0xEC")]
	private float chg;

	[Token(Token = "0x4000C87")]
	[FieldOffset(Offset = "0xF0")]
	private int chh;

	[Token(Token = "0x4000C88")]
	[FieldOffset(Offset = "0xF8")]
	private PlanetGenerator chi;

	[Token(Token = "0x4000C89")]
	[FieldOffset(Offset = "0x100")]
	private Transform chj;

	[Token(Token = "0x4000C8A")]
	[FieldOffset(Offset = "0x108")]
	private float chk;

	[Token(Token = "0x4000C8B")]
	[FieldOffset(Offset = "0x110")]
	private List<Vector3> chl;

	[Token(Token = "0x4000C8C")]
	[FieldOffset(Offset = "0x118")]
	private List<float> chm;

	[Token(Token = "0x4000C8D")]
	[FieldOffset(Offset = "0x120")]
	private int chn;

	[Token(Token = "0x4000C8E")]
	[FieldOffset(Offset = "0x124")]
	private int cho;

	[Token(Token = "0x4000C8F")]
	[FieldOffset(Offset = "0x128")]
	private int chp;

	[Token(Token = "0x4000C90")]
	[FieldOffset(Offset = "0x12C")]
	private float chq;

	[Token(Token = "0x4000C91")]
	[FieldOffset(Offset = "0x130")]
	private float chr;

	[Token(Token = "0x4000C92")]
	[FieldOffset(Offset = "0x134")]
	private float chs;

	[Token(Token = "0x4000C93")]
	[FieldOffset(Offset = "0x138")]
	private float cht;

	[Token(Token = "0x4000C94")]
	[FieldOffset(Offset = "0x13C")]
	private bool chu;

	[Token(Token = "0x4000C95")]
	[FieldOffset(Offset = "0x13D")]
	private bool chv;

	[Token(Token = "0x4000C96")]
	[FieldOffset(Offset = "0x140")]
	private float chw;

	[Token(Token = "0x4000C97")]
	[FieldOffset(Offset = "0x144")]
	private bool chx;

	[Token(Token = "0x6000FB8")]
	[Address(RVA = "0x21FC750", Offset = "0x21F8750", VA = "0x21FC750")]
	internal void fh(int a, int b)
	{
	}

	[Token(Token = "0x6000FB9")]
	[Address(RVA = "0x21FCBA4", Offset = "0x21F8BA4", VA = "0x21FCBA4")]
	internal void fi(float a)
	{
	}

	[Token(Token = "0x6000FBA")]
	[Address(RVA = "0x21FDD40", Offset = "0x21F9D40", VA = "0x21FDD40")]
	private void fj(List<int> a)
	{
	}

	[Token(Token = "0x6000FBB")]
	[Address(RVA = "0x21FE3E8", Offset = "0x21FA3E8", VA = "0x21FE3E8")]
	private void fk(Vector3 a)
	{
	}

	[Token(Token = "0x6000FBC")]
	[Address(RVA = "0x21FDA1C", Offset = "0x21F9A1C", VA = "0x21FDA1C")]
	private Vector3 fl(float a, ref int b)
	{
		return default;
	}

	[Token(Token = "0x6000FBD")]
	[Address(RVA = "0x21FE2E8", Offset = "0x21FA2E8", VA = "0x21FE2E8")]
	private Vector3 fm(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float e)
	{
		return default;
	}

	[Token(Token = "0x6000FBE")]
	[Address(RVA = "0x21FE2C8", Offset = "0x21FA2C8", VA = "0x21FE2C8")]
	private Vector3 fn(int a)
	{
		return default;
	}

	[Token(Token = "0x6000FBF")]
	[Address(RVA = "0x21FE600", Offset = "0x21FA600", VA = "0x21FE600")]
	private void fo()
	{
	}

	[Token(Token = "0x6000FC0")]
	[Address(RVA = "0x21FD908", Offset = "0x21F9908", VA = "0x21FD908")]
	private void fp(bool a)
	{
	}

	[Token(Token = "0x6000FC1")]
	[Address(RVA = "0x21FD738", Offset = "0x21F9738", VA = "0x21FD738")]
	private bool fq()
	{
		return default;
	}

	[Token(Token = "0x6000FC2")]
	[Address(RVA = "0x21FCB08", Offset = "0x21F8B08", VA = "0x21FCB08")]
	private void fr(bool a = true)
	{
	}

	[Token(Token = "0x6000FC3")]
	[Address(RVA = "0x21FD59C", Offset = "0x21F959C", VA = "0x21FD59C")]
	private bool fs()
	{
		return default;
	}

	[Token(Token = "0x6000FC4")]
	[Address(RVA = "0x21FE93C", Offset = "0x21FA93C", VA = "0x21FE93C")]
	protected void ft()
	{
	}

	[Token(Token = "0x6000FC5")]
	[Address(RVA = "0x21FDCE8", Offset = "0x21F9CE8", VA = "0x21FDCE8")]
	private static bool fu(Vector3 a)
	{
		return default;
	}

	[Token(Token = "0x6000FC6")]
	[Address(RVA = "0x21FCA64", Offset = "0x21F8A64", VA = "0x21FCA64")]
	private void fv()
	{
	}

	[Token(Token = "0x6000FC7")]
	[Address(RVA = "0x21FE9D4", Offset = "0x21FA9D4", VA = "0x21FE9D4")]
	public PlanetAnimal()
	{
	}
}
