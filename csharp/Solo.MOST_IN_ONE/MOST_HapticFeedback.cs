using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace Solo.MOST_IN_ONE;

[Token(Token = "0x2000130")]
public static class MOST_HapticFeedback
{
	[Serializable]
	[Token(Token = "0x2000131")]
	[Tooltip("Each element = one pulse")]
	public struct CustomHapticPattern
	{
		[Token(Token = "0x4000757")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public IOS_Haptic[] IOS_HapticPattern;

		[Token(Token = "0x4000758")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public Android_Haptic[] Android_HapticPattern;

		[Token(Token = "0x60008D5")]
		[Address(RVA = "0x24863DC", Offset = "0x24823DC", VA = "0x24863DC")]
		public CustomHapticPattern(IOS_Haptic[] iosHaptic, Android_Haptic[] androidHaptic)
		{
		}

		[Token(Token = "0x60008D6")]
		[Address(RVA = "0x24863E8", Offset = "0x24823E8", VA = "0x24863E8")]
		public readonly float GetDuration()
		{
			return default;
		}

		[Token(Token = "0x60008D7")]
		[Address(RVA = "0x2486478", Offset = "0x2482478", VA = "0x2486478")]
		public readonly float IOSDuration()
		{
			return default;
		}

		[Token(Token = "0x60008D8")]
		[Address(RVA = "0x24863F0", Offset = "0x24823F0", VA = "0x24863F0")]
		public readonly float AndroidDuration()
		{
			return default;
		}
	}

	[Serializable]
	[Token(Token = "0x2000132")]
	public struct IOS_Haptic
	{
		[Token(Token = "0x4000759")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public float Delay;

		[Token(Token = "0x400075A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
		public HapticTypes PulseType;

		[Token(Token = "0x60008D9")]
		[Address(RVA = "0x24864F4", Offset = "0x24824F4", VA = "0x24864F4")]
		public IOS_Haptic(HapticTypes type, float delay)
		{
		}
	}

	[Serializable]
	[Token(Token = "0x2000133")]
	public struct Android_Haptic
	{
		[Token(Token = "0x400075B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public long Delay;

		[Token(Token = "0x400075C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public long PulseTime;

		[Token(Token = "0x400075D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public int PulseStrength;

		[Token(Token = "0x60008DA")]
		[Address(RVA = "0x2486504", Offset = "0x2482504", VA = "0x2486504")]
		public Android_Haptic(long delay, long pattern, int amplitudes)
		{
		}
	}

	[Token(Token = "0x2000134")]
	public enum HapticTypes
	{
		[Token(Token = "0x400075F")]
		Selection,
		[Token(Token = "0x4000760")]
		Success,
		[Token(Token = "0x4000761")]
		Warning,
		[Token(Token = "0x4000762")]
		Failure,
		[Token(Token = "0x4000763")]
		LightImpact,
		[Token(Token = "0x4000764")]
		MediumImpact,
		[Token(Token = "0x4000765")]
		HeavyImpact,
		[Token(Token = "0x4000766")]
		RigidImpact,
		[Token(Token = "0x4000767")]
		SoftImpact
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x2000135")]
	[CompilerGenerated]
	private struct _003CRunAndroidAsync_003Ed__21 : IAsyncStateMachine
	{
		[Token(Token = "0x4000768")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000769")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x400076A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public CustomHapticPattern pattern;

		[Token(Token = "0x400076B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public CancellationToken token;

		[Token(Token = "0x400076C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60008DB")]
		[Address(RVA = "0x2486514", Offset = "0x2482514", VA = "0x2486514", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x60008DC")]
		[Address(RVA = "0x2486A90", Offset = "0x2482A90", VA = "0x2486A90", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x2000136")]
	[CompilerGenerated]
	private struct _003CRunIOSAsync_003Ed__20 : IAsyncStateMachine
	{
		[Token(Token = "0x400076D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400076E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x400076F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public CustomHapticPattern pattern;

		[Token(Token = "0x4000770")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public CancellationToken token;

		[Token(Token = "0x4000771")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		private IOS_Haptic[] _003C_003E7__wrap1;

		[Token(Token = "0x4000772")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		private int _003C_003E7__wrap2;

		[Token(Token = "0x4000773")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60008DD")]
		[Address(RVA = "0x2486B00", Offset = "0x2482B00", VA = "0x2486B00", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x60008DE")]
		[Address(RVA = "0x2486DA0", Offset = "0x2482DA0", VA = "0x2486DA0", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[Token(Token = "0x400074E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static bool _initialized;

	[Token(Token = "0x400074F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static AndroidJavaObject _androidVibrator;

	[Token(Token = "0x4000750")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private static AndroidJavaClass _vibrationEffectClass;

	[Token(Token = "0x4000751")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private static int _androidApiLevel;

	[Token(Token = "0x4000752")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
	private static float _lastHapticTime;

	[Token(Token = "0x4000753")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private static float _hapticCooldown;

	[Token(Token = "0x4000754")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private static Task _activePattern;

	[Token(Token = "0x4000755")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private static CancellationTokenSource _cts;

	[Token(Token = "0x4000756")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private static readonly object _lock;

	[Token(Token = "0x17000079")]
	public static bool IsPlaying
	{
		[Token(Token = "0x60008C8")]
		[Address(RVA = "0x248552C", Offset = "0x248152C", VA = "0x248552C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700007A")]
	public static bool HapticsEnabled
	{
		[Token(Token = "0x60008D2")]
		[Address(RVA = "0x2485804", Offset = "0x2481804", VA = "0x2485804")]
		get
		{
			return default;
		}
		[Token(Token = "0x60008D3")]
		[Address(RVA = "0x24862DC", Offset = "0x24822DC", VA = "0x24862DC")]
		set
		{
		}
	}

	[Token(Token = "0x60008C5")]
	[Address(RVA = "0x248491C", Offset = "0x248091C", VA = "0x248491C")]
	private static void IOSDefaultHapticsToAndroidPatterns(HapticTypes type, out long[] pattern, out int[] amplitudes)
	{
	}

	[Token(Token = "0x60008C6")]
	[Address(RVA = "0x2484CF4", Offset = "0x2480CF4", VA = "0x2484CF4")]
	[RuntimeInitializeOnLoadMethod]
	private static void Initialize()
	{
	}

	[Token(Token = "0x60008C7")]
	[Address(RVA = "0x2485394", Offset = "0x2481394", VA = "0x2485394")]
	public static void GenerateWithCooldown(HapticTypes type, float cooldown = -1f)
	{
	}

	[Token(Token = "0x60008C9")]
	[Address(RVA = "0x24855C4", Offset = "0x24815C4", VA = "0x24855C4")]
	public static void GeneratePattern(CustomHapticPattern pattern)
	{
	}

	[Token(Token = "0x60008CA")]
	[Address(RVA = "0x248589C", Offset = "0x248189C", VA = "0x248589C")]
	private static Task RunPatternAsync(CustomHapticPattern pattern, CancellationToken token)
	{
		return null;
	}

	[Token(Token = "0x60008CB")]
	[Address(RVA = "0x24859E8", Offset = "0x24819E8", VA = "0x24859E8")]
	[AsyncStateMachine(typeof(_003CRunIOSAsync_003Ed__20))]
	private static Task RunIOSAsync(CustomHapticPattern pattern, CancellationToken token)
	{
		return null;
	}

	[Token(Token = "0x60008CC")]
	[Address(RVA = "0x2485910", Offset = "0x2481910", VA = "0x2485910")]
	[AsyncStateMachine(typeof(_003CRunAndroidAsync_003Ed__21))]
	private static Task RunAndroidAsync(CustomHapticPattern pattern, CancellationToken token)
	{
		return null;
	}

	[Token(Token = "0x60008CD")]
	[Address(RVA = "0x2485AC4", Offset = "0x2481AC4", VA = "0x2485AC4")]
	public static void Stop()
	{
	}

	[Token(Token = "0x60008CE")]
	[Address(RVA = "0x248546C", Offset = "0x248146C", VA = "0x248546C")]
	public static void Generate(HapticTypes type)
	{
	}

	[Token(Token = "0x60008CF")]
	[Address(RVA = "0x2484D5C", Offset = "0x2480D5C", VA = "0x2484D5C")]
	private static void InitializeAndroid()
	{
	}

	[Token(Token = "0x60008D0")]
	[Address(RVA = "0x2485BF0", Offset = "0x2481BF0", VA = "0x2485BF0")]
	private static void GenerateAndroid(long[] pattern, int[] amplitudes)
	{
	}

	[Token(Token = "0x60008D1")]
	[Address(RVA = "0x2486188", Offset = "0x2482188", VA = "0x2486188")]
	public static bool IsSupported()
	{
		return default;
	}
}
