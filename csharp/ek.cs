using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CodeStage.AntiCheat.ObscuredTypes;
using Il2CppDummyDll;
using UnityEngine.Networking;

[Token(Token = "0x2000346")]
public class ek
{
	[Token(Token = "0x2000347")]
	public enum RequestTypes
	{
		[Token(Token = "0x400147E")]
		UPLOAD_GAMESTATE,
		[Token(Token = "0x400147F")]
		CHANGE_PLAYERNAME,
		[Token(Token = "0x4001480")]
		GET_LEADERBOARD,
		[Token(Token = "0x4001481")]
		RECOVER
	}

	[Token(Token = "0x2000348")]
	public enum StatusTypes
	{
		[Token(Token = "0x4001483")]
		SUCCESSFUL,
		[Token(Token = "0x4001484")]
		CONNECTION_ERROR,
		[Token(Token = "0x4001485")]
		SERVER_ERROR,
		[Token(Token = "0x4001486")]
		WRONG_UPLOAD_RUNNER,
		[Token(Token = "0x4001487")]
		PAYLOAD_TOO_LARGE
	}

	[Token(Token = "0x2000349")]
	internal sealed class RequestHandle
	{
		[Token(Token = "0x4001488")]
		[FieldOffset(Offset = "0x10")]
		internal bool IsDone;

		[Token(Token = "0x400148B")]
		[FieldOffset(Offset = "0x18")]
		internal UnityWebRequest ActiveRequest;

