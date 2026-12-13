using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using PlanetEvolution;
using UnityEngine;
using UnityEngine.Purchasing;

[Token(Token = "0x200030B")]
public class dn : MonoBehaviour
{
	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x200030C")]
	[CompilerGenerated]
	private struct _003CInitialize_003Ed__16 : IAsyncStateMachine
	{
		[Token(Token = "0x400131D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400131E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x400131F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public dn _003C_003E4__this;

		[Token(Token = "0x4001320")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x6001A5E")]
		[Address(RVA = "0x22F294C", Offset = "0x22EE94C", VA = "0x22F294C", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x6001A5F")]
		[Address(RVA = "0x22F326C", Offset = "0x22EF26C", VA = "0x22F326C", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[Token(Token = "0x4001319")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	[CompilerGenerated]
	private EventHandler m_djz;

	[Token(Token = "0x400131A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static bool dka;

	[Token(Token = "0x400131B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private bool dkb;

	[Token(Token = "0x400131C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x31")]
	private bool dkc;

	[Token(Token = "0x17000206")]
	public static dn djx
	{
		[Token(Token = "0x6001A1F")]
		[Address(RVA = "0x22EBB50", Offset = "0x22E7B50", VA = "0x22EBB50")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x6001A52")]
		[Address(RVA = "0x22F1390", Offset = "0x22ED390", VA = "0x22F1390")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000207")]
	public StoreController djy
	{
		[Token(Token = "0x6001A2C")]
		[Address(RVA = "0x22ED958", Offset = "0x22E9958", VA = "0x22ED958")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x6001A3D")]
		[Address(RVA = "0x22EE97C", Offset = "0x22EA97C", VA = "0x22EE97C")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x14000043")]
	public event EventHandler djz
	{
		[Token(Token = "0x6001A23")]
		[Address(RVA = "0x22EB9A4", Offset = "0x22E79A4", VA = "0x22EB9A4")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6001A2E")]
		[Address(RVA = "0x22EB1B4", Offset = "0x22E71B4", VA = "0x22EB1B4")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x6001A20")]
	[Address(RVA = "0x22EBBA0", Offset = "0x22E7BA0", VA = "0x22EBBA0")]
	public bool ngy()
	{
		return default;
	}

	[Token(Token = "0x6001A21")]
	[Address(RVA = "0x22EBBCC", Offset = "0x22E7BCC", VA = "0x22EBBCC")]
	private void buq(List<Product> a)
	{
	}

	[Token(Token = "0x6001A22")]
	[Address(RVA = "0x22EB458", Offset = "0x22E7458", VA = "0x22EB458")]
	internal string bvb(IAPProducts a)
	{
		return null;
	}

	[Token(Token = "0x6001A24")]
	[Address(RVA = "0x22EBF64", Offset = "0x22E7F64", VA = "0x22EBF64")]
	[CompilerGenerated]
	private void bvd(FailedOrder a)
	{
	}

	[Token(Token = "0x6001A25")]
	[Address(RVA = "0x22EC094", Offset = "0x22E8094", VA = "0x22EC094")]
	public static IAPProducts bhs(string a)
	{
		return default;
	}

	[Token(Token = "0x6001A26")]
	[Address(RVA = "0x22EC180", Offset = "0x22E8180", VA = "0x22EC180")]
	private void nof()
	{
	}

	[Token(Token = "0x6001A27")]
	[Address(RVA = "0x22EC2C0", Offset = "0x22E82C0", VA = "0x22EC2C0")]
	public static IAPProducts mpq(string a)
	{
		return default;
	}

	[Token(Token = "0x6001A28")]
	[Address(RVA = "0x22EC3FC", Offset = "0x22E83FC", VA = "0x22EC3FC")]
	public void buu(PendingOrder a)
	{
	}

	[Token(Token = "0x6001A29")]
	[Address(RVA = "0x22ED724", Offset = "0x22E9724", VA = "0x22ED724")]
	private void erc(StoreConnectionFailureDescription a)
	{
	}

	[Token(Token = "0x6001A2A")]
	[Address(RVA = "0x22ED730", Offset = "0x22E9730", VA = "0x22ED730")]
	public bool ids(IAPProducts a)
	{
		return default;
	}

	[Token(Token = "0x6001A2B")]
	[Address(RVA = "0x22ED818", Offset = "0x22E9818", VA = "0x22ED818")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001A2D")]
	[Address(RVA = "0x22ED964", Offset = "0x22E9964", VA = "0x22ED964")]
	private void net()
	{
	}

	[Token(Token = "0x6001A2F")]
	[Address(RVA = "0x22EDAA4", Offset = "0x22E9AA4", VA = "0x22EDAA4")]
	public static string dgw(IAPProducts a)
	{
		return null;
	}

	[Token(Token = "0x6001A30")]
	[Address(RVA = "0x22EDDA8", Offset = "0x22E9DA8", VA = "0x22EDDA8")]
	private bool lzp(string a)
	{
		return default;
	}

	[Token(Token = "0x6001A31")]
	[Address(RVA = "0x22EDF38", Offset = "0x22E9F38", VA = "0x22EDF38")]
	private void bur(StoreConnectionFailureDescription a)
	{
	}

	[Token(Token = "0x6001A32")]
	[Address(RVA = "0x22EDF44", Offset = "0x22E9F44", VA = "0x22EDF44")]
	public void mss()
	{
	}

	[Token(Token = "0x6001A33")]
	[Address(RVA = "0x22EE010", Offset = "0x22EA010", VA = "0x22EE010")]
	public bool jqp(IAPProducts a)
	{
		return default;
	}

	[Token(Token = "0x6001A34")]
	[Address(RVA = "0x22EE0F8", Offset = "0x22EA0F8", VA = "0x22EE0F8")]
	public void cmb(MyPurchaseDatas a, TenjinIAPEventDatas b)
	{
	}

	[Token(Token = "0x6001A35")]
	[Address(RVA = "0x22EE764", Offset = "0x22EA764", VA = "0x22EE764")]
	public void jep(string a, PurchaseFailureReason b)
	{
	}

	[Token(Token = "0x6001A36")]
	[Address(RVA = "0x22EE7CC", Offset = "0x22EA7CC", VA = "0x22EE7CC")]
	public bool hiq(IAPProducts a)
	{
		return default;
	}

	[Token(Token = "0x6001A37")]
	[Address(RVA = "0x22EE8B4", Offset = "0x22EA8B4", VA = "0x22EE8B4")]
	private void hic(List<Product> a)
	{
	}

	[Token(Token = "0x6001A38")]
	[Address(RVA = "0x22EE394", Offset = "0x22EA394", VA = "0x22EE394")]
	public static IAPProducts buz(string a)
	{
		return default;
	}

	[Token(Token = "0x6001A39")]
	[Address(RVA = "0x22EBC60", Offset = "0x22E7C60", VA = "0x22EBC60")]
	public static string buy(IAPProducts a)
	{
		return null;
	}

	[Token(Token = "0x6001A3A")]
	[Address(RVA = "0x22EE948", Offset = "0x22EA948", VA = "0x22EE948")]
	public void duz()
	{
	}

	[Token(Token = "0x6001A3B")]
	[Address(RVA = "0x22EE950", Offset = "0x22EA950", VA = "0x22EE950")]
	public bool har()
	{
		return default;
	}

	[Token(Token = "0x6001A3C")]
	[Address(RVA = "0x22EADE8", Offset = "0x22E6DE8", VA = "0x22EADE8")]
	public bool but(IAPProducts a)
	{
		return default;
	}

	[Token(Token = "0x6001A3E")]
	[Address(RVA = "0x22EE988", Offset = "0x22EA988", VA = "0x22EE988")]
	private void oeh()
	{
	}

	[Token(Token = "0x6001A3F")]
	[Address(RVA = "0x22EEAC8", Offset = "0x22EAAC8", VA = "0x22EEAC8")]
	private static string dfk(Dictionary<string, object> a, string b)
	{
		return null;
	}

	[Token(Token = "0x6001A40")]
	[Address(RVA = "0x22EC02C", Offset = "0x22E802C", VA = "0x22EC02C")]
	public void buv(string a, PurchaseFailureReason b)
	{
	}

	[Token(Token = "0x6001A41")]
	[Address(RVA = "0x22EEB68", Offset = "0x22EAB68", VA = "0x22EEB68")]
	public bool dw()
	{
		return default;
	}

	[Token(Token = "0x6001A42")]
	[Address(RVA = "0x22EEB94", Offset = "0x22EAB94", VA = "0x22EEB94")]
	public void mli(PendingOrder a)
	{
	}

	[Token(Token = "0x6001A43")]
	[Address(RVA = "0x22EF9F0", Offset = "0x22EB9F0", VA = "0x22EF9F0")]
	internal string jub(IAPProducts a)
	{
		return null;
	}

	[Token(Token = "0x6001A44")]
	[Address(RVA = "0x22EFA3C", Offset = "0x22EBA3C", VA = "0x22EFA3C")]
	public bool oqb()
	{
		return default;
	}

	[Token(Token = "0x6001A45")]
	[Address(RVA = "0x22EFA68", Offset = "0x22EBA68", VA = "0x22EFA68")]
	public void bhh()
	{
	}

	[Token(Token = "0x6001A46")]
	[Address(RVA = "0x22EFA70", Offset = "0x22EBA70", VA = "0x22EFA70")]
	public static float ofc(string a)
	{
		return default;
	}

	[Token(Token = "0x6001A47")]
	[Address(RVA = "0x22EFC48", Offset = "0x22EBC48", VA = "0x22EFC48")]
	public static IAPProducts bew(string a)
	{
		return default;
	}

	[Token(Token = "0x6001A48")]
	[Address(RVA = "0x22EADBC", Offset = "0x22E6DBC", VA = "0x22EADBC")]
	public bool bus()
	{
		return default;
	}

	[Token(Token = "0x6001A49")]
	[Address(RVA = "0x22ED2F8", Offset = "0x22E92F8", VA = "0x22ED2F8")]
	private bool buw(string a)
	{
		return default;
	}

	[Token(Token = "0x6001A4A")]
	[Address(RVA = "0x22EFDC4", Offset = "0x22EBDC4", VA = "0x22EFDC4")]
	public bool guv(IAPProducts a)
	{
		return default;
	}

	[Token(Token = "0x6001A4B")]
	[Address(RVA = "0x22EFEAC", Offset = "0x22EBEAC", VA = "0x22EFEAC")]
	private static string mbs(Dictionary<string, object> a, string b)
	{
		return null;
	}

	[Token(Token = "0x6001A4C")]
	[Address(RVA = "0x22EFF4C", Offset = "0x22EBF4C", VA = "0x22EFF4C")]
	public void fbg(PendingOrder a)
	{
	}

	[Token(Token = "0x6001A4D")]
	[Address(RVA = "0x22F0DA8", Offset = "0x22ECDA8", VA = "0x22F0DA8")]
	public void eoq(string a, PurchaseFailureReason b)
	{
	}

	[Token(Token = "0x6001A4E")]
	[Address(RVA = "0x22F0E10", Offset = "0x22ECE10", VA = "0x22F0E10")]
	public static string ori(IAPProducts a)
	{
		return null;
	}

	[Token(Token = "0x6001A4F")]
	[Address(RVA = "0x22EDF4C", Offset = "0x22E9F4C", VA = "0x22EDF4C")]
	[AsyncStateMachine(typeof(_003CInitialize_003Ed__16))]
	private Task bup()
	{
		return null;
	}

	[Token(Token = "0x6001A50")]
	[Address(RVA = "0x22F1114", Offset = "0x22ED114", VA = "0x22F1114")]
	private bool bft(string a)
	{
		return default;
	}

	[Token(Token = "0x6001A51")]
	[Address(RVA = "0x22F12A4", Offset = "0x22ED2A4", VA = "0x22F12A4")]
	public static IAPProducts nkr(string a)
	{
		return default;
	}

	[Token(Token = "0x6001A53")]
	[Address(RVA = "0x22F13E4", Offset = "0x22ED3E4", VA = "0x22F13E4")]
	private void gwt()
	{
	}

	[Token(Token = "0x6001A54")]
	[Address(RVA = "0x22ED488", Offset = "0x22E9488", VA = "0x22ED488")]
	public void bux(MyPurchaseDatas a, TenjinIAPEventDatas b)
	{
	}

	[Token(Token = "0x6001A55")]
	[Address(RVA = "0x22F1524", Offset = "0x22ED524", VA = "0x22F1524")]
	public dn()
	{
	}

	[Token(Token = "0x6001A56")]
	[Address(RVA = "0x22F1530", Offset = "0x22ED530", VA = "0x22F1530")]
	private void htf(List<Product> a)
	{
	}

	[Token(Token = "0x6001A57")]
	[Address(RVA = "0x22F15C4", Offset = "0x22ED5C4", VA = "0x22F15C4")]
	public void sc(PendingOrder a)
	{
	}

	[Token(Token = "0x6001A58")]
	[Address(RVA = "0x22F2420", Offset = "0x22EE420", VA = "0x22F2420")]
	private void dtp(List<Product> a)
	{
	}

	[Token(Token = "0x6001A59")]
	[Address(RVA = "0x22F24B4", Offset = "0x22EE4B4", VA = "0x22F24B4")]
	public void buo()
	{
	}

	[Token(Token = "0x6001A5A")]
	[Address(RVA = "0x22F24BC", Offset = "0x22EE4BC", VA = "0x22F24BC")]
	internal string mad(IAPProducts a)
	{
		return null;
	}

	[Token(Token = "0x6001A5B")]
	[Address(RVA = "0x22F2508", Offset = "0x22EE508", VA = "0x22F2508")]
	private static string elp(Dictionary<string, object> a, string b)
	{
		return null;
	}

	[Token(Token = "0x6001A5C")]
	[Address(RVA = "0x22F25A8", Offset = "0x22EE5A8", VA = "0x22F25A8")]
	public static float bva(string a)
	{
		return default;
	}

	[Token(Token = "0x6001A5D")]
	[Address(RVA = "0x22ED258", Offset = "0x22E9258", VA = "0x22ED258")]
	private static string bvc(Dictionary<string, object> a, string b)
	{
		return null;
	}
}
