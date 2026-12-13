using System;
using System.Runtime.CompilerServices;
using CodeStage.AntiCheat.ObscuredTypes;
using Il2CppDummyDll;
using PlanetEvolution;
using UnityEngine;

[Token(Token = "0x2000275")]
public class bz : MonoBehaviour
{
	[Token(Token = "0x2000276")]
	public enum AvailableLanguages
	{
		[Token(Token = "0x4000EC0")]
		English,
		[Token(Token = "0x4000EC1")]
		German,
		[Token(Token = "0x4000EC2")]
		Spanish,
		[Token(Token = "0x4000EC3")]
		French,
		[Token(Token = "0x4000EC4")]
		Russian,
		[Token(Token = "0x4000EC5")]
		Italian,
		[Token(Token = "0x4000EC6")]
		Turkish,
		[Token(Token = "0x4000EC7")]
		Polish,
		[Token(Token = "0x4000EC8")]
		Japanese,
		[Token(Token = "0x4000EC9")]
		SimplifiedChinese,
		[Token(Token = "0x4000ECA")]
		TraditionalChinese,
		[Token(Token = "0x4000ECB")]
		Vietnamese,
		[Token(Token = "0x4000ECC")]
		Korean,
		[Token(Token = "0x4000ECD")]
		Portuguese_BR
	}

	[Token(Token = "0x4000E9F")]
	internal const float cqd = 0.85f;

	[Token(Token = "0x4000EA0")]
	internal const float cqe = 0.65f;

	[Token(Token = "0x4000EA1")]
	internal const float cqf = 0.85f;

	[Token(Token = "0x4000EA2")]
	internal const float cqg = 0.65f;

	[Token(Token = "0x4000EA3")]
	private const int cqh = 60;

	[Token(Token = "0x4000EA4")]
	private const int cqi = -1;

	[Token(Token = "0x4000EA5")]
	private const int cqj = 2;

	[Token(Token = "0x4000EA6")]
	[FieldOffset(Offset = "0x0")]
	private static float cqk;

	[Token(Token = "0x4000EA7")]
	[FieldOffset(Offset = "0x8")]
	[CompilerGenerated]
	private static EventHandler<Rect> m_cql;

	[Token(Token = "0x4000EA8")]
	[FieldOffset(Offset = "0x10")]
	private static Rect cqm;

	[Token(Token = "0x4000EA9")]
	[FieldOffset(Offset = "0x20")]
	[CompilerGenerated]
	private static EventHandler m_cqn;

	[Token(Token = "0x4000EAA")]
	[FieldOffset(Offset = "0x28")]
	internal static int cqo;

	[Token(Token = "0x4000EAB")]
	[FieldOffset(Offset = "0x2C")]
	internal static int cqp;

	[Token(Token = "0x4000EAC")]
	[FieldOffset(Offset = "0x30")]
	internal static bool cqq;

	[Token(Token = "0x4000EAD")]
	[FieldOffset(Offset = "0x38")]
	internal static ObscuredString cqr;

	[Token(Token = "0x4000EAE")]
	[FieldOffset(Offset = "0x40")]
	internal static ObscuredString cqs;

	[Token(Token = "0x4000EAF")]
	[FieldOffset(Offset = "0x48")]
	internal static ObscuredString cqt;

	[Token(Token = "0x4000EB0")]
	[FieldOffset(Offset = "0x50")]
	internal static ObscuredString cqu;

	[Token(Token = "0x4000EB1")]
	[FieldOffset(Offset = "0x58")]
	internal static ObscuredBool cqv;

	[Token(Token = "0x4000EB2")]
	[FieldOffset(Offset = "0x64")]
	internal static bool cqw;

	[Token(Token = "0x4000EB3")]
	[FieldOffset(Offset = "0x65")]
	internal static bool cqx;

	[Token(Token = "0x4000EB4")]
	[FieldOffset(Offset = "0x66")]
	internal static bool cqy;

	[Token(Token = "0x4000EB5")]
	[FieldOffset(Offset = "0x67")]
	internal static bool cqz;

	[Token(Token = "0x4000EB7")]
	[FieldOffset(Offset = "0x6C")]
	internal static int crb;

