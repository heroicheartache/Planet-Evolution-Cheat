using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeStage.AntiCheat.ObscuredTypes;
using Il2CppDummyDll;
using PlanetEvolution;

[Token(Token = "0x200035B")]
public static class en
{
	[Token(Token = "0x200035C")]
	private sealed class LeaderboardAction
	{
		[Token(Token = "0x4001536")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal int Scene;

		[Token(Token = "0x4001537")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
		internal int Runner;

		[Token(Token = "0x4001538")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal LeaderboardRequest Payload;

		[Token(Token = "0x4001539")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal UploadCompletion Upload;

		[Token(Token = "0x400153A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal ek.RequestHandle Request;

		[Token(Token = "0x400153B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal Action<ek.StatusTypes, LeaderboardResponse> Callback;

		[Token(Token = "0x6001CF3")]
		[Address(RVA = "0x2351FA4", Offset = "0x234DFA4", VA = "0x2351FA4")]
		public LeaderboardAction()
		{
		}
	}

	[Token(Token = "0x200035D")]
	private sealed class UploadCompletion
	{
		[Token(Token = "0x400153C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal Action<ek.StatusTypes, GameStateResponse> Typed;

		[Token(Token = "0x400153D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal Action<ek.StatusTypes, string> Raw;

		[Token(Token = "0x400153E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal string RequiredEventId;

		[Token(Token = "0x400153F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal bool WaitForAllEventsAcknowledged;

		[Token(Token = "0x4001540")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x29")]
		internal bool Invoked;

		[Token(Token = "0x6001CF4")]
		[Address(RVA = "0x2351FB0", Offset = "0x234DFB0", VA = "0x2351FB0")]
		public UploadCompletion()
		{
		}
	}

	[Token(Token = "0x200035E")]
	private sealed class UploadWork
	{
		[Token(Token = "0x4001541")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		internal List<UploadCompletion> Completions;

		[Token(Token = "0x4001542")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		internal List<ServerEvent> Events;

		[Token(Token = "0x4001543")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		internal int Cursor;

		[Token(Token = "0x4001544")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		internal int Scene;

		[Token(Token = "0x4001545")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		internal string AccountId;

		[Token(Token = "0x4001546")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		internal string PriorityEventId;

		[Token(Token = "0x4001547")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		internal bool Preparing;

		[Token(Token = "0x4001548")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x39")]
		internal bool InFlight;

		[Token(Token = "0x4001549")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x3A")]
		internal bool HandlingResponse;

		[Token(Token = "0x400154A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x3B")]
		internal bool Completing;

		[Token(Token = "0x400154B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
		internal bool SentPacket;

		[Token(Token = "0x400154C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x3D")]
		internal bool HadDeferredEvents;

		[Token(Token = "0x400154D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x3E")]
		internal bool RetryAllowedForPacket;

		[Token(Token = "0x400154E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal int MaxEvents;

		[Token(Token = "0x400154F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		internal ek.RequestHandle Request;

		[Token(Token = "0x4001550")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		internal GameStateResponse LastResponse;

		[Token(Token = "0x4001551")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
		internal string LastJson;

		[Token(Token = "0x6001CF5")]
		[Address(RVA = "0x2351FBC", Offset = "0x234DFBC", VA = "0x2351FBC")]
		public UploadWork()
		{
		}
	}

	[Token(Token = "0x4001515")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static LeaderboardAction dqa;

	[Token(Token = "0x4001516")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static UploadWork dqb;

	[Token(Token = "0x4001517")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private static List<UploadCompletion> dqc;

	[Token(Token = "0x4001518")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private static bool dqd;

	[Token(Token = "0x4001519")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x19")]
	private static bool dqe;

	[Token(Token = "0x400151A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private static string dqf;

	[Token(Token = "0x400151B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private static bool dqg;

	[Token(Token = "0x400151C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x29")]
	private static bool dqh;

	[Token(Token = "0x400151D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private static double dqi;

	[Token(Token = "0x400151E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private static int dqj;

	[Token(Token = "0x400151F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private static readonly Dictionary<string, double> dqk;

	[Token(Token = "0x4001520")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private static int dql;

	[Token(Token = "0x4001521")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private static double dqm;

	[Token(Token = "0x4001522")]
	private const float dqn = 5f;

	[Token(Token = "0x4001523")]
	private const float dqo = 180f;

	[Token(Token = "0x4001524")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	private static readonly string dqp;

	[Token(Token = "0x4001525")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	[CompilerGenerated]
	private static EventHandler<GameStateResponse> m_dqq;

	[Token(Token = "0x4001526")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	[CompilerGenerated]
	private static EventHandler<bool> m_dqr;

	[Token(Token = "0x4001528")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x74")]
	private static int dqt;

	[Token(Token = "0x4001529")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
	private static int dqu;

	[Token(Token = "0x400152A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
	private static int dqv;

	[Token(Token = "0x400152B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
	private static int dqw;

	[Token(Token = "0x400152D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
	internal static ObscuredBool dqy;

	[Token(Token = "0x400152F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
	private static float dra;

	[Token(Token = "0x4001531")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
	private static ObscuredBool drc;

	[Token(Token = "0x4001532")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xD4")]
	private static ObscuredInt drd;

	[Token(Token = "0x4001533")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE4")]
	private static ObscuredFloat dre;

	[Token(Token = "0x4001534")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
	internal static float drf;

	[Token(Token = "0x4001535")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xFC")]
	private static bool drg;

	[Token(Token = "0x1700022C")]
	internal static int dqs
	{
		[Token(Token = "0x6001CE7")]
		[Address(RVA = "0x23415D4", Offset = "0x233D5D4", VA = "0x23415D4")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x6001C94")]
		[Address(RVA = "0x232FAD0", Offset = "0x232BAD0", VA = "0x232FAD0")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x1700022D")]
	internal static string dqx
	{
		[Token(Token = "0x6001CBA")]
		[Address(RVA = "0x2338DB8", Offset = "0x2334DB8", VA = "0x2338DB8")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x6001C82")]
		[Address(RVA = "0x232B134", Offset = "0x2327134", VA = "0x232B134")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x1700022E")]
	internal static ObscuredLong dqz
	{
		[Token(Token = "0x6001CEC")]
		[Address(RVA = "0x2341FD4", Offset = "0x233DFD4", VA = "0x2341FD4")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x6001C87")]
		[Address(RVA = "0x232CBF0", Offset = "0x2328BF0", VA = "0x232CBF0")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x1700022F")]
	internal static float drb
	{
		[Token(Token = "0x6001C7D")]
		[Address(RVA = "0x23288E4", Offset = "0x23248E4", VA = "0x23288E4")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x6001C89")]
		[Address(RVA = "0x232CD64", Offset = "0x2328D64", VA = "0x232CD64")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x1400004B")]
	internal static event EventHandler<GameStateResponse> dqq
	{
		[Token(Token = "0x6001C88")]
		[Address(RVA = "0x232CC68", Offset = "0x2328C68", VA = "0x232CC68")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6001CCF")]
		[Address(RVA = "0x233C5C8", Offset = "0x23385C8", VA = "0x233C5C8")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x1400004C")]
	internal static event EventHandler<bool> dqr
	{
		[Token(Token = "0x6001CE1")]
		[Address(RVA = "0x233FDD0", Offset = "0x233BDD0", VA = "0x233FDD0")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6001C81")]
		[Address(RVA = "0x232B038", Offset = "0x2327038", VA = "0x232B038")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x6001C56")]
	[Address(RVA = "0x23193D4", Offset = "0x23153D4", VA = "0x23193D4")]
	internal static void ccu()
	{
	}

	[Token(Token = "0x6001C57")]
	[Address(RVA = "0x231971C", Offset = "0x231571C", VA = "0x231971C")]
	private static bool ceg(ServerEvent a)
	{
		return default;
	}

	[Token(Token = "0x6001C58")]
	[Address(RVA = "0x2319820", Offset = "0x2315820", VA = "0x2319820")]
	private static void ffi(UploadWork a, GameStateResponse b, string c)
	{
	}

	[Token(Token = "0x6001C59")]
	[Address(RVA = "0x231A058", Offset = "0x2316058", VA = "0x231A058")]
	private static void ccw(LeaderboardAction a, ek.StatusTypes b, [Optional] LeaderboardResponse c)
	{
	}

	[Token(Token = "0x6001C5A")]
	[Address(RVA = "0x231A4C0", Offset = "0x23164C0", VA = "0x231A4C0")]
	internal static void ceu()
	{
	}

	[Token(Token = "0x6001C5B")]
	[Address(RVA = "0x231A98C", Offset = "0x231698C", VA = "0x231A98C")]
	private static bool fyk(UploadWork a, ek.StatusTypes b, string c, List<ServerEvent> d, bool e)
	{
		return default;
	}

	[Token(Token = "0x6001C5C")]
	private static bool cea<b>(string a, string b, Func<b, bool> c, out b d)
	{
		return default;
	}

	[Token(Token = "0x6001C5D")]
	[Address(RVA = "0x231ACFC", Offset = "0x2316CFC", VA = "0x231ACFC")]
	private static void cdv()
	{
	}

	[Token(Token = "0x6001C5E")]
	[Address(RVA = "0x231AEF8", Offset = "0x2316EF8", VA = "0x231AEF8")]
	private static void keb(UploadWork a, int b, List<ServerEvent> c, int d, ek.StatusTypes e, string f)
	{
	}

	[Token(Token = "0x6001C5F")]
	[Address(RVA = "0x231F474", Offset = "0x231B474", VA = "0x231F474")]
	internal static void gyv(Action<ek.StatusTypes, string> a, string b)
	{
	}

	[Token(Token = "0x6001C60")]
	[Address(RVA = "0x231FC98", Offset = "0x231BC98", VA = "0x231FC98")]
	private static void lrn()
	{
	}

	[Token(Token = "0x6001C61")]
	[Address(RVA = "0x231FEDC", Offset = "0x231BEDC", VA = "0x231FEDC")]
	private static void q(string a, Exception b, int c = -1, string d = "uploadsave")
	{
	}

	[Token(Token = "0x6001C62")]
	[Address(RVA = "0x2320408", Offset = "0x231C408", VA = "0x2320408")]
	private static void cdi()
	{
	}

	[Token(Token = "0x6001C63")]
	[Address(RVA = "0x2320644", Offset = "0x231C644", VA = "0x2320644")]
	internal static void cfe(PlayerNameChangeRequest a, Action<ek.StatusTypes, PlayerNameChangeResponse> b)
	{
	}

	[Token(Token = "0x6001C64")]
	[Address(RVA = "0x2320AA4", Offset = "0x231CAA4", VA = "0x2320AA4")]
	private static void cey(object a, EventArgs b)
	{
	}

	[Token(Token = "0x6001C65")]
	[Address(RVA = "0x2320BE0", Offset = "0x231CBE0", VA = "0x2320BE0")]
	private static void hum([Optional][DefaultParameterValue(false)] bool a, [Optional] string b)
	{
	}

	[Token(Token = "0x6001C66")]
	[Address(RVA = "0x2321B3C", Offset = "0x231DB3C", VA = "0x2321B3C")]
	private static void hrh(bool a)
	{
	}

	[Token(Token = "0x6001C67")]
	[Address(RVA = "0x2321D1C", Offset = "0x231DD1C", VA = "0x2321D1C")]
	private static void fr([Optional][DefaultParameterValue(false)] bool a, [Optional] string b)
	{
	}

	[Token(Token = "0x6001C68")]
	[Address(RVA = "0x23221D4", Offset = "0x231E1D4", VA = "0x23221D4")]
	internal static void kxg(Action<ek.StatusTypes, GameStateResponse> a)
	{
	}

	[Token(Token = "0x6001C69")]
	[Address(RVA = "0x2320734", Offset = "0x231C734", VA = "0x2320734")]
	internal static void cdc(Action<ek.StatusTypes, GameStateResponse> a)
	{
	}

	[Token(Token = "0x6001C6A")]
	[Address(RVA = "0x2322544", Offset = "0x231E544", VA = "0x2322544")]
	private static bool dmi(LeaderboardAction a)
	{
		return default;
	}

	[Token(Token = "0x6001C6B")]
	[Address(RVA = "0x232264C", Offset = "0x231E64C", VA = "0x232264C")]
	private static void kxr(bool a)
	{
	}

	[Token(Token = "0x6001C6C")]
	[Address(RVA = "0x2322890", Offset = "0x231E890", VA = "0x2322890")]
	private static bool cef(UploadWork a, string b)
	{
		return default;
	}

	[Token(Token = "0x6001C6D")]
	[Address(RVA = "0x23229D4", Offset = "0x231E9D4", VA = "0x23229D4")]
	internal static GameState cfc()
	{
		return default;
	}

	[Token(Token = "0x6001C6E")]
	[Address(RVA = "0x2323C7C", Offset = "0x231FC7C", VA = "0x2323C7C")]
	private static void jeu(UploadWork a, GameStateResponse b, string c)
	{
	}

	[Token(Token = "0x6001C6F")]
	[Address(RVA = "0x2323E50", Offset = "0x231FE50", VA = "0x2323E50")]
	private static void bzs(UploadWork a, GameStateResponse b, string c)
	{
	}

	[Token(Token = "0x6001C70")]
	[Address(RVA = "0x2324024", Offset = "0x2320024", VA = "0x2324024")]
	private static void mmp(UploadWork a)
	{
	}

	[Token(Token = "0x6001C71")]
	[Address(RVA = "0x2325420", Offset = "0x2321420", VA = "0x2325420")]
	internal static void cdf(Action<ek.StatusTypes, string> a)
	{
	}

	[Token(Token = "0x6001C72")]
	[Address(RVA = "0x23257FC", Offset = "0x23217FC", VA = "0x23257FC")]
	internal static void blt(Action<ek.StatusTypes, GameStateResponse> a)
	{
	}

	[Token(Token = "0x6001C73")]
	[Address(RVA = "0x2325B6C", Offset = "0x2321B6C", VA = "0x2325B6C")]
	private static void ilv([Optional][DefaultParameterValue(false)] bool a, [Optional] string b)
	{
	}

	[Token(Token = "0x6001C74")]
	[Address(RVA = "0x2326024", Offset = "0x2322024", VA = "0x2326024")]
	private static void cre(UploadWork a)
	{
	}

	[Token(Token = "0x6001C75")]
	[Address(RVA = "0x23261D4", Offset = "0x23221D4", VA = "0x23261D4")]
	private static void cdb()
	{
	}

	[Token(Token = "0x6001C76")]
	[Address(RVA = "0x2326398", Offset = "0x2322398", VA = "0x2326398")]
	private static void cdq(UploadWork a, int b, List<ServerEvent> c, int d, ek.StatusTypes e, string f)
	{
	}

	[Token(Token = "0x6001C77")]
	[Address(RVA = "0x2327CDC", Offset = "0x2323CDC", VA = "0x2327CDC")]
	internal static void fg(PlayerNameChangeRequest a, Action<ek.StatusTypes, PlayerNameChangeResponse> b)
	{
	}

	[Token(Token = "0x6001C78")]
	[Address(RVA = "0x2327DCC", Offset = "0x2323DCC", VA = "0x2327DCC")]
	private static void ipw(UploadWork a, ek.StatusTypes b)
	{
	}

	[Token(Token = "0x6001C79")]
	[Address(RVA = "0x2328664", Offset = "0x2324664", VA = "0x2328664")]
	private static bool lyo(LeaderboardAction a)
	{
		return default;
	}

	[Token(Token = "0x6001C7A")]
	[Address(RVA = "0x232876C", Offset = "0x232476C", VA = "0x232876C")]
	private static void chz(object a, EventArgs b)
	{
	}

	[Token(Token = "0x6001C7B")]
	[Address(RVA = "0x231E140", Offset = "0x231A140", VA = "0x231E140")]
	private static bool cds(UploadWork a, ek.StatusTypes b, string c, List<ServerEvent> d, bool e)
	{
		return default;
	}

	[Token(Token = "0x6001C7C")]
	[Address(RVA = "0x23288B8", Offset = "0x23248B8", VA = "0x23288B8")]
	private static string ivy(ServerEvent a)
	{
		return null;
	}

	[Token(Token = "0x6001C7E")]
	[Address(RVA = "0x2328944", Offset = "0x2324944", VA = "0x2328944")]
	private static string oih(ServerEvent a)
	{
		return null;
	}

	[Token(Token = "0x6001C7F")]
	[Address(RVA = "0x2321A1C", Offset = "0x231DA1C", VA = "0x2321A1C")]
	private static void cdn()
	{
	}

	[Token(Token = "0x6001C80")]
	[Address(RVA = "0x2328970", Offset = "0x2324970", VA = "0x2328970")]
	private static void cdo()
	{
	}

	[Token(Token = "0x6001C83")]
	[Address(RVA = "0x232B198", Offset = "0x2327198", VA = "0x232B198")]
	private static void kva(LeaderboardAction a, ek.StatusTypes b)
	{
	}

	[Token(Token = "0x6001C84")]
	[Address(RVA = "0x232BD20", Offset = "0x2327D20", VA = "0x232BD20")]
	private static void cex(object a, EventArgs b)
	{
	}

	[Token(Token = "0x6001C85")]
	[Address(RVA = "0x231E6F4", Offset = "0x231A6F4", VA = "0x231E6F4")]
	private static void cdw()
	{
	}

	[Token(Token = "0x6001C86")]
	[Address(RVA = "0x232BE94", Offset = "0x2327E94", VA = "0x232BE94")]
	private static void ltq()
	{
	}

	[Token(Token = "0x6001C8A")]
	[Address(RVA = "0x232CDD0", Offset = "0x2328DD0", VA = "0x232CDD0")]
	internal static void ccx(LeaderboardRequest a, Action<ek.StatusTypes, LeaderboardResponse> b)
	{
	}

	[Token(Token = "0x6001C8B")]
	[Address(RVA = "0x231D8AC", Offset = "0x23198AC", VA = "0x231D8AC")]
	private static void cdr(UploadWork a, ek.StatusTypes b)
	{
	}

	[Token(Token = "0x6001C8C")]
	[Address(RVA = "0x232D698", Offset = "0x2329698", VA = "0x232D698")]
	private static void cew(object a, bool b)
	{
	}

	[Token(Token = "0x6001C8D")]
	[Address(RVA = "0x232DBBC", Offset = "0x2329BBC", VA = "0x232DBBC")]
	private static GameState ifl(int a)
	{
		return default;
	}

	[Token(Token = "0x6001C8E")]
	[Address(RVA = "0x2329C48", Offset = "0x2325C48", VA = "0x2329C48")]
	private static void cdp(UploadWork a)
	{
	}

	[Token(Token = "0x6001C8F")]
	private static void cdy<a>(EventHandler<a> a, a b)
	{
	}

	[Token(Token = "0x6001C90")]
	[Address(RVA = "0x231F7F0", Offset = "0x231B7F0", VA = "0x231F7F0")]
	private static void cdh([Optional][DefaultParameterValue(false)] bool a, [Optional] string b)
	{
	}

	[Token(Token = "0x6001C91")]
	[Address(RVA = "0x232EDB0", Offset = "0x232ADB0", VA = "0x232EDB0")]
	private static void cfb(bool a)
	{
	}

	[Token(Token = "0x6001C92")]
	[Address(RVA = "0x232EF90", Offset = "0x232AF90", VA = "0x232EF90")]
	private static void hxf(GameStateResponse a)
	{
	}

	[Token(Token = "0x6001C93")]
	[Address(RVA = "0x2322A90", Offset = "0x231EA90", VA = "0x2322A90")]
	private static GameState cfd(int a)
	{
		return default;
	}

	[Token(Token = "0x6001C95")]
	[Address(RVA = "0x232FB34", Offset = "0x232BB34", VA = "0x232FB34")]
	internal static void ggj()
	{
	}

	[Token(Token = "0x6001C96")]
	[Address(RVA = "0x232FE7C", Offset = "0x232BE7C", VA = "0x232FE7C")]
	private static void oqw(UploadWork a, ek.StatusTypes b)
	{
	}

	[Token(Token = "0x6001C97")]
	[Address(RVA = "0x231E7B8", Offset = "0x231A7B8", VA = "0x231E7B8")]
	private static void cez(GameStateResponse a, int b, List<ServerEvent> c)
	{
	}

	[Token(Token = "0x6001C98")]
	[Address(RVA = "0x23197F4", Offset = "0x23157F4", VA = "0x23197F4")]
	private static string ced(ServerEvent a)
	{
		return null;
	}

	[Token(Token = "0x6001C99")]
	[Address(RVA = "0x2331248", Offset = "0x232D248", VA = "0x2331248")]
	internal static void gxq()
	{
	}

	[Token(Token = "0x6001C9A")]
	[Address(RVA = "0x2331590", Offset = "0x232D590", VA = "0x2331590")]
	private static void nsg(UploadWork a, ek.StatusTypes b)
	{
	}

	[Token(Token = "0x6001C9B")]
	[Address(RVA = "0x2331E28", Offset = "0x232DE28", VA = "0x2331E28")]
	private static void bwg(bool a)
	{
	}

	[Token(Token = "0x6001C9C")]
	[Address(RVA = "0x233206C", Offset = "0x232E06C", VA = "0x233206C")]
	private static bool kye(LeaderboardResponse a)
	{
		return default;
	}

	[Token(Token = "0x6001C9D")]
	[Address(RVA = "0x2325480", Offset = "0x2321480", VA = "0x2325480")]
	internal static void cdg(Action<ek.StatusTypes, string> a, string b)
	{
	}

	[Token(Token = "0x6001C9E")]
	[Address(RVA = "0x23320E8", Offset = "0x232E0E8", VA = "0x23320E8")]
	private static void mro(LeaderboardAction a, ek.StatusTypes b, [Optional] LeaderboardResponse c)
	{
	}

	[Token(Token = "0x6001C9F")]
	[Address(RVA = "0x2332448", Offset = "0x232E448", VA = "0x2332448")]
	private static bool hkc(UploadWork a)
	{
		return default;
	}

	[Token(Token = "0x6001CA0")]
	[Address(RVA = "0x23326C0", Offset = "0x232E6C0", VA = "0x23326C0")]
	private static void nlg(UploadWork a)
	{
	}

	[Token(Token = "0x6001CA1")]
	[Address(RVA = "0x2332870", Offset = "0x232E870", VA = "0x2332870")]
	private static void eue(LeaderboardAction a, ek.StatusTypes b)
	{
	}

	[Token(Token = "0x6001CA2")]
	[Address(RVA = "0x23333F8", Offset = "0x232F3F8", VA = "0x23333F8")]
	private static void osf()
	{
	}

	[Token(Token = "0x6001CA3")]
	[Address(RVA = "0x23335F4", Offset = "0x232F5F4", VA = "0x23335F4")]
	internal static string ejc()
	{
		return null;
	}

	[Token(Token = "0x6001CA4")]
	[Address(RVA = "0x2334260", Offset = "0x2330260", VA = "0x2334260")]
	private static bool ceb(RecoveryResponse a)
	{
		return default;
	}

	[Token(Token = "0x6001CA5")]
	[Address(RVA = "0x23342E0", Offset = "0x23302E0", VA = "0x23342E0")]
	internal static string dyb()
	{
		return null;
	}

	[Token(Token = "0x6001CA6")]
	[Address(RVA = "0x23350F4", Offset = "0x23310F4", VA = "0x23350F4")]
	private static void jvu()
	{
	}

	[Token(Token = "0x6001CA7")]
	[Address(RVA = "0x231ED74", Offset = "0x231AD74", VA = "0x231ED74")]
	private static void cdt(UploadWork a, GameStateResponse b, string c)
	{
	}

	[Token(Token = "0x6001CA8")]
	[Address(RVA = "0x23352BC", Offset = "0x23312BC", VA = "0x23352BC")]
	private static bool ogu(ServerEvent a)
	{
		return default;
	}

	[Token(Token = "0x6001CA9")]
	[Address(RVA = "0x2335394", Offset = "0x2331394", VA = "0x2335394")]
	private static bool mse(LeaderboardResponse a)
	{
		return default;
	}

	[Token(Token = "0x6001CAA")]
	[Address(RVA = "0x2329878", Offset = "0x2325878", VA = "0x2329878")]
	private static void ceh()
	{
	}

	[Token(Token = "0x6001CAB")]
	[Address(RVA = "0x2335410", Offset = "0x2331410", VA = "0x2335410")]
	private static bool ljr(LeaderboardResponse a)
	{
		return default;
	}

	[Token(Token = "0x6001CAC")]
	[Address(RVA = "0x233548C", Offset = "0x233148C", VA = "0x233548C")]
	internal static void cdd(Action<ek.StatusTypes, GameStateResponse> a)
	{
	}

	[Token(Token = "0x6001CAE")]
	[Address(RVA = "0x2321098", Offset = "0x231D098", VA = "0x2321098")]
	private static bool cdj(List<UploadCompletion> a)
	{
		return default;
	}

	[Token(Token = "0x6001CAF")]
	[Address(RVA = "0x2335A28", Offset = "0x2331A28", VA = "0x2335A28")]
	private static void jiz([Optional][DefaultParameterValue(false)] bool a, [Optional] string b)
	{
	}

	[Token(Token = "0x6001CB0")]
	[Address(RVA = "0x231A3B8", Offset = "0x23163B8", VA = "0x231A3B8")]
	private static bool ccv(LeaderboardAction a)
	{
		return default;
	}

	[Token(Token = "0x6001CB1")]
	[Address(RVA = "0x2335EE0", Offset = "0x2331EE0", VA = "0x2335EE0")]
	internal static void cff(RecoveryRequest a, Action<ek.StatusTypes, RecoveryResponse> b)
	{
	}

	[Token(Token = "0x6001CB2")]
	[Address(RVA = "0x2335FC0", Offset = "0x2331FC0", VA = "0x2335FC0")]
	private static bool kff(UploadWork a)
	{
		return default;
	}

	[Token(Token = "0x6001CB3")]
	[Address(RVA = "0x23199F4", Offset = "0x23159F4", VA = "0x23199F4")]
	private static void cdu(UploadCompletion a, ek.StatusTypes b, GameStateResponse c, string d)
	{
	}

	[Token(Token = "0x6001CB4")]
	[Address(RVA = "0x2336238", Offset = "0x2332238", VA = "0x2336238")]
	private static void mey(object a, bool b)
	{
	}

	[Token(Token = "0x6001CB5")]
	[Address(RVA = "0x233675C", Offset = "0x233275C", VA = "0x233675C")]
	private static void cfr(UploadWork a, int b, List<ServerEvent> c, int d, ek.StatusTypes e, string f)
	{
	}

	[Token(Token = "0x6001CB6")]
	[Address(RVA = "0x23380A4", Offset = "0x23340A4", VA = "0x23380A4")]
	private static void lee()
	{
	}

	[Token(Token = "0x6001CB7")]
	[Address(RVA = "0x23382E8", Offset = "0x23342E8", VA = "0x23382E8")]
	private static void neg(LeaderboardAction a, ek.StatusTypes b, [Optional] LeaderboardResponse c)
	{
	}

	[Token(Token = "0x6001CB8")]
	[Address(RVA = "0x2338648", Offset = "0x2334648", VA = "0x2338648")]
	private static void lpb(string a, Exception b, int c = -1, string d = "uploadsave")
	{
	}

	[Token(Token = "0x6001CB9")]
	[Address(RVA = "0x2338B74", Offset = "0x2334B74", VA = "0x2338B74")]
	private static void emv(bool a)
	{
	}

	[Token(Token = "0x6001CBB")]
	[Address(RVA = "0x2338E18", Offset = "0x2334E18", VA = "0x2338E18")]
	private static bool jph(UploadWork a, ek.StatusTypes b, string c, List<ServerEvent> d, bool e)
	{
		return default;
	}

	[Token(Token = "0x6001CBC")]
	[Address(RVA = "0x2339188", Offset = "0x2335188", VA = "0x2339188")]
	private static void mxo(object a, float b)
	{
	}

	[Token(Token = "0x6001CBD")]
	[Address(RVA = "0x2339390", Offset = "0x2335390", VA = "0x2339390")]
	private static bool irp(UploadWork a, ek.StatusTypes b, string c, List<ServerEvent> d, bool e)
	{
		return default;
	}

	[Token(Token = "0x6001CBE")]
	[Address(RVA = "0x2339700", Offset = "0x2335700", VA = "0x2339700")]
	internal static void fjo(RecoveryRequest a, Action<ek.StatusTypes, RecoveryResponse> b)
	{
	}

	[Token(Token = "0x6001CBF")]
	[Address(RVA = "0x23397E0", Offset = "0x23357E0", VA = "0x23397E0")]
	private static void ndn()
	{
	}

	[Token(Token = "0x6001CC0")]
	[Address(RVA = "0x23399DC", Offset = "0x23359DC", VA = "0x23399DC")]
	private static bool ipe(UploadWork a, string b)
	{
		return default;
	}

	[Token(Token = "0x6001CC1")]
	[Address(RVA = "0x2339B20", Offset = "0x2335B20", VA = "0x2339B20")]
	private static void gtm()
	{
	}

	[Token(Token = "0x6001CC2")]
	[Address(RVA = "0x2339D1C", Offset = "0x2335D1C", VA = "0x2339D1C")]
	private static void ccz(LeaderboardAction a, ek.StatusTypes b, string c)
	{
	}

	[Token(Token = "0x6001CC3")]
	[Address(RVA = "0x231EF48", Offset = "0x231AF48", VA = "0x231EF48")]
	private static void cdz(string a, Exception b, int c = -1, string d = "uploadsave")
	{
	}

	[Token(Token = "0x6001CC4")]
	[Address(RVA = "0x233A194", Offset = "0x2336194", VA = "0x233A194")]
	private static void vc(object a, float b)
	{
	}

	[Token(Token = "0x6001CC5")]
	[Address(RVA = "0x233A39C", Offset = "0x233639C", VA = "0x233A39C")]
	internal static void hfg(RecoveryRequest a, Action<ek.StatusTypes, RecoveryResponse> b)
	{
	}

	[Token(Token = "0x6001CC6")]
	[Address(RVA = "0x233A47C", Offset = "0x233647C", VA = "0x233A47C")]
	private static void lae(object a, bool b)
	{
	}

	[Token(Token = "0x6001CC7")]
	[Address(RVA = "0x233A9A0", Offset = "0x23369A0", VA = "0x233A9A0")]
	private static bool cec(LeaderboardResponse a)
	{
		return default;
	}

	[Token(Token = "0x6001CC8")]
	[Address(RVA = "0x233AA1C", Offset = "0x2336A1C", VA = "0x233AA1C")]
	internal static void opv(Action<ek.StatusTypes, string> a)
	{
	}

	[Token(Token = "0x6001CC9")]
	[Address(RVA = "0x233AA7C", Offset = "0x2336A7C", VA = "0x233AA7C")]
	private static void ezh()
	{
	}

	[Token(Token = "0x6001CCA")]
	[Address(RVA = "0x233B7DC", Offset = "0x23377DC", VA = "0x233B7DC")]
	private static void don(object a, bool b)
	{
	}

	[Token(Token = "0x6001CCB")]
	[Address(RVA = "0x231C840", Offset = "0x2318840", VA = "0x231C840")]
	private static bool cdm(UploadWork a)
	{
		return default;
	}

	[Token(Token = "0x6001CCC")]
	[Address(RVA = "0x231A75C", Offset = "0x231675C", VA = "0x231A75C")]
	private static void cdl()
	{
	}

	[Token(Token = "0x6001CCD")]
	[Address(RVA = "0x23211E0", Offset = "0x231D1E0", VA = "0x23211E0")]
	private static void cdk(UploadWork a)
	{
	}

	[Token(Token = "0x6001CCE")]
	[Address(RVA = "0x233BD00", Offset = "0x2337D00", VA = "0x233BD00")]
	internal static void nua(LeaderboardRequest a, Action<ek.StatusTypes, LeaderboardResponse> b)
	{
	}

	[Token(Token = "0x6001CD0")]
	[Address(RVA = "0x233C6C4", Offset = "0x23386C4", VA = "0x233C6C4")]
	private static void gye(object a, EventArgs b)
	{
	}

	[Token(Token = "0x6001CD1")]
	[Address(RVA = "0x233C83C", Offset = "0x233883C", VA = "0x233C83C")]
	private static void osa(string a, Exception b, int c = -1, string d = "uploadsave")
	{
	}

	[Token(Token = "0x6001CD2")]
	[Address(RVA = "0x233CD68", Offset = "0x2338D68", VA = "0x233CD68")]
	private static void otw(string a, Exception b, int c = -1, string d = "uploadsave")
	{
	}

	[Token(Token = "0x6001CD3")]
	[Address(RVA = "0x23296C8", Offset = "0x23256C8", VA = "0x23296C8")]
	private static void cee(UploadWork a)
	{
	}

	[Token(Token = "0x6001CD4")]
	[Address(RVA = "0x233D294", Offset = "0x2339294", VA = "0x233D294")]
	private static bool bly(RecoveryResponse a)
	{
		return default;
	}

	[Token(Token = "0x6001CD5")]
	[Address(RVA = "0x233D314", Offset = "0x2339314", VA = "0x233D314")]
	internal static void cjt(Action<ek.StatusTypes, GameStateResponse> a)
	{
	}

	[Token(Token = "0x6001CD6")]
	[Address(RVA = "0x233D684", Offset = "0x2339684", VA = "0x233D684")]
	private static void kbn(bool a)
	{
	}

	[Token(Token = "0x6001CD7")]
	[Address(RVA = "0x233D8C8", Offset = "0x23398C8", VA = "0x233D8C8")]
	private static bool eif(LeaderboardResponse a)
	{
		return default;
	}

	[Token(Token = "0x6001CD8")]
	[Address(RVA = "0x233D944", Offset = "0x2339944", VA = "0x233D944")]
	private static bool dms(LeaderboardAction a)
	{
		return default;
	}

	[Token(Token = "0x6001CD9")]
	[Address(RVA = "0x233DA4C", Offset = "0x2339A4C", VA = "0x233DA4C")]
	private static void zb()
	{
	}

	[Token(Token = "0x6001CDA")]
	[Address(RVA = "0x233E790", Offset = "0x233A790", VA = "0x233E790")]
	internal static void kqh()
	{
	}

	[Token(Token = "0x6001CDB")]
	[Address(RVA = "0x233EAD8", Offset = "0x233AAD8", VA = "0x233EAD8")]
	private static void ccy(LeaderboardAction a, ek.StatusTypes b)
	{
	}

	[Token(Token = "0x6001CDC")]
	[Address(RVA = "0x2330714", Offset = "0x232C714", VA = "0x2330714")]
	private static void cfa(GameStateResponse a)
	{
	}

	[Token(Token = "0x6001CDD")]
	[Address(RVA = "0x233F660", Offset = "0x233B660", VA = "0x233F660")]
	private static bool dzn(ServerEvent a)
	{
		return default;
	}

	[Token(Token = "0x6001CDE")]
	[Address(RVA = "0x233F738", Offset = "0x233B738", VA = "0x233F738")]
	internal static void hcp(Action<ek.StatusTypes, GameStateResponse> a)
	{
	}

	[Token(Token = "0x6001CDF")]
	[Address(RVA = "0x233FA58", Offset = "0x233BA58", VA = "0x233FA58")]
	private static void dbi(object a, EventArgs b)
	{
	}

	[Token(Token = "0x6001CE0")]
	[Address(RVA = "0x233FBCC", Offset = "0x233BBCC", VA = "0x233FBCC")]
	private static void cev(object a, float b)
	{
	}

	[Token(Token = "0x6001CE2")]
	[Address(RVA = "0x233FECC", Offset = "0x233BECC", VA = "0x233FECC")]
	internal static void cde(string a)
	{
	}

	[Token(Token = "0x6001CE3")]
	[Address(RVA = "0x23400F8", Offset = "0x233C0F8", VA = "0x23400F8")]
	internal static string jgf()
	{
		return null;
	}

	[Token(Token = "0x6001CE4")]
	[Address(RVA = "0x2340F08", Offset = "0x233CF08", VA = "0x2340F08")]
	internal static void rg()
	{
	}

	[Token(Token = "0x6001CE5")]
	[Address(RVA = "0x2341250", Offset = "0x233D250", VA = "0x2341250")]
	private static void ono(object a, EventArgs b)
	{
	}

	[Token(Token = "0x6001CE6")]
	[Address(RVA = "0x234139C", Offset = "0x233D39C", VA = "0x234139C")]
	private static void nwq()
	{
	}

	[Token(Token = "0x6001CE8")]
	[Address(RVA = "0x231E4B0", Offset = "0x231A4B0", VA = "0x231E4B0")]
	private static void cdx(bool a)
	{
	}

	[Token(Token = "0x6001CE9")]
	[Address(RVA = "0x2341634", Offset = "0x233D634", VA = "0x2341634")]
	private static void jlw(GameStateResponse a, int b, List<ServerEvent> c)
	{
	}

	[Token(Token = "0x6001CEA")]
	[Address(RVA = "0x2341BF8", Offset = "0x233DBF8", VA = "0x2341BF8")]
	private static void ncr(object a, float b)
	{
	}

	[Token(Token = "0x6001CEB")]
	[Address(RVA = "0x2341E00", Offset = "0x233DE00", VA = "0x2341E00")]
	private static void nbf(UploadWork a, GameStateResponse b, string c)
	{
	}

	[Token(Token = "0x6001CED")]
	[Address(RVA = "0x234203C", Offset = "0x233E03C", VA = "0x234203C")]
	private static GameState ffn(int a)
	{
		return default;
	}

	[Token(Token = "0x6001CEE")]
	[Address(RVA = "0x2343230", Offset = "0x233F230", VA = "0x2343230")]
	private static void gtu()
	{
	}

	[Token(Token = "0x6001CEF")]
	[Address(RVA = "0x231CAB8", Offset = "0x2318AB8", VA = "0x231CAB8")]
	internal static string cda()
	{
		return null;
	}

	[Token(Token = "0x6001CF0")]
	[Address(RVA = "0x2343F8C", Offset = "0x233FF8C", VA = "0x2343F8C")]
	private static bool msh(UploadWork a)
	{
		return default;
	}

	[Token(Token = "0x6001CF1")]
	[Address(RVA = "0x2344204", Offset = "0x2340204", VA = "0x2344204")]
	internal static void coh(RecoveryRequest a, Action<ek.StatusTypes, RecoveryResponse> b)
	{
	}

	[Token(Token = "0x6001CF2")]
	[Address(RVA = "0x23442E4", Offset = "0x23402E4", VA = "0x23442E4")]
	private static void gtf(bool a)
	{
	}
}
