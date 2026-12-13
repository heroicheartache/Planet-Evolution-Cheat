using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using PlanetEvolution;
using UnityEngine;

[Token(Token = "0x20002AF")]
public class cx : MonoBehaviour
{
	[Token(Token = "0x4001048")]
	private const int dac = -8;

	[Token(Token = "0x4001049")]
	private const int dad = 115;

	[Token(Token = "0x400104A")]
	private const int dae = 90;

	[Token(Token = "0x400104B")]
	private const float daf = 0.8f;

	[Token(Token = "0x400104C")]
	private const float dag = 0.8f;

	[Token(Token = "0x400104D")]
	[FieldOffset(Offset = "0x0")]
	private static readonly Vector2 dah;

	[Token(Token = "0x400104E")]
	[FieldOffset(Offset = "0x8")]
	private static readonly Vector2 dai;

	[Token(Token = "0x400104F")]
	[FieldOffset(Offset = "0x20")]
	public RectTransform BuffsViewHolderParent;

	[Token(Token = "0x4001050")]
	[FieldOffset(Offset = "0x28")]
	public BuffViewHolder TabScoreMultiplicatorBuff_ViewHolder_Prefab;

	[Token(Token = "0x4001051")]
	[FieldOffset(Offset = "0x30")]
	public BuffViewHolder GravityBoosterBuff_ViewHolder_Prefab;

	[Token(Token = "0x4001052")]
	[FieldOffset(Offset = "0x38")]
	public BuffViewHolder StarterPackBoosterBuff_ViewHolder_Prefab;

	[Token(Token = "0x4001053")]
	[FieldOffset(Offset = "0x40")]
	public BuffViewHolder Prestige_ViewHolder_Prefab;

	[Token(Token = "0x4001054")]
	[FieldOffset(Offset = "0x48")]
	public BuffViewHolder NoAds_ViewHolder_Prefab;

	[Token(Token = "0x4001055")]
	[FieldOffset(Offset = "0x50")]
	public BuffViewHolder CurrentPlanetMatter_ViewHolder_Prefab;

	[Token(Token = "0x4001056")]
	[FieldOffset(Offset = "0x58")]
	public BuffViewHolder PreviousPlanetsMatter_ViewHolder_Prefab;

	[Token(Token = "0x4001057")]
	[FieldOffset(Offset = "0x60")]
	public RectTransform SettingsButtonRectTransform;

	[Token(Token = "0x4001058")]
	[FieldOffset(Offset = "0x68")]
	private List<bn> daj;

	[Token(Token = "0x4001059")]
	[FieldOffset(Offset = "0x70")]
	private int dak;

	[Token(Token = "0x400105A")]
	[FieldOffset(Offset = "0x74")]
	private int dal;

	[Token(Token = "0x400105B")]
	[FieldOffset(Offset = "0x78")]
	private bool dam;

	[Token(Token = "0x400105C")]
	[FieldOffset(Offset = "0x79")]
	private bool dan;

	[Token(Token = "0x6001770")]
	[Address(RVA = "0x228C8EC", Offset = "0x22888EC", VA = "0x228C8EC")]
	private void oie(BuffViewHolder a, bn b)
	{
	}

	[Token(Token = "0x6001771")]
	[Address(RVA = "0x228D244", Offset = "0x2289244", VA = "0x228D244")]
	private void cbw(object a, bn b)
	{
	}

	[Token(Token = "0x6001772")]
	[Address(RVA = "0x228E130", Offset = "0x228A130", VA = "0x228E130")]
	private void bjy(object a, bn b)
	{
	}

	[Token(Token = "0x6001773")]
	[Address(RVA = "0x228F3BC", Offset = "0x228B3BC", VA = "0x228F3BC")]
	private Vector2 dpr(bool a = false)
	{
		return default;
	}

	[Token(Token = "0x6001774")]
	[Address(RVA = "0x228F498", Offset = "0x228B498", VA = "0x228F498")]
	private void iqw(object a, bn b)
	{
	}

	[Token(Token = "0x6001775")]
	[Address(RVA = "0x228FB2C", Offset = "0x228BB2C", VA = "0x228FB2C")]
	internal void bjt()
	{
	}

	[Token(Token = "0x6001776")]
	[Address(RVA = "0x228FE54", Offset = "0x228BE54", VA = "0x228FE54")]
	private void bjz(object a, bn b)
	{
	}

	[Token(Token = "0x6001777")]
	[Address(RVA = "0x229012C", Offset = "0x228C12C", VA = "0x229012C")]
	private void bka(object a, bv b)
	{
	}

	[Token(Token = "0x6001779")]
	[Address(RVA = "0x22901B4", Offset = "0x228C1B4", VA = "0x22901B4")]
	private void hvb(object a, EventArgs b)
	{
	}

