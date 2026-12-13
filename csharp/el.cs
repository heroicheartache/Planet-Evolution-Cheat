using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200034B")]
internal static class el
{
	[Token(Token = "0x200034C")]
	private sealed class TraceInfo
	{
		[Token(Token = "0x40014AB")]
		[FieldOffset(Offset = "0x10")]
		internal long Id;

		[Token(Token = "0x40014AC")]
		[FieldOffset(Offset = "0x18")]
		internal long Parent;

		[Token(Token = "0x40014AD")]
		[FieldOffset(Offset = "0x20")]
		internal double CreatedAt;

		[Token(Token = "0x6001C40")]
		[Address(RVA = "0x234BFBC", Offset = "0x2347FBC", VA = "0x234BFBC")]
		public TraceInfo()
		{
		}
	}

	[Token(Token = "0x200034D")]
	private sealed class TraceScope : IDisposable
	{
		[Token(Token = "0x40014AE")]
		[FieldOffset(Offset = "0x10")]
		private readonly long previous;

		[Token(Token = "0x6001C41")]
		[Address(RVA = "0x234D3F4", Offset = "0x23493F4", VA = "0x234D3F4")]
		internal TraceScope(long id)
		{
		}

		[Token(Token = "0x6001C42")]
		[Address(RVA = "0x234E288", Offset = "0x234A288", VA = "0x234E288", Slot = "4")]
		public void Dispose()
		{
		}
	}

	[Token(Token = "0x200034E")]
	private sealed class HttpTrace
	{
		[Token(Token = "0x40014AF")]
		[FieldOffset(Offset = "0x10")]
		internal WeakReference<ek.RequestHandle> Handle;

		[Token(Token = "0x40014B0")]
		[FieldOffset(Offset = "0x18")]
		internal ek.RequestTypes Endpoint;

		[Token(Token = "0x6001C43")]
		[Address(RVA = "0x234C2AC", Offset = "0x23482AC", VA = "0x234C2AC")]
		public HttpTrace()
		{
		}
	}

	[Token(Token = "0x400149C")]
	[FieldOffset(Offset = "0x0")]
	internal static bool dpi;

	[Token(Token = "0x400149D")]
	internal const string dpj = "[PE-NETTEST]";

	[Token(Token = "0x400149E")]
	[FieldOffset(Offset = "0x8")]
	private static readonly ConditionalWeakTable<object, TraceInfo> dpk;

	[Token(Token = "0x400149F")]
	[FieldOffset(Offset = "0x10")]
	private static readonly string dpl;

	[Token(Token = "0x40014A0")]
	[FieldOffset(Offset = "0x18")]
	private static long dpm;

	[Token(Token = "0x40014A1")]
	[FieldOffset(Offset = "0x20")]
	private static readonly List<HttpTrace> dpn;

	[Token(Token = "0x40014A2")]
	[ThreadStatic]
	private static long dpo;

	[Token(Token = "0x40014A3")]
	[ThreadStatic]
	private static bool dpp;

	[Token(Token = "0x40014A4")]
	[FieldOffset(Offset = "0x28")]
	private static double dpq;

	[Token(Token = "0x40014A5")]
	[FieldOffset(Offset = "0x30")]
	private static double dpr;

	[Token(Token = "0x40014A6")]
	[FieldOffset(Offset = "0x38")]
	private static bool dps;

	[Token(Token = "0x40014A7")]
	[FieldOffset(Offset = "0x3C")]
	private static NetworkReachability dpt;

	[Token(Token = "0x40014A8")]
	[FieldOffset(Offset = "0x40")]
	private static bool dpu;

	[Token(Token = "0x40014A9")]
	[FieldOffset(Offset = "0x44")]
	private static float dpv;

	[Token(Token = "0x40014AA")]
	[FieldOffset(Offset = "0x48")]
	private static int dpw;

