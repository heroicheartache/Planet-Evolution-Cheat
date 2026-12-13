using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using HexasphereGrid;
using Il2CppDummyDll;
using UnityEngine;

namespace HexasphereGrid_Demos;

[Token(Token = "0x2000216")]
public class CapsuleMover : MonoBehaviour
{
	[Token(Token = "0x2000217")]
	[CompilerGenerated]
	private sealed class _003CMoveCapsule_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000BB6")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000BB7")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000BB8")]
		[FieldOffset(Offset = "0x20")]
		public CapsuleMover _003C_003E4__this;

		[Token(Token = "0x4000BB9")]
		[FieldOffset(Offset = "0x28")]
		public Vector3 endPosition;

		[Token(Token = "0x4000BBA")]
		[FieldOffset(Offset = "0x34")]
		private Vector3 _003CstartPosition_003E5__2;

		[Token(Token = "0x4000BBB")]
		[FieldOffset(Offset = "0x40")]
		private float _003Ct_003E5__3;

		[Token(Token = "0x170001A3")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000ECB")]
			[Address(RVA = "0x21EBA70", Offset = "0x21E7A70", VA = "0x21EBA70", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170001A4")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000ECD")]
			[Address(RVA = "0x21EBAB8", Offset = "0x21E7AB8", VA = "0x21EBAB8", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000EC8")]
		[Address(RVA = "0x21EB5C0", Offset = "0x21E75C0", VA = "0x21EB5C0")]
		[DebuggerHidden]
		public _003CMoveCapsule_003Ed__6(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000EC9")]
		[Address(RVA = "0x21EB604", Offset = "0x21E7604", VA = "0x21EB604", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000ECA")]
		[Address(RVA = "0x21EB60C", Offset = "0x21E760C", VA = "0x21EB60C", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000ECC")]
		[Address(RVA = "0x21EBA7C", Offset = "0x21E7A7C", VA = "0x21EBA7C", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000BB3")]
	[FieldOffset(Offset = "0x20")]
	public float duration;

	[Token(Token = "0x4000BB4")]
	[FieldOffset(Offset = "0x28")]
	private Hexasphere hexa;

	[Token(Token = "0x4000BB5")]
	[FieldOffset(Offset = "0x30")]
	private float startTime;

	[Token(Token = "0x6000EC2")]
	[Address(RVA = "0x21EB2D8", Offset = "0x21E72D8", VA = "0x21EB2D8")]
	private void Start()
	{
	}

	[Token(Token = "0x6000EC3")]
	[Address(RVA = "0x21EB438", Offset = "0x21E7438", VA = "0x21EB438")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000EC4")]
	[Address(RVA = "0x21EB4D0", Offset = "0x21E74D0", VA = "0x21EB4D0")]
	private void Hexa_OnTileClick(int tileIndex)
	{
	}

	[Token(Token = "0x6000EC5")]
	[Address(RVA = "0x21EB534", Offset = "0x21E7534", VA = "0x21EB534")]
	[IteratorStateMachine(typeof(_003CMoveCapsule_003Ed__6))]
	private IEnumerator MoveCapsule(Vector3 endPosition)
	{
		return null;
	}

	[Token(Token = "0x6000EC6")]
	[Address(RVA = "0x21EB3B0", Offset = "0x21E73B0", VA = "0x21EB3B0")]
	private void AlignToSurface()
	{
	}

	[Token(Token = "0x6000EC7")]
	[Address(RVA = "0x21EB5F0", Offset = "0x21E75F0", VA = "0x21EB5F0")]
	public CapsuleMover()
	{
	}
}
