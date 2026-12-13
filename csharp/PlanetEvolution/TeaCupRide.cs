using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x2000242")]
public class TeaCupRide : MonoBehaviour
{
	[Token(Token = "0x4000D62")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform platform;

	[Token(Token = "0x4000D63")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Transform teapot;

	[Token(Token = "0x4000D64")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Transform[] teaCups;

	[Token(Token = "0x4000D65")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float platformSpeed;

	[Token(Token = "0x4000D66")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	private float teapotSpeedMultiplier;

	[Token(Token = "0x4000D67")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private float minCupSpeed;

	[Token(Token = "0x4000D68")]
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	private float maxCupSpeed;

	[Token(Token = "0x4000D69")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private float speedChangeInterval;

	[Token(Token = "0x4000D6A")]
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	private float speedLerpSpeed;

	[Token(Token = "0x4000D6B")]
	[FieldOffset(Offset = "0x50")]
	private float[] cjw;

	[Token(Token = "0x4000D6C")]
	[FieldOffset(Offset = "0x58")]
	private float[] cjx;

	[Token(Token = "0x4000D6D")]
	[FieldOffset(Offset = "0x60")]
	private float[] cjy;

	[Token(Token = "0x6001009")]
	[Address(RVA = "0x22027B4", Offset = "0x21FE7B4", VA = "0x22027B4")]
	private void Start()
	{
	}

	[Token(Token = "0x600100A")]
	[Address(RVA = "0x220297C", Offset = "0x21FE97C", VA = "0x220297C")]
	private void Update()
	{
	}

	[Token(Token = "0x600100B")]
	[Address(RVA = "0x22029A4", Offset = "0x21FE9A4", VA = "0x22029A4")]
	private void hj()
	{
	}

	[Token(Token = "0x600100C")]
	[Address(RVA = "0x2202A60", Offset = "0x21FEA60", VA = "0x2202A60")]
	private void hk()
	{
	}

	[Token(Token = "0x600100D")]
	[Address(RVA = "0x2202B20", Offset = "0x21FEB20", VA = "0x2202B20")]
	private void hl()
	{
	}

	[Token(Token = "0x600100E")]
	[Address(RVA = "0x220287C", Offset = "0x21FE87C", VA = "0x220287C")]
	private void hm(int a, bool b)
	{
	}

	[Token(Token = "0x600100F")]
	[Address(RVA = "0x2202CE4", Offset = "0x21FECE4", VA = "0x2202CE4")]
	public TeaCupRide()
	{
	}
}
