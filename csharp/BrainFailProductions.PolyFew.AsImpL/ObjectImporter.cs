using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using BrainFailProductions.PolyFewRuntime;
using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFew.AsImpL;

[Token(Token = "0x2000121")]
public class ObjectImporter : MonoBehaviour
{
	[Token(Token = "0x2000122")]
	private enum ImportPhase
	{
		[Token(Token = "0x400070C")]
		Idle,
		[Token(Token = "0x400070D")]
		TextureImport,
		[Token(Token = "0x400070E")]
		ObjLoad,
		[Token(Token = "0x400070F")]
		AssetBuild,
		[Token(Token = "0x4000710")]
		Done
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x2000123")]
	[CompilerGenerated]
	private struct _003CImportModelAsync_003Ed__31 : IAsyncStateMachine
	{
		[Token(Token = "0x4000711")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000712")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<GameObject> _003C_003Et__builder;

		[Token(Token = "0x4000713")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public ObjectImporter _003C_003E4__this;

		[Token(Token = "0x4000714")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string filePath;

		[Token(Token = "0x4000715")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public ImportOptions options;

		[Token(Token = "0x4000716")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public string objName;

		[Token(Token = "0x4000717")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public Transform parentObj;

		[Token(Token = "0x4000718")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		public string texturesFolderPath;

		[Token(Token = "0x4000719")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		public string materialsFolderPath;

		[Token(Token = "0x400071A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		private TaskAwaiter<GameObject> _003C_003Eu__1;

		[Token(Token = "0x6000866")]
		[Address(RVA = "0x247F324", Offset = "0x247B324", VA = "0x247F324", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x6000867")]
		[Address(RVA = "0x247F884", Offset = "0x247B884", VA = "0x247F884", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x2000124")]
	[CompilerGenerated]
	private struct _003CImportModelFromNetwork_003Ed__32 : IAsyncStateMachine
	{
		[Token(Token = "0x400071B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400071C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder<GameObject> _003C_003Et__builder;

		[Token(Token = "0x400071D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public ObjectImporter _003C_003E4__this;

		[Token(Token = "0x400071E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public ImportOptions options;

		[Token(Token = "0x400071F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public string objName;

		[Token(Token = "0x4000720")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public PolyfewRuntime.ReferencedNumeric<float> downloadProgress;

		[Token(Token = "0x4000721")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public string objURL;

		[Token(Token = "0x4000722")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		public string diffuseTexURL;

		[Token(Token = "0x4000723")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		public string bumpTexURL;

		[Token(Token = "0x4000724")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		public string specularTexURL;

		[Token(Token = "0x4000725")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		public string opacityTexURL;

		[Token(Token = "0x4000726")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		public string materialURL;

		[Token(Token = "0x4000727")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
		private TaskAwaiter<GameObject> _003C_003Eu__1;

		[Token(Token = "0x6000868")]
		[Address(RVA = "0x247F908", Offset = "0x247B908", VA = "0x247F908", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x6000869")]
		[Address(RVA = "0x247FE9C", Offset = "0x247BE9C", VA = "0x247FE9C", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[Token(Token = "0x40006FB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static PolyfewRuntime.ReferencedNumeric<float> downloadProgress;

	[Token(Token = "0x40006FC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	public static int activeDownloads;

	[Token(Token = "0x40006FD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC")]
	private static float objDownloadProgress;

	[Token(Token = "0x40006FE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private static float textureDownloadProgress;

	[Token(Token = "0x40006FF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
	private static float materialDownloadProgress;

	[Token(Token = "0x4000700")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public static bool isException;

	[Token(Token = "0x4000701")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	protected int numTotalImports;

	[Token(Token = "0x4000702")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
	protected bool allLoaded;

	[Token(Token = "0x4000703")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	protected ImportOptions buildOptions;

	[Token(Token = "0x4000704")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	protected List<Loader> loaderList;

	[Token(Token = "0x4000705")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private ImportPhase importPhase;

	[Token(Token = "0x4000706")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	[CompilerGenerated]
	private Action m_ImportingStart;

	[Token(Token = "0x4000707")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	[CompilerGenerated]
	private Action m_ImportingComplete;

	[Token(Token = "0x4000708")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	[CompilerGenerated]
	private Action<GameObject, string> m_CreatedModel;

	[Token(Token = "0x4000709")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	[CompilerGenerated]
	private Action<GameObject, string> m_ImportedModel;

	[Token(Token = "0x400070A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	[CompilerGenerated]
	private Action<string> m_ImportError;

	[Token(Token = "0x17000070")]
	public int NumImportRequests
	{
		[Token(Token = "0x600085B")]
		[Address(RVA = "0x247E91C", Offset = "0x247A91C", VA = "0x247E91C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x14000004")]
	public event Action ImportingStart
	{
		[Token(Token = "0x6000851")]
		[Address(RVA = "0x247E23C", Offset = "0x247A23C", VA = "0x247E23C")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000852")]
		[Address(RVA = "0x247E2E0", Offset = "0x247A2E0", VA = "0x247E2E0")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000005")]
	public event Action ImportingComplete
	{
		[Token(Token = "0x6000853")]
		[Address(RVA = "0x247E384", Offset = "0x247A384", VA = "0x247E384")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000854")]
		[Address(RVA = "0x247E428", Offset = "0x247A428", VA = "0x247E428")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000006")]
	public event Action<GameObject, string> CreatedModel
	{
		[Token(Token = "0x6000855")]
		[Address(RVA = "0x247E4CC", Offset = "0x247A4CC", VA = "0x247E4CC")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000856")]
		[Address(RVA = "0x247E584", Offset = "0x247A584", VA = "0x247E584")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000007")]
	public event Action<GameObject, string> ImportedModel
	{
		[Token(Token = "0x6000857")]
		[Address(RVA = "0x247E63C", Offset = "0x247A63C", VA = "0x247E63C")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000858")]
		[Address(RVA = "0x247E6F4", Offset = "0x247A6F4", VA = "0x247E6F4")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000008")]
	public event Action<string> ImportError
	{
		[Token(Token = "0x6000859")]
		[Address(RVA = "0x247E7AC", Offset = "0x247A7AC", VA = "0x247E7AC")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x600085A")]
		[Address(RVA = "0x247E864", Offset = "0x247A864", VA = "0x247E864")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x6000850")]
	[Address(RVA = "0x247E174", Offset = "0x247A174", VA = "0x247E174")]
	public ObjectImporter()
	{
	}

	[Token(Token = "0x600085C")]
	[Address(RVA = "0x247E928", Offset = "0x247A928", VA = "0x247E928")]
	private Loader CreateLoader(string absolutePath, bool isNetwork = false)
	{
		return null;
	}

	[Token(Token = "0x600085D")]
	[Address(RVA = "0x247DF18", Offset = "0x2479F18", VA = "0x247DF18")]
	[AsyncStateMachine(typeof(_003CImportModelAsync_003Ed__31))]
	public Task<GameObject> ImportModelAsync(string objName, string filePath, Transform parentObj, ImportOptions options, string texturesFolderPath = "", string materialsFolderPath = "")
	{
		return null;
	}

	[Token(Token = "0x600085E")]
	[Address(RVA = "0x247EC14", Offset = "0x247AC14", VA = "0x247EC14")]
	[AsyncStateMachine(typeof(_003CImportModelFromNetwork_003Ed__32))]
	public Task<GameObject> ImportModelFromNetwork(string objURL, string objName, string diffuseTexURL, string bumpTexURL, string specularTexURL, string opacityTexURL, string materialURL, PolyfewRuntime.ReferencedNumeric<float> downloadProgress, ImportOptions options)
	{
		return null;
	}

	[Token(Token = "0x600085F")]
	[Address(RVA = "0x247ED60", Offset = "0x247AD60", VA = "0x247ED60")]
	public void ImportModelFromNetworkWebGL(string objURL, string objName, string diffuseTexURL, string bumpTexURL, string specularTexURL, string opacityTexURL, string materialURL, PolyfewRuntime.ReferencedNumeric<float> downloadProgress, ImportOptions options, Action<GameObject> OnSuccess, Action<Exception> OnError)
	{
	}

	[Token(Token = "0x6000860")]
	[Address(RVA = "0x247F078", Offset = "0x247B078", VA = "0x247F078", Slot = "4")]
	public virtual void UpdateStatus()
	{
	}

	[Token(Token = "0x6000861")]
	[Address(RVA = "0x247F294", Offset = "0x247B294", VA = "0x247F294", Slot = "5")]
	protected virtual void Update()
	{
	}

	[Token(Token = "0x6000862")]
	[Address(RVA = "0x247F2A4", Offset = "0x247B2A4", VA = "0x247F2A4", Slot = "6")]
	protected virtual void OnImportingComplete()
	{
	}

	[Token(Token = "0x6000863")]
	[Address(RVA = "0x247F2C4", Offset = "0x247B2C4", VA = "0x247F2C4", Slot = "7")]
	protected virtual void OnModelCreated(GameObject obj, string absolutePath)
	{
	}

	[Token(Token = "0x6000864")]
	[Address(RVA = "0x247F2E4", Offset = "0x247B2E4", VA = "0x247F2E4", Slot = "8")]
	protected virtual void OnImported(GameObject obj, string absolutePath)
	{
	}

	[Token(Token = "0x6000865")]
	[Address(RVA = "0x247F304", Offset = "0x247B304", VA = "0x247F304", Slot = "9")]
	protected virtual void OnImportError(string absolutePath)
	{
	}
}
