using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace ithappy;

[Token(Token = "0x2000142")]
public class BlendShapeAnimator : MonoBehaviour
{
	[Token(Token = "0x2000143")]
	[CompilerGenerated]
	private sealed class _003CAnimateBlendShape_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40007DA")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40007DB")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40007DC")]
		[FieldOffset(Offset = "0x20")]
		public BlendShapeAnimator _003C_003E4__this;

		[Token(Token = "0x17000081")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600093D")]
			[Address(RVA = "0x248F7E4", Offset = "0x248B7E4", VA = "0x248F7E4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000082")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600093F")]
			[Address(RVA = "0x248F82C", Offset = "0x248B82C", VA = "0x248F82C", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600093A")]
		[Address(RVA = "0x248F634", Offset = "0x248B634", VA = "0x248F634")]
		[DebuggerHidden]
		public _003CAnimateBlendShape_003Ed__7(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600093B")]
		[Address(RVA = "0x248F758", Offset = "0x248B758", VA = "0x248F758", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600093C")]
		[Address(RVA = "0x248F760", Offset = "0x248B760", VA = "0x248F760", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600093E")]
		[Address(RVA = "0x248F7F0", Offset = "0x248B7F0", VA = "0x248F7F0", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000144")]
	[CompilerGenerated]
	private sealed class _003CAnimateToValue_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40007DD")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40007DE")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40007DF")]
		[FieldOffset(Offset = "0x20")]
		public BlendShapeAnimator _003C_003E4__this;

		[Token(Token = "0x40007E0")]
		[FieldOffset(Offset = "0x28")]
		public float targetValue;

		[Token(Token = "0x40007E1")]
		[FieldOffset(Offset = "0x2C")]
		private float _003CelapsedTime_003E5__2;

		[Token(Token = "0x40007E2")]
		[FieldOffset(Offset = "0x30")]
		private float _003CinitialBlendShapeValue_003E5__3;

		[Token(Token = "0x40007E3")]
		[FieldOffset(Offset = "0x34")]
		private float _003Cduration_003E5__4;

		[Token(Token = "0x17000083")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000943")]
			[Address(RVA = "0x248F96C", Offset = "0x248B96C", VA = "0x248F96C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000084")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000945")]
			[Address(RVA = "0x248F9B4", Offset = "0x248B9B4", VA = "0x248F9B4", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000940")]
		[Address(RVA = "0x248F6DC", Offset = "0x248B6DC", VA = "0x248F6DC")]
		[DebuggerHidden]
		public _003CAnimateToValue_003Ed__8(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000941")]
		[Address(RVA = "0x248F838", Offset = "0x248B838", VA = "0x248F838", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000942")]
		[Address(RVA = "0x248F840", Offset = "0x248B840", VA = "0x248F840", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000944")]
		[Address(RVA = "0x248F978", Offset = "0x248B978", VA = "0x248F978", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x40007D5")]
	[FieldOffset(Offset = "0x20")]
	private SkinnedMeshRenderer skinnedMeshRenderer;

	[Token(Token = "0x40007D6")]
	[FieldOffset(Offset = "0x28")]
	public int blendShapeIndex;

	[Token(Token = "0x40007D7")]
	[FieldOffset(Offset = "0x2C")]
	public float maxBlendShapeValue;

	[Token(Token = "0x40007D8")]
	[FieldOffset(Offset = "0x30")]
	public float animationSpeed;

	[Token(Token = "0x40007D9")]
	[FieldOffset(Offset = "0x38")]
	public AnimationCurve animationCurve;

	[Token(Token = "0x6000935")]
	[Address(RVA = "0x248F414", Offset = "0x248B414", VA = "0x248F414")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000936")]
	[Address(RVA = "0x248F4D8", Offset = "0x248B4D8", VA = "0x248F4D8")]
	private void Start()
	{
	}

	[Token(Token = "0x6000937")]
	[Address(RVA = "0x248F5CC", Offset = "0x248B5CC", VA = "0x248F5CC")]
	[IteratorStateMachine(typeof(_003CAnimateBlendShape_003Ed__7))]
	private IEnumerator AnimateBlendShape()
	{
		return null;
	}

	[Token(Token = "0x6000938")]
	[Address(RVA = "0x248F664", Offset = "0x248B664", VA = "0x248F664")]
	[IteratorStateMachine(typeof(_003CAnimateToValue_003Ed__8))]
	private IEnumerator AnimateToValue(float targetValue)
	{
		return null;
	}

	[Token(Token = "0x6000939")]
	[Address(RVA = "0x248F70C", Offset = "0x248B70C", VA = "0x248F70C")]
	public BlendShapeAnimator()
	{
	}
}