	[Token(Token = "0x6001C1B")]
	[Address(RVA = "0x2348FEC", Offset = "0x2344FEC", VA = "0x2348FEC")]
	private static void ccl()
	{
	}

	[Token(Token = "0x6001C1C")]
	[Address(RVA = "0x2349CB0", Offset = "0x2345CB0", VA = "0x2349CB0")]
	internal static string kiy(string a)
	{
		return null;
	}

	[Token(Token = "0x6001C1D")]
	[Address(RVA = "0x2349EB0", Offset = "0x2345EB0", VA = "0x2349EB0")]
	internal static bool bfk(ref double a, double b)
	{
		return default;
	}

	[Token(Token = "0x6001C1E")]
	[Address(RVA = "0x23452C8", Offset = "0x23412C8", VA = "0x23452C8")]
	internal static long cce(object a)
	{
		return default;
	}

	[Token(Token = "0x6001C1F")]
	[Address(RVA = "0x234A064", Offset = "0x2346064", VA = "0x234A064")]
	private static void cku()
	{
	}

	[Token(Token = "0x6001C20")]
	[Address(RVA = "0x2348918", Offset = "0x2344918", VA = "0x2348918")]
	internal static string ccn(string a)
	{
		return null;
	}

	[Token(Token = "0x6001C21")]
	[Address(RVA = "0x2345D40", Offset = "0x2341D40", VA = "0x2345D40")]
	internal static double ccf(object a)
	{
		return default;
	}

	[Token(Token = "0x6001C22")]
	[Address(RVA = "0x234A684", Offset = "0x2346684", VA = "0x234A684")]
	internal static long fhw(object a)
	{
		return default;
	}

	[Token(Token = "0x6001C23")]
	[Address(RVA = "0x234A764", Offset = "0x2346764", VA = "0x234A764")]
	internal static string ksp(string a)
	{
		return null;
	}

	[Token(Token = "0x6001C24")]
	[Address(RVA = "0x234AA80", Offset = "0x2346A80", VA = "0x234AA80")]
	internal static long egs(object a)
	{
		return default;
	}

	[Token(Token = "0x6001C25")]
	[Address(RVA = "0x234AB60", Offset = "0x2346B60", VA = "0x234AB60")]
	internal static string ijw(string a)
	{
		return null;
	}

	[Token(Token = "0x6001C26")]
	[Address(RVA = "0x2349F54", Offset = "0x2345F54", VA = "0x2349F54")]
	private static TraceInfo ccc(object a)
	{
		return null;
	}

	[Token(Token = "0x6001C27")]
	[Address(RVA = "0x234960C", Offset = "0x234560C", VA = "0x234960C")]
	internal static bool cch(ref double a, double b)
	{
		return default;
	}

	[Token(Token = "0x6001C28")]
	[Address(RVA = "0x234AE7C", Offset = "0x2346E7C", VA = "0x234AE7C")]
	internal static bool xk(ref double a, double b)
	{
		return default;
	}

	[Token(Token = "0x6001C29")]
	[Address(RVA = "0x234AF20", Offset = "0x2346F20", VA = "0x234AF20")]
	internal static double fgr(object a)
	{
		return default;
	}

	[Token(Token = "0x6001C2A")]
	[Address(RVA = "0x234B024", Offset = "0x2347024", VA = "0x234B024")]
	internal static string nku(string a)
	{
		return null;
	}

	[Token(Token = "0x6001C2B")]
	[Address(RVA = "0x234B340", Offset = "0x2347340", VA = "0x234B340")]
	internal static string kgi(string a)
	{
		return null;
	}

	[Token(Token = "0x6001C2C")]
	[Address(RVA = "0x234B544", Offset = "0x2347544", VA = "0x234B544")]
	internal static bool ffp(ref double a, double b)
	{
		return default;
	}

