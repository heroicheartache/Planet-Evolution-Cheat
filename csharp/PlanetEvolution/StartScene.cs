using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace PlanetEvolution;

[Token(Token = "0x2000311")]
public class StartScene : MonoBehaviour
{
	[Token(Token = "0x2000312")]
	[CompilerGenerated]
	private sealed class _003CLoadSceneAsync_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400132D")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400132E")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400132F")]
		[FieldOffset(Offset = "0x20")]
		public StartScene _003C_003E4__this;

		[Token(Token = "0x4001330")]
		[FieldOffset(Offset = "0x28")]
		private AsyncOperation _003CasyncLoad_003E5__2;

		[Token(Token = "0x17000208")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6001A7B")]
			[Address(RVA = "0x22F4800", Offset = "0x22F0800", VA = "0x22F4800", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000209")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6001A7D")]
			[Address(RVA = "0x22F4848", Offset = "0x22F0848", VA = "0x22F4848", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6001A78")]
		[Address(RVA = "0x22F4674", Offset = "0x22F0674", VA = "0x22F4674")]
		[DebuggerHidden]
		public _003CLoadSceneAsync_003Ed__8(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6001A79")]
		[Address(RVA = "0x22F46B0", Offset = "0x22F06B0", VA = "0x22F46B0", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6001A7A")]
		[Address(RVA = "0x22F46B8", Offset = "0x22F06B8", VA = "0x22F46B8", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6001A7C")]
		[Address(RVA = "0x22F480C", Offset = "0x22F080C", VA = "0x22F480C", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4001327")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Image SplashImage;

	[Token(Token = "0x4001328")]
	[FieldOffset(Offset = "0x28")]
	private float dkg;

	[Token(Token = "0x4001329")]
	[FieldOffset(Offset = "0x2C")]
	private bool dkh;

	[Token(Token = "0x400132A")]
	[FieldOffset(Offset = "0x2D")]
	private bool dki;

	[Token(Token = "0x400132B")]
	[FieldOffset(Offset = "0x30")]
	private float dkj;

	[Token(Token = "0x400132C")]
	[FieldOffset(Offset = "0x34")]
	private float dkk;

	[Token(Token = "0x6001A74")]
	[Address(RVA = "0x22F41C8", Offset = "0x22F01C8", VA = "0x22F41C8")]
	private void Start()
	{
	}

	[Token(Token = "0x6001A75")]
	[Address(RVA = "0x22F433C", Offset = "0x22F033C", VA = "0x22F433C")]
	private void Update()
	{
	}

	[Token(Token = "0x6001A76")]
	[Address(RVA = "0x22F42D4", Offset = "0x22F02D4", VA = "0x22F42D4")]
	[IteratorStateMachine(typeof(_003CLoadSceneAsync_003Ed__8))]
	private IEnumerator bvi()
	{
		return null;
	}

	[Token(Token = "0x6001A77")]
	[Address(RVA = "0x22F46A4", Offset = "0x22F06A4", VA = "0x22F46A4")]
	public StartScene()
	{
	}
}
