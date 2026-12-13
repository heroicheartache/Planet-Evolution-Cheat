using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using HexasphereGrid;
using Il2CppDummyDll;
using UnityEngine;

namespace HexasphereGrid_Demos;

[Token(Token = "0x200021B")]
public class Demo2 : MonoBehaviour
{
	[Token(Token = "0x200021C")]
	[CompilerGenerated]
	private sealed class _003CCycleColors_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000BDE")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000BDF")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000BE0")]
		[FieldOffset(Offset = "0x20")]
		public Demo2 _003C_003E4__this;

		[Token(Token = "0x170001A5")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000EEA")]
			[Address(RVA = "0x21EE53C", Offset = "0x21EA53C", VA = "0x21EE53C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x170001A6")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000EEC")]
			[Address(RVA = "0x21EE584", Offset = "0x21EA584", VA = "0x21EE584", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000EE7")]
		[Address(RVA = "0x21EE380", Offset = "0x21EA380", VA = "0x21EE380")]
		[DebuggerHidden]
		public _003CCycleColors_003Ed__10(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000EE8")]
		[Address(RVA = "0x21EE3BC", Offset = "0x21EA3BC", VA = "0x21EE3BC", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000EE9")]
		[Address(RVA = "0x21EE3C4", Offset = "0x21EA3C4", VA = "0x21EE3C4", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000EEB")]
		[Address(RVA = "0x21EE548", Offset = "0x21EA548", VA = "0x21EE548", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000BD6")]
	[FieldOffset(Offset = "0x20")]
	public Texture2D worldTerritories;

	[Token(Token = "0x4000BD7")]
	[FieldOffset(Offset = "0x28")]
	private Hexasphere hexa;

	[Token(Token = "0x4000BD8")]
	[FieldOffset(Offset = "0x30")]
	private Color32 seaColor;

	[Token(Token = "0x4000BD9")]
	[FieldOffset(Offset = "0x34")]
	private bool cycleColorsEnabled;

	[Token(Token = "0x4000BDA")]
	[FieldOffset(Offset = "0x38")]
	private Color32 currentColor;

	[Token(Token = "0x4000BDB")]
	[FieldOffset(Offset = "0x3C")]
	private Color32 blinkColor;

	[Token(Token = "0x4000BDC")]
	[FieldOffset(Offset = "0x40")]
	private bool blinkBit;

	[Token(Token = "0x4000BDD")]
	[FieldOffset(Offset = "0x48")]
	private List<int> currentTerritoryTiles;

	[Token(Token = "0x6000EE3")]
	[Address(RVA = "0x21EDF70", Offset = "0x21E9F70", VA = "0x21EDF70")]
	private void Start()
	{
	}

	[Token(Token = "0x6000EE4")]
	[Address(RVA = "0x21EE120", Offset = "0x21EA120", VA = "0x21EE120")]
	private void TileMouseOver(int tileIndex)
	{
	}

	[Token(Token = "0x6000EE5")]
	[Address(RVA = "0x21EE0B8", Offset = "0x21EA0B8", VA = "0x21EE0B8")]
	[IteratorStateMachine(typeof(_003CCycleColors_003Ed__10))]
	private IEnumerator CycleColors()
	{
		return null;
	}

	[Token(Token = "0x6000EE6")]
	[Address(RVA = "0x21EE3B0", Offset = "0x21EA3B0", VA = "0x21EE3B0")]
	public Demo2()
	{
	}
}