	[Token(Token = "0x6001C2D")]
	[Address(RVA = "0x234B5E8", Offset = "0x23475E8", VA = "0x234B5E8")]
	internal static long oqj(object a)
	{
		return default;
	}

	[Token(Token = "0x6001C2F")]
	[Address(RVA = "0x23451E8", Offset = "0x23411E8", VA = "0x23451E8")]
	internal static long ccd(object a)
	{
		return default;
	}

	[Token(Token = "0x6001C30")]
	[Address(RVA = "0x234B830", Offset = "0x2347830", VA = "0x234B830")]
	internal static bool eqd(ref double a, double b)
	{
		return default;
	}

	[Token(Token = "0x6001C31")]
	[Address(RVA = "0x234B8D4", Offset = "0x23478D4", VA = "0x234B8D4")]
	private static void bzz()
	{
	}

	[Token(Token = "0x6001C32")]
	[Address(RVA = "0x234BEFC", Offset = "0x2347EFC", VA = "0x234BEFC")]
	private static TraceInfo ccb(object a)
	{
		return null;
	}

	[Token(Token = "0x6001C33")]
	[Address(RVA = "0x2348544", Offset = "0x2344544", VA = "0x2348544")]
	internal static string ccm(string a)
	{
		return null;
	}

	[Token(Token = "0x6001C34")]
	[Address(RVA = "0x234BFC8", Offset = "0x2347FC8", VA = "0x234BFC8")]
	internal static void lta(ek.RequestHandle a, ek.RequestTypes b)
	{
	}

	[Token(Token = "0x6001C35")]
	[Address(RVA = "0x234C2B8", Offset = "0x23482B8", VA = "0x234C2B8")]
	private static void fwk()
	{
	}

	[Token(Token = "0x6001C36")]
	[Address(RVA = "0x234C8E0", Offset = "0x23488E0", VA = "0x234C8E0")]
	internal static long nuz(object a)
	{
		return default;
	}

	[Token(Token = "0x6001C37")]
	[Address(RVA = "0x23496B0", Offset = "0x23456B0", VA = "0x23496B0")]
	internal static string cco(ek.RequestHandle a)
	{
		return null;
	}

	[Token(Token = "0x6001C38")]
	[Address(RVA = "0x234C9C0", Offset = "0x23489C0", VA = "0x234C9C0")]
	private static void kty()
	{
	}

	[Token(Token = "0x6001C39")]
	[Address(RVA = "0x2344F04", Offset = "0x2340F04", VA = "0x2344F04")]
	internal static void cck(ek.RequestHandle a, ek.RequestTypes b)
	{
	}

	[Token(Token = "0x6001C3A")]
	[Address(RVA = "0x23453A8", Offset = "0x23413A8", VA = "0x23453A8")]
	internal static void cci(string a, FormattableString b)
	{
	}

	[Token(Token = "0x6001C3B")]
	[Address(RVA = "0x234CFE8", Offset = "0x2348FE8", VA = "0x234CFE8")]
	internal static void ewz(ek.RequestHandle a, ek.RequestTypes b)
	{
	}

	[Token(Token = "0x6001C3C")]
	[Address(RVA = "0x234D2CC", Offset = "0x23492CC", VA = "0x234D2CC")]
	internal static IDisposable ccg(object a, bool b = false)
	{
		return null;
	}

	[Token(Token = "0x6001C3D")]
	[Address(RVA = "0x234D480", Offset = "0x2349480", VA = "0x234D480")]
	internal static string jts(string a)
	{
		return null;
	}

	[Token(Token = "0x6001C3E")]
	[Address(RVA = "0x234D79C", Offset = "0x234979C", VA = "0x234D79C")]
	internal static string kha(ek.RequestHandle a)
	{
		return null;
	}

	[Token(Token = "0x6001C3F")]
	[Address(RVA = "0x234DD9C", Offset = "0x2349D9C", VA = "0x234DD9C")]
	internal static void ccj()
	{
	}
}
