using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CodeStage.AntiCheat.ObscuredTypes;
using Il2CppDummyDll;
using PlanetEvolution;

[Token(Token = "0x2000270")]
public static class bw
{
	[Token(Token = "0x2000271")]
	public enum CheatDetectionTypes
	{
		[Token(Token = "0x4000E6C")]
		MEMORY_PROTECTION,
		[Token(Token = "0x4000E6D")]
		PLAYER_PREFS_PROTECTION,
		[Token(Token = "0x4000E6E")]
		INVALID_PURCHASE_RECEIPT,
		[Token(Token = "0x4000E6F")]
		RECOVERY_GAMESTATE_CHANGED,
		[Token(Token = "0x4000E70")]
		SERVER_DETECTED
	}

	[Token(Token = "0x4000E67")]
	[FieldOffset(Offset = "0x0")]
	private static ObscuredBool cpx;

	[Token(Token = "0x4000E69")]
	[FieldOffset(Offset = "0x18")]
	private static ObscuredLong cpz;

	[Token(Token = "0x4000E6A")]
	[FieldOffset(Offset = "0x38")]
	private static readonly Stopwatch cqa;

	[Token(Token = "0x170001DA")]
	internal static ObscuredBool cpy
	{
		[Token(Token = "0x600149E")]
		[Address(RVA = "0x2249B18", Offset = "0x2245B18", VA = "0x2249B18")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x600149D")]
		[Address(RVA = "0x2249AA4", Offset = "0x2245AA4", VA = "0x2249AA4")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x6001496")]
	[Address(RVA = "0x22491B0", Offset = "0x22451B0", VA = "0x22491B0")]
	private static void yg(object a, EventArgs b)
	{
	}

	[Token(Token = "0x6001497")]
	[Address(RVA = "0x2249344", Offset = "0x2245344", VA = "0x2249344")]
	public static void brd(CheatDetectionTypes a, bool b)
	{
	}

	[Token(Token = "0x6001498")]
	[Address(RVA = "0x2249524", Offset = "0x2245524", VA = "0x2249524")]
	private static void yf(object a, bool b)
	{
	}

	[Token(Token = "0x6001499")]
	[Address(RVA = "0x224973C", Offset = "0x224573C", VA = "0x224973C")]
	internal static void jwc(object a, GameStateResponse b)
	{
	}

	[Token(Token = "0x600149A")]
	[Address(RVA = "0x224992C", Offset = "0x224592C", VA = "0x224992C")]
	private static void oly(object a, bool b)
	{
	}

	[Token(Token = "0x600149B")]
	[Address(RVA = "0x224969C", Offset = "0x224569C", VA = "0x224969C")]
	internal static long yi()
	{
		return default;
	}

	[Token(Token = "0x600149C")]
	[Address(RVA = "0x2249204", Offset = "0x2245204", VA = "0x2249204")]
	private static void yh(object a, EventArgs b)
	{
	}

	[Token(Token = "0x600149F")]
	[Address(RVA = "0x2249B7C", Offset = "0x2245B7C", VA = "0x2249B7C")]
	internal static void ye()
	{
	}

	[Token(Token = "0x60014A0")]
	[Address(RVA = "0x2249FF8", Offset = "0x2245FF8", VA = "0x2249FF8")]
	internal static void ici()
	{
	}

	[Token(Token = "0x60014A1")]
	[Address(RVA = "0x224A474", Offset = "0x2246474", VA = "0x224A474")]
	private static void hbg(object a, bool b)
	{
	}

	[Token(Token = "0x60014A3")]
	[Address(RVA = "0x224A664", Offset = "0x2246664", VA = "0x224A664")]
	internal static long bu()
	{
		return default;
	}

	[Token(Token = "0x60014A4")]
	[Address(RVA = "0x224A704", Offset = "0x2246704", VA = "0x224A704")]
	internal static long lii()
	{
		return default;
	}

	[Token(Token = "0x60014A5")]
	[Address(RVA = "0x224A7A4", Offset = "0x22467A4", VA = "0x224A7A4")]
	internal static void gwx(object a, GameStateResponse b)
	{
	}

	[Token(Token = "0x60014A6")]
	[Address(RVA = "0x224A994", Offset = "0x2246994", VA = "0x224A994")]
	public static void yk(CheatDetectionTypes a, bool b)
	{
	}

	[Token(Token = "0x60014A7")]
	[Address(RVA = "0x224AB74", Offset = "0x2246B74", VA = "0x224AB74")]
	internal static void kbw(object a, GameStateResponse b)
	{
	}

	[Token(Token = "0x60014A8")]
	[Address(RVA = "0x224AD64", Offset = "0x2246D64", VA = "0x224AD64")]
	internal static void jlg(object a, GameStateResponse b)
	{
	}

	[Token(Token = "0x60014A9")]
	[Address(RVA = "0x224AF54", Offset = "0x2246F54", VA = "0x224AF54")]
	internal static void yj(object a, GameStateResponse b)
	{
	}

	[Token(Token = "0x60014AA")]
	[Address(RVA = "0x224B144", Offset = "0x2247144", VA = "0x224B144")]
	public static void krc(CheatDetectionTypes a, bool b)
	{
	}
}
