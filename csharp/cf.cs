using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using Google.Play.Common;
using Google.Play.Review;
using Il2CppDummyDll;
using Solo.MOST_IN_ONE;
using TMPro;
using Unity.Notifications.Android;
using UnityEngine;
using UnityEngine.EventSystems;

[Token(Token = "0x200027E")]
public class cf
{
	[Token(Token = "0x200027F")]
	public enum DeviceTypes
	{
		[Token(Token = "0x4000F08")]
		Tablet,
		[Token(Token = "0x4000F09")]
		Phone
	}

	[Token(Token = "0x2000283")]
	[CompilerGenerated]
	private sealed class _003CCallActionFrameDelayed_003Ed__30 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000F11")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000F12")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000F13")]
		[FieldOffset(Offset = "0x20")]
		public int frames;

		[Token(Token = "0x4000F14")]
		[FieldOffset(Offset = "0x28")]
		public Action action;

		[Token(Token = "0x4000F15")]
		[FieldOffset(Offset = "0x30")]
		private WaitForEndOfFrame _003Cwfeof_003E5__2;

		[Token(Token = "0x4000F16")]
		[FieldOffset(Offset = "0x38")]
		private int _003Ci_003E5__3;

		[Token(Token = "0x170001DE")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6001545")]
			[Address(RVA = "0x225979C", Offset = "0x225579C", VA = "0x225979C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170001DF")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6001547")]
			[Address(RVA = "0x22597E4", Offset = "0x22557E4", VA = "0x22597E4", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6001542")]
		[Address(RVA = "0x2258E7C", Offset = "0x2254E7C", VA = "0x2258E7C")]
		[DebuggerHidden]
		public _003CCallActionFrameDelayed_003Ed__30(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6001543")]
		[Address(RVA = "0x22596C0", Offset = "0x22556C0", VA = "0x22596C0", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6001544")]
		[Address(RVA = "0x22596C8", Offset = "0x22556C8", VA = "0x22596C8", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6001546")]
		[Address(RVA = "0x22597A8", Offset = "0x22557A8", VA = "0x22597A8", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000284")]
	[CompilerGenerated]
	private sealed class _003CRequestMobileNotificationsAuthorization_003Ed__28 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000F17")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000F18")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000F19")]
		[FieldOffset(Offset = "0x20")]
		public Action onFinished;

		[Token(Token = "0x4000F1A")]
		[FieldOffset(Offset = "0x28")]
		private PermissionRequest _003Crequest_003E5__2;

		[Token(Token = "0x170001E0")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600154B")]
			[Address(RVA = "0x22598C0", Offset = "0x22558C0", VA = "0x22598C0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170001E1")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600154D")]
			[Address(RVA = "0x2259908", Offset = "0x2255908", VA = "0x2259908", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6001548")]
		[Address(RVA = "0x2258970", Offset = "0x2254970", VA = "0x2258970")]
		[DebuggerHidden]
		public _003CRequestMobileNotificationsAuthorization_003Ed__28(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6001549")]
		[Address(RVA = "0x22597F0", Offset = "0x22557F0", VA = "0x22597F0", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600154A")]
		[Address(RVA = "0x22597F8", Offset = "0x22557F8", VA = "0x22597F8", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600154C")]
		[Address(RVA = "0x22598CC", Offset = "0x22558CC", VA = "0x22598CC", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000285")]
	[CompilerGenerated]
	private sealed class _003CShowNativeRatePopup_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000F1B")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000F1C")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000F1D")]
		[FieldOffset(Offset = "0x20")]
		private ReviewManager _003CreviewManager_003E5__2;

		[Token(Token = "0x4000F1E")]
		[FieldOffset(Offset = "0x28")]
		private PlayAsyncOperation<PlayReviewInfo, ReviewErrorCode> _003CplayReviewInfoAsyncOperation_003E5__3;

		[Token(Token = "0x4000F1F")]
		[FieldOffset(Offset = "0x30")]
		private PlayAsyncOperation<VoidResult, ReviewErrorCode> _003CshowReviewPopupAsyncOperation_003E5__4;

		[Token(Token = "0x170001E2")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6001551")]
			[Address(RVA = "0x2259AD0", Offset = "0x2255AD0", VA = "0x2259AD0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170001E3")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6001553")]
			[Address(RVA = "0x2259B18", Offset = "0x2255B18", VA = "0x2259B18", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600154E")]
		[Address(RVA = "0x2255504", Offset = "0x2251504", VA = "0x2255504")]
		[DebuggerHidden]
		public _003CShowNativeRatePopup_003Ed__27(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600154F")]
		[Address(RVA = "0x2259914", Offset = "0x2255914", VA = "0x2259914", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6001550")]
		[Address(RVA = "0x225991C", Offset = "0x225591C", VA = "0x225991C", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6001552")]
		[Address(RVA = "0x2259ADC", Offset = "0x2255ADC", VA = "0x2259ADC", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000EFA")]
	[FieldOffset(Offset = "0x0")]
	internal static readonly DateTime csi;

	[Token(Token = "0x4000EFB")]
	[FieldOffset(Offset = "0x8")]
	internal static readonly DeviceTypes csj;

	[Token(Token = "0x4000EFC")]
	[FieldOffset(Offset = "0x10")]
	internal static CultureInfo csk;

	[Token(Token = "0x4000EFD")]
	[FieldOffset(Offset = "0x18")]
	internal static readonly StringBuilder csl;

	[Token(Token = "0x4000EFE")]
	[FieldOffset(Offset = "0x20")]
	private static readonly StringBuilder csm;

	[Token(Token = "0x4000EFF")]
	[FieldOffset(Offset = "0x28")]
	private static readonly StringBuilder csn;

	[Token(Token = "0x4000F00")]
	private const string cso = "0";

	[Token(Token = "0x4000F01")]
	[FieldOffset(Offset = "0x30")]
	private static readonly string[] csp;

	[Token(Token = "0x4000F02")]
	[FieldOffset(Offset = "0x38")]
	private static readonly string[] csq;

	[Token(Token = "0x4000F03")]
	[FieldOffset(Offset = "0x40")]
	private static readonly string[] csr;

	[Token(Token = "0x4000F04")]
	[FieldOffset(Offset = "0x48")]
	private static readonly string[] css;

	[Token(Token = "0x4000F05")]
	internal const string cst = "с";

	[Token(Token = "0x4000F06")]
	[FieldOffset(Offset = "0x50")]
	private static List<RaycastResult> csu;

	[Token(Token = "0x6001506")]
	[Address(RVA = "0x2252404", Offset = "0x224E404", VA = "0x2252404")]
	internal static void hxk(MOST_HapticFeedback.HapticTypes a)
	{
	}

	[Token(Token = "0x6001507")]
	[Address(RVA = "0x22525A8", Offset = "0x224E5A8", VA = "0x22525A8")]
	internal static void zv(double a, bool b, bool c, bool d, bool e, TextMeshProUGUI f)
	{
	}

	[Token(Token = "0x6001508")]
	[Address(RVA = "0x2252FE8", Offset = "0x224EFE8", VA = "0x2252FE8")]
	internal static bool ur()
	{
		return default;
	}

	[Token(Token = "0x6001509")]
	[Address(RVA = "0x2253270", Offset = "0x224F270", VA = "0x2253270")]
	[CompilerGenerated]
	internal static float ban()
	{
		return default;
	}

	[Token(Token = "0x600150A")]
	[Address(RVA = "0x22532E0", Offset = "0x224F2E0", VA = "0x22532E0")]
	internal static string bet(string a)
	{
		return null;
	}

	[Token(Token = "0x600150B")]
	[Address(RVA = "0x22534D4", Offset = "0x224F4D4", VA = "0x22534D4")]
	internal static bool nas(double a, double b, double c = 0.0001)
	{
		return default;
	}

	[Token(Token = "0x600150C")]
	[Address(RVA = "0x2253550", Offset = "0x224F550", VA = "0x2253550")]
	internal static long baf(double a)
	{
		return default;
	}

	[Token(Token = "0x600150D")]
	[Address(RVA = "0x225355C", Offset = "0x224F55C", VA = "0x225355C")]
	internal static void edh(MOST_HapticFeedback.CustomHapticPattern a)
	{
	}

	[Token(Token = "0x600150E")]
	[Address(RVA = "0x2253748", Offset = "0x224F748", VA = "0x2253748")]
	internal static RaycastResult fbk(Vector2 a, out bool b)
	{
		return default;
	}

	[Token(Token = "0x600150F")]
	[Address(RVA = "0x2253A60", Offset = "0x224FA60", VA = "0x2253A60")]
	private static void lgk(int a)
	{
	}

	[Token(Token = "0x6001510")]
	[Address(RVA = "0x2253C00", Offset = "0x224FC00", VA = "0x2253C00")]
	public static void bam(Action<string> a)
	{
	}

	[Token(Token = "0x6001511")]
	[Address(RVA = "0x22540C8", Offset = "0x22500C8", VA = "0x22540C8")]
	internal static string jus(double a, bool b, bool c, bool d)
	{
		return null;
	}

	[Token(Token = "0x6001512")]
	[Address(RVA = "0x2254B54", Offset = "0x2250B54", VA = "0x2254B54")]
	internal static string gzk(double a, bool b, bool c, bool d)
	{
		return null;
	}

	[Token(Token = "0x6001513")]
	[Address(RVA = "0x22554A4", Offset = "0x22514A4", VA = "0x22554A4")]
	[IteratorStateMachine(typeof(_003CShowNativeRatePopup_003Ed__27))]
	internal static IEnumerator bag()
	{
		return null;
	}

	[Token(Token = "0x6001514")]
	[Address(RVA = "0x2255534", Offset = "0x2251534", VA = "0x2255534")]
	private static DeviceTypes baa()
	{
		return default;
	}

	[Token(Token = "0x6001515")]
	[Address(RVA = "0x22556F8", Offset = "0x22516F8", VA = "0x22556F8")]
	internal static bool evk()
	{
		return default;
	}

	[Token(Token = "0x6001516")]
	[Address(RVA = "0x2255980", Offset = "0x2251980", VA = "0x2255980")]
	internal static string hox(double a, bool b, bool c, bool d)
	{
		return null;
	}

	[Token(Token = "0x6001517")]
	[Address(RVA = "0x2256284", Offset = "0x2252284", VA = "0x2256284")]
	internal static double bab(double a, double b, float c)
	{
		return default;
	}

	[Token(Token = "0x6001518")]
	[Address(RVA = "0x22549CC", Offset = "0x22509CC", VA = "0x22549CC")]
	private static void zx(int a)
	{
	}

	[Token(Token = "0x6001519")]
	[Address(RVA = "0x22562B4", Offset = "0x22522B4", VA = "0x22562B4")]
	internal static bool bad(double a, double b, double c = 0.0001)
	{
		return default;
	}

	[Token(Token = "0x600151A")]
	[Address(RVA = "0x2256330", Offset = "0x2252330", VA = "0x2256330")]
	public cf()
	{
	}

	[Token(Token = "0x600151C")]
	[Address(RVA = "0x2256910", Offset = "0x2252910", VA = "0x2256910")]
	internal static bool gbr()
	{
		return default;
	}

	[Token(Token = "0x600151D")]
	[Address(RVA = "0x2256B98", Offset = "0x2252B98", VA = "0x2256B98")]
	internal static void kw()
	{
	}

	[Token(Token = "0x600151E")]
	[Address(RVA = "0x2256D4C", Offset = "0x2252D4C", VA = "0x2256D4C")]
	internal static bool gfc(double a, double b, double c = 0.0001)
	{
		return default;
	}

	[Token(Token = "0x600151F")]
	[Address(RVA = "0x2256DC8", Offset = "0x2252DC8", VA = "0x2256DC8")]
	internal static bool kel(double a, double b, double c = 0.0001)
	{
		return default;
	}

	[Token(Token = "0x6001520")]
	[Address(RVA = "0x2256E44", Offset = "0x2252E44", VA = "0x2256E44")]
	internal static List<RaycastResult> nya(Vector2 a)
	{
		return null;
	}

	[Token(Token = "0x6001521")]
	[Address(RVA = "0x22526D4", Offset = "0x224E6D4", VA = "0x22526D4")]
	internal static string zw(double a, bool b, bool c, bool d)
	{
		return null;
	}

	[Token(Token = "0x6001522")]
	[Address(RVA = "0x2256F88", Offset = "0x2252F88", VA = "0x2256F88")]
	internal static void hvx()
	{
	}

	[Token(Token = "0x6001523")]
	[Address(RVA = "0x225707C", Offset = "0x225307C", VA = "0x225707C")]
	internal static void nid(double a, bool b, bool c, bool d, bool e, TextMeshProUGUI f)
	{
	}

	[Token(Token = "0x6001524")]
	[Address(RVA = "0x22571A8", Offset = "0x22531A8", VA = "0x22571A8")]
	internal static RaycastResult bal(Vector2 a, out bool b)
	{
		return default;
	}

	[Token(Token = "0x6001525")]
	[Address(RVA = "0x225737C", Offset = "0x225337C", VA = "0x225737C")]
	internal static void cas(double a, bool b, bool c, bool d, bool e, TextMeshProUGUI f)
	{
	}

	[Token(Token = "0x6001526")]
	[Address(RVA = "0x22574A8", Offset = "0x22534A8", VA = "0x22574A8")]
	internal static void zz(MOST_HapticFeedback.CustomHapticPattern a)
	{
	}

	[Token(Token = "0x6001527")]
	[Address(RVA = "0x2257694", Offset = "0x2253694", VA = "0x2257694")]
	private static void nuh(object a, EventArgs b)
	{
	}

	[Token(Token = "0x6001528")]
	[Address(RVA = "0x2257754", Offset = "0x2253754", VA = "0x2257754")]
	internal static void zt()
	{
	}

	[Token(Token = "0x6001529")]
	[Address(RVA = "0x2257848", Offset = "0x2253848", VA = "0x2257848")]
	internal static string bae(string a)
	{
		return null;
	}

	[Token(Token = "0x600152A")]
	[Address(RVA = "0x2257A3C", Offset = "0x2253A3C", VA = "0x2257A3C")]
	private static DeviceTypes gha()
	{
		return default;
	}

	[Token(Token = "0x600152B")]
	[Address(RVA = "0x2257C08", Offset = "0x2253C08", VA = "0x2257C08")]
	internal static List<RaycastResult> efk(Vector2 a)
	{
		return null;
	}

	[Token(Token = "0x600152C")]
	[Address(RVA = "0x2257D4C", Offset = "0x2253D4C", VA = "0x2257D4C")]
	internal static bool rv(double a, double b, double c = 0.0001)
	{
		return default;
	}

	[Token(Token = "0x600152D")]
	[Address(RVA = "0x2257DC8", Offset = "0x2253DC8", VA = "0x2257DC8")]
	internal static Vector3 bac(Vector3 a, Vector3 b, float c)
	{
		return default;
	}

	[Token(Token = "0x600152E")]
	[Address(RVA = "0x2257DF4", Offset = "0x2253DF4", VA = "0x2257DF4")]
	public static void npa(Action<string> a)
	{
	}

	[Token(Token = "0x600152F")]
	[Address(RVA = "0x22582B0", Offset = "0x22542B0", VA = "0x22582B0")]
	internal static RaycastResult cec(Vector2 a, out bool b)
	{
		return default;
	}

	[Token(Token = "0x6001530")]
	[Address(RVA = "0x2258484", Offset = "0x2254484", VA = "0x2258484")]
	internal static void ivj(double a, bool b, bool c, bool d, bool e, TextMeshProUGUI f)
	{
	}

	[Token(Token = "0x6001531")]
	[Address(RVA = "0x22585B0", Offset = "0x22545B0", VA = "0x22585B0")]
	internal static void due(double a, bool b, bool c, bool d, bool e, TextMeshProUGUI f)
	{
	}

	[Token(Token = "0x6001532")]
	[Address(RVA = "0x22586DC", Offset = "0x22546DC", VA = "0x22586DC")]
	internal static long ndj(double a)
	{
		return default;
	}

	[Token(Token = "0x6001533")]
	[Address(RVA = "0x22586E8", Offset = "0x22546E8", VA = "0x22586E8")]
	internal static bool nbc()
	{
		return default;
	}

	[Token(Token = "0x6001534")]
	[Address(RVA = "0x225391C", Offset = "0x224F91C", VA = "0x225391C")]
	internal static List<RaycastResult> bak(Vector2 a)
	{
		return null;
	}

	[Token(Token = "0x6001535")]
	[Address(RVA = "0x2250E64", Offset = "0x224CE64", VA = "0x2250E64")]
	[IteratorStateMachine(typeof(_003CRequestMobileNotificationsAuthorization_003Ed__28))]
	internal static IEnumerator bah(Action a)
	{
		return null;
	}

	[Token(Token = "0x6001536")]
	[Address(RVA = "0x22589A0", Offset = "0x22549A0", VA = "0x22589A0")]
	internal static double okh(double a, double b, float c)
	{
		return default;
	}

	[Token(Token = "0x6001537")]
	[Address(RVA = "0x22589D8", Offset = "0x22549D8", VA = "0x22589D8")]
	internal static bool bai()
	{
		return default;
	}

	[Token(Token = "0x6001538")]
	[Address(RVA = "0x2256C8C", Offset = "0x2252C8C", VA = "0x2256C8C")]
	private static void zu(object a, EventArgs b)
	{
	}

	[Token(Token = "0x6001539")]
	[Address(RVA = "0x2258C60", Offset = "0x2254C60", VA = "0x2258C60")]
	internal static void zy(MOST_HapticFeedback.HapticTypes a)
	{
	}

	[Token(Token = "0x600153A")]
	[Address(RVA = "0x2258E04", Offset = "0x2254E04", VA = "0x2258E04")]
	[IteratorStateMachine(typeof(_003CCallActionFrameDelayed_003Ed__30))]
	internal static IEnumerator baj(int a, Action b)
	{
		return null;
	}
}
