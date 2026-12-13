using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BrainFailProductions.PolyFew.AsImpL;
using BrainFailProductions.PolyFew.UnityMeshSimplifier;
using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFewRuntime;

[Token(Token = "0x20000A2")]
public class PolyfewRuntime : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20000A3")]
	public class ObjectMeshPairs : Dictionary<GameObject, MeshRendererPair>
	{
		[Token(Token = "0x600065F")]
		[Address(RVA = "0x244BA80", Offset = "0x2447A80", VA = "0x244BA80")]
		public ObjectMeshPairs()
		{
		}
	}

	[Token(Token = "0x20000A4")]
	public enum MeshCombineTarget
	{
		[Token(Token = "0x40003B4")]
		SkinnedAndStatic,
		[Token(Token = "0x40003B5")]
		StaticOnly,
		[Token(Token = "0x40003B6")]
		SkinnedOnly
	}

	[Serializable]
	[Token(Token = "0x20000A5")]
	public class MeshRendererPair
	{
		[Token(Token = "0x40003B7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public bool attachedToMeshFilter;

		[Token(Token = "0x40003B8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public Mesh mesh;

		[Token(Token = "0x6000660")]
		[Address(RVA = "0x244BADC", Offset = "0x2447ADC", VA = "0x244BADC")]
		public MeshRendererPair(bool attachedToMeshFilter, Mesh mesh)
		{
		}

		[Token(Token = "0x6000661")]
		[Address(RVA = "0x24528BC", Offset = "0x244E8BC", VA = "0x24528BC")]
		public void Destruct()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000A6")]
	public class CustomMeshActionStructure
	{
		[Token(Token = "0x40003B9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public MeshRendererPair meshRendererPair;

		[Token(Token = "0x40003BA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public GameObject gameObject;

		[Token(Token = "0x40003BB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Action action;

		[Token(Token = "0x6000662")]
		[Address(RVA = "0x2452958", Offset = "0x244E958", VA = "0x2452958")]
		public CustomMeshActionStructure(MeshRendererPair meshRendererPair, GameObject gameObject, Action action)
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000A7")]
	public class SimplificationOptions
	{
		[Token(Token = "0x40003BC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public float simplificationStrength;

		[Token(Token = "0x40003BD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
		public bool simplifyMeshLossless;

		[Token(Token = "0x40003BE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x15")]
		public bool enableSmartlinking;

		[Token(Token = "0x40003BF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x16")]
		public bool recalculateNormals;

		[Token(Token = "0x40003C0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x17")]
		public bool preserveUVSeamEdges;

		[Token(Token = "0x40003C1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public bool preserveUVFoldoverEdges;

		[Token(Token = "0x40003C2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x19")]
		public bool preserveBorderEdges;

		[Token(Token = "0x40003C3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x1A")]
		public bool regardPreservationSpheres;

		[Token(Token = "0x40003C4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public List<PreservationSphere> preservationSpheres;

		[Token(Token = "0x40003C5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public bool regardCurvature;

		[Token(Token = "0x40003C6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		public int maxIterations;

		[Token(Token = "0x40003C7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public float aggressiveness;

		[Token(Token = "0x40003C8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x34")]
		public bool useEdgeSort;

		[Token(Token = "0x6000663")]
		[Address(RVA = "0x245299C", Offset = "0x244E99C", VA = "0x245299C")]
		public SimplificationOptions()
		{
		}

		[Token(Token = "0x6000664")]
		[Address(RVA = "0x2452A34", Offset = "0x244EA34", VA = "0x2452A34")]
		public SimplificationOptions(float simplificationStrength, bool simplifyOptimal, bool enableSmartlink, bool recalculateNormals, bool preserveUVSeamEdges, bool preserveUVFoldoverEdges, bool preserveBorderEdges, bool regardToleranceSphere, List<PreservationSphere> preservationSpheres, bool regardCurvature, int maxIterations, float aggressiveness, bool useEdgeSort)
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000A8")]
	public class PreservationSphere
	{
		[Token(Token = "0x40003C9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public Vector3 worldPosition;

		[Token(Token = "0x40003CA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
		public float diameter;

		[Token(Token = "0x40003CB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public float preservationStrength;

		[Token(Token = "0x6000665")]
		[Address(RVA = "0x2452B9C", Offset = "0x244EB9C", VA = "0x2452B9C")]
		public PreservationSphere(Vector3 worldPosition, float diameter, float preservationStrength)
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000A9")]
	public class OBJImportOptions : ImportOptions
	{
		[Token(Token = "0x6000666")]
		[Address(RVA = "0x2452BFC", Offset = "0x244EBFC", VA = "0x2452BFC")]
		public OBJImportOptions()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000AA")]
	public class OBJExportOptions
	{
		[Token(Token = "0x40003CC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public readonly bool applyPosition;

		[Token(Token = "0x40003CD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x11")]
		public readonly bool applyRotation;

		[Token(Token = "0x40003CE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x12")]
		public readonly bool applyScale;

		[Token(Token = "0x40003CF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x13")]
		public readonly bool generateMaterials;

		[Token(Token = "0x40003D0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
		public readonly bool exportTextures;

		[Token(Token = "0x6000667")]
		[Address(RVA = "0x2452C08", Offset = "0x244EC08", VA = "0x2452C08")]
		public OBJExportOptions(bool applyPosition, bool applyRotation, bool applyScale, bool generateMaterials, bool exportTextures)
		{
		}
	}

	[Token(Token = "0x20000AB")]
	public class ReferencedNumeric<T> where T : struct, IComparable, IComparable<T>, IConvertible, IEquatable<T>, IFormattable
	{
		[Token(Token = "0x40003D1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		private T val;

		[Token(Token = "0x1700003D")]
		public T Value
		{
			[Token(Token = "0x6000668")]
			get
			{
				//IL_0002: Expected VT, but got Obj
				return (T)null;
			}
			[Token(Token = "0x6000669")]
			set
			{
			}
		}

		[Token(Token = "0x600066A")]
		public ReferencedNumeric(T value)
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000AC")]
	public class MaterialProperties
	{
		[Token(Token = "0x40003D2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public readonly int texArrIndex;

		[Token(Token = "0x40003D3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
		public readonly int matIndex;

		[Token(Token = "0x40003D4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public readonly string materialName;

		[Token(Token = "0x40003D5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public readonly Material originalMaterial;

		[Token(Token = "0x40003D6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public Color albedoTint;

		[Token(Token = "0x40003D7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public Vector4 uvTileOffset;

		[Token(Token = "0x40003D8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		public float normalIntensity;

		[Token(Token = "0x40003D9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
		public float occlusionIntensity;

		[Token(Token = "0x40003DA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		public float smoothnessIntensity;

		[Token(Token = "0x40003DB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x54")]
		public float glossMapScale;

		[Token(Token = "0x40003DC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		public float metalIntensity;

		[Token(Token = "0x40003DD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
		public Color emissionColor;

		[Token(Token = "0x40003DE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
		public Vector4 detailUVTileOffset;

		[Token(Token = "0x40003DF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
		public float alphaCutoff;

		[Token(Token = "0x40003E0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
		public Color specularColor;

		[Token(Token = "0x40003E1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
		public float detailNormalScale;

		[Token(Token = "0x40003E2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x94")]
		public float heightIntensity;

		[Token(Token = "0x40003E3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x98")]
		public readonly float uvSec;

		[Token(Token = "0x600066B")]
		[Address(RVA = "0x24520B0", Offset = "0x244E0B0", VA = "0x24520B0")]
		public MaterialProperties(int texArrIndex, int matIndex, string materialName, Material originalMaterial, Color albedoTint, Vector4 uvTileOffset, float normalIntensity, float occlusionIntensity, float smoothnessIntensity, float glossMapScale, float metalIntensity, Color emissionColor, Vector4 detailUVTileOffset, float alphaCutoff, Color specularColor, float detailNormalScale, float heightIntensity, float uvSec)
		{
		}

		[Token(Token = "0x600066C")]
		[Address(RVA = "0x2452338", Offset = "0x244E338", VA = "0x2452338")]
		public void BurnAttrToImg(ref Texture2D burnOn, int index, int textureArrayIndex)
		{
		}
	}

	[Token(Token = "0x20000B6")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass20_0
	{
		[Token(Token = "0x4000439")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public bool isWorking;

		[Token(Token = "0x400043A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public Action<GameObject> OnSuccess;

		[Token(Token = "0x6000692")]
		[Address(RVA = "0x245537C", Offset = "0x245137C", VA = "0x245537C")]
		public _003C_003Ec__DisplayClass20_0()
		{
		}

		[Token(Token = "0x6000693")]
		[Address(RVA = "0x2455388", Offset = "0x2451388", VA = "0x2455388")]
		internal void _003CImportOBJFromFileSystem_003Eb__0(GameObject importedObject)
		{
		}
	}

	[Token(Token = "0x20000B7")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass21_0
	{
		[Token(Token = "0x400043B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public bool isWorking;

		[Token(Token = "0x400043C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public Action<GameObject> OnSuccess;

		[Token(Token = "0x400043D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Action<Exception> OnError;

		[Token(Token = "0x6000694")]
		[Address(RVA = "0x24553B4", Offset = "0x24513B4", VA = "0x24553B4")]
		public _003C_003Ec__DisplayClass21_0()
		{
		}

		[Token(Token = "0x6000695")]
		[Address(RVA = "0x24553C0", Offset = "0x24513C0", VA = "0x24553C0")]
		internal void _003CImportOBJFromNetwork_003Eb__0(GameObject importedObject)
		{
		}

		[Token(Token = "0x6000696")]
		[Address(RVA = "0x24553EC", Offset = "0x24513EC", VA = "0x24553EC")]
		internal void _003CImportOBJFromNetwork_003Eb__1(Exception ex)
		{
		}
	}

	[Token(Token = "0x20000B8")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass22_0
	{
		[Token(Token = "0x400043E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public bool isWorking;

		[Token(Token = "0x400043F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public Action OnSuccess;

		[Token(Token = "0x6000697")]
		[Address(RVA = "0x2455418", Offset = "0x2451418", VA = "0x2455418")]
		public _003C_003Ec__DisplayClass22_0()
		{
		}

		[Token(Token = "0x6000698")]
		[Address(RVA = "0x2455424", Offset = "0x2451424", VA = "0x2455424")]
		internal void _003CExportGameObjectToOBJ_003Eb__0()
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x20000B9")]
	[CompilerGenerated]
	private struct _003CExportGameObjectToOBJ_003Ed__22 : IAsyncStateMachine
	{
		[Token(Token = "0x4000440")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000441")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000442")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public Action OnSuccess;

		[Token(Token = "0x4000443")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public GameObject toExport;

		[Token(Token = "0x4000444")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public string exportPath;

		[Token(Token = "0x4000445")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public OBJExportOptions exportOptions;

		[Token(Token = "0x4000446")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		public Action<Exception> OnError;

		[Token(Token = "0x4000447")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		private _003C_003Ec__DisplayClass22_0 _003C_003E8__1;

		[Token(Token = "0x4000448")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x6000699")]
		[Address(RVA = "0x2455450", Offset = "0x2451450", VA = "0x2455450", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x600069A")]
		[Address(RVA = "0x2456754", Offset = "0x2452754", VA = "0x2456754", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x20000BA")]
	[CompilerGenerated]
	private struct _003CImportOBJFromFileSystem_003Ed__20 : IAsyncStateMachine
	{
		[Token(Token = "0x4000449")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400044A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x400044B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public Action<GameObject> OnSuccess;

		[Token(Token = "0x400044C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public string objAbsolutePath;

		[Token(Token = "0x400044D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public string texturesFolderPath;

		[Token(Token = "0x400044E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public string materialsFolderPath;

		[Token(Token = "0x400044F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		public OBJImportOptions importOptions;

		[Token(Token = "0x4000450")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		private _003C_003Ec__DisplayClass20_0 _003C_003E8__1;

		[Token(Token = "0x4000451")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		public Action<Exception> OnError;

		[Token(Token = "0x4000452")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x600069B")]
		[Address(RVA = "0x2456764", Offset = "0x2452764", VA = "0x2456764", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x600069C")]
		[Address(RVA = "0x2456CA4", Offset = "0x2452CA4", VA = "0x2456CA4", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x20000BB")]
	[CompilerGenerated]
	private struct _003CImportOBJFromNetwork_003Ed__21 : IAsyncStateMachine
	{
		[Token(Token = "0x4000453")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000454")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncVoidMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000455")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public Action<GameObject> OnSuccess;

		[Token(Token = "0x4000456")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public Action<Exception> OnError;

		[Token(Token = "0x4000457")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public string objURL;

		[Token(Token = "0x4000458")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public string objName;

		[Token(Token = "0x4000459")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		public string diffuseTexURL;

		[Token(Token = "0x400045A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		public string bumpTexURL;

		[Token(Token = "0x400045B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		public string specularTexURL;

		[Token(Token = "0x400045C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		public string opacityTexURL;

		[Token(Token = "0x400045D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		public string materialURL;

		[Token(Token = "0x400045E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
		public ReferencedNumeric<float> downloadProgress;

		[Token(Token = "0x400045F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
		public OBJImportOptions importOptions;

		[Token(Token = "0x4000460")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
		private _003C_003Ec__DisplayClass21_0 _003C_003E8__1;

		[Token(Token = "0x4000461")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x600069D")]
		[Address(RVA = "0x2456CB4", Offset = "0x2452CB4", VA = "0x2456CB4", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x600069E")]
		[Address(RVA = "0x2457114", Offset = "0x2453114", VA = "0x2457114", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[Token(Token = "0x40003B2")]
	private const int MAX_LOD_COUNT = 8;

	[Token(Token = "0x600064A")]
	[Address(RVA = "0x2447B10", Offset = "0x2443B10", VA = "0x2447B10")]
	public static int SimplifyObjectDeep(GameObject toSimplify, SimplificationOptions simplificationOptions, Action<GameObject, MeshRendererPair> OnEachMeshSimplified)
	{
		return default;
	}

	[Token(Token = "0x600064B")]
	[Address(RVA = "0x244A014", Offset = "0x2446014", VA = "0x244A014")]
	public static ObjectMeshPairs SimplifyObjectDeep(GameObject toSimplify, SimplificationOptions simplificationOptions)
	{
		return null;
	}

	[Token(Token = "0x600064C")]
	[Address(RVA = "0x244BB14", Offset = "0x2447B14", VA = "0x244BB14")]
	public static int SimplifyObjectDeep(ObjectMeshPairs objectMeshPairs, SimplificationOptions simplificationOptions, Action<GameObject, MeshRendererPair> OnEachMeshSimplified)
	{
		return default;
	}

	[Token(Token = "0x600064D")]
	[Address(RVA = "0x244D6B4", Offset = "0x24496B4", VA = "0x244D6B4")]
	public static List<Mesh> SimplifyMeshes(List<Mesh> meshesToSimplify, SimplificationOptions simplificationOptions, Action<Mesh> OnEachMeshSimplified)
	{
		return null;
	}

	[Token(Token = "0x600064E")]
	[Address(RVA = "0x2449728", Offset = "0x2445728", VA = "0x2449728")]
	public static ObjectMeshPairs GetObjectMeshPairs(GameObject forObject, bool includeInactive)
	{
		return null;
	}

	[Token(Token = "0x600064F")]
	[Address(RVA = "0x244E648", Offset = "0x244A648", VA = "0x244E648")]
	public static void CombineMeshesInGameObject(GameObject forObject, bool skipInactiveRenderers, Action<string, string> OnError, MeshCombineTarget combineTarget = MeshCombineTarget.SkinnedAndStatic)
	{
	}

	[Token(Token = "0x6000650")]
	[Address(RVA = "0x245000C", Offset = "0x244C00C", VA = "0x245000C")]
	public static GameObject CombineMeshesFromRenderers(Transform rootTransform, MeshRenderer[] originalMeshRenderers, SkinnedMeshRenderer[] originalSkinnedMeshRenderers, Action<string, string> OnError)
	{
		return null;
	}

	[Token(Token = "0x6000651")]
	[Address(RVA = "0x24507E8", Offset = "0x244C7E8", VA = "0x24507E8")]
	public static void ConvertSkinnedMeshesInGameObject(GameObject forObject, bool skipInactiveRenderers, Action<string, string> OnError)
	{
	}

	[Token(Token = "0x6000652")]
	[Address(RVA = "0x245100C", Offset = "0x244D00C", VA = "0x245100C")]
	public static Tuple<SkinnedMeshRenderer, MeshRenderer, Mesh>[] ConvertSkinnedMeshesFromRenderers(SkinnedMeshRenderer[] renderersToConvert, Action<string, string> OnError)
	{
		return null;
	}

	[Token(Token = "0x6000653")]
	[Address(RVA = "0x24515BC", Offset = "0x244D5BC", VA = "0x24515BC")]
	[AsyncStateMachine(typeof(_003CImportOBJFromFileSystem_003Ed__20))]
	public static void ImportOBJFromFileSystem(string objAbsolutePath, string texturesFolderPath, string materialsFolderPath, Action<GameObject> OnSuccess, Action<Exception> OnError, [Optional] OBJImportOptions importOptions)
	{
	}

	[Token(Token = "0x6000654")]
	[Address(RVA = "0x2451690", Offset = "0x244D690", VA = "0x2451690")]
	[AsyncStateMachine(typeof(_003CImportOBJFromNetwork_003Ed__21))]
	public static void ImportOBJFromNetwork(string objURL, string objName, string diffuseTexURL, string bumpTexURL, string specularTexURL, string opacityTexURL, string materialURL, ReferencedNumeric<float> downloadProgress, Action<GameObject> OnSuccess, Action<Exception> OnError, [Optional] OBJImportOptions importOptions)
	{
	}

	[Token(Token = "0x6000655")]
	[Address(RVA = "0x2451784", Offset = "0x244D784", VA = "0x2451784")]
	[AsyncStateMachine(typeof(_003CExportGameObjectToOBJ_003Ed__22))]
	public static void ExportGameObjectToOBJ(GameObject toExport, string exportPath, Action OnSuccess, Action<Exception> OnError, [Optional] OBJExportOptions exportOptions)
	{
	}

	[Token(Token = "0x6000656")]
	[Address(RVA = "0x2451844", Offset = "0x244D844", VA = "0x2451844")]
	public static int CountTriangles(bool countDeep, GameObject forObject)
	{
		return default;
	}

	[Token(Token = "0x6000657")]
	[Address(RVA = "0x244E454", Offset = "0x244A454", VA = "0x244E454")]
	public static int CountTriangles(List<Mesh> toCount)
	{
		return default;
	}

	[Token(Token = "0x6000658")]
	[Address(RVA = "0x2451BE4", Offset = "0x244DBE4", VA = "0x2451BE4")]
	public static List<MaterialProperties> GetMaterialsProperties(GameObject forObject)
	{
		return null;
	}

	[Token(Token = "0x6000659")]
	[Address(RVA = "0x245224C", Offset = "0x244E24C", VA = "0x245224C")]
	public static void ChangeMaterialProperties(MaterialProperties changeTo, GameObject forObject)
	{
	}

	[Token(Token = "0x600065A")]
	[Address(RVA = "0x2449FA8", Offset = "0x2445FA8", VA = "0x2449FA8")]
	private static void SetParametersForSimplifier(SimplificationOptions simplificationOptions, MeshSimplifier meshSimplifier)
	{
	}

	[Token(Token = "0x600065B")]
	[Address(RVA = "0x2449A74", Offset = "0x2445A74", VA = "0x2449A74")]
	private static bool AreAnyFeasibleMeshes(ObjectMeshPairs objectMeshPairs)
	{
		return default;
	}

	[Token(Token = "0x600065C")]
	[Address(RVA = "0x2452684", Offset = "0x244E684", VA = "0x2452684")]
	private static void AssignReducedMesh(GameObject gameObject, Mesh originalMesh, Mesh reducedMesh, bool attachedToMeshfilter, bool assignBindposes)
	{
	}

	[Token(Token = "0x600065D")]
	[Address(RVA = "0x2449D74", Offset = "0x2445D74", VA = "0x2449D74")]
	private static int CountTriangles(ObjectMeshPairs objectMeshPairs)
	{
		return default;
	}

	[Token(Token = "0x600065E")]
	[Address(RVA = "0x24528B0", Offset = "0x244E8B0", VA = "0x24528B0")]
	public PolyfewRuntime()
	{
	}
}
