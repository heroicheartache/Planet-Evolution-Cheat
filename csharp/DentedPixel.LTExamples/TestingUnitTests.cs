using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace DentedPixel.LTExamples;

[Token(Token = "0x2000139")]
public class TestingUnitTests : MonoBehaviour
{
	[Token(Token = "0x200013E")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass24_0
	{
		[Token(Token = "0x40007AE")]
		[FieldOffset(Offset = "0x10")]
		public TestingUnitTests _003C_003E4__this;

		[Token(Token = "0x40007AF")]
		[FieldOffset(Offset = "0x18")]
		public int pauseCount;

		[Token(Token = "0x40007B0")]
		[FieldOffset(Offset = "0x20")]
		public GameObject cubeRound;

		[Token(Token = "0x40007B1")]
		[FieldOffset(Offset = "0x28")]
		public Vector3 onStartPos;

		[Token(Token = "0x40007B2")]
		[FieldOffset(Offset = "0x34")]
		public Vector3 onStartPosSpline;

		[Token(Token = "0x40007B3")]
		[FieldOffset(Offset = "0x40")]
		public GameObject cubeSpline;

		[Token(Token = "0x40007B4")]
		[FieldOffset(Offset = "0x48")]
		public GameObject cubeSeq;

		[Token(Token = "0x40007B5")]
		[FieldOffset(Offset = "0x50")]
		public GameObject cubeBounds;

		[Token(Token = "0x40007B6")]
		[FieldOffset(Offset = "0x58")]
		public bool didPassBounds;

		[Token(Token = "0x40007B7")]
		[FieldOffset(Offset = "0x5C")]
		public Vector3 failPoint;

		[Token(Token = "0x40007B8")]
		[FieldOffset(Offset = "0x68")]
		public int setOnStartNum;

		[Token(Token = "0x40007B9")]
		[FieldOffset(Offset = "0x6C")]
		public bool setPosOnUpdate;

		[Token(Token = "0x40007BA")]
		[FieldOffset(Offset = "0x70")]
		public int setPosNum;

		[Token(Token = "0x40007BB")]
		[FieldOffset(Offset = "0x74")]
		public bool hasGroupTweensCheckStarted;

		[Token(Token = "0x40007BC")]
		[FieldOffset(Offset = "0x78")]
		public float previousXlt4;

		[Token(Token = "0x40007BD")]
		[FieldOffset(Offset = "0x7C")]
		public bool onUpdateWasCalled;

		[Token(Token = "0x40007BE")]
		[FieldOffset(Offset = "0x80")]
		public float start;

		[Token(Token = "0x40007BF")]
		[FieldOffset(Offset = "0x84")]
		public float expectedTime;

		[Token(Token = "0x40007C0")]
		[FieldOffset(Offset = "0x88")]
		public bool didGetCorrectOnUpdate;

		[Token(Token = "0x40007C1")]
		[FieldOffset(Offset = "0x90")]
		public Action _003C_003E9__13;

		[Token(Token = "0x40007C2")]
		[FieldOffset(Offset = "0x98")]
		public Action<Vector3> _003C_003E9__14;

		[Token(Token = "0x40007C3")]
		[FieldOffset(Offset = "0xA0")]
		public Action _003C_003E9__16;

		[Token(Token = "0x40007C4")]
		[FieldOffset(Offset = "0xA8")]
		public Action<object> _003C_003E9__15;

		[Token(Token = "0x6000911")]
		[Address(RVA = "0x248B06C", Offset = "0x248706C", VA = "0x248B06C")]
		public _003C_003Ec__DisplayClass24_0()
		{
		}

		[Token(Token = "0x6000912")]
		[Address(RVA = "0x248B078", Offset = "0x2487078", VA = "0x248B078")]
		internal void _003CtimeBasedTesting_003Eb__0()
		{
		}

		[Token(Token = "0x6000913")]
		[Address(RVA = "0x248B0A4", Offset = "0x24870A4", VA = "0x248B0A4")]
		internal void _003CtimeBasedTesting_003Eb__1()
		{
		}

		[Token(Token = "0x6000914")]
		[Address(RVA = "0x248B0D0", Offset = "0x24870D0", VA = "0x248B0D0")]
		internal void _003CtimeBasedTesting_003Eb__2(float val)
		{
		}

		[Token(Token = "0x6000915")]
		[Address(RVA = "0x248B0E4", Offset = "0x24870E4", VA = "0x248B0E4")]
		internal void _003CtimeBasedTesting_003Eb__3()
		{
		}

		[Token(Token = "0x6000916")]
		[Address(RVA = "0x248B2A0", Offset = "0x24872A0", VA = "0x248B2A0")]
		internal void _003CtimeBasedTesting_003Eb__4()
		{
		}

		[Token(Token = "0x6000917")]
		[Address(RVA = "0x248B5D4", Offset = "0x24875D4", VA = "0x248B5D4")]
		internal void _003CtimeBasedTesting_003Eb__5()
		{
		}

		[Token(Token = "0x6000918")]
		[Address(RVA = "0x248B7B0", Offset = "0x24877B0", VA = "0x248B7B0")]
		internal void _003CtimeBasedTesting_003Eb__6(float val)
		{
		}

		[Token(Token = "0x6000919")]
		[Address(RVA = "0x248B8D8", Offset = "0x24878D8", VA = "0x248B8D8")]
		internal void _003CtimeBasedTesting_003Eb__7()
		{
		}

		[Token(Token = "0x600091A")]
		[Address(RVA = "0x248BA60", Offset = "0x2487A60", VA = "0x248BA60")]
		internal void _003CtimeBasedTesting_003Eb__13()
		{
		}

		[Token(Token = "0x600091B")]
		[Address(RVA = "0x248BA74", Offset = "0x2487A74", VA = "0x248BA74")]
		internal void _003CtimeBasedTesting_003Eb__14(Vector3 newPosition)
		{
		}

		[Token(Token = "0x600091C")]
		[Address(RVA = "0x248BAC4", Offset = "0x2487AC4", VA = "0x248BAC4")]
		internal void _003CtimeBasedTesting_003Eb__15(object param)
		{
		}

		[Token(Token = "0x600091D")]
		[Address(RVA = "0x248BD8C", Offset = "0x2487D8C", VA = "0x248BD8C")]
		internal void _003CtimeBasedTesting_003Eb__16()
		{
		}

		[Token(Token = "0x600091E")]
		[Address(RVA = "0x248C048", Offset = "0x2488048", VA = "0x248C048")]
		internal void _003CtimeBasedTesting_003Eb__8()
		{
		}

		[Token(Token = "0x600091F")]
		[Address(RVA = "0x248C2E0", Offset = "0x24882E0", VA = "0x248C2E0")]
		internal void _003CtimeBasedTesting_003Eb__9(float val)
		{
		}

		[Token(Token = "0x6000920")]
		[Address(RVA = "0x248C2F0", Offset = "0x24882F0", VA = "0x248C2F0")]
		internal void _003CtimeBasedTesting_003Eb__10()
		{
		}

		[Token(Token = "0x6000921")]
		[Address(RVA = "0x248C564", Offset = "0x2488564", VA = "0x248C564")]
		internal void _003CtimeBasedTesting_003Eb__11(Vector3 val)
		{
		}

		[Token(Token = "0x6000922")]
		[Address(RVA = "0x248C5A0", Offset = "0x24885A0", VA = "0x248C5A0")]
		internal void _003CtimeBasedTesting_003Eb__12()
		{
		}
	}

	[Token(Token = "0x200013F")]
	[CompilerGenerated]
	private sealed class _003ClotsOfCancels_003Ed__25 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40007C5")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40007C6")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40007C7")]
		[FieldOffset(Offset = "0x20")]
		public TestingUnitTests _003C_003E4__this;

