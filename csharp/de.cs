using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using PlanetEvolution;
using TMPro;
using UnityEngine;

[Token(Token = "0x20002D7")]
public class de : MonoBehaviour
{
	[Token(Token = "0x20002D8")]
	public enum RankingStatusTypes
	{
		[Token(Token = "0x40011B3")]
		UP,
		[Token(Token = "0x40011B4")]
		DOWN,
		[Token(Token = "0x40011B5")]
		EQUAL
	}

	[Token(Token = "0x40011A2")]
	private const int dfm = 10;

	[Token(Token = "0x40011A3")]
	[FieldOffset(Offset = "0x20")]
	public RectTransform BackgroundImageRectTransform;

	[Token(Token = "0x40011A4")]
	[FieldOffset(Offset = "0x28")]
	public TextMeshProUGUI LiveRankingText;

	[Token(Token = "0x40011A5")]
	[FieldOffset(Offset = "0x30")]
	public RectTransform[] StatusIconsRectTransforms;

	[Token(Token = "0x40011A6")]
	[FieldOffset(Offset = "0x38")]
	public RectTransform[] Score_Board_Borders;

	[Token(Token = "0x40011A7")]
	[FieldOffset(Offset = "0x40")]
	public RectTransform[] Live_Ranking_Borders;

	[Token(Token = "0x40011A8")]
	[FieldOffset(Offset = "0x48")]
	private RankingStatusTypes dfn;

	[Token(Token = "0x40011A9")]
	[FieldOffset(Offset = "0x4C")]
	private int dfo;

	[Token(Token = "0x40011AA")]
	[FieldOffset(Offset = "0x50")]
	private int dfp;

	[Token(Token = "0x40011AB")]
	[FieldOffset(Offset = "0x54")]
	private bool dfq;

	[Token(Token = "0x40011AC")]
	[FieldOffset(Offset = "0x55")]
	private bool dfr;

	[Token(Token = "0x40011AD")]
	[FieldOffset(Offset = "0x58")]
	private int dfs;

	[Token(Token = "0x40011AE")]
	[FieldOffset(Offset = "0x5C")]
	private int dft;

	[Token(Token = "0x40011AF")]
	[FieldOffset(Offset = "0x60")]
	private float dfu;

	[Token(Token = "0x40011B0")]
	[FieldOffset(Offset = "0x64")]
	private bool dfv;

	[Token(Token = "0x40011B1")]
	[FieldOffset(Offset = "0x65")]
	private bool dfw;

	[Token(Token = "0x6001874")]
	[Address(RVA = "0x22AD500", Offset = "0x22A9500", VA = "0x22AD500")]
	private void egi()
	{
	}

	[Token(Token = "0x6001875")]
	[Address(RVA = "0x22AD714", Offset = "0x22A9714", VA = "0x22AD714")]
	private void ojf(object a, EventArgs b)
	{
	}

	[Token(Token = "0x6001876")]
	[Address(RVA = "0x22AD87C", Offset = "0x22A987C", VA = "0x22AD87C")]
	internal void bol()
	{
	}

	[Token(Token = "0x6001877")]
	[Address(RVA = "0x22ADDC4", Offset = "0x22A9DC4", VA = "0x22ADDC4")]
	private void Hide()
	{
	}

	[Token(Token = "0x6001878")]
	[Address(RVA = "0x22ADFF8", Offset = "0x22A9FF8", VA = "0x22ADFF8")]
	internal void ooy()
	{
	}

	[Token(Token = "0x6001879")]
	[Address(RVA = "0x22AE2A4", Offset = "0x22AA2A4", VA = "0x22AE2A4")]
	private void hop(object a, GameStateResponse b)
	{
	}

	[Token(Token = "0x600187A")]
	[Address(RVA = "0x22AE62C", Offset = "0x22AA62C", VA = "0x22AE62C")]
	[CompilerGenerated]
	private void boz()
	{
	}

	[Token(Token = "0x600187B")]
	[Address(RVA = "0x22AE7F0", Offset = "0x22AA7F0", VA = "0x22AE7F0")]
	private void boo(RankingStatusTypes a)
	{
	}

	[Token(Token = "0x600187C")]
	[Address(RVA = "0x22AEB54", Offset = "0x22AAB54", VA = "0x22AEB54")]
	private void hdz(object a, EventArgs b)
	{
	}

	[Token(Token = "0x600187D")]
	[Address(RVA = "0x22AECBC", Offset = "0x22AACBC", VA = "0x22AECBC")]
	private void lgz()
	{
	}

