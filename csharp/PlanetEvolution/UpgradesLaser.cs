using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x2000290")]
public class UpgradesLaser : MonoBehaviour
{
	[Token(Token = "0x4000F87")]
	private const float cvh = 0.1f;

	[Token(Token = "0x4000F88")]
	[FieldOffset(Offset = "0x20")]
	private float cvi;

	[Token(Token = "0x4000F89")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Transform mTransform;

	[Token(Token = "0x4000F8A")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private LineRenderer LaserLineRenderer;

	[Token(Token = "0x4000F8B")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Transform HitEffectTransform;

	[Token(Token = "0x4000F8C")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private ParticleSystem HitEffectParticleSystem;

	[Token(Token = "0x4000F8D")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private int UpgradeIndex;

	[Token(Token = "0x4000F8F")]
	[FieldOffset(Offset = "0x4D")]
	private bool cvk;

	[Token(Token = "0x4000F90")]
	[FieldOffset(Offset = "0x4E")]
	private bool cvl;

	[Token(Token = "0x4000F91")]
	[FieldOffset(Offset = "0x4F")]
	private bool cvm;

	[Token(Token = "0x4000F92")]
	[FieldOffset(Offset = "0x50")]
	private float cvn;

	[Token(Token = "0x4000F93")]
	[FieldOffset(Offset = "0x54")]
	private float cvo;

	[Token(Token = "0x4000F94")]
	[FieldOffset(Offset = "0x58")]
	private bool cvp;

	[Token(Token = "0x4000F95")]
	[FieldOffset(Offset = "0x5C")]
	private float cvq;

	[Token(Token = "0x4000F96")]
	[FieldOffset(Offset = "0x60")]
	private int cvr;

	[Token(Token = "0x4000F97")]
	[FieldOffset(Offset = "0x64")]
	private float cvs;

	[Token(Token = "0x4000F98")]
	[FieldOffset(Offset = "0x68")]
	private float cvt;

	[Token(Token = "0x4000F99")]
	[FieldOffset(Offset = "0x6C")]
	private float cvu;

	[Token(Token = "0x4000F9A")]
	[FieldOffset(Offset = "0x70")]
	private float cvv;

	[Token(Token = "0x4000F9B")]
	[FieldOffset(Offset = "0x74")]
	private float cvw;

	[Token(Token = "0x4000F9C")]
	[FieldOffset(Offset = "0x78")]
	private int cvx;

	[Token(Token = "0x4000F9D")]
	[FieldOffset(Offset = "0x7C")]
	private int cvy;

	[Token(Token = "0x170001E8")]
	internal bool cvj
	{
		[Token(Token = "0x60015C7")]
		[Address(RVA = "0x226345C", Offset = "0x225F45C", VA = "0x226345C")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x60015C8")]
		[Address(RVA = "0x2263468", Offset = "0x225F468", VA = "0x2263468")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x60015C9")]
	[Address(RVA = "0x2263474", Offset = "0x225F474", VA = "0x2263474")]
	private void bcl(bool a)
	{
	}

	[Token(Token = "0x60015CA")]
	[Address(RVA = "0x2263F00", Offset = "0x225FF00", VA = "0x2263F00")]
	private void bcm(object a, float b)
	{
	}

	[Token(Token = "0x60015CB")]
	[Address(RVA = "0x226389C", Offset = "0x225F89C", VA = "0x226389C")]
	private void bcn()
	{
	}

	[Token(Token = "0x60015CC")]
	[Address(RVA = "0x2263A68", Offset = "0x225FA68", VA = "0x2263A68")]
	private void bco()
	{
	}

	[Token(Token = "0x60015CD")]
	[Address(RVA = "0x2263F64", Offset = "0x225FF64", VA = "0x2263F64")]
	internal void bcp(bool a)
	{
	}

	[Token(Token = "0x60015CE")]
	[Address(RVA = "0x2264148", Offset = "0x2260148", VA = "0x2264148")]
	internal void bcq()
	{
	}

	[Token(Token = "0x60015CF")]
	[Address(RVA = "0x2264158", Offset = "0x2260158", VA = "0x2264158")]
	public UpgradesLaser()
	{
	}

	[Token(Token = "0x60015D0")]
	[Address(RVA = "0x226417C", Offset = "0x226017C", VA = "0x226417C")]
	[CompilerGenerated]
	private void bcr()
	{
	}

	[Token(Token = "0x60015D1")]
	[Address(RVA = "0x2264248", Offset = "0x2260248", VA = "0x2264248")]
	[CompilerGenerated]
	private void bcs()
	{
	}
}