		[Token(Token = "0x17000228")]
		internal bool IsCancellationRequested
		{
			[Token(Token = "0x6001C0C")]
			[Address(RVA = "0x2345D10", Offset = "0x2341D10", VA = "0x2345D10")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x6001C0D")]
			[Address(RVA = "0x2345D1C", Offset = "0x2341D1C", VA = "0x2345D1C")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x17000229")]
		internal bool SuppressCallback
		{
			[Token(Token = "0x6001C0E")]
			[Address(RVA = "0x2345D28", Offset = "0x2341D28", VA = "0x2345D28")]
			[CompilerGenerated]
			get
			{
				return default;
			}
			[Token(Token = "0x6001C0F")]
			[Address(RVA = "0x2345D34", Offset = "0x2341D34", VA = "0x2345D34")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x6001C10")]
		[Address(RVA = "0x234580C", Offset = "0x234180C", VA = "0x234580C")]
		internal void Abort()
		{
		}

		[Token(Token = "0x6001C11")]
		[Address(RVA = "0x2345E34", Offset = "0x2341E34", VA = "0x2345E34")]
		internal void Forget()
		{
		}

		[Token(Token = "0x6001C12")]
		[Address(RVA = "0x2344EF8", Offset = "0x2340EF8", VA = "0x2344EF8")]
		public RequestHandle()
		{
		}
	}

	[Token(Token = "0x200034A")]
	[CompilerGenerated]
	private sealed class _003CPostRequest_003Ed__11 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400148C")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400148D")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400148E")]
		[FieldOffset(Offset = "0x20")]
		public string json;

		[Token(Token = "0x400148F")]
		[FieldOffset(Offset = "0x28")]
		public RequestTypes requestType;

		[Token(Token = "0x4001490")]
		[FieldOffset(Offset = "0x30")]
		public RequestHandle handle;

		[Token(Token = "0x4001491")]
		[FieldOffset(Offset = "0x38")]
		public Action<StatusTypes, string> callback;

		[Token(Token = "0x4001492")]
		[FieldOffset(Offset = "0x40")]
		public bool tryOnlyOnce;

		[Token(Token = "0x4001493")]
		[FieldOffset(Offset = "0x44")]
		private int _003Cscene_003E5__2;

		[Token(Token = "0x4001494")]
		[FieldOffset(Offset = "0x48")]
		private byte[] _003Cbody_003E5__3;

		[Token(Token = "0x4001495")]
		[FieldOffset(Offset = "0x50")]
		private int _003CmaxRetries_003E5__4;

		[Token(Token = "0x4001496")]
		[FieldOffset(Offset = "0x54")]
		private int _003Cattempt_003E5__5;

		[Token(Token = "0x4001497")]
		[FieldOffset(Offset = "0x58")]
		private string _003Cresponse_003E5__6;

		[Token(Token = "0x4001498")]
		[FieldOffset(Offset = "0x60")]
		private string _003CnetTestResponseKind_003E5__7;

		[Token(Token = "0x4001499")]
		[FieldOffset(Offset = "0x68")]
		private double _003CnetTestAttemptStarted_003E5__8;

		[Token(Token = "0x400149A")]
		[FieldOffset(Offset = "0x70")]
		private double _003CretryTime_003E5__9;

		[Token(Token = "0x400149B")]
		[FieldOffset(Offset = "0x78")]
		private UnityWebRequest _003Crequest_003E5__10;

		[Token(Token = "0x1700022A")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6001C18")]
			[Address(RVA = "0x2348F98", Offset = "0x2344F98", VA = "0x2348F98", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700022B")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6001C1A")]
			[Address(RVA = "0x2348FE0", Offset = "0x2344FE0", VA = "0x2348FE0", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6001C13")]
		[Address(RVA = "0x23445E4", Offset = "0x23405E4", VA = "0x23445E4")]
		[DebuggerHidden]
		public _003CPostRequest_003Ed__11(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6001C14")]
		[Address(RVA = "0x2346040", Offset = "0x2342040", VA = "0x2346040", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6001C15")]
		[Address(RVA = "0x23460F8", Offset = "0x23420F8", VA = "0x23460F8", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6001C16")]
		[Address(RVA = "0x2348C14", Offset = "0x2344C14", VA = "0x2348C14")]
		private void _003C_003Em__Finally1()
		{
		}

		[Token(Token = "0x6001C17")]
		[Address(RVA = "0x2348B58", Offset = "0x2344B58", VA = "0x2348B58")]
		private void _003C_003Em__Finally2()
		{
		}

		[Token(Token = "0x6001C19")]
		[Address(RVA = "0x2348FA4", Offset = "0x2344FA4", VA = "0x2348FA4", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4001478")]
	private const int dpd = 5;

	[Token(Token = "0x4001479")]
	private const int dpe = 2;

	[Token(Token = "0x400147A")]
	private const int dpf = 1;

	[Token(Token = "0x400147B")]
	[FieldOffset(Offset = "0x0")]
	private static readonly ObscuredString dpg;

	[Token(Token = "0x400147C")]
	[FieldOffset(Offset = "0x8")]
	private static readonly string[] dph;

	[Token(Token = "0x6001C02")]
	[Address(RVA = "0x2344544", Offset = "0x2340544", VA = "0x2344544")]
	internal static void cbx()
	{
	}

	[Token(Token = "0x6001C03")]
	[Address(RVA = "0x234454C", Offset = "0x234054C", VA = "0x234454C")]
	[IteratorStateMachine(typeof(_003CPostRequest_003Ed__11))]
	private static IEnumerator cca(RequestTypes a, string b, Action<StatusTypes, string> c, RequestHandle d, bool e)
	{
		return null;
	}

	[Token(Token = "0x6001C04")]
	[Address(RVA = "0x2344614", Offset = "0x2340614", VA = "0x2344614")]
	internal static void cby(RequestTypes a, string b, Action<StatusTypes, string> c, bool d = false)
	{
	}

	[Token(Token = "0x6001C05")]
	[Address(RVA = "0x2344E68", Offset = "0x2340E68", VA = "0x2344E68")]
	internal static void mmd(RequestTypes a, string b, Action<StatusTypes, string> c, bool d = false)
	{
	}

	[Token(Token = "0x6001C06")]
	[Address(RVA = "0x2344EEC", Offset = "0x2340EEC", VA = "0x2344EEC")]
	public ek()
	{
	}

	[Token(Token = "0x6001C07")]
	[Address(RVA = "0x2344698", Offset = "0x2340698", VA = "0x2344698")]
	internal static RequestHandle cbz(RequestTypes a, string b, Action<StatusTypes, string> c, bool d = false)
	{
		return null;
	}

	[Token(Token = "0x6001C08")]
	[Address(RVA = "0x2345A68", Offset = "0x2341A68", VA = "0x2345A68")]
	internal static void ore(RequestTypes a, string b, Action<StatusTypes, string> c, bool d = false)
	{
	}

	[Token(Token = "0x6001C09")]
	[Address(RVA = "0x2345AEC", Offset = "0x2341AEC", VA = "0x2345AEC")]
	internal static void jiw(RequestTypes a, string b, Action<StatusTypes, string> c, bool d = false)
	{
	}

	[Token(Token = "0x6001C0B")]
	[Address(RVA = "0x2345C8C", Offset = "0x2341C8C", VA = "0x2345C8C")]
	internal static void jvl(RequestTypes a, string b, Action<StatusTypes, string> c, bool d = false)
	{
	}
}