	[Token(Token = "0x600177A")]
	[Address(RVA = "0x2290514", Offset = "0x228C514", VA = "0x2290514")]
	private void fie(object a, EventArgs b)
	{
	}

	[Token(Token = "0x600177B")]
	[Address(RVA = "0x22905D0", Offset = "0x228C5D0", VA = "0x22905D0")]
	private void bju(object a, EventArgs b)
	{
	}

	[Token(Token = "0x600177C")]
	[Address(RVA = "0x2290914", Offset = "0x228C914", VA = "0x2290914")]
	private void bkb(object a, bn b)
	{
	}

	[Token(Token = "0x600177D")]
	[Address(RVA = "0x2290E4C", Offset = "0x228CE4C", VA = "0x2290E4C")]
	private void bjv(object a, EventArgs b)
	{
	}

	[Token(Token = "0x600177E")]
	[Address(RVA = "0x2290EF4", Offset = "0x228CEF4", VA = "0x2290EF4")]
	private Vector2 mdh(bool a = false)
	{
		return default;
	}

	[Token(Token = "0x600177F")]
	[Address(RVA = "0x2290FD0", Offset = "0x228CFD0", VA = "0x2290FD0")]
	private void hny(object a, bn b)
	{
	}

	[Token(Token = "0x6001780")]
	[Address(RVA = "0x2291010", Offset = "0x228D010", VA = "0x2291010")]
	private void idm(object a, EventArgs b)
	{
	}

	[Token(Token = "0x6001781")]
	[Address(RVA = "0x22910B8", Offset = "0x228D0B8", VA = "0x22910B8")]
	private Vector2 hyf(bool a = false)
	{
		return default;
	}

	[Token(Token = "0x6001782")]
	[Address(RVA = "0x2291194", Offset = "0x228D194", VA = "0x2291194")]
	private void osl(object a, EventArgs b)
	{
	}

	[Token(Token = "0x6001783")]
	[Address(RVA = "0x22914F4", Offset = "0x228D4F4", VA = "0x22914F4")]
	private void bzt(object a, bn b)
	{
	}

	[Token(Token = "0x6001784")]
	[Address(RVA = "0x2291B90", Offset = "0x228DB90", VA = "0x2291B90")]
	private void gkz(BuffViewHolder a, bn b)
	{
	}

	[Token(Token = "0x6001785")]
	[Address(RVA = "0x228DA10", Offset = "0x2289A10", VA = "0x228DA10")]
	private Vector2 bke(bool a = false)
	{
		return default;
	}

	[Token(Token = "0x6001786")]
	[Address(RVA = "0x22924E8", Offset = "0x228E4E8", VA = "0x22924E8")]
	private void itk(object a, bn b)
	{
	}

	[Token(Token = "0x6001787")]
	[Address(RVA = "0x2292528", Offset = "0x228E528", VA = "0x2292528")]
	private void bjw(object a, EventArgs b)
	{
	}

	[Token(Token = "0x6001788")]
	[Address(RVA = "0x228E7B4", Offset = "0x228A7B4", VA = "0x228E7B4")]
	private void bkc(BuffViewHolder a, bn b)
	{
	}

	[Token(Token = "0x6001789")]
	[Address(RVA = "0x22925E4", Offset = "0x228E5E4", VA = "0x22925E4")]
	public cx()
	{
	}

	[Token(Token = "0x600178A")]
	[Address(RVA = "0x22925F8", Offset = "0x228E5F8", VA = "0x22925F8")]
	private void jiw(object a, bn b)
	{
	}

	[Token(Token = "0x600178B")]
	[Address(RVA = "0x2292C94", Offset = "0x228EC94", VA = "0x2292C94")]
	private Vector2 hle(bool a = false)
	{
		return default;
	}

	[Token(Token = "0x600178C")]
	[Address(RVA = "0x2292D70", Offset = "0x228ED70", VA = "0x2292D70")]
	internal void bjx(bn a, bool b)
	{
	}

	[Token(Token = "0x600178D")]
	[Address(RVA = "0x2292F9C", Offset = "0x228EF9C", VA = "0x2292F9C")]
	private void ois(object a, EventArgs b)
	{
	}

	[Token(Token = "0x600178E")]
	[Address(RVA = "0x2293058", Offset = "0x228F058", VA = "0x2293058")]
	private void gyf(object a, bn b)
	{
	}

	[Token(Token = "0x600178F")]
	[Address(RVA = "0x228DAEC", Offset = "0x2289AEC", VA = "0x228DAEC")]
	private Vector2 bkd(BuffViewHolder a, bool b = false)
	{
		return default;
	}
}