	[Token(Token = "0x600187E")]
	[Address(RVA = "0x22AEF84", Offset = "0x22AAF84", VA = "0x22AEF84")]
	[CompilerGenerated]
	private void bot()
	{
	}

	[Token(Token = "0x600187F")]
	[Address(RVA = "0x22AEF94", Offset = "0x22AAF94", VA = "0x22AEF94")]
	[CompilerGenerated]
	private void box(float a)
	{
	}

	[Token(Token = "0x6001880")]
	[Address(RVA = "0x22AF108", Offset = "0x22AB108", VA = "0x22AF108")]
	[CompilerGenerated]
	private void bou()
	{
	}

	[Token(Token = "0x6001881")]
	[Address(RVA = "0x22AF118", Offset = "0x22AB118", VA = "0x22AF118")]
	[CompilerGenerated]
	private void boy()
	{
	}

	[Token(Token = "0x6001882")]
	[Address(RVA = "0x22AF1B4", Offset = "0x22AB1B4", VA = "0x22AF1B4")]
	private void lwn(object a, bool b)
	{
	}

	[Token(Token = "0x6001883")]
	[Address(RVA = "0x22AF1E0", Offset = "0x22AB1E0", VA = "0x22AF1E0")]
	private void mev(object a, GameStateResponse b)
	{
	}

	[Token(Token = "0x6001884")]
	[Address(RVA = "0x22AE50C", Offset = "0x22AA50C", VA = "0x22AE50C")]
	internal void bon(bool a, string b, RankingStatusTypes c)
	{
	}

	[Token(Token = "0x6001885")]
	[Address(RVA = "0x22AF658", Offset = "0x22AB658", VA = "0x22AF658")]
	private void ibr(RankingStatusTypes a)
	{
	}

	[Token(Token = "0x6001886")]
	[Address(RVA = "0x22AF448", Offset = "0x22AB448", VA = "0x22AF448")]
	private void Show()
	{
	}

	[Token(Token = "0x6001887")]
	[Address(RVA = "0x22AF9D4", Offset = "0x22AB9D4", VA = "0x22AF9D4")]
	private void boq(object a, GameStateResponse b)
	{
	}

	[Token(Token = "0x6001888")]
	[Address(RVA = "0x22AFC30", Offset = "0x22ABC30", VA = "0x22AFC30")]
	internal void jdv(bool a, string b, RankingStatusTypes c)
	{
	}

	[Token(Token = "0x6001889")]
	[Address(RVA = "0x22AFD54", Offset = "0x22ABD54", VA = "0x22AFD54")]
	private void bor(object a, bool b)
	{
	}

	[Token(Token = "0x600188A")]
	[Address(RVA = "0x22AFD80", Offset = "0x22ABD80", VA = "0x22AFD80")]
	public de()
	{
	}

	[Token(Token = "0x600188B")]
	[Address(RVA = "0x22AFD9C", Offset = "0x22ABD9C", VA = "0x22AFD9C")]
	private void bom(object a, EventArgs b)
	{
	}

	[Token(Token = "0x600188C")]
	[Address(RVA = "0x22AFF04", Offset = "0x22ABF04", VA = "0x22AFF04")]
	internal void nkk()
	{
	}

	[Token(Token = "0x600188D")]
	[Address(RVA = "0x22B01B0", Offset = "0x22AC1B0", VA = "0x22B01B0")]
	private void kxx()
	{
	}

	[Token(Token = "0x600188E")]
	[Address(RVA = "0x22B0478", Offset = "0x22AC478", VA = "0x22B0478")]
	private void mxf()
	{
	}

	[Token(Token = "0x600188F")]
	[Address(RVA = "0x22ADB28", Offset = "0x22A9B28", VA = "0x22ADB28")]
	private void bop()
	{
	}

	[Token(Token = "0x6001890")]
	[Address(RVA = "0x22B0740", Offset = "0x22AC740", VA = "0x22B0740")]
	[CompilerGenerated]
	private void bov()
	{
	}

	[Token(Token = "0x6001891")]
	[Address(RVA = "0x22B08BC", Offset = "0x22AC8BC", VA = "0x22B08BC")]
	[CompilerGenerated]
	private void bow()
	{
	}

	[Token(Token = "0x6001892")]
	[Address(RVA = "0x22B0A4C", Offset = "0x22ACA4C", VA = "0x22B0A4C")]
	[CompilerGenerated]
	private void bos(object a, Rect b)
	{
	}
}
