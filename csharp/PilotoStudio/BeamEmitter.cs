using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace PilotoStudio;

[Token(Token = "0x200012C")]
[ExecuteAlways]
public class BeamEmitter : MonoBehaviour
{
	[Token(Token = "0x200012D")]
	[CompilerGenerated]
	private sealed class _003CBeamStart_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000744")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000745")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000746")]
		[FieldOffset(Offset = "0x20")]
		public BeamEmitter _003C_003E4__this;

		[Token(Token = "0x4000747")]
		[FieldOffset(Offset = "0x28")]
		private float _003CelapsedTime_003E5__2;

		[Token(Token = "0x17000077")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60008A1")]
			[Address(RVA = "0x248372C", Offset = "0x247F72C", VA = "0x248372C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000078")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60008A3")]
			[Address(RVA = "0x2483774", Offset = "0x247F774", VA = "0x2483774", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600089E")]
		[Address(RVA = "0x2482874", Offset = "0x247E874", VA = "0x2482874")]
		[DebuggerHidden]
		public _003CBeamStart_003Ed__12(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600089F")]
		[Address(RVA = "0x2483538", Offset = "0x247F538", VA = "0x2483538", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60008A0")]
		[Address(RVA = "0x2483540", Offset = "0x247F540", VA = "0x2483540", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60008A2")]
		[Address(RVA = "0x2483738", Offset = "0x247F738", VA = "0x2483738", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x400073D")]
	[FieldOffset(Offset = "0x20")]
	[Space]
	[SerializeField]
	private List<LineRenderer> beams;

	[Token(Token = "0x400073E")]
	[FieldOffset(Offset = "0x28")]
	[Space]
	[SerializeField]
	private List<ParticleSystem> beamSystems;

	[Token(Token = "0x400073F")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Space]
	private float beamLifetime;

	[Token(Token = "0x4000740")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Transform beamTarget;

	[Token(Token = "0x4000741")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private GameObject beamTargetHitFX;

	[Token(Token = "0x4000742")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private List<float> desiredWidth;

	[Token(Token = "0x4000743")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private List<ParticleSystem.MinMaxCurve> defaultDensity;

	[Token(Token = "0x600088E")]
	[Address(RVA = "0x24821B4", Offset = "0x247E1B4", VA = "0x24821B4")]
	private void AssignChildBeamsToArray()
	{
	}

	[Token(Token = "0x600088F")]
	[Address(RVA = "0x24821DC", Offset = "0x247E1DC", VA = "0x24821DC")]
	private void GetChildLineRenderers()
	{
	}

	[Token(Token = "0x6000890")]
	[Address(RVA = "0x2482340", Offset = "0x247E340", VA = "0x2482340")]
	private void GetChildBeamEmitters()
	{
	}

	[Token(Token = "0x6000891")]
	[Address(RVA = "0x2482678", Offset = "0x247E678", VA = "0x2482678")]
	private void AssignBeamThickness()
	{
	}

	[Token(Token = "0x6000892")]
	[Address(RVA = "0x24827A0", Offset = "0x247E7A0", VA = "0x24827A0")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000893")]
	[Address(RVA = "0x248280C", Offset = "0x247E80C", VA = "0x248280C")]
	[IteratorStateMachine(typeof(_003CBeamStart_003Ed__12))]
	private IEnumerator BeamStart()
	{
		return null;
	}

	[Token(Token = "0x6000894")]
	[Address(RVA = "0x24824D8", Offset = "0x247E4D8", VA = "0x24824D8")]
	private void CacheParticleDensity()
	{
	}

	[Token(Token = "0x6000895")]
	[Address(RVA = "0x24828A4", Offset = "0x247E8A4", VA = "0x24828A4")]
	private void UpdateParticleDensity()
	{
	}

	[Token(Token = "0x6000896")]
	[Address(RVA = "0x2482B54", Offset = "0x247EB54", VA = "0x2482B54")]
	private void UpdateImpactFX()
	{
	}

	[Token(Token = "0x6000897")]
	[Address(RVA = "0x2482BE8", Offset = "0x247EBE8", VA = "0x2482BE8")]
	private void PreviewBeam()
	{
	}

	[Token(Token = "0x6000898")]
	[Address(RVA = "0x2482BF0", Offset = "0x247EBF0", VA = "0x2482BF0")]
	public void PlayBeam()
	{
	}

	[Token(Token = "0x6000899")]
	[Address(RVA = "0x2483298", Offset = "0x247F298", VA = "0x2483298")]
	private void StartLineRenderers()
	{
	}

	[Token(Token = "0x600089A")]
	[Address(RVA = "0x24830D4", Offset = "0x247F0D4", VA = "0x24830D4")]
	private void PlayLineRenderers()
	{
	}

	[Token(Token = "0x600089B")]
	[Address(RVA = "0x2482C6C", Offset = "0x247EC6C", VA = "0x2482C6C")]
	private void PlayEdgeSystems()
	{
	}

	[Token(Token = "0x600089C")]
	[Address(RVA = "0x24833D4", Offset = "0x247F3D4", VA = "0x24833D4")]
	private void Update()
	{
	}

	[Token(Token = "0x600089D")]
	[Address(RVA = "0x24833DC", Offset = "0x247F3DC", VA = "0x24833DC")]
	public BeamEmitter()
	{
	}
}
