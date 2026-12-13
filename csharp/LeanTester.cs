using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000055")]
public class LeanTester : MonoBehaviour
{
	[Token(Token = "0x2000056")]
	[CompilerGenerated]
	private sealed class _003CtimeoutCheck_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40001B9")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40001BA")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40001BB")]
		[FieldOffset(Offset = "0x20")]
		public LeanTester _003C_003E4__this;

		[Token(Token = "0x40001BC")]
		[FieldOffset(Offset = "0x28")]
		private float _003CpauseEndTime_003E5__2;

		[Token(Token = "0x17000021")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60002D9")]
			[Address(RVA = "0x22D45FC", Offset = "0x22D05FC", VA = "0x22D45FC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000022")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60002DB")]
			[Address(RVA = "0x22D4644", Offset = "0x22D0644", VA = "0x22D4644", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60002D6")]
		[Address(RVA = "0x22D40F0", Offset = "0x22D00F0", VA = "0x22D40F0")]
		[DebuggerHidden]
		public _003CtimeoutCheck_003Ed__2(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60002D7")]
		[Address(RVA = "0x22D4134", Offset = "0x22D0134", VA = "0x22D4134", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60002D8")]
		[Address(RVA = "0x22D413C", Offset = "0x22D013C", VA = "0x22D413C", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60002DA")]
		[Address(RVA = "0x22D4608", Offset = "0x22D0608", VA = "0x22D4608", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x40001B8")]
	[FieldOffset(Offset = "0x20")]
	public float timeout;

	[Token(Token = "0x60002D3")]
	[Address(RVA = "0x22D4060", Offset = "0x22D0060", VA = "0x22D4060")]
	public void Start()
	{
	}

	[Token(Token = "0x60002D4")]
	[Address(RVA = "0x22D4088", Offset = "0x22D0088", VA = "0x22D4088")]
	[IteratorStateMachine(typeof(_003CtimeoutCheck_003Ed__2))]
	private IEnumerator timeoutCheck()
	{
		return null;
	}

	[Token(Token = "0x60002D5")]
	[Address(RVA = "0x22D4120", Offset = "0x22D0120", VA = "0x22D4120")]
	public LeanTester()
	{
	}
}