	[Token(Token = "0x4000EB8")]
	[FieldOffset(Offset = "0x70")]
	private static bool crc;

	[Token(Token = "0x4000EB9")]
	[FieldOffset(Offset = "0x71")]
	internal static bool crd;

	[Token(Token = "0x4000EBA")]
	[FieldOffset(Offset = "0x72")]
	internal static bool cre;

	[Token(Token = "0x4000EBB")]
	[FieldOffset(Offset = "0x73")]
	internal static bool crf;

	[Token(Token = "0x4000EBC")]
	[FieldOffset(Offset = "0x78")]
	private static InstallReferrerEvent crg;

	[Token(Token = "0x4000EBD")]
	[FieldOffset(Offset = "0x80")]
	private static bool crh;

	[Token(Token = "0x170001DC")]
	internal static int cra
	{
		[Token(Token = "0x60014D0")]
		[Address(RVA = "0x224DB64", Offset = "0x2249B64", VA = "0x224DB64")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x60014C1")]
		[Address(RVA = "0x224BC38", Offset = "0x2247C38", VA = "0x224BC38")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x170001DD")]
	internal static int cri
	{
		[Token(Token = "0x60014DC")]
		[Address(RVA = "0x224F764", Offset = "0x224B764", VA = "0x224F764")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x60014C6")]
		[Address(RVA = "0x224CFC8", Offset = "0x2248FC8", VA = "0x224CFC8")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x14000026")]
	internal static event EventHandler<Rect> cql
	{
		[Token(Token = "0x60014B9")]
		[Address(RVA = "0x224B700", Offset = "0x2247700", VA = "0x224B700")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60014D4")]
		[Address(RVA = "0x224EA34", Offset = "0x224AA34", VA = "0x224EA34")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000027")]
	internal static event EventHandler cqn
	{
		[Token(Token = "0x60014BB")]
		[Address(RVA = "0x224B860", Offset = "0x2247860", VA = "0x224B860")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60014D6")]
		[Address(RVA = "0x224EC38", Offset = "0x224AC38", VA = "0x224EC38")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x60014BA")]
	[Address(RVA = "0x224B7FC", Offset = "0x22477FC", VA = "0x224B7FC")]
	private void krb(object a, EventArgs b)
	{
	}

	[Token(Token = "0x60014BC")]
	[Address(RVA = "0x224B944", Offset = "0x2247944", VA = "0x224B944")]
	internal static void ys()
	{
	}

	[Token(Token = "0x60014BD")]
	[Address(RVA = "0x224BA04", Offset = "0x2247A04", VA = "0x224BA04")]
	private void hmv(object a, EventArgs b)
	{
	}

	[Token(Token = "0x60014BE")]
	[Address(RVA = "0x224BA68", Offset = "0x2247A68", VA = "0x224BA68")]
	private static void kzi(string a, string b, LogType c)
	{
	}

	[Token(Token = "0x60014BF")]
	[Address(RVA = "0x224BB70", Offset = "0x2247B70", VA = "0x224BB70")]
	private void cng(object a, EventArgs b)
	{
	}

	[Token(Token = "0x60014C0")]
	[Address(RVA = "0x224BBD4", Offset = "0x2247BD4", VA = "0x224BBD4")]
	private void yy(object a, EventArgs b)
	{
	}

	[Token(Token = "0x60014C2")]
	[Address(RVA = "0x224BC9C", Offset = "0x2247C9C", VA = "0x224BC9C")]
	public bz()
	{
	}

	[Token(Token = "0x60014C3")]
	[Address(RVA = "0x224BCA8", Offset = "0x2247CA8", VA = "0x224BCA8")]
	private void yv(object a, EventArgs b)
	{
	}

	[Token(Token = "0x60014C4")]
	[Address(RVA = "0x224BF0C", Offset = "0x2247F0C", VA = "0x224BF0C")]
	internal static AvailableLanguages za(string a)
	{
		return default;
	}

	[Token(Token = "0x60014C5")]
	[Address(RVA = "0x224C440", Offset = "0x2248440", VA = "0x224C440")]
	private void Awake()
	{
	}

	[Token(Token = "0x60014C7")]
	[Address(RVA = "0x224D02C", Offset = "0x224902C", VA = "0x224D02C")]
	internal static AvailableLanguages fvj(string a)
	{
		return default;
	}

	[Token(Token = "0x60014C9")]
	[Address(RVA = "0x224D2F4", Offset = "0x22492F4", VA = "0x224D2F4")]
	private static void zb(string a, string b, LogType c)
	{
	}

	[Token(Token = "0x60014CA")]
	[Address(RVA = "0x224D3FC", Offset = "0x22493FC", VA = "0x224D3FC")]
	internal static void dro()
	{
	}

	[Token(Token = "0x60014CB")]
	[Address(RVA = "0x224D4BC", Offset = "0x22494BC", VA = "0x224D4BC")]
	private void ecy(object a, UpgradePurchasedEventArgs b)
	{
	}

	[Token(Token = "0x60014CC")]
	[Address(RVA = "0x224D6BC", Offset = "0x22496BC", VA = "0x224D6BC")]
	internal static void nbp()
	{
	}

	[Token(Token = "0x60014CD")]
	[Address(RVA = "0x224D77C", Offset = "0x224977C", VA = "0x224D77C")]
	internal static void nbw(int a)
	{
	}

	[Token(Token = "0x60014CE")]
	[Address(RVA = "0x224D924", Offset = "0x2249924", VA = "0x224D924")]
	internal static AvailableLanguages orf(string a)
	{
		return default;
	}

	[Token(Token = "0x60014CF")]
	[Address(RVA = "0x224D9D4", Offset = "0x22499D4", VA = "0x224D9D4")]
	internal static AvailableLanguages rn(string a)
	{
		return default;
	}

	[Token(Token = "0x60014D1")]
	[Address(RVA = "0x224DBC4", Offset = "0x2249BC4", VA = "0x224DBC4")]
	private void ckm(object a, float b)
	{
	}

	[Token(Token = "0x60014D2")]
	[Address(RVA = "0x224E1FC", Offset = "0x224A1FC", VA = "0x224E1FC")]
	private void yw(object a, UpgradePurchasedEventArgs b)
	{
	}

	[Token(Token = "0x60014D3")]
	[Address(RVA = "0x224E3FC", Offset = "0x224A3FC", VA = "0x224E3FC")]
	private void mqx(object a, float b)
	{
	}

	[Token(Token = "0x60014D5")]
	[Address(RVA = "0x224EB30", Offset = "0x224AB30", VA = "0x224EB30")]
	private static void cjq(string a, string b, LogType c)
	{
	}

	[Token(Token = "0x60014D7")]
	[Address(RVA = "0x224ED1C", Offset = "0x224AD1C", VA = "0x224ED1C")]
	internal static void bxv()
	{
	}

	[Token(Token = "0x60014D8")]
	[Address(RVA = "0x224EDDC", Offset = "0x224ADDC", VA = "0x224EDDC")]
	private static void man(string a, string b, LogType c)
	{
	}

	[Token(Token = "0x60014D9")]
	[Address(RVA = "0x224EEE4", Offset = "0x224AEE4", VA = "0x224EEE4")]
	private static void iio(string a, string b, LogType c)
	{
	}

	[Token(Token = "0x60014DA")]
	[Address(RVA = "0x224EFEC", Offset = "0x224AFEC", VA = "0x224EFEC")]
	internal static AvailableLanguages fsp(string a)
	{
		return default;
	}

	[Token(Token = "0x60014DB")]
	[Address(RVA = "0x224F138", Offset = "0x224B138", VA = "0x224F138")]
	private void yx(object a, float b)
	{
	}

	[Token(Token = "0x60014DD")]
	[Address(RVA = "0x224F7C4", Offset = "0x224B7C4", VA = "0x224F7C4")]
	internal static void dao(int a)
	{
	}

	[Token(Token = "0x60014DE")]
	[Address(RVA = "0x224CE20", Offset = "0x2248E20", VA = "0x224CE20")]
	internal static void yz(int a)
	{
	}
}
