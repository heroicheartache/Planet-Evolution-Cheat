using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000016")]
public class MB_DynamicAddDeleteExample : MonoBehaviour
{
	[Token(Token = "0x2000017")]
	[CompilerGenerated]
	private sealed class _003ClargeNumber_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000063")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000064")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000065")]
		[FieldOffset(Offset = "0x20")]
		public MB_DynamicAddDeleteExample _003C_003E4__this;

		[Token(Token = "0x17000001")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000040")]
			[Address(RVA = "0x21AECB0", Offset = "0x21AACB0", VA = "0x21AECB0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000002")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000042")]
			[Address(RVA = "0x21AECF8", Offset = "0x21AACF8", VA = "0x21AECF8", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600003D")]
		[Address(RVA = "0x21AE9DC", Offset = "0x21AA9DC", VA = "0x21AE9DC")]
		[DebuggerHidden]
		public _003ClargeNumber_003Ed__6(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600003E")]
		[Address(RVA = "0x21AEB64", Offset = "0x21AAB64", VA = "0x21AEB64", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600003F")]
		[Address(RVA = "0x21AEB6C", Offset = "0x21AAB6C", VA = "0x21AEB6C", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000041")]
		[Address(RVA = "0x21AECBC", Offset = "0x21AACBC", VA = "0x21AECBC", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x400005F")]
	[FieldOffset(Offset = "0x20")]
	public GameObject prefab;

	[Token(Token = "0x4000060")]
	[FieldOffset(Offset = "0x28")]
	private List<GameObject> objsInCombined;

	[Token(Token = "0x4000061")]
	[FieldOffset(Offset = "0x30")]
	private MB3_MultiMeshBaker mbd;

	[Token(Token = "0x4000062")]
	[FieldOffset(Offset = "0x38")]
	private GameObject[] objs;

	[Token(Token = "0x6000038")]
	[Address(RVA = "0x21AE4D4", Offset = "0x21AA4D4", VA = "0x21AE4D4")]
	private float GaussianValue()
	{
		return default;
	}

	[Token(Token = "0x6000039")]
	[Address(RVA = "0x21AE570", Offset = "0x21AA570", VA = "0x21AE570")]
	private void Start()
	{
	}

	[Token(Token = "0x600003A")]
	[Address(RVA = "0x21AE974", Offset = "0x21AA974", VA = "0x21AE974")]
	[IteratorStateMachine(typeof(_003ClargeNumber_003Ed__6))]
	private IEnumerator largeNumber()
	{
		return null;
	}

	[Token(Token = "0x600003B")]
	[Address(RVA = "0x21AEA0C", Offset = "0x21AAA0C", VA = "0x21AEA0C")]
	private void OnGUI()
	{
	}

	[Token(Token = "0x600003C")]
	[Address(RVA = "0x21AEAE0", Offset = "0x21AAAE0", VA = "0x21AEAE0")]
	public MB_DynamicAddDeleteExample()
	{
	}
}
