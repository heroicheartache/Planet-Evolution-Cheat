using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Networking;

namespace BrainFailProductions.PolyFew.AsImpL;

[Token(Token = "0x200010E")]
public class LoaderObj : Loader
{
	[Token(Token = "0x200010F")]
	private class BumpParamDef
	{
		[Token(Token = "0x40006A3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public string optionName;

		[Token(Token = "0x40006A4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public string valueType;

		[Token(Token = "0x40006A5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public int valueNumMin;

		[Token(Token = "0x40006A6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		public int valueNumMax;

		[Token(Token = "0x600081A")]
		[Address(RVA = "0x2479680", Offset = "0x2475680", VA = "0x2479680")]
		public BumpParamDef(string name, string type, int numMin, int numMax)
		{
		}
	}

	[Token(Token = "0x2000110")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		[Token(Token = "0x40006A7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public bool isWorking;

		[Token(Token = "0x40006A8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public byte[] downloadedBytes;

		[Token(Token = "0x40006A9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Exception ex;

		[Token(Token = "0x600081B")]
		[Address(RVA = "0x24797D8", Offset = "0x24757D8", VA = "0x24797D8")]
		public _003C_003Ec__DisplayClass4_0()
		{
		}

		[Token(Token = "0x600081C")]
		[Address(RVA = "0x24797E4", Offset = "0x24757E4", VA = "0x24797E4")]
		internal void _003CLoadModelFileNetworked_003Eb__0(byte[] bytes)
		{
		}

		[Token(Token = "0x600081D")]
		[Address(RVA = "0x24797F4", Offset = "0x24757F4", VA = "0x24797F4")]
		internal void _003CLoadModelFileNetworked_003Eb__1(string error)
		{
		}
	}

	[Token(Token = "0x2000111")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		[Token(Token = "0x40006AA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public bool isWorking;

		[Token(Token = "0x40006AB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public LoaderObj _003C_003E4__this;

		[Token(Token = "0x40006AC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Exception ex;

		[Token(Token = "0x40006AD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public Action<Exception> OnError;

		[Token(Token = "0x600081E")]
		[Address(RVA = "0x24798D0", Offset = "0x24758D0", VA = "0x24798D0")]
		public _003C_003Ec__DisplayClass5_0()
		{
		}

		[Token(Token = "0x600081F")]
		[Address(RVA = "0x24798DC", Offset = "0x24758DC", VA = "0x24798DC")]
		internal void _003CLoadModelFileNetworkedWebGL_003Eb__0(string text)
		{
		}

		[Token(Token = "0x6000820")]
		[Address(RVA = "0x2479900", Offset = "0x2475900", VA = "0x2479900")]
		internal void _003CLoadModelFileNetworkedWebGL_003Eb__1(string error)
		{
		}
	}

	[Token(Token = "0x2000112")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		[Token(Token = "0x40006AE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public bool isWorking;

		[Token(Token = "0x40006AF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public byte[] downloadedBytes;

		[Token(Token = "0x6000821")]
		[Address(RVA = "0x2479A0C", Offset = "0x2475A0C", VA = "0x2479A0C")]
		public _003C_003Ec__DisplayClass7_0()
		{
		}

		[Token(Token = "0x6000822")]
		[Address(RVA = "0x2479A18", Offset = "0x2475A18", VA = "0x2479A18")]
		internal void _003CLoadMaterialLibrary_003Eb__0(byte[] bytes)
		{
		}

		[Token(Token = "0x6000823")]
		[Address(RVA = "0x2479A28", Offset = "0x2475A28", VA = "0x2479A28")]
		internal void _003CLoadMaterialLibrary_003Eb__1(string error)
		{
		}
	}

	[Token(Token = "0x2000113")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		[Token(Token = "0x40006B0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public bool isWorking;

		[Token(Token = "0x40006B1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public LoaderObj _003C_003E4__this;

		[Token(Token = "0x6000824")]
		[Address(RVA = "0x2479B00", Offset = "0x2475B00", VA = "0x2479B00")]
		public _003C_003Ec__DisplayClass8_0()
		{
		}

		[Token(Token = "0x6000825")]
		[Address(RVA = "0x2479B0C", Offset = "0x2475B0C", VA = "0x2479B0C")]
		internal void _003CLoadMaterialLibraryWebGL_003Eb__0(string text)
		{
		}

		[Token(Token = "0x6000826")]
		[Address(RVA = "0x2479B30", Offset = "0x2475B30", VA = "0x2479B30")]
		internal void _003CLoadMaterialLibraryWebGL_003Eb__1(string error)
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x2000114")]
	[CompilerGenerated]
	private struct _003CLoadMaterialLibrary_003Ed__6 : IAsyncStateMachine
	{
		[Token(Token = "0x40006B2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40006B3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40006B4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public LoaderObj _003C_003E4__this;

		[Token(Token = "0x40006B5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string absolutePath;

		[Token(Token = "0x40006B6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public string materialsFolderPath;

		[Token(Token = "0x40006B7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		private StreamReader _003Csr_003E5__2;

		[Token(Token = "0x40006B8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		private TaskAwaiter<string> _003C_003Eu__1;

		[Token(Token = "0x6000827")]
		[Address(RVA = "0x2479C08", Offset = "0x2475C08", VA = "0x2479C08", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x6000828")]
		[Address(RVA = "0x247A2F8", Offset = "0x24762F8", VA = "0x247A2F8", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x2000115")]
	[CompilerGenerated]
	private struct _003CLoadMaterialLibrary_003Ed__7 : IAsyncStateMachine
	{
		[Token(Token = "0x40006B9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40006BA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40006BB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public LoaderObj _003C_003E4__this;

		[Token(Token = "0x40006BC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string materialURL;

		[Token(Token = "0x40006BD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private _003C_003Ec__DisplayClass7_0 _003C_003E8__1;

		[Token(Token = "0x40006BE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x40006BF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		private StreamReader _003Csr_003E5__2;

		[Token(Token = "0x40006C0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private TaskAwaiter<string> _003C_003Eu__2;

		[Token(Token = "0x6000829")]
		[Address(RVA = "0x247A368", Offset = "0x2476368", VA = "0x247A368", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x600082A")]
		[Address(RVA = "0x247ACC4", Offset = "0x2476CC4", VA = "0x247ACC4", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[Token(Token = "0x2000116")]
	[CompilerGenerated]
	private sealed class _003CLoadMaterialLibraryWebGL_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40006C1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40006C2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40006C3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public LoaderObj _003C_003E4__this;

		[Token(Token = "0x40006C4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string materialURL;

		[Token(Token = "0x40006C5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private _003C_003Ec__DisplayClass8_0 _003C_003E8__1;

		[Token(Token = "0x17000069")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600082E")]
			[Address(RVA = "0x247AFF0", Offset = "0x2476FF0", VA = "0x247AFF0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700006A")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000830")]
			[Address(RVA = "0x247B038", Offset = "0x2477038", VA = "0x247B038", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600082B")]
		[Address(RVA = "0x2477DF8", Offset = "0x2473DF8", VA = "0x2477DF8")]
		[DebuggerHidden]
		public _003CLoadMaterialLibraryWebGL_003Ed__8(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600082C")]
		[Address(RVA = "0x247AD34", Offset = "0x2476D34", VA = "0x247AD34", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600082D")]
		[Address(RVA = "0x247AD3C", Offset = "0x2476D3C", VA = "0x247AD3C", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600082F")]
		[Address(RVA = "0x247AFFC", Offset = "0x2476FFC", VA = "0x247AFFC", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x2000117")]
	[CompilerGenerated]
	private struct _003CLoadModelFile_003Ed__3 : IAsyncStateMachine
	{
		[Token(Token = "0x40006C6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40006C7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40006C8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public string absolutePath;

		[Token(Token = "0x40006C9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public LoaderObj _003C_003E4__this;

		[Token(Token = "0x40006CA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private StreamReader _003Csr_003E5__2;

		[Token(Token = "0x40006CB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		private TaskAwaiter<string> _003C_003Eu__1;

		[Token(Token = "0x6000831")]
		[Address(RVA = "0x247B044", Offset = "0x2477044", VA = "0x247B044", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x6000832")]
		[Address(RVA = "0x247B5B0", Offset = "0x24775B0", VA = "0x247B5B0", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x2000118")]
	[CompilerGenerated]
	private struct _003CLoadModelFileNetworked_003Ed__4 : IAsyncStateMachine
	{
		[Token(Token = "0x40006CC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x40006CD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x40006CE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public LoaderObj _003C_003E4__this;

		[Token(Token = "0x40006CF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string objURL;

		[Token(Token = "0x40006D0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private _003C_003Ec__DisplayClass4_0 _003C_003E8__1;

		[Token(Token = "0x40006D1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x40006D2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		private StreamReader _003Csr_003E5__2;

		[Token(Token = "0x40006D3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private TaskAwaiter<string> _003C_003Eu__2;

		[Token(Token = "0x6000833")]
		[Address(RVA = "0x247B620", Offset = "0x2477620", VA = "0x247B620", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x6000834")]
		[Address(RVA = "0x247C0E8", Offset = "0x24780E8", VA = "0x247C0E8", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[Token(Token = "0x2000119")]
	[CompilerGenerated]
	private sealed class _003CLoadModelFileNetworkedWebGL_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40006D4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40006D5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40006D6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public LoaderObj _003C_003E4__this;

		[Token(Token = "0x40006D7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public Action<Exception> OnError;

		[Token(Token = "0x40006D8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public string objURL;

		[Token(Token = "0x40006D9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		private _003C_003Ec__DisplayClass5_0 _003C_003E8__1;

		[Token(Token = "0x1700006B")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000838")]
			[Address(RVA = "0x247C70C", Offset = "0x247870C", VA = "0x247C70C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700006C")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600083A")]
			[Address(RVA = "0x247C754", Offset = "0x2478754", VA = "0x247C754", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000835")]
		[Address(RVA = "0x2477BA0", Offset = "0x2473BA0", VA = "0x2477BA0")]
		[DebuggerHidden]
		public _003CLoadModelFileNetworkedWebGL_003Ed__5(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000836")]
		[Address(RVA = "0x247C158", Offset = "0x2478158", VA = "0x247C158", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000837")]
		[Address(RVA = "0x247C160", Offset = "0x2478160", VA = "0x247C160", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000839")]
		[Address(RVA = "0x247C718", Offset = "0x2478718", VA = "0x247C718", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x200011A")]
	[CompilerGenerated]
	private sealed class _003CLoadOrDownloadText_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40006DA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40006DB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40006DC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public LoaderObj _003C_003E4__this;

		[Token(Token = "0x40006DD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string url;

		[Token(Token = "0x40006DE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public bool notifyErrors;

		[Token(Token = "0x40006DF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		private UnityWebRequest _003Cuwr_003E5__2;

		[Token(Token = "0x1700006D")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600083E")]
			[Address(RVA = "0x247C8A0", Offset = "0x24788A0", VA = "0x247C8A0", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700006E")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000840")]
			[Address(RVA = "0x247C8E8", Offset = "0x24788E8", VA = "0x247C8E8", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600083B")]
		[Address(RVA = "0x2479748", Offset = "0x2475748", VA = "0x2479748")]
		[DebuggerHidden]
		public _003CLoadOrDownloadText_003Ed__20(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600083C")]
		[Address(RVA = "0x247C760", Offset = "0x2478760", VA = "0x247C760", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600083D")]
		[Address(RVA = "0x247C768", Offset = "0x2478768", VA = "0x247C768", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600083F")]
		[Address(RVA = "0x247C8AC", Offset = "0x24788AC", VA = "0x247C8AC", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x40006A1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
	private string mtlLib;

	[Token(Token = "0x40006A2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x98")]
	private string loadedText;

	[Token(Token = "0x17000068")]
	protected override bool HasMaterialLibrary
	{
		[Token(Token = "0x6000813")]
		[Address(RVA = "0x2478BB4", Offset = "0x2474BB4", VA = "0x2478BB4", Slot = "4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000807")]
	[Address(RVA = "0x247657C", Offset = "0x247257C", VA = "0x247657C", Slot = "5")]
	public override string[] ParseTexturePaths(string absolutePath)
	{
		return null;
	}

	[Token(Token = "0x6000808")]
	[Address(RVA = "0x2477978", Offset = "0x2473978", VA = "0x2477978", Slot = "6")]
	[AsyncStateMachine(typeof(_003CLoadModelFile_003Ed__3))]
	protected override Task LoadModelFile(string absolutePath, string texturesFolderPath = "", string materialsFolderPath = "")
	{
		return null;
	}

	[Token(Token = "0x6000809")]
	[Address(RVA = "0x2477A4C", Offset = "0x2473A4C", VA = "0x2477A4C", Slot = "7")]
	[AsyncStateMachine(typeof(_003CLoadModelFileNetworked_003Ed__4))]
	protected override Task LoadModelFileNetworked(string objURL)
	{
		return null;
	}

	[Token(Token = "0x600080A")]
	[Address(RVA = "0x2477B24", Offset = "0x2473B24", VA = "0x2477B24", Slot = "8")]
	[IteratorStateMachine(typeof(_003CLoadModelFileNetworkedWebGL_003Ed__5))]
	protected override IEnumerator LoadModelFileNetworkedWebGL(string objURL, Action<Exception> OnError)
	{
		return null;
	}

	[Token(Token = "0x600080B")]
	[Address(RVA = "0x2477BD0", Offset = "0x2473BD0", VA = "0x2477BD0", Slot = "9")]
	[AsyncStateMachine(typeof(_003CLoadMaterialLibrary_003Ed__6))]
	protected override Task LoadMaterialLibrary(string absolutePath, string materialsFolderPath = "")
	{
		return null;
	}

	[Token(Token = "0x600080C")]
	[Address(RVA = "0x2477CAC", Offset = "0x2473CAC", VA = "0x2477CAC", Slot = "10")]
	[AsyncStateMachine(typeof(_003CLoadMaterialLibrary_003Ed__7))]
	protected override Task LoadMaterialLibrary(string materialURL)
	{
		return null;
	}

	[Token(Token = "0x600080D")]
	[Address(RVA = "0x2477D84", Offset = "0x2473D84", VA = "0x2477D84", Slot = "11")]
	[IteratorStateMachine(typeof(_003CLoadMaterialLibraryWebGL_003Ed__8))]
	protected override IEnumerator LoadMaterialLibraryWebGL(string materialURL)
	{
		return null;
	}

	[Token(Token = "0x600080E")]
	[Address(RVA = "0x2477E28", Offset = "0x2473E28", VA = "0x2477E28")]
	private void GetFaceIndicesByOneFaceLine(DataSet.FaceIndices[] faces, string[] p, bool isFaceIndexPlus)
	{
	}

	[Token(Token = "0x600080F")]
	[Address(RVA = "0x24781FC", Offset = "0x24741FC", VA = "0x24781FC")]
	private Vector3 ConvertVec3(float x, float y, float z)
	{
		return default;
	}

	[Token(Token = "0x6000810")]
	[Address(RVA = "0x2478294", Offset = "0x2474294", VA = "0x2478294")]
	private float ParseFloat(string floatString)
	{
		return default;
	}

	[Token(Token = "0x6000811")]
	[Address(RVA = "0x2478318", Offset = "0x2474318", VA = "0x2478318")]
	protected void ParseGeometryData(string objDataText)
	{
	}

	[Token(Token = "0x6000812")]
	[Address(RVA = "0x24769C4", Offset = "0x24729C4", VA = "0x24769C4")]
	private string ParseMaterialLibName(string path)
	{
		return null;
	}

	[Token(Token = "0x6000814")]
	[Address(RVA = "0x2478BC8", Offset = "0x2474BC8", VA = "0x2478BC8")]
	private void ParseMaterialData(string data)
	{
	}

	[Token(Token = "0x6000815")]
	[Address(RVA = "0x2476B1C", Offset = "0x2472B1C", VA = "0x2476B1C")]
	private void ParseMaterialData(string[] lines, List<MaterialData> mtlData)
	{
	}

	[Token(Token = "0x6000816")]
	[Address(RVA = "0x2478D40", Offset = "0x2474D40", VA = "0x2478D40")]
	private void ParseBumpParameters(string[] param, MaterialData mtlData)
	{
	}

	[Token(Token = "0x6000817")]
	[Address(RVA = "0x2478CC0", Offset = "0x2474CC0", VA = "0x2478CC0")]
	private Color StringsToColor(string[] p)
	{
		return default;
	}

	[Token(Token = "0x6000818")]
	[Address(RVA = "0x24796C8", Offset = "0x24756C8", VA = "0x24796C8")]
	[IteratorStateMachine(typeof(_003CLoadOrDownloadText_003Ed__20))]
	private IEnumerator LoadOrDownloadText(string url, bool notifyErrors = true)
	{
		return null;
	}

	[Token(Token = "0x6000819")]
	[Address(RVA = "0x2479778", Offset = "0x2475778", VA = "0x2479778")]
	public LoaderObj()
	{
	}
}
