using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace PlanetEvolution;

[Token(Token = "0x20002CD")]
public class Leaderboard : MonoBehaviour
{
	[Token(Token = "0x20002CE")]
	private enum RequestType
	{
		[Token(Token = "0x4001172")]
		BEST,
		[Token(Token = "0x4001173")]
		LOCAL_PLAYER
	}

	[Token(Token = "0x20002CF")]
	public enum LocalRequestType
	{
		[Token(Token = "0x4001175")]
		EXPAND_TOP,
		[Token(Token = "0x4001176")]
		EXPAND_BOTTOM,
		[Token(Token = "0x4001177")]
		REFRESH_ALL
	}

	[Token(Token = "0x4001142")]
	private const float ddj = 0.25f;

	[Token(Token = "0x4001143")]
	[FieldOffset(Offset = "0x20")]
	private float ddk;

	[Token(Token = "0x4001144")]
	private const int ddl = 90;

	[Token(Token = "0x4001145")]
	private const int ddm = 200;

	[Token(Token = "0x4001146")]
	private const int ddn = 100;

	[Token(Token = "0x4001147")]
	private const int ddo = 100;

	[Token(Token = "0x4001148")]
	private const int ddp = 100;

	[Token(Token = "0x4001149")]
	private const int ddq = 10;

	[Token(Token = "0x400114A")]
	private const float ddr = 2f;

	[Token(Token = "0x400114B")]
	[FieldOffset(Offset = "0x24")]
	private float dds;

	[Token(Token = "0x400114C")]
	[FieldOffset(Offset = "0x28")]
	private bool ddt;

	[Token(Token = "0x400114D")]
	private const float ddu = 1f;

	[Token(Token = "0x400114E")]
	[FieldOffset(Offset = "0x2C")]
	private float ddv;

	[Token(Token = "0x400114F")]
	[FieldOffset(Offset = "0x30")]
	private bool ddw;

	[Token(Token = "0x4001150")]
	[FieldOffset(Offset = "0x34")]
	private LocalRequestType ddx;

	[Token(Token = "0x4001151")]
	private const float ddy = 0.25f;

	[Token(Token = "0x4001152")]
	[FieldOffset(Offset = "0x38")]
	private float ddz;

	[Token(Token = "0x4001153")]
	private const float dea = 2f;

	[Token(Token = "0x4001154")]
	[FieldOffset(Offset = "0x3C")]
	private float deb;

	[Token(Token = "0x4001156")]
	[FieldOffset(Offset = "0x48")]
	[CompilerGenerated]
	private EventHandler<bool> m_ded;

	[Token(Token = "0x4001157")]
	[FieldOffset(Offset = "0x50")]
	public LeaderboardListAdapter TheLeaderboardListAdapter;

