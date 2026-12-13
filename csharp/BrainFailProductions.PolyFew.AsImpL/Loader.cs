using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using BrainFailProductions.PolyFewRuntime;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Networking;

namespace BrainFailProductions.PolyFew.AsImpL;

[Token(Token = "0x20000FC")]
public abstract class Loader : MonoBehaviour
{
	[Token(Token = "0x20000FD")]
	protected struct BuildStats
	{
		[Token(Token = "0x4000608")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public float texturesTime;

		[Token(Token = "0x4000609")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
		public float materialsTime;

		[Token(Token = "0x400060A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public float objectsTime;
	}

	[Token(Token = "0x20000FE")]
	protected struct Stats
	{
		[Token(Token = "0x400060B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public float modelParseTime;

		[Token(Token = "0x400060C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
		public float materialsParseTime;

		[Token(Token = "0x400060D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public float buildTime;

		[Token(Token = "0x400060E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xC")]
		public BuildStats buildStats;

		[Token(Token = "0x400060F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public float totalTime;
	}

	[Token(Token = "0x20000FF")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass52_0
	{
		[Token(Token = "0x4000610")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public bool isWorking;

		[Token(Token = "0x4000611")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public byte[] downloadedBytes;

		[Token(Token = "0x60007CA")]
		[Address(RVA = "0x246F4F0", Offset = "0x246B4F0", VA = "0x246F4F0")]
		public _003C_003Ec__DisplayClass52_0()
		{
		}

		[Token(Token = "0x60007CB")]
		[Address(RVA = "0x246F4FC", Offset = "0x246B4FC", VA = "0x246F4FC")]
		internal void _003CLoadMaterialTexture_003Eb__0(byte[] bytes)
		{
		}

		[Token(Token = "0x60007CC")]
		[Address(RVA = "0x246F50C", Offset = "0x246B50C", VA = "0x246F50C")]
		internal void _003CLoadMaterialTexture_003Eb__1(string error)
		{
		}
	}

	[Token(Token = "0x2000100")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass53_0
	{
		[Token(Token = "0x4000612")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public bool isWorking;

		[Token(Token = "0x4000613")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public Loader _003C_003E4__this;

		[Token(Token = "0x60007CD")]
		[Address(RVA = "0x246F5E4", Offset = "0x246B5E4", VA = "0x246F5E4")]
		public _003C_003Ec__DisplayClass53_0()
		{
		}

		[Token(Token = "0x60007CE")]
		[Address(RVA = "0x246F5F0", Offset = "0x246B5F0", VA = "0x246F5F0")]
		internal void _003CLoadMaterialTextureWebGL_003Eb__0(Texture2D texture)
		{
		}

		[Token(Token = "0x60007CF")]
		[Address(RVA = "0x246F614", Offset = "0x246B614", VA = "0x246F614")]
		internal void _003CLoadMaterialTextureWebGL_003Eb__1(string error)
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x2000101")]
	[CompilerGenerated]
	private struct _003CBuild_003Ed__43 : IAsyncStateMachine
	{
		[Token(Token = "0x4000614")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000615")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000616")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Loader _003C_003E4__this;

		[Token(Token = "0x4000617")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string absolutePath;

		[Token(Token = "0x4000618")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public string texturesFolderPath;

		[Token(Token = "0x4000619")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public string objName;

		[Token(Token = "0x400061A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public Transform parentTransform;

		[Token(Token = "0x400061B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private float _003CprevTime_003E5__2;

		[Token(Token = "0x400061C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		private string _003CbasePath_003E5__3;

		[Token(Token = "0x400061D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		private int _003Ccount_003E5__4;

		[Token(Token = "0x400061E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		private List<MaterialData>.Enumerator _003C_003E7__wrap4;

		[Token(Token = "0x400061F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
		private MaterialData _003Cmtl_003E5__6;

		[Token(Token = "0x4000620")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60007D0")]
		[Address(RVA = "0x246F6EC", Offset = "0x246B6EC", VA = "0x246F6EC", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x60007D1")]
		[Address(RVA = "0x2470478", Offset = "0x246C478", VA = "0x2470478", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[Token(Token = "0x2000102")]
	[CompilerGenerated]
	private sealed class _003CDownloadFile_003Ed__57 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000621")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000622")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000623")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public PolyfewRuntime.ReferencedNumeric<float> downloadProgress;

		[Token(Token = "0x4000624")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string url;

		[Token(Token = "0x4000625")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public Action<string> OnError;

		[Token(Token = "0x4000626")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public Loader _003C_003E4__this;

		[Token(Token = "0x4000627")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public Action<byte[]> DownloadComplete;

		[Token(Token = "0x4000628")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private UnityWebRequest _003Cwebrequest_003E5__2;

		[Token(Token = "0x4000629")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		private float _003ColdProgress_003E5__3;

		[Token(Token = "0x400062A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		private Coroutine _003Cprogress_003E5__4;

		[Token(Token = "0x1700005A")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60007D5")]
			[Address(RVA = "0x2470898", Offset = "0x246C898", VA = "0x2470898", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700005B")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60007D7")]
			[Address(RVA = "0x24708E0", Offset = "0x246C8E0", VA = "0x24708E0", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60007D2")]
		[Address(RVA = "0x24704E8", Offset = "0x246C4E8", VA = "0x24704E8")]
		[DebuggerHidden]
		public _003CDownloadFile_003Ed__57(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60007D3")]
		[Address(RVA = "0x2470518", Offset = "0x246C518", VA = "0x2470518", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60007D4")]
		[Address(RVA = "0x2470520", Offset = "0x246C520", VA = "0x2470520", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60007D6")]
		[Address(RVA = "0x24708A4", Offset = "0x246C8A4", VA = "0x24708A4", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000103")]
	[CompilerGenerated]
	private sealed class _003CDownloadFileWebGL_003Ed__59 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400062B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400062C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400062D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public PolyfewRuntime.ReferencedNumeric<float> downloadProgress;

		[Token(Token = "0x400062E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string url;

		[Token(Token = "0x400062F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public Action<string> OnError;

		[Token(Token = "0x4000630")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public Loader _003C_003E4__this;

		[Token(Token = "0x4000631")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public Action<string> DownloadComplete;

		[Token(Token = "0x4000632")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private UnityWebRequest _003Cwebrequest_003E5__2;

		[Token(Token = "0x4000633")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		private float _003ColdProgress_003E5__3;

		[Token(Token = "0x4000634")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		private Coroutine _003Cprogress_003E5__4;

		[Token(Token = "0x1700005C")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60007DB")]
			[Address(RVA = "0x2470D0C", Offset = "0x246CD0C", VA = "0x2470D0C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700005D")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60007DD")]
			[Address(RVA = "0x2470D54", Offset = "0x246CD54", VA = "0x2470D54", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60007D8")]
		[Address(RVA = "0x24708EC", Offset = "0x246C8EC", VA = "0x24708EC")]
		[DebuggerHidden]
		public _003CDownloadFileWebGL_003Ed__59(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60007D9")]
		[Address(RVA = "0x247091C", Offset = "0x246C91C", VA = "0x247091C", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60007DA")]
		[Address(RVA = "0x2470924", Offset = "0x246C924", VA = "0x2470924", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60007DC")]
		[Address(RVA = "0x2470D18", Offset = "0x246CD18", VA = "0x2470D18", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000104")]
	[CompilerGenerated]
	private sealed class _003CDownloadTexFileWebGL_003Ed__60 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000635")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000636")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000637")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public PolyfewRuntime.ReferencedNumeric<float> downloadProgress;

		[Token(Token = "0x4000638")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string url;

		[Token(Token = "0x4000639")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public Action<string> OnError;

		[Token(Token = "0x400063A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public Loader _003C_003E4__this;

		[Token(Token = "0x400063B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public Action<Texture2D> DownloadComplete;

		[Token(Token = "0x400063C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private UnityWebRequest _003Cwebrequest_003E5__2;

		[Token(Token = "0x400063D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		private float _003ColdProgress_003E5__3;

		[Token(Token = "0x400063E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		private Coroutine _003Cprogress_003E5__4;

		[Token(Token = "0x1700005E")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60007E1")]
			[Address(RVA = "0x247112C", Offset = "0x246D12C", VA = "0x247112C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700005F")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60007E3")]
			[Address(RVA = "0x2471174", Offset = "0x246D174", VA = "0x2471174", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60007DE")]
		[Address(RVA = "0x2470D60", Offset = "0x246CD60", VA = "0x2470D60")]
		[DebuggerHidden]
		public _003CDownloadTexFileWebGL_003Ed__60(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60007DF")]
		[Address(RVA = "0x2470D90", Offset = "0x246CD90", VA = "0x2470D90", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60007E0")]
		[Address(RVA = "0x2470D98", Offset = "0x246CD98", VA = "0x2470D98", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60007E2")]
		[Address(RVA = "0x2471138", Offset = "0x246D138", VA = "0x2471138", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x2000105")]
	[CompilerGenerated]
	private sealed class _003CGetProgress_003Ed__58 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400063F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000640")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000641")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public PolyfewRuntime.ReferencedNumeric<float> downloadProgress;

		[Token(Token = "0x4000642")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public UnityWebRequest webrequest;

		[Token(Token = "0x4000643")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private float _003ColdProgress_003E5__2;

		[Token(Token = "0x17000060")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60007E7")]
			[Address(RVA = "0x2471358", Offset = "0x246D358", VA = "0x2471358", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000061")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60007E9")]
			[Address(RVA = "0x24713A0", Offset = "0x246D3A0", VA = "0x24713A0", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60007E4")]
		[Address(RVA = "0x2471180", Offset = "0x246D180", VA = "0x2471180")]
		[DebuggerHidden]
		public _003CGetProgress_003Ed__58(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60007E5")]
		[Address(RVA = "0x24711B0", Offset = "0x246D1B0", VA = "0x24711B0", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60007E6")]
		[Address(RVA = "0x24711B8", Offset = "0x246D1B8", VA = "0x24711B8", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60007E8")]
		[Address(RVA = "0x2471364", Offset = "0x246D364", VA = "0x2471364", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x2000106")]
	[CompilerGenerated]
	private struct _003CLoad_003Ed__33 : IAsyncStateMachine
	{
		[Token(Token = "0x4000644")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000645")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<GameObject> _003C_003Et__builder;

		[Token(Token = "0x4000646")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public string objAbsolutePath;

		[Token(Token = "0x4000647")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string objName;

		[Token(Token = "0x4000648")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public Loader _003C_003E4__this;

		[Token(Token = "0x4000649")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public string texturesFolderPath;

		[Token(Token = "0x400064A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public string materialsFolderPath;

		[Token(Token = "0x400064B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		public Transform parentObj;

		[Token(Token = "0x400064C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		private float _003ClastTime_003E5__2;

		[Token(Token = "0x400064D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x54")]
		private float _003CstartTime_003E5__3;

		[Token(Token = "0x400064E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

		[Token(Token = "0x400064F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		private TaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x60007EA")]
		[Address(RVA = "0x24713AC", Offset = "0x246D3AC", VA = "0x24713AC", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x60007EB")]
		[Address(RVA = "0x2471CDC", Offset = "0x246DCDC", VA = "0x2471CDC", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x2000107")]
	[CompilerGenerated]
	private struct _003CLoadFromNetwork_003Ed__34 : IAsyncStateMachine
	{
		[Token(Token = "0x4000650")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000651")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<GameObject> _003C_003Et__builder;

		[Token(Token = "0x4000652")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public string objName;

		[Token(Token = "0x4000653")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public Loader _003C_003E4__this;

		[Token(Token = "0x4000654")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public string objURL;

		[Token(Token = "0x4000655")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public string materialURL;

		[Token(Token = "0x4000656")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public string diffuseTexURL;

		[Token(Token = "0x4000657")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		public string bumpTexURL;

		[Token(Token = "0x4000658")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		public string specularTexURL;

		[Token(Token = "0x4000659")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		public string opacityTexURL;

		[Token(Token = "0x400065A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		private float _003ClastTime_003E5__2;

		[Token(Token = "0x400065B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x64")]
		private float _003CstartTime_003E5__3;

		[Token(Token = "0x400065C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

		[Token(Token = "0x400065D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
		private TaskAwaiter _003C_003Eu__2;

		[Token(Token = "0x60007EC")]
		[Address(RVA = "0x2471D60", Offset = "0x246DD60", VA = "0x2471D60", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x60007ED")]
		[Address(RVA = "0x2472848", Offset = "0x246E848", VA = "0x2472848", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[Token(Token = "0x2000108")]
	[CompilerGenerated]
	private sealed class _003CLoadFromNetworkWebGL_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400065E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400065F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000660")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public string objName;

		[Token(Token = "0x4000661")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public Loader _003C_003E4__this;

		[Token(Token = "0x4000662")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public string objURL;

		[Token(Token = "0x4000663")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public Action<Exception> OnError;

		[Token(Token = "0x4000664")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public string materialURL;

		[Token(Token = "0x4000665")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		public string diffuseTexURL;

		[Token(Token = "0x4000666")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		public string bumpTexURL;

		[Token(Token = "0x4000667")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		public string specularTexURL;

		[Token(Token = "0x4000668")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		public string opacityTexURL;

		[Token(Token = "0x4000669")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		public Action<GameObject> OnSuccess;

		[Token(Token = "0x400066A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
		private float _003ClastTime_003E5__2;

		[Token(Token = "0x400066B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x74")]
		private float _003CstartTime_003E5__3;

		[Token(Token = "0x17000062")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60007F1")]
			[Address(RVA = "0x2472EF0", Offset = "0x246EEF0", VA = "0x2472EF0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000063")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60007F3")]
			[Address(RVA = "0x2472F38", Offset = "0x246EF38", VA = "0x2472F38", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60007EE")]
		[Address(RVA = "0x24728CC", Offset = "0x246E8CC", VA = "0x24728CC")]
		[DebuggerHidden]
		public _003CLoadFromNetworkWebGL_003Ed__35(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60007EF")]
		[Address(RVA = "0x24728FC", Offset = "0x246E8FC", VA = "0x24728FC", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60007F0")]
		[Address(RVA = "0x2472904", Offset = "0x246E904", VA = "0x2472904", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60007F2")]
		[Address(RVA = "0x2472EFC", Offset = "0x246EEFC", VA = "0x2472EFC", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x2000109")]
	[CompilerGenerated]
	private struct _003CLoadMaterialTexture_003Ed__51 : IAsyncStateMachine
	{
		[Token(Token = "0x400066C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400066D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x400066E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Loader _003C_003E4__this;

		[Token(Token = "0x400066F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string texturesFolderPath;

		[Token(Token = "0x4000670")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public string basePath;

		[Token(Token = "0x4000671")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public string path;

		[Token(Token = "0x4000672")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		private byte[] _003Cresult_003E5__2;

		[Token(Token = "0x4000673")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private FileStream _003Cstream_003E5__3;

		[Token(Token = "0x4000674")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		private TaskAwaiter<int> _003C_003Eu__1;

		[Token(Token = "0x60007F4")]
		[Address(RVA = "0x2472F44", Offset = "0x246EF44", VA = "0x2472F44", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x60007F5")]
		[Address(RVA = "0x2473604", Offset = "0x246F604", VA = "0x2473604", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x200010A")]
	[CompilerGenerated]
	private struct _003CLoadMaterialTexture_003Ed__52 : IAsyncStateMachine
	{
		[Token(Token = "0x4000675")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000676")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000677")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Loader _003C_003E4__this;

		[Token(Token = "0x4000678")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string textureURL;

		[Token(Token = "0x4000679")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private _003C_003Ec__DisplayClass52_0 _003C_003E8__1;

		[Token(Token = "0x400067A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60007F6")]
		[Address(RVA = "0x2473674", Offset = "0x246F674", VA = "0x2473674", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x60007F7")]
		[Address(RVA = "0x2473D2C", Offset = "0x246FD2C", VA = "0x2473D2C", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[Token(Token = "0x200010B")]
	[CompilerGenerated]
	private sealed class _003CLoadMaterialTextureWebGL_003Ed__53 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400067B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400067C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400067D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Loader _003C_003E4__this;

		[Token(Token = "0x400067E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string textureURL;

		[Token(Token = "0x400067F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private _003C_003Ec__DisplayClass53_0 _003C_003E8__1;

		[Token(Token = "0x17000064")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x60007FB")]
			[Address(RVA = "0x247425C", Offset = "0x247025C", VA = "0x247425C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000065")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x60007FD")]
			[Address(RVA = "0x24742A4", Offset = "0x24702A4", VA = "0x24742A4", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x60007F8")]
		[Address(RVA = "0x2473D9C", Offset = "0x246FD9C", VA = "0x2473D9C")]
		[DebuggerHidden]
		public _003CLoadMaterialTextureWebGL_003Ed__53(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x60007F9")]
		[Address(RVA = "0x2473DCC", Offset = "0x246FDCC", VA = "0x2473DCC", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x60007FA")]
		[Address(RVA = "0x2473DD4", Offset = "0x246FDD4", VA = "0x2473DD4", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x60007FC")]
		[Address(RVA = "0x2474268", Offset = "0x2470268", VA = "0x2474268", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x200010C")]
	[CompilerGenerated]
	private struct _003CNetworkedBuild_003Ed__44 : IAsyncStateMachine
	{
		[Token(Token = "0x4000680")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000681")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000682")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Loader _003C_003E4__this;

		[Token(Token = "0x4000683")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string diffuseTexURL;

		[Token(Token = "0x4000684")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public string bumpTexURL;

		[Token(Token = "0x4000685")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public string specularTexURL;

		[Token(Token = "0x4000686")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public string opacityTexURL;

		[Token(Token = "0x4000687")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		public string objName;

		[Token(Token = "0x4000688")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		public Transform parentTransform;

		[Token(Token = "0x4000689")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		public string objURL;

		[Token(Token = "0x400068A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		private float _003CprevTime_003E5__2;

		[Token(Token = "0x400068B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		private ObjectBuilder.ProgressInfo _003Cinfo_003E5__3;

		[Token(Token = "0x400068C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
		private float _003CobjInitPerc_003E5__4;

		[Token(Token = "0x400068D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
		private GameObject _003CnewObj_003E5__5;

		[Token(Token = "0x400068E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
		private float _003CinitProgress_003E5__6;

		[Token(Token = "0x400068F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x84")]
		private int _003Ccount_003E5__7;

		[Token(Token = "0x4000690")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
		private List<MaterialData>.Enumerator _003C_003E7__wrap7;

		[Token(Token = "0x4000691")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
		private MaterialData _003Cmtl_003E5__9;

		[Token(Token = "0x4000692")]
		[Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x60007FE")]
		[Address(RVA = "0x24742B0", Offset = "0x24702B0", VA = "0x24742B0", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x60007FF")]
		[Address(RVA = "0x2475778", Offset = "0x2471778", VA = "0x2475778", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[Token(Token = "0x200010D")]
	[CompilerGenerated]
	private sealed class _003CNetworkedBuildWebGL_003Ed__45 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000693")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000694")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000695")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Loader _003C_003E4__this;

		[Token(Token = "0x4000696")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string diffuseTexURL;

		[Token(Token = "0x4000697")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public string bumpTexURL;

		[Token(Token = "0x4000698")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public string specularTexURL;

		[Token(Token = "0x4000699")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public string opacityTexURL;

		[Token(Token = "0x400069A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		public string objName;

		[Token(Token = "0x400069B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		public Transform parentTransform;

		[Token(Token = "0x400069C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		public string objURL;

		[Token(Token = "0x400069D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		private float _003CprevTime_003E5__2;

		[Token(Token = "0x400069E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x64")]
		private int _003Ccount_003E5__3;

		[Token(Token = "0x400069F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		private List<MaterialData>.Enumerator _003C_003E7__wrap3;

		[Token(Token = "0x40006A0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
		private MaterialData _003Cmtl_003E5__5;

		[Token(Token = "0x17000066")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000804")]
			[Address(RVA = "0x2476528", Offset = "0x2472528", VA = "0x2476528", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000067")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000806")]
			[Address(RVA = "0x2476570", Offset = "0x2472570", VA = "0x2476570", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000800")]
		[Address(RVA = "0x24757E8", Offset = "0x24717E8", VA = "0x24757E8")]
		[DebuggerHidden]
		public _003CNetworkedBuildWebGL_003Ed__45(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000801")]
		[Address(RVA = "0x2475818", Offset = "0x2471818", VA = "0x2475818", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000802")]
		[Address(RVA = "0x2475838", Offset = "0x2471838", VA = "0x2475838", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000803")]
		[Address(RVA = "0x24764D0", Offset = "0x24724D0", VA = "0x24764D0")]
		private void _003C_003Em__Finally1()
		{
		}

		[Token(Token = "0x6000805")]
		[Address(RVA = "0x2476534", Offset = "0x2472534", VA = "0x2476534", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x40005F6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static LoadingProgress totalProgress;

	[Token(Token = "0x40005F7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	public ImportOptions buildOptions;

	[Token(Token = "0x40005F8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	public PolyfewRuntime.ReferencedNumeric<float> individualProgress;

	[Token(Token = "0x40005F9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	protected static float LOAD_PHASE_PERC;

	[Token(Token = "0x40005FA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC")]
	protected static float TEXTURE_PHASE_PERC;

	[Token(Token = "0x40005FB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	protected static float MATERIAL_PHASE_PERC;

	[Token(Token = "0x40005FC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
	protected static float BUILD_PHASE_PERC;

	[Token(Token = "0x40005FD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	protected static Dictionary<string, GameObject> loadedModels;

	[Token(Token = "0x40005FE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	protected static Dictionary<string, int> instanceCount;

	[Token(Token = "0x40005FF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	protected DataSet dataSet;

	[Token(Token = "0x4000600")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	protected ObjectBuilder objectBuilder;

	[Token(Token = "0x4000601")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	protected List<MaterialData> materialData;

	[Token(Token = "0x4000602")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	protected SingleLoadingProgress objLoadingProgress;

	[Token(Token = "0x4000603")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	protected Stats loadStats;

	[Token(Token = "0x4000604")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	private Texture2D loadedTexture;

	[Token(Token = "0x4000605")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
	[CompilerGenerated]
	private Action<GameObject, string> m_ModelCreated;

	[Token(Token = "0x4000606")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
	[CompilerGenerated]
	private Action<GameObject, string> m_ModelLoaded;

	[Token(Token = "0x4000607")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
	[CompilerGenerated]
	private Action<string> m_ModelError;

	[Token(Token = "0x17000057")]
	public bool ConvertVertAxis
	{
		[Token(Token = "0x60007A2")]
		[Address(RVA = "0x246D80C", Offset = "0x246980C", VA = "0x246D80C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60007A3")]
		[Address(RVA = "0x246D830", Offset = "0x2469830", VA = "0x246D830")]
		set
		{
		}
	}

	[Token(Token = "0x17000058")]
	public float Scaling
	{
		[Token(Token = "0x60007A4")]
		[Address(RVA = "0x246D8A8", Offset = "0x24698A8", VA = "0x246D8A8")]
		get
		{
			return default;
		}
		[Token(Token = "0x60007A5")]
		[Address(RVA = "0x246D8C4", Offset = "0x24698C4", VA = "0x246D8C4")]
		set
		{
		}
	}

	[Token(Token = "0x17000059")]
	protected abstract bool HasMaterialLibrary
	{
		[Token(Token = "0x60007A6")]
		get;
	}

	[Token(Token = "0x14000001")]
	public event Action<GameObject, string> ModelCreated
	{
		[Token(Token = "0x60007A7")]
		[Address(RVA = "0x246D940", Offset = "0x2469940", VA = "0x246D940")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60007A8")]
		[Address(RVA = "0x246D9F8", Offset = "0x24699F8", VA = "0x246D9F8")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000002")]
	public event Action<GameObject, string> ModelLoaded
	{
		[Token(Token = "0x60007A9")]
		[Address(RVA = "0x246DAB0", Offset = "0x2469AB0", VA = "0x246DAB0")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60007AA")]
		[Address(RVA = "0x246DB68", Offset = "0x2469B68", VA = "0x246DB68")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000003")]
	public event Action<string> ModelError
	{
		[Token(Token = "0x60007AB")]
		[Address(RVA = "0x246DC20", Offset = "0x2469C20", VA = "0x246DC20")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x60007AC")]
		[Address(RVA = "0x246DCD8", Offset = "0x2469CD8", VA = "0x246DCD8")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x60007AD")]
	[Address(RVA = "0x246DD90", Offset = "0x2469D90", VA = "0x246DD90")]
	public static GameObject GetModelByPath(string absolutePath)
	{
		return null;
	}

	[Token(Token = "0x60007AE")]
	[Address(RVA = "0x246DE70", Offset = "0x2469E70", VA = "0x246DE70")]
	[AsyncStateMachine(typeof(_003CLoad_003Ed__33))]
	public Task<GameObject> Load(string objName, string objAbsolutePath, Transform parentObj, string texturesFolderPath = "", string materialsFolderPath = "")
	{
		return null;
	}

	[Token(Token = "0x60007AF")]
	[Address(RVA = "0x246DF9C", Offset = "0x2469F9C", VA = "0x246DF9C")]
	[AsyncStateMachine(typeof(_003CLoadFromNetwork_003Ed__34))]
	public Task<GameObject> LoadFromNetwork(string objURL, string diffuseTexURL, string bumpTexURL, string specularTexURL, string opacityTexURL, string materialURL, string objName)
	{
		return null;
	}

	[Token(Token = "0x60007B0")]
	[Address(RVA = "0x246E0E0", Offset = "0x246A0E0", VA = "0x246E0E0")]
	[IteratorStateMachine(typeof(_003CLoadFromNetworkWebGL_003Ed__35))]
	public IEnumerator LoadFromNetworkWebGL(string objURL, string diffuseTexURL, string bumpTexURL, string specularTexURL, string opacityTexURL, string materialURL, string objName, Action<GameObject> OnSuccess, Action<Exception> OnError)
	{
		return null;
	}

	[Token(Token = "0x60007B1")]
	public abstract string[] ParseTexturePaths(string absolutePath);

	[Token(Token = "0x60007B2")]
	protected abstract Task LoadModelFile(string absolutePath, string texturesFolderPath = "", string materialsFolderPath = "");

	[Token(Token = "0x60007B3")]
	protected abstract Task LoadModelFileNetworked(string objURL);

	[Token(Token = "0x60007B4")]
	protected abstract IEnumerator LoadModelFileNetworkedWebGL(string objURL, Action<Exception> OnError);

	[Token(Token = "0x60007B5")]
	protected abstract Task LoadMaterialLibrary(string absolutePath, string materialsFolderPath = "");

	[Token(Token = "0x60007B6")]
	protected abstract Task LoadMaterialLibrary(string materialURL);

	[Token(Token = "0x60007B7")]
	protected abstract IEnumerator LoadMaterialLibraryWebGL(string materialURL);

	[Token(Token = "0x60007B8")]
	[Address(RVA = "0x246E1AC", Offset = "0x246A1AC", VA = "0x246E1AC")]
	[AsyncStateMachine(typeof(_003CBuild_003Ed__43))]
	protected Task Build(string absolutePath, string objName, Transform parentTransform, string texturesFolderPath = "")
	{
		return null;
	}

	[Token(Token = "0x60007B9")]
	[Address(RVA = "0x246E2A4", Offset = "0x246A2A4", VA = "0x246E2A4")]
	[AsyncStateMachine(typeof(_003CNetworkedBuild_003Ed__44))]
	protected Task NetworkedBuild(Transform parentTransform, string objName, string objURL, string diffuseTexURL, string bumpTexURL, string specularTexURL, string opacityTexURL)
	{
		return null;
	}

	[Token(Token = "0x60007BA")]
	[Address(RVA = "0x246E3B8", Offset = "0x246A3B8", VA = "0x246E3B8")]
	[IteratorStateMachine(typeof(_003CNetworkedBuildWebGL_003Ed__45))]
	protected IEnumerator NetworkedBuildWebGL(Transform parentTransform, string objName, string objURL, string diffuseTexURL, string bumpTexURL, string specularTexURL, string opacityTexURL)
	{
		return null;
	}

	[Token(Token = "0x60007BB")]
	[Address(RVA = "0x246E470", Offset = "0x246A470", VA = "0x246E470")]
	protected string GetDirName(string absolutePath)
	{
		return null;
	}

	[Token(Token = "0x60007BC")]
	[Address(RVA = "0x246E5E0", Offset = "0x246A5E0", VA = "0x246E5E0", Slot = "12")]
	protected virtual void OnLoaded(GameObject obj, string absolutePath)
	{
	}

	[Token(Token = "0x60007BD")]
	[Address(RVA = "0x246E8B0", Offset = "0x246A8B0", VA = "0x246E8B0", Slot = "13")]
	protected virtual void OnCreated(GameObject obj, string absolutePath)
	{
	}

	[Token(Token = "0x60007BE")]
	[Address(RVA = "0x246E988", Offset = "0x246A988", VA = "0x246E988", Slot = "14")]
	protected virtual void OnLoadFailed(string absolutePath)
	{
	}

	[Token(Token = "0x60007BF")]
	[Address(RVA = "0x246E9A8", Offset = "0x246A9A8", VA = "0x246E9A8")]
	private string GetTextureUrl(string basePath, string texturePath)
	{
		return null;
	}

	[Token(Token = "0x60007C0")]
	[Address(RVA = "0x246EB58", Offset = "0x246AB58", VA = "0x246EB58")]
	[AsyncStateMachine(typeof(_003CLoadMaterialTexture_003Ed__51))]
	private Task LoadMaterialTexture(string basePath, string path, string texturesFolderPath = "")
	{
		return null;
	}

	[Token(Token = "0x60007C1")]
	[Address(RVA = "0x246EC48", Offset = "0x246AC48", VA = "0x246EC48")]
	[AsyncStateMachine(typeof(_003CLoadMaterialTexture_003Ed__52))]
	private Task LoadMaterialTexture(string textureURL)
	{
		return null;
	}

	[Token(Token = "0x60007C2")]
	[Address(RVA = "0x246ED1C", Offset = "0x246AD1C", VA = "0x246ED1C")]
	[IteratorStateMachine(typeof(_003CLoadMaterialTextureWebGL_003Ed__53))]
	private IEnumerator LoadMaterialTextureWebGL(string textureURL)
	{
		return null;
	}

	[Token(Token = "0x60007C3")]
	[Address(RVA = "0x246ED98", Offset = "0x246AD98", VA = "0x246ED98")]
	private Texture2D LoadTexture(UnityWebRequest loader)
	{
		return null;
	}

	[Token(Token = "0x60007C4")]
	[Address(RVA = "0x246F074", Offset = "0x246B074", VA = "0x246F074")]
	[IteratorStateMachine(typeof(_003CDownloadFile_003Ed__57))]
	public IEnumerator DownloadFile(string url, PolyfewRuntime.ReferencedNumeric<float> downloadProgress, Action<byte[]> DownloadComplete, Action<string> OnError)
	{
		return null;
	}

	[Token(Token = "0x60007C5")]
	[Address(RVA = "0x246F10C", Offset = "0x246B10C", VA = "0x246F10C")]
	[IteratorStateMachine(typeof(_003CGetProgress_003Ed__58))]
	private IEnumerator GetProgress(UnityWebRequest webrequest, PolyfewRuntime.ReferencedNumeric<float> downloadProgress)
	{
		return null;
	}

	[Token(Token = "0x60007C6")]
	[Address(RVA = "0x246F188", Offset = "0x246B188", VA = "0x246F188")]
	[IteratorStateMachine(typeof(_003CDownloadFileWebGL_003Ed__59))]
	public IEnumerator DownloadFileWebGL(string url, PolyfewRuntime.ReferencedNumeric<float> downloadProgress, Action<string> DownloadComplete, Action<string> OnError)
	{
		return null;
	}

	[Token(Token = "0x60007C7")]
	[Address(RVA = "0x246F220", Offset = "0x246B220", VA = "0x246F220")]
	[IteratorStateMachine(typeof(_003CDownloadTexFileWebGL_003Ed__60))]
	public IEnumerator DownloadTexFileWebGL(string url, PolyfewRuntime.ReferencedNumeric<float> downloadProgress, Action<Texture2D> DownloadComplete, Action<string> OnError)
	{
		return null;
	}

	[Token(Token = "0x60007C8")]
	[Address(RVA = "0x246F2B8", Offset = "0x246B2B8", VA = "0x246F2B8")]
	protected Loader()
	{
	}
}