		[Token(Token = "0x40007C8")]
		[FieldOffset(Offset = "0x28")]
		private int _003CcubeCount_003E5__2;

		[Token(Token = "0x40007C9")]
		[FieldOffset(Offset = "0x30")]
		private int[] _003CtweensA_003E5__3;

		[Token(Token = "0x40007CA")]
		[FieldOffset(Offset = "0x38")]
		private GameObject[] _003CaGOs_003E5__4;

		[Token(Token = "0x40007CB")]
		[FieldOffset(Offset = "0x40")]
		private int[] _003CtweensB_003E5__5;

		[Token(Token = "0x40007CC")]
		[FieldOffset(Offset = "0x48")]
		private GameObject[] _003CbGOs_003E5__6;

		[Token(Token = "0x1700007B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000926")]
			[Address(RVA = "0x248D0D4", Offset = "0x24890D4", VA = "0x248D0D4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700007C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000928")]
			[Address(RVA = "0x248D11C", Offset = "0x248911C", VA = "0x248D11C", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000923")]
		[Address(RVA = "0x2488E64", Offset = "0x2484E64", VA = "0x2488E64")]
		[DebuggerHidden]
		public _003ClotsOfCancels_003Ed__25(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000924")]
		[Address(RVA = "0x248C644", Offset = "0x2488644", VA = "0x248C644", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000925")]
		[Address(RVA = "0x248C64C", Offset = "0x248864C", VA = "0x248C64C", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000927")]
		[Address(RVA = "0x248D0E0", Offset = "0x24890E0", VA = "0x248D0E0", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000140")]
	[CompilerGenerated]
	private sealed class _003CpauseTimeNow_003Ed__26 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40007CD")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40007CE")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40007CF")]
		[FieldOffset(Offset = "0x20")]
		public TestingUnitTests _003C_003E4__this;

		[Token(Token = "0x1700007D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600092C")]
			[Address(RVA = "0x248D31C", Offset = "0x248931C", VA = "0x248D31C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700007E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600092E")]
			[Address(RVA = "0x248D364", Offset = "0x2489364", VA = "0x248D364", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000929")]
		[Address(RVA = "0x2488EFC", Offset = "0x2484EFC", VA = "0x2488EFC")]
		[DebuggerHidden]
		public _003CpauseTimeNow_003Ed__26(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600092A")]
		[Address(RVA = "0x248D128", Offset = "0x2489128", VA = "0x248D128", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600092B")]
		[Address(RVA = "0x248D130", Offset = "0x2489130", VA = "0x248D130", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600092D")]
		[Address(RVA = "0x248D328", Offset = "0x2489328", VA = "0x248D328", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000141")]
	[CompilerGenerated]
	private sealed class _003CtimeBasedTesting_003Ed__24 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40007D0")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40007D1")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40007D2")]
		[FieldOffset(Offset = "0x20")]
		public TestingUnitTests _003C_003E4__this;

		[Token(Token = "0x40007D3")]
		[FieldOffset(Offset = "0x28")]
		private _003C_003Ec__DisplayClass24_0 _003C_003E8__1;

		[Token(Token = "0x40007D4")]
		[FieldOffset(Offset = "0x30")]
		private int _003CdescriptionMatchCount_003E5__2;

		[Token(Token = "0x1700007F")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000932")]
			[Address(RVA = "0x248F3C0", Offset = "0x248B3C0", VA = "0x248F3C0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000080")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000934")]
			[Address(RVA = "0x248F408", Offset = "0x248B408", VA = "0x248F408", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600092F")]
		[Address(RVA = "0x2488DCC", Offset = "0x2484DCC", VA = "0x2488DCC")]
		[DebuggerHidden]
		public _003CtimeBasedTesting_003Ed__24(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000930")]
		[Address(RVA = "0x248D370", Offset = "0x2489370", VA = "0x248D370", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000931")]
		[Address(RVA = "0x248D378", Offset = "0x2489378", VA = "0x248D378", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000933")]
		[Address(RVA = "0x248F3CC", Offset = "0x248B3CC", VA = "0x248F3CC", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000778")]
	[FieldOffset(Offset = "0x20")]
	public GameObject cube1;

	[Token(Token = "0x4000779")]
	[FieldOffset(Offset = "0x28")]
	public GameObject cube2;

	[Token(Token = "0x400077A")]
	[FieldOffset(Offset = "0x30")]
	public GameObject cube3;

	[Token(Token = "0x400077B")]
	[FieldOffset(Offset = "0x38")]
	public GameObject cube4;

	[Token(Token = "0x400077C")]
	[FieldOffset(Offset = "0x40")]
	public GameObject cubeAlpha1;

	[Token(Token = "0x400077D")]
	[FieldOffset(Offset = "0x48")]
	public GameObject cubeAlpha2;

	[Token(Token = "0x400077E")]
	[FieldOffset(Offset = "0x50")]
	private bool eventGameObjectWasCalled;

	[Token(Token = "0x400077F")]
	[FieldOffset(Offset = "0x51")]
	private bool eventGeneralWasCalled;

	[Token(Token = "0x4000780")]
	[FieldOffset(Offset = "0x54")]
	private int lt1Id;

	[Token(Token = "0x4000781")]
	[FieldOffset(Offset = "0x58")]
	private LTDescr lt2;

	[Token(Token = "0x4000782")]
	[FieldOffset(Offset = "0x60")]
	private LTDescr lt3;

	[Token(Token = "0x4000783")]
	[FieldOffset(Offset = "0x68")]
	private LTDescr lt4;

	[Token(Token = "0x4000784")]
	[FieldOffset(Offset = "0x70")]
	private LTDescr[] groupTweens;

	[Token(Token = "0x4000785")]
	[FieldOffset(Offset = "0x78")]
	private GameObject[] groupGOs;

	[Token(Token = "0x4000786")]
	[FieldOffset(Offset = "0x80")]
	private int groupTweensCnt;

	[Token(Token = "0x4000787")]
	[FieldOffset(Offset = "0x84")]
	private int rotateRepeat;

	[Token(Token = "0x4000788")]
	[FieldOffset(Offset = "0x88")]
	private int rotateRepeatAngle;

	[Token(Token = "0x4000789")]
	[FieldOffset(Offset = "0x90")]
	private GameObject boxNoCollider;

	[Token(Token = "0x400078A")]
	[FieldOffset(Offset = "0x98")]
	private float timeElapsedNormalTimeScale;

	[Token(Token = "0x400078B")]
	[FieldOffset(Offset = "0x9C")]
	private float timeElapsedIgnoreTimeScale;

	[Token(Token = "0x400078C")]
	[FieldOffset(Offset = "0xA0")]
	private bool pauseTweenDidFinish;

	[Token(Token = "0x60008E5")]
	[Address(RVA = "0x24872A4", Offset = "0x24832A4", VA = "0x24872A4")]
	private void Awake()
	{
	}

	[Token(Token = "0x60008E6")]
	[Address(RVA = "0x2487374", Offset = "0x2483374", VA = "0x2487374")]
	private void Start()
	{
	}

	[Token(Token = "0x60008E7")]
	[Address(RVA = "0x2488CB4", Offset = "0x2484CB4", VA = "0x2488CB4")]
	private GameObject cubeNamed(string name)
	{
		return null;
	}

	[Token(Token = "0x60008E8")]
	[Address(RVA = "0x2488D64", Offset = "0x2484D64", VA = "0x2488D64")]
	[IteratorStateMachine(typeof(_003CtimeBasedTesting_003Ed__24))]
	private IEnumerator timeBasedTesting()
	{
		return null;
	}

	[Token(Token = "0x60008E9")]
	[Address(RVA = "0x2488DFC", Offset = "0x2484DFC", VA = "0x2488DFC")]
	[IteratorStateMachine(typeof(_003ClotsOfCancels_003Ed__25))]
	private IEnumerator lotsOfCancels()
	{
		return null;
	}

	[Token(Token = "0x60008EA")]
	[Address(RVA = "0x2488E94", Offset = "0x2484E94", VA = "0x2488E94")]
	[IteratorStateMachine(typeof(_003CpauseTimeNow_003Ed__26))]
	private IEnumerator pauseTimeNow()
	{
		return null;
	}

	[Token(Token = "0x60008EB")]
	[Address(RVA = "0x2488F2C", Offset = "0x2484F2C", VA = "0x2488F2C")]
	private void rotateRepeatFinished()
	{
	}

	[Token(Token = "0x60008EC")]
	[Address(RVA = "0x2488F90", Offset = "0x2484F90", VA = "0x2488F90")]
	private void rotateRepeatAllFinished()
	{
	}

	[Token(Token = "0x60008ED")]
	[Address(RVA = "0x24891A0", Offset = "0x24851A0", VA = "0x24891A0")]
	private void eventGameObjectCalled(LTEvent e)
	{
	}

	[Token(Token = "0x60008EE")]
	[Address(RVA = "0x24891B0", Offset = "0x24851B0", VA = "0x24891B0")]
	private void eventGeneralCalled(LTEvent e)
	{
	}

	[Token(Token = "0x60008EF")]
	[Address(RVA = "0x24891C0", Offset = "0x24851C0", VA = "0x24891C0")]
	public TestingUnitTests()
	{
	}
}
