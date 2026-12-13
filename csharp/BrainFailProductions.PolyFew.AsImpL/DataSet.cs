using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFew.AsImpL;

[Token(Token = "0x20000F0")]
public class DataSet
{
	[Token(Token = "0x20000F1")]
	public struct FaceIndices
	{
		[Token(Token = "0x40005AF")]
		[FieldOffset(Offset = "0x0")]
		public int vertIdx;

		[Token(Token = "0x40005B0")]
		[FieldOffset(Offset = "0x4")]
		public int uvIdx;

		[Token(Token = "0x40005B1")]
		[FieldOffset(Offset = "0x8")]
		public int normIdx;
	}

	[Token(Token = "0x20000F2")]
	public class ObjectData
	{
		[Token(Token = "0x40005B2")]
		[FieldOffset(Offset = "0x10")]
		public string name;

		[Token(Token = "0x40005B3")]
		[FieldOffset(Offset = "0x18")]
		public List<FaceGroupData> faceGroups;

		[Token(Token = "0x40005B4")]
		[FieldOffset(Offset = "0x20")]
		public List<FaceIndices> allFaces;

		[Token(Token = "0x40005B5")]
		[FieldOffset(Offset = "0x28")]
		public bool hasNormals;

		[Token(Token = "0x40005B6")]
		[FieldOffset(Offset = "0x29")]
		public bool hasColors;

		[Token(Token = "0x6000785")]
		[Address(RVA = "0x2467CFC", Offset = "0x2463CFC", VA = "0x2467CFC")]
		public ObjectData()
		{
		}
	}

	[Token(Token = "0x20000F3")]
	public class FaceGroupData
	{
		[Token(Token = "0x40005B7")]
		[FieldOffset(Offset = "0x10")]
		public string name;

		[Token(Token = "0x40005B8")]
		[FieldOffset(Offset = "0x18")]
		public string materialName;

		[Token(Token = "0x40005B9")]
		[FieldOffset(Offset = "0x20")]
		public List<FaceIndices> faces;

		[Token(Token = "0x17000054")]
		public bool IsEmpty
		{
			[Token(Token = "0x6000787")]
			[Address(RVA = "0x246824C", Offset = "0x246424C", VA = "0x246824C")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x6000786")]
		[Address(RVA = "0x2467DC8", Offset = "0x2463DC8", VA = "0x2467DC8")]
		public FaceGroupData()
		{
		}
	}

	[Token(Token = "0x40005A6")]
	[FieldOffset(Offset = "0x10")]
	public List<ObjectData> objectList;

	[Token(Token = "0x40005A7")]
	[FieldOffset(Offset = "0x18")]
	public List<Vector3> vertList;

	[Token(Token = "0x40005A8")]
	[FieldOffset(Offset = "0x20")]
	public List<Vector2> uvList;

	[Token(Token = "0x40005A9")]
	[FieldOffset(Offset = "0x28")]
	public List<Vector3> normalList;

	[Token(Token = "0x40005AA")]
	[FieldOffset(Offset = "0x30")]
	public List<Color> colorList;

	[Token(Token = "0x40005AB")]
	[FieldOffset(Offset = "0x38")]
	private int unnamedGroupIndex;

	[Token(Token = "0x40005AC")]
	[FieldOffset(Offset = "0x40")]
	private ObjectData currObjData;

	[Token(Token = "0x40005AD")]
	[FieldOffset(Offset = "0x48")]
	private FaceGroupData currGroup;

	[Token(Token = "0x40005AE")]
	[FieldOffset(Offset = "0x50")]
	private bool noFaceDefined;

	[Token(Token = "0x17000052")]
	public string CurrGroupName
	{
		[Token(Token = "0x6000777")]
		[Address(RVA = "0x2467754", Offset = "0x2463754", VA = "0x2467754")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000053")]
	public bool IsEmpty
	{
		[Token(Token = "0x6000778")]
		[Address(RVA = "0x24677CC", Offset = "0x24637CC", VA = "0x24677CC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000779")]
	[Address(RVA = "0x2467824", Offset = "0x2463824", VA = "0x2467824")]
	public static string GetFaceIndicesKey(FaceIndices fi)
	{
		return null;
	}

	[Token(Token = "0x600077A")]
	[Address(RVA = "0x246794C", Offset = "0x246394C", VA = "0x246794C")]
	public static string FixMaterialName(string mtlName)
	{
		return null;
	}

	[Token(Token = "0x600077B")]
	[Address(RVA = "0x2467A00", Offset = "0x2463A00", VA = "0x2467A00")]
	public DataSet()
	{
	}

	[Token(Token = "0x600077C")]
	[Address(RVA = "0x2467E50", Offset = "0x2463E50", VA = "0x2467E50")]
	public void AddObject(string objectName)
	{
	}

	[Token(Token = "0x600077D")]
	[Address(RVA = "0x2468074", Offset = "0x2464074", VA = "0x2468074")]
	public void AddGroup(string groupName)
	{
	}

	[Token(Token = "0x600077E")]
	[Address(RVA = "0x24682A4", Offset = "0x24642A4", VA = "0x24682A4")]
	public void AddMaterialName(string matName)
	{
	}

	[Token(Token = "0x600077F")]
	[Address(RVA = "0x2468360", Offset = "0x2464360", VA = "0x2468360")]
	public void AddVertex(Vector3 vertex)
	{
	}

	[Token(Token = "0x6000780")]
	[Address(RVA = "0x2468444", Offset = "0x2464444", VA = "0x2468444")]
	public void AddUV(Vector2 uv)
	{
	}

	[Token(Token = "0x6000781")]
	[Address(RVA = "0x2468508", Offset = "0x2464508", VA = "0x2468508")]
	public void AddNormal(Vector3 normal)
	{
	}

	[Token(Token = "0x6000782")]
	[Address(RVA = "0x24685EC", Offset = "0x24645EC", VA = "0x24685EC")]
	public void AddColor(Color color)
	{
	}

	[Token(Token = "0x6000783")]
	[Address(RVA = "0x24686D0", Offset = "0x24646D0", VA = "0x24686D0")]
	public void AddFaceIndices(FaceIndices faceIdx)
	{
	}

	[Token(Token = "0x6000784")]
	[Address(RVA = "0x2468820", Offset = "0x2464820", VA = "0x2468820")]
	public void PrintSummary()
	{
	}
}
