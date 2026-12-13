using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFew.AsImpL;

[Token(Token = "0x20000F7")]
public class ObjectBuilder
{
	[Token(Token = "0x20000F8")]
	public class ProgressInfo
	{
		[Token(Token = "0x40005D9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public int materialsLoaded;

		[Token(Token = "0x40005DA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
		public int objectsLoaded;

		[Token(Token = "0x40005DB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public int groupsLoaded;

		[Token(Token = "0x40005DC")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
		public int numGroups;

		[Token(Token = "0x600079D")]
		[Address(RVA = "0x246D1BC", Offset = "0x24691BC", VA = "0x246D1BC")]
		public ProgressInfo()
		{
		}
	}

	[Token(Token = "0x20000F9")]
	private class BuildStatus
	{
		[Token(Token = "0x40005DD")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public bool newObject;

		[Token(Token = "0x40005DE")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
		public int objCount;

		[Token(Token = "0x40005DF")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public int subObjCount;

		[Token(Token = "0x40005E0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
		public int idxCount;

		[Token(Token = "0x40005E1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public int grpIdx;

		[Token(Token = "0x40005E2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
		public int numGroups;

		[Token(Token = "0x40005E3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public int grpFaceIdx;

		[Token(Token = "0x40005E4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		public int meshPartIdx;

		[Token(Token = "0x40005E5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public int totFaceIdxCount;

		[Token(Token = "0x40005E6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public GameObject currObjGameObject;

		[Token(Token = "0x40005E7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		internal GameObject subObjParent;

		[Token(Token = "0x600079E")]
		[Address(RVA = "0x246D148", Offset = "0x2469148", VA = "0x246D148")]
		public BuildStatus()
		{
		}
	}

	[Token(Token = "0x40005D0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	public ImportOptions buildOptions;

	[Token(Token = "0x40005D1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private BuildStatus buildStatus;

	[Token(Token = "0x40005D2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private DataSet currDataSet;

	[Token(Token = "0x40005D3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private GameObject currParentObj;

	[Token(Token = "0x40005D4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private Dictionary<string, Material> currMaterials;

	[Token(Token = "0x40005D5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private List<MaterialData> materialData;

	[Token(Token = "0x40005D6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static int MAX_VERTICES_LIMIT_FOR_A_MESH;

	[Token(Token = "0x40005D7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
	private static int MAX_INDICES_LIMIT_FOR_A_MESH;

	[Token(Token = "0x40005D8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static int MAX_VERT_COUNT;

	[Token(Token = "0x17000055")]
	public Dictionary<string, Material> ImportedMaterials
	{
		[Token(Token = "0x600078F")]
		[Address(RVA = "0x24699F8", Offset = "0x24659F8", VA = "0x24699F8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000056")]
	public int NumImportedMaterials
	{
		[Token(Token = "0x6000790")]
		[Address(RVA = "0x2469A04", Offset = "0x2465A04", VA = "0x2469A04")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000791")]
	[Address(RVA = "0x2469A68", Offset = "0x2465A68", VA = "0x2469A68")]
	public void InitBuildMaterials(List<MaterialData> materialData, bool hasColors)
	{
	}

	[Token(Token = "0x6000792")]
	[Address(RVA = "0x2469D00", Offset = "0x2465D00", VA = "0x2469D00")]
	public bool BuildMaterials(ProgressInfo info)
	{
		return default;
	}

	[Token(Token = "0x6000793")]
	[Address(RVA = "0x246AB30", Offset = "0x2466B30", VA = "0x246AB30")]
	public void StartBuildObjectAsync(DataSet dataSet, GameObject parentObj, [Optional] Dictionary<string, Material> materials)
	{
	}

	[Token(Token = "0x6000794")]
	[Address(RVA = "0x246AB44", Offset = "0x2466B44", VA = "0x246AB44")]
	public bool BuildObjectAsync(ref ProgressInfo info)
	{
		return default;
	}

	[Token(Token = "0x6000795")]
	[Address(RVA = "0x246B7A8", Offset = "0x24677A8", VA = "0x246B7A8")]
	public static void Solve(Mesh origMesh)
	{
	}

	[Token(Token = "0x6000796")]
	[Address(RVA = "0x246BF10", Offset = "0x2467F10", VA = "0x246BF10")]
	public static void BuildMeshCollider(GameObject targetObject, bool convex = false, bool isTrigger = false, bool inflateMesh = false, float skinWidth = 0.01f)
	{
	}

	[Token(Token = "0x6000797")]
	[Address(RVA = "0x246AB9C", Offset = "0x2466B9C", VA = "0x246AB9C")]
	protected bool BuildNextObject(GameObject parentObj, Dictionary<string, Material> mats)
	{
		return default;
	}

	[Token(Token = "0x6000798")]
	[Address(RVA = "0x246C144", Offset = "0x2468144", VA = "0x246C144")]
	private GameObject ImportSubObject(GameObject parentObj, DataSet.ObjectData objData, Dictionary<string, Material> mats)
	{
		return null;
	}

	[Token(Token = "0x6000799")]
	[Address(RVA = "0x2469F00", Offset = "0x2465F00", VA = "0x2469F00")]
	private Material BuildMaterial(MaterialData md)
	{
		return null;
	}

	[Token(Token = "0x600079A")]
	[Address(RVA = "0x246C070", Offset = "0x2468070", VA = "0x246C070")]
	private bool Using32bitIndices()
	{
		return default;
	}

	[Token(Token = "0x600079B")]
	[Address(RVA = "0x246D0D8", Offset = "0x24690D8", VA = "0x246D0D8")]
	public ObjectBuilder()
	{
	}
}
