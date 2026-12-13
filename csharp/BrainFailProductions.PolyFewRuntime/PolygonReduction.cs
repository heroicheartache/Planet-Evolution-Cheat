using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BrainFailProductions.PolyFewRuntime;

[Token(Token = "0x20000C4")]
public class PolygonReduction : MonoBehaviour
{
	[Token(Token = "0x20000C9")]
	[CompilerGenerated]
	private sealed class _003CShowMessage_003Ed__40 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40004DA")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40004DB")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40004DC")]
		[FieldOffset(Offset = "0x20")]
		public string message;

		[Token(Token = "0x40004DD")]
		[FieldOffset(Offset = "0x28")]
		public PolygonReduction _003C_003E4__this;

		[Token(Token = "0x1700003E")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60006E6")]
			[Address(RVA = "0x245DCF8", Offset = "0x2459CF8", VA = "0x245DCF8", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700003F")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60006E8")]
			[Address(RVA = "0x245DD40", Offset = "0x2459D40", VA = "0x245DD40", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60006E3")]
		[Address(RVA = "0x245D24C", Offset = "0x245924C", VA = "0x245D24C")]
		[DebuggerHidden]
		public _003CShowMessage_003Ed__40(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60006E4")]
		[Address(RVA = "0x245DBA4", Offset = "0x2459BA4", VA = "0x245DBA4", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60006E5")]
		[Address(RVA = "0x245DBAC", Offset = "0x2459BAC", VA = "0x245DBAC", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60006E7")]
		[Address(RVA = "0x245DD04", Offset = "0x2459D04", VA = "0x245DD04", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x20000CA")]
	[CompilerGenerated]
	private sealed class _003CUpdateProgress_003Ed__42 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40004DE")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40004DF")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40004E0")]
		[FieldOffset(Offset = "0x20")]
		public PolygonReduction _003C_003E4__this;

		[Token(Token = "0x17000040")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60006EC")]
			[Address(RVA = "0x245DECC", Offset = "0x2459ECC", VA = "0x245DECC", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000041")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60006EE")]
			[Address(RVA = "0x245DF14", Offset = "0x2459F14", VA = "0x245DF14", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60006E9")]
		[Address(RVA = "0x245D27C", Offset = "0x245927C", VA = "0x245D27C")]
		[DebuggerHidden]
		public _003CUpdateProgress_003Ed__42(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60006EA")]
		[Address(RVA = "0x245DD4C", Offset = "0x2459D4C", VA = "0x245DD4C", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60006EB")]
		[Address(RVA = "0x245DD54", Offset = "0x2459D54", VA = "0x245DD54", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60006ED")]
		[Address(RVA = "0x245DED8", Offset = "0x2459ED8", VA = "0x245DED8", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x40004B4")]
	[FieldOffset(Offset = "0x20")]
	public Slider reductionStrength;

	[Token(Token = "0x40004B5")]
	[FieldOffset(Offset = "0x28")]
	public Slider preservationStrength;

	[Token(Token = "0x40004B6")]
	[FieldOffset(Offset = "0x30")]
	public Toggle preserveUVFoldover;

	[Token(Token = "0x40004B7")]
	[FieldOffset(Offset = "0x38")]
	public Toggle preserveUVSeams;

	[Token(Token = "0x40004B8")]
	[FieldOffset(Offset = "0x40")]
	public Toggle preserveBorders;

	[Token(Token = "0x40004B9")]
	[FieldOffset(Offset = "0x48")]
	public Toggle enableSmartLinking;

	[Token(Token = "0x40004BA")]
	[FieldOffset(Offset = "0x50")]
	public Toggle preserveFace;

	[Token(Token = "0x40004BB")]
	[FieldOffset(Offset = "0x58")]
	public Toggle recalculateNormals;

	[Token(Token = "0x40004BC")]
	[FieldOffset(Offset = "0x60")]
	public Toggle regardCurvature;

	[Token(Token = "0x40004BD")]
	[FieldOffset(Offset = "0x68")]
	public InputField trianglesCount;

	[Token(Token = "0x40004BE")]
	[FieldOffset(Offset = "0x70")]
	public Text message;

	[Token(Token = "0x40004BF")]
	[FieldOffset(Offset = "0x78")]
	public Text progress;

	[Token(Token = "0x40004C0")]
	[FieldOffset(Offset = "0x80")]
	public Button exportButton;

	[Token(Token = "0x40004C1")]
	[FieldOffset(Offset = "0x88")]
	public Button importFromFileSystem;

	[Token(Token = "0x40004C2")]
	[FieldOffset(Offset = "0x90")]
	public Button importFromWeb;

	[Token(Token = "0x40004C3")]
	[FieldOffset(Offset = "0x98")]
	public Slider progressSlider;

	[Token(Token = "0x40004C4")]
	[FieldOffset(Offset = "0xA0")]
	public GameObject uninteractivePanel;

	[Token(Token = "0x40004C5")]
	[FieldOffset(Offset = "0xA8")]
	public GameObject targetObject;

	[Token(Token = "0x40004C6")]
	[FieldOffset(Offset = "0xB0")]
	public Transform preservationSphere;

	[Token(Token = "0x40004C7")]
	[FieldOffset(Offset = "0xB8")]
	public EventSystem eventSystem;

	[Token(Token = "0x40004C8")]
	[FieldOffset(Offset = "0xC0")]
	private PolyfewRuntime.ObjectMeshPairs objectMeshPairs;

	[Token(Token = "0x40004C9")]
	[FieldOffset(Offset = "0xC8")]
	private bool didApplyLosslessLast;

	[Token(Token = "0x40004CA")]
	[FieldOffset(Offset = "0xC9")]
	private bool disableTemporary;

	[Token(Token = "0x40004CB")]
	[FieldOffset(Offset = "0xD0")]
	private GameObject barabarianRef;

	[Token(Token = "0x40004CC")]
	[FieldOffset(Offset = "0xD8")]
	private PolyfewRuntime.ReferencedNumeric<float> downloadProgress;

	[Token(Token = "0x40004CD")]
	[FieldOffset(Offset = "0xE0")]
	private bool isImportingFromNetwork;

	[Token(Token = "0x40004CE")]
	[FieldOffset(Offset = "0xE1")]
	private bool isWebGL;

	[Token(Token = "0x60006C4")]
	[Address(RVA = "0x245B760", Offset = "0x2457760", VA = "0x245B760")]
	private void Start()
	{
	}

	[Token(Token = "0x60006C5")]
	[Address(RVA = "0x245B88C", Offset = "0x245788C", VA = "0x245B88C")]
	private void Update()
	{
	}

	[Token(Token = "0x60006C6")]
	[Address(RVA = "0x245B9FC", Offset = "0x24579FC", VA = "0x245B9FC")]
	public void OnReductionChange(float value)
	{
	}

	[Token(Token = "0x60006C7")]
	[Address(RVA = "0x245C15C", Offset = "0x245815C", VA = "0x245C15C")]
	public void SimplifyLossless()
	{
	}

	[Token(Token = "0x60006C8")]
	[Address(RVA = "0x245C384", Offset = "0x2458384", VA = "0x245C384")]
	public void ImportOBJ()
	{
	}

	[Token(Token = "0x60006C9")]
	[Address(RVA = "0x245C630", Offset = "0x2458630", VA = "0x245C630")]
	public void ImportOBJFromNetwork()
	{
	}

	[Token(Token = "0x60006CA")]
	[Address(RVA = "0x245C958", Offset = "0x2458958", VA = "0x245C958")]
	public void ExportGameObjectToOBJ()
	{
	}

	[Token(Token = "0x60006CB")]
	[Address(RVA = "0x245CC64", Offset = "0x2458C64", VA = "0x245CC64")]
	public void OnToggleStateChanged(bool isOn)
	{
	}

	[Token(Token = "0x60006CC")]
	[Address(RVA = "0x245CD0C", Offset = "0x2458D0C", VA = "0x245CD0C")]
	public void OnPreservationStrengthChange(float value)
	{
	}

	[Token(Token = "0x60006CD")]
	[Address(RVA = "0x245CD18", Offset = "0x2458D18", VA = "0x245CD18")]
	public void Reset()
	{
	}

	[Token(Token = "0x60006CE")]
	[Address(RVA = "0x245D010", Offset = "0x2459010", VA = "0x245D010")]
	public static void OnSliderSelect()
	{
	}

	[Token(Token = "0x60006CF")]
	[Address(RVA = "0x245D064", Offset = "0x2459064", VA = "0x245D064")]
	public static void OnSliderDeselect()
	{
	}

	[Token(Token = "0x60006D0")]
	[Address(RVA = "0x245D0B4", Offset = "0x24590B4", VA = "0x245D0B4")]
	private bool IsMouseOverUI(RectTransform uiElement)
	{
		return default;
	}

	[Token(Token = "0x60006D1")]
	[Address(RVA = "0x245D1D8", Offset = "0x24591D8", VA = "0x245D1D8")]
	[IteratorStateMachine(typeof(_003CShowMessage_003Ed__40))]
	private IEnumerator ShowMessage(string message)
	{
		return null;
	}

	[Token(Token = "0x60006D2")]
	[Address(RVA = "0x245CF2C", Offset = "0x2458F2C", VA = "0x245CF2C")]
	private void ResetSettings()
	{
	}

	[Token(Token = "0x60006D3")]
	[Address(RVA = "0x245C8F0", Offset = "0x24588F0", VA = "0x245C8F0")]
	[IteratorStateMachine(typeof(_003CUpdateProgress_003Ed__42))]
	private IEnumerator UpdateProgress()
	{
		return null;
	}

	[Token(Token = "0x60006D4")]
	[Address(RVA = "0x245BE2C", Offset = "0x2457E2C", VA = "0x245BE2C")]
	private void AssignMeshesFromPairs()
	{
	}

	[Token(Token = "0x60006D5")]
	[Address(RVA = "0x245D2AC", Offset = "0x24592AC", VA = "0x245D2AC")]
	public PolygonReduction()
	{
	}
}