	[Token(Token = "0x4001158")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private Image LoadingBarBackgroundImageAndParent;

	[Token(Token = "0x4001159")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private RectTransform LoadingBarRectTransform;

	[Token(Token = "0x400115A")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	private dg BestYouSwitch;

	[Token(Token = "0x400115B")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private Material BestPlayersRankImageMaterial;

	[Token(Token = "0x400115C")]
	[FieldOffset(Offset = "0x78")]
	private float dee;

	[Token(Token = "0x400115D")]
	[FieldOffset(Offset = "0x7C")]
	private RequestType def;

	[Token(Token = "0x400115E")]
	[FieldOffset(Offset = "0x80")]
	private bool deg;

	[Token(Token = "0x400115F")]
	[FieldOffset(Offset = "0x81")]
	private bool deh;

	[Token(Token = "0x4001160")]
	[FieldOffset(Offset = "0x82")]
	private bool dei;

	[Token(Token = "0x4001161")]
	[FieldOffset(Offset = "0x83")]
	private bool dej;

	[Token(Token = "0x4001162")]
	[FieldOffset(Offset = "0x84")]
	private int dek;

	[Token(Token = "0x4001163")]
	[FieldOffset(Offset = "0x88")]
	private int del;

	[Token(Token = "0x4001164")]
	[FieldOffset(Offset = "0x8C")]
	private int dem;

	[Token(Token = "0x4001165")]
	[FieldOffset(Offset = "0x90")]
	private bool den;

	[Token(Token = "0x4001166")]
	[FieldOffset(Offset = "0x91")]
	private bool deo;

	[Token(Token = "0x4001167")]
	[FieldOffset(Offset = "0x98")]
	private long dep;

	[Token(Token = "0x4001168")]
	[FieldOffset(Offset = "0xA0")]
	private long deq;

	[Token(Token = "0x4001169")]
	[FieldOffset(Offset = "0xA8")]
	private double der;

	[Token(Token = "0x400116A")]
	[FieldOffset(Offset = "0xB0")]
	private bool des;

	[Token(Token = "0x400116B")]
	[FieldOffset(Offset = "0xB8")]
	private double det;

	[Token(Token = "0x400116C")]
	[FieldOffset(Offset = "0xC0")]
	private double deu;

	[Token(Token = "0x400116D")]
	[FieldOffset(Offset = "0xC8")]
	private long dev;

	[Token(Token = "0x400116E")]
	[FieldOffset(Offset = "0xD0")]
	private double dew;

	[Token(Token = "0x400116F")]
	[FieldOffset(Offset = "0xD8")]
	private int dex;

	[Token(Token = "0x4001170")]
	[FieldOffset(Offset = "0xDC")]
	private int dey;

	[Token(Token = "0x170001FE")]
	internal bool dec
	{
		[Token(Token = "0x6001839")]
		[Address(RVA = "0x22A618C", Offset = "0x22A218C", VA = "0x22A618C")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x600183A")]
		[Address(RVA = "0x22A6198", Offset = "0x22A2198", VA = "0x22A6198")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x1400003E")]
	internal event EventHandler<bool> ded
	{
		[Token(Token = "0x600183B")]
		[Address(RVA = "0x22A61A4", Offset = "0x22A21A4", VA = "0x22A61A4")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x600183C")]
		[Address(RVA = "0x22A625C", Offset = "0x22A225C", VA = "0x22A625C")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x600183D")]
	[Address(RVA = "0x22A6314", Offset = "0x22A2314", VA = "0x22A6314")]
	private void bmy()
	{
	}

	[Token(Token = "0x600183E")]
	[Address(RVA = "0x22A6394", Offset = "0x22A2394", VA = "0x22A6394")]
	private void bmz(LeaderboardRequest a, string b, Action<ek.StatusTypes, LeaderboardResponse> c)
	{
	}

	[Token(Token = "0x600183F")]
	[Address(RVA = "0x22A68A0", Offset = "0x22A28A0", VA = "0x22A68A0")]
	private string bna()
	{
		return null;
	}

	[Token(Token = "0x6001840")]
	[Address(RVA = "0x22A64DC", Offset = "0x22A24DC", VA = "0x22A64DC")]
	private void bnb(LeaderboardRequest a, string b)
	{
	}

	[Token(Token = "0x6001841")]
	[Address(RVA = "0x22A6794", Offset = "0x22A2794", VA = "0x22A6794")]
	private Action<ek.StatusTypes, LeaderboardResponse> bnc(LeaderboardRequest a, string b, Action<ek.StatusTypes, LeaderboardResponse> c)
	{
		return null;
	}

	[Token(Token = "0x6001842")]
	[Address(RVA = "0x22A6F80", Offset = "0x22A2F80", VA = "0x22A6F80")]
	internal void bnd()
	{
	}

	[Token(Token = "0x6001843")]
	[Address(RVA = "0x22A7300", Offset = "0x22A3300", VA = "0x22A7300")]
	private void bne(object a, float b)
	{
	}

	[Token(Token = "0x6001844")]
	[Address(RVA = "0x22A8724", Offset = "0x22A4724", VA = "0x22A8724")]
	private void bnf(object a, EventArgs b)
	{
	}

	[Token(Token = "0x6001845")]
	[Address(RVA = "0x22A8748", Offset = "0x22A4748", VA = "0x22A8748")]
	private void bng(object a, bool b)
	{
	}

	[Token(Token = "0x6001846")]
	[Address(RVA = "0x22A7924", Offset = "0x22A3924", VA = "0x22A7924")]
	private void bnh(RequestType a)
	{
	}

	[Token(Token = "0x6001847")]
	[Address(RVA = "0x22A825C", Offset = "0x22A425C", VA = "0x22A825C")]
	private void bni(bool a)
	{
	}

	[Token(Token = "0x6001848")]
	[Address(RVA = "0x22A7B24", Offset = "0x22A3B24", VA = "0x22A7B24")]
	private void bnj()
	{
	}

	[Token(Token = "0x6001849")]
	[Address(RVA = "0x22A7DF8", Offset = "0x22A3DF8", VA = "0x22A7DF8")]
	private void bnk()
	{
	}

	[Token(Token = "0x600184A")]
	[Address(RVA = "0x22A809C", Offset = "0x22A409C", VA = "0x22A809C")]
	private void bnl()
	{
	}

	[Token(Token = "0x600184B")]
	[Address(RVA = "0x22A906C", Offset = "0x22A506C", VA = "0x22A906C")]
	private bool bnm(LocalRequestType a, bool b = false)
	{
		return default;
	}

	[Token(Token = "0x600184C")]
	[Address(RVA = "0x22A94C0", Offset = "0x22A54C0", VA = "0x22A94C0")]
	private void bnn(double a)
	{
	}

	[Token(Token = "0x600184D")]
	[Address(RVA = "0x22A8768", Offset = "0x22A4768", VA = "0x22A8768")]
	private void bno(bool a)
	{
	}

	[Token(Token = "0x600184E")]
	[Address(RVA = "0x22A8D60", Offset = "0x22A4D60", VA = "0x22A8D60")]
	private void bnp(int a)
	{
	}

	[Token(Token = "0x600184F")]
	[Address(RVA = "0x22A9B58", Offset = "0x22A5B58", VA = "0x22A9B58")]
	private void bnq(object a, bool b)
	{
	}

	[Token(Token = "0x6001850")]
	[Address(RVA = "0x22A9BD8", Offset = "0x22A5BD8", VA = "0x22A9BD8")]
	private void bnr(object a, GameMenu.GameMenuTabTypes b)
	{
	}

	[Token(Token = "0x6001851")]
	[Address(RVA = "0x22AA02C", Offset = "0x22A602C", VA = "0x22AA02C")]
	private void bns(object a, double b)
	{
	}

	[Token(Token = "0x6001852")]
	[Address(RVA = "0x22A8E64", Offset = "0x22A4E64", VA = "0x22A8E64")]
	private void bnt()
	{
	}

	[Token(Token = "0x6001853")]
	[Address(RVA = "0x22A8C9C", Offset = "0x22A4C9C", VA = "0x22A8C9C")]
	private void bnu()
	{
	}

	[Token(Token = "0x6001854")]
	[Address(RVA = "0x22AA068", Offset = "0x22A6068", VA = "0x22AA068")]
	private void bnv(object a, string b)
	{
	}

	[Token(Token = "0x6001855")]
	[Address(RVA = "0x22AA1BC", Offset = "0x22A61BC", VA = "0x22AA1BC")]
	private void bnw(object a, bool b)
	{
	}

	[Token(Token = "0x6001856")]
	[Address(RVA = "0x22AA458", Offset = "0x22A6458", VA = "0x22AA458")]
	public Leaderboard()
	{
	}

	[Token(Token = "0x6001857")]
	[Address(RVA = "0x22AA474", Offset = "0x22A6474", VA = "0x22AA474")]
	[CompilerGenerated]
	private void bnx(object a, EventArgs b)
	{
	}

	[Token(Token = "0x6001858")]
	[Address(RVA = "0x22AA524", Offset = "0x22A6524", VA = "0x22AA524")]
	[CompilerGenerated]
	private void bny(ek.StatusTypes a, LeaderboardResponse b)
	{
	}

	[Token(Token = "0x6001859")]
	[Address(RVA = "0x22AABD8", Offset = "0x22A6BD8", VA = "0x22AABD8")]
	[CompilerGenerated]
	private void bnz(ek.StatusTypes a, LeaderboardResponse b)
	{
	}

	[Token(Token = "0x600185A")]
	[Address(RVA = "0x22AB2F4", Offset = "0x22A72F4", VA = "0x22AB2F4")]
	[CompilerGenerated]
	private void boa(float a)
	{
	}

	[Token(Token = "0x600185B")]
	[Address(RVA = "0x22AB310", Offset = "0x22A7310", VA = "0x22AB310")]
	[CompilerGenerated]
	private void bob()
	{
	}

	[Token(Token = "0x600185C")]
	[Address(RVA = "0x22AB320", Offset = "0x22A7320", VA = "0x22AB320")]
	[CompilerGenerated]
	private void boc(float a)
	{
	}

	[Token(Token = "0x600185D")]
	[Address(RVA = "0x22AB340", Offset = "0x22A7340", VA = "0x22AB340")]
	[CompilerGenerated]
	private void bod()
	{
	}
}
