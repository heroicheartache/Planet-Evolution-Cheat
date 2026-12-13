using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using BrainFailProductions.PolyFew.AsImpL;
using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFewRuntime;

[Token(Token = "0x20000BC")]
public class UtilityServicesRuntime : MonoBehaviour
{
	[Token(Token = "0x20000BD")]
	public class OBJExporterImporter
	{
		[StructLayout(LayoutKind.Auto)]
		[Token(Token = "0x20000BF")]
		[CompilerGenerated]
		private struct _003CExportMeshToOBJ_003Ed__15 : IAsyncStateMachine
		{
			[Token(Token = "0x400046F")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
			public int _003C_003E1__state;

			[Token(Token = "0x4000470")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Token(Token = "0x4000471")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			public OBJExporterImporter _003C_003E4__this;

			[Token(Token = "0x4000472")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			public Mesh mesh;

			[Token(Token = "0x4000473")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
			public string exportPath;

			[Token(Token = "0x4000474")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
			private string _003CobjectName_003E5__2;

			[Token(Token = "0x4000475")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
			private StringBuilder _003Csb_003E5__3;

			[Token(Token = "0x4000476")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
			private int _003ClastIndex_003E5__4;

			[Token(Token = "0x4000477")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
			private int _003CfaceOrder_003E5__5;

			[Token(Token = "0x4000478")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
			private Vector3[] _003C_003E7__wrap5;

			[Token(Token = "0x4000479")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
			private int _003C_003E7__wrap6;

			[Token(Token = "0x400047A")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
			private Vector3 _003Cvx_003E5__8;

			[Token(Token = "0x400047B")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
			private TaskAwaiter _003C_003Eu__1;

			[Token(Token = "0x400047C")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
			private Vector2[] _003C_003E7__wrap8;

			[Token(Token = "0x400047D")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
			private Vector2 _003Cv_003E5__10;

			[Token(Token = "0x400047E")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
			private int[] _003Ctris_003E5__11;

			[Token(Token = "0x400047F")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
			private int _003Ct_003E5__12;

			[Token(Token = "0x60006B8")]
			[Address(RVA = "0x2458B24", Offset = "0x2454B24", VA = "0x2458B24", Slot = "4")]
			private void MoveNext()
			{
			}

			[Token(Token = "0x60006B9")]
			[Address(RVA = "0x2459ACC", Offset = "0x2455ACC", VA = "0x2459ACC", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[Token(Token = "0x20000C0")]
		[CompilerGenerated]
		private struct _003CImportFromLocalFileSystem_003Ed__20 : IAsyncStateMachine
		{
			[Token(Token = "0x4000480")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
			public int _003C_003E1__state;

			[Token(Token = "0x4000481")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
			public AsyncTaskMethodBuilder _003C_003Et__builder;

			[Token(Token = "0x4000482")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
			public string objPath;

			[Token(Token = "0x4000483")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			public string texturesFolderPath;

			[Token(Token = "0x4000484")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
			public string materialsFolderPath;

			[Token(Token = "0x4000485")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
			public PolyfewRuntime.OBJImportOptions importOptions;

			[Token(Token = "0x4000486")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
			public Action<GameObject> Callback;

			[Token(Token = "0x4000487")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
			private GameObject _003CobjectToPopulate_003E5__2;

			[Token(Token = "0x4000488")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
			private ObjectImporter _003CobjImporter_003E5__3;

			[Token(Token = "0x4000489")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
			private TaskAwaiter<GameObject> _003C_003Eu__1;

			[Token(Token = "0x60006BA")]
			[Address(RVA = "0x2459B3C", Offset = "0x2455B3C", VA = "0x2459B3C", Slot = "4")]
			private void MoveNext()
			{
			}

			[Token(Token = "0x60006BB")]
			[Address(RVA = "0x245A740", Offset = "0x2456740", VA = "0x245A740", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[Token(Token = "0x20000C1")]
		[CompilerGenerated]
		private struct _003CImportFromNetwork_003Ed__21 : IAsyncStateMachine
		{
			[Token(Token = "0x400048A")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
			public int _003C_003E1__state;

			[Token(Token = "0x400048B")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
			public AsyncVoidMethodBuilder _003C_003Et__builder;

			[Token(Token = "0x400048C")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			public string objURL;

			[Token(Token = "0x400048D")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
			public string diffuseTexURL;

			[Token(Token = "0x400048E")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
			public string materialURL;

			[Token(Token = "0x400048F")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
			public PolyfewRuntime.ReferencedNumeric<float> downloadProgress;

			[Token(Token = "0x4000490")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
			public PolyfewRuntime.OBJImportOptions importOptions;

			[Token(Token = "0x4000491")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
			public string objName;

			[Token(Token = "0x4000492")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
			public string bumpTexURL;

			[Token(Token = "0x4000493")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
			public string specularTexURL;

			[Token(Token = "0x4000494")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
			public string opacityTexURL;

			[Token(Token = "0x4000495")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
			public Action<GameObject> OnSuccess;

			[Token(Token = "0x4000496")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
			public Action<Exception> OnError;

			[Token(Token = "0x4000497")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
			private GameObject _003CobjectToPopulate_003E5__2;

			[Token(Token = "0x4000498")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
			private ObjectImporter _003CobjImporter_003E5__3;

			[Token(Token = "0x4000499")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
			private TaskAwaiter<GameObject> _003C_003Eu__1;

			[Token(Token = "0x60006BC")]
			[Address(RVA = "0x245A7B0", Offset = "0x24567B0", VA = "0x245A7B0", Slot = "4")]
			private void MoveNext()
			{
			}

			[Token(Token = "0x60006BD")]
			[Address(RVA = "0x245AD9C", Offset = "0x2456D9C", VA = "0x245AD9C", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[Token(Token = "0x20000C2")]
		[CompilerGenerated]
		private struct _003CImportFromNetworkWebGL_003Ed__22 : IAsyncStateMachine
		{
			[Token(Token = "0x400049A")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
			public int _003C_003E1__state;

			[Token(Token = "0x400049B")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
			public AsyncVoidMethodBuilder _003C_003Et__builder;

			[Token(Token = "0x400049C")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
			public Action<GameObject> OnSuccess;

			[Token(Token = "0x400049D")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
			public Action<Exception> OnError;

			[Token(Token = "0x400049E")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
			public string objURL;

			[Token(Token = "0x400049F")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
			public string diffuseTexURL;

			[Token(Token = "0x40004A0")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
			public string materialURL;

			[Token(Token = "0x40004A1")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
			public PolyfewRuntime.ReferencedNumeric<float> downloadProgress;

			[Token(Token = "0x40004A2")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
			public PolyfewRuntime.OBJImportOptions importOptions;

			[Token(Token = "0x40004A3")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
			public string objName;

			[Token(Token = "0x40004A4")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
			public string bumpTexURL;

			[Token(Token = "0x40004A5")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
			public string specularTexURL;

			[Token(Token = "0x40004A6")]
			[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
			public string opacityTexURL;

			[Token(Token = "0x60006BE")]
			[Address(RVA = "0x245ADAC", Offset = "0x2456DAC", VA = "0x245ADAC", Slot = "4")]
			private void MoveNext()
			{
			}

			[Token(Token = "0x60006BF")]
			[Address(RVA = "0x245B2C0", Offset = "0x24572C0", VA = "0x245B2C0", Slot = "5")]
			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}
		}

		[Token(Token = "0x4000462")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private bool applyPosition;

		[Token(Token = "0x4000463")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x11")]
		private bool applyRotation;

		[Token(Token = "0x4000464")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x12")]
		private bool applyScale;

		[Token(Token = "0x4000465")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x13")]
		private bool generateMaterials;

		[Token(Token = "0x4000466")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
		private bool exportTextures;

		[Token(Token = "0x4000467")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private string exportPath;

		[Token(Token = "0x4000468")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		private MeshFilter meshFilter;

		[Token(Token = "0x4000469")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		private Mesh meshToExport;

		[Token(Token = "0x400046A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private MeshRenderer meshRenderer;

		[Token(Token = "0x60006A7")]
		[Address(RVA = "0x245581C", Offset = "0x245181C", VA = "0x245581C")]
		public OBJExporterImporter()
		{
		}

		[Token(Token = "0x60006A8")]
		[Address(RVA = "0x24576A8", Offset = "0x24536A8", VA = "0x24576A8")]
		private void InitializeExporter(GameObject toExport, string exportPath, PolyfewRuntime.OBJExportOptions exportOptions)
		{
		}

		[Token(Token = "0x60006A9")]
		[Address(RVA = "0x2457A44", Offset = "0x2453A44", VA = "0x2457A44")]
		private void InitializeExporter(Mesh toExport, string exportPath)
		{
		}

		[Token(Token = "0x60006AA")]
		[Address(RVA = "0x2457C38", Offset = "0x2453C38", VA = "0x2457C38")]
		private Vector3 RotateAroundPoint(Vector3 point, Vector3 pivot, Quaternion angle)
		{
			return default;
		}

		[Token(Token = "0x60006AB")]
		[Address(RVA = "0x2457C90", Offset = "0x2453C90", VA = "0x2457C90")]
		private Vector3 MultiplyVec3s(Vector3 v1, Vector3 v2)
		{
			return default;
		}

		[Token(Token = "0x60006AC")]
		[Address(RVA = "0x2455834", Offset = "0x2451834", VA = "0x2455834")]
		public void ExportGameObjectToOBJ(GameObject toExport, string exportPath, [Optional] PolyfewRuntime.OBJExportOptions exportOptions, [Optional] Action OnSuccess)
		{
		}

		[Token(Token = "0x60006AD")]
		[Address(RVA = "0x2458390", Offset = "0x2454390", VA = "0x2458390")]
		[AsyncStateMachine(typeof(_003CExportMeshToOBJ_003Ed__15))]
		public Task ExportMeshToOBJ(Mesh mesh, string exportPath)
		{
			return null;
		}

		[Token(Token = "0x60006AE")]
		[Address(RVA = "0x2458474", Offset = "0x2454474", VA = "0x2458474")]
		private string TryExportTexture(string propertyName, Material m, string exportPath)
		{
			return null;
		}

		[Token(Token = "0x60006AF")]
		[Address(RVA = "0x2458598", Offset = "0x2454598", VA = "0x2458598")]
		private string ExportTexture(Texture2D t, string exportPath)
		{
			return null;
		}

		[Token(Token = "0x60006B0")]
		[Address(RVA = "0x2458294", Offset = "0x2454294", VA = "0x2458294")]
		private string ConstructOBJString(int index)
		{
			return null;
		}

		[Token(Token = "0x60006B1")]
		[Address(RVA = "0x2457CA4", Offset = "0x2453CA4", VA = "0x2457CA4")]
		private string MaterialToString(Material m)
		{
			return null;
		}

		[Token(Token = "0x60006B2")]
		[Address(RVA = "0x2456BB4", Offset = "0x2452BB4", VA = "0x2456BB4")]
		[AsyncStateMachine(typeof(_003CImportFromLocalFileSystem_003Ed__20))]
		public Task ImportFromLocalFileSystem(string objPath, string texturesFolderPath, string materialsFolderPath, Action<GameObject> Callback, [Optional] PolyfewRuntime.OBJImportOptions importOptions)
		{
			return null;
		}

		[Token(Token = "0x60006B3")]
		[Address(RVA = "0x2457024", Offset = "0x2453024", VA = "0x2457024")]
		[AsyncStateMachine(typeof(_003CImportFromNetwork_003Ed__21))]
		public void ImportFromNetwork(string objURL, string objName, string diffuseTexURL, string bumpTexURL, string specularTexURL, string opacityTexURL, string materialURL, PolyfewRuntime.ReferencedNumeric<float> downloadProgress, Action<GameObject> OnSuccess, Action<Exception> OnError, [Optional] PolyfewRuntime.OBJImportOptions importOptions)
		{
		}

		[Token(Token = "0x60006B4")]
		[Address(RVA = "0x2458904", Offset = "0x2454904", VA = "0x2458904")]
		[AsyncStateMachine(typeof(_003CImportFromNetworkWebGL_003Ed__22))]
		public void ImportFromNetworkWebGL(string objURL, string objName, string diffuseTexURL, string bumpTexURL, string specularTexURL, string opacityTexURL, string materialURL, PolyfewRuntime.ReferencedNumeric<float> downloadProgress, Action<GameObject> OnSuccess, Action<Exception> OnError, [Optional] PolyfewRuntime.OBJImportOptions importOptions)
		{
		}
	}

	[Token(Token = "0x600069F")]
	[Address(RVA = "0x2457124", Offset = "0x2453124", VA = "0x2457124")]
	public static Texture2D DuplicateTexture(Texture2D source)
	{
		return null;
	}

	[Token(Token = "0x60006A0")]
	[Address(RVA = "0x244F974", Offset = "0x244B974", VA = "0x244F974")]
	public static Renderer[] GetChildRenderersForCombining(GameObject forObject, bool skipInactiveChildObjects)
	{
		return null;
	}

	[Token(Token = "0x60006A1")]
	[Address(RVA = "0x244FBA0", Offset = "0x244BBA0", VA = "0x244FBA0")]
	public static MeshRenderer CreateStaticLevelRenderer(string name, Transform parentTransform, Transform originalTransform, Mesh mesh, Material[] materials)
	{
		return null;
	}

	[Token(Token = "0x60006A2")]
	[Address(RVA = "0x244FDF4", Offset = "0x244BDF4", VA = "0x244FDF4")]
	public static SkinnedMeshRenderer CreateSkinnedLevelRenderer(string name, Transform parentTransform, Transform originalTransform, Mesh mesh, Material[] materials, Transform rootBone, Transform[] bones)
	{
		return null;
	}

	[Token(Token = "0x60006A3")]
	[Address(RVA = "0x24572D0", Offset = "0x24532D0", VA = "0x24572D0")]
	private static void CollectChildRenderersForCombining(Transform transform, List<Renderer> resultRenderers, bool skipInactiveChildObjects)
	{
	}

	[Token(Token = "0x60006A4")]
	[Address(RVA = "0x24575AC", Offset = "0x24535AC", VA = "0x24575AC")]
	private static void ParentAndResetTransform(Transform transform, Transform parentTransform)
	{
	}

	[Token(Token = "0x60006A5")]
	[Address(RVA = "0x2457520", Offset = "0x2453520", VA = "0x2457520")]
	public static void ParentAndOffsetTransform(Transform transform, Transform parentTransform, Transform originalTransform)
	{
	}

	[Token(Token = "0x60006A6")]
	[Address(RVA = "0x245769C", Offset = "0x245369C", VA = "0x245769C")]
	public UtilityServicesRuntime()
	{
	}
}
