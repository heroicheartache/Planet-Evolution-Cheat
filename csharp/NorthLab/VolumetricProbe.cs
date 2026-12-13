using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace NorthLab;

[Token(Token = "0x2000226")]
[ExecuteInEditMode]
public class VolumetricProbe : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000227")]
	[Obsolete]
	public struct Island
	{
		[Token(Token = "0x4000C34")]
		[FieldOffset(Offset = "0x0")]
		public Vector3[] vertices;

		[Token(Token = "0x6000F57")]
		[Address(RVA = "0x21F4E54", Offset = "0x21F0E54", VA = "0x21F4E54")]
		public Island(Vector3[] vertices)
		{
		}

		[Token(Token = "0x6000F58")]
		[Address(RVA = "0x21F4E60", Offset = "0x21F0E60", VA = "0x21F4E60")]
		public Island(Island island)
		{
		}

		[Token(Token = "0x6000F59")]
		[Address(RVA = "0x21F4F2C", Offset = "0x21F0F2C", VA = "0x21F4F2C")]
		public Island(Mesh mesh)
		{
		}

		[Token(Token = "0x6000F5A")]
		[Address(RVA = "0x21F5108", Offset = "0x21F1108", VA = "0x21F5108")]
		public Island(MeshFilter meshFilter)
		{
		}

		[Token(Token = "0x6000F5B")]
		[Address(RVA = "0x21F53A0", Offset = "0x21F13A0", VA = "0x21F53A0")]
		public void Swap(int a, int b)
		{
		}

		[Token(Token = "0x6000F5C")]
		[Address(RVA = "0x21F5428", Offset = "0x21F1428", VA = "0x21F5428")]
		public void Scale(float scale)
		{
		}
	}

	[Token(Token = "0x4000C16")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Obsolete]
	private Island[] islands;

	[Token(Token = "0x4000C17")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private VolumetricWindow[] windows;

	[Token(Token = "0x4000C18")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Light lightSource;

	[Token(Token = "0x4000C19")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Transform overrideTransform;

	[Token(Token = "0x4000C1A")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private float overrideIntensity;

	[Token(Token = "0x4000C1B")]
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	private Color overrideColor;

	[Token(Token = "0x4000C1C")]
	[FieldOffset(Offset = "0x54")]
	[SerializeField]
	private bool isStatic;

	[Token(Token = "0x4000C1D")]
	[FieldOffset(Offset = "0x55")]
	[SerializeField]
	private bool forceUpdate;

	[Token(Token = "0x4000C1E")]
	[FieldOffset(Offset = "0x56")]
	[SerializeField]
	private bool usePhysics;

	[Token(Token = "0x4000C1F")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private float rayDist;

	[Token(Token = "0x4000C20")]
	[FieldOffset(Offset = "0x5C")]
	[SerializeField]
	private LayerMask layerMask;

	[Token(Token = "0x4000C21")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private Material material;

	[Token(Token = "0x4000C22")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Space]
	private bool useLightColor;

	[Token(Token = "0x4000C23")]
	[FieldOffset(Offset = "0x69")]
	[SerializeField]
	private bool useLightIntensity;

	[Token(Token = "0x4000C24")]
	[FieldOffset(Offset = "0x6C")]
	[SerializeField]
	private float lightIntensityMultiplier;

	[Token(Token = "0x4000C25")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private float lightIntensityClamp;

	[Token(Token = "0x4000C26")]
	[FieldOffset(Offset = "0x74")]
	[SerializeField]
	[Space]
	private Color startColor;

	[Token(Token = "0x4000C27")]
	[FieldOffset(Offset = "0x84")]
	[SerializeField]
	private Color endColor;

	[Token(Token = "0x4000C28")]
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	[Space]
	private ParticleSystem particles;

	[Token(Token = "0x4000C29")]
	[FieldOffset(Offset = "0xA0")]
	private Mesh mesh;

	[Token(Token = "0x4000C2A")]
	[FieldOffset(Offset = "0xA8")]
	private MeshFilter meshFilter;

	[Token(Token = "0x4000C2B")]
	[FieldOffset(Offset = "0xB0")]
	private MeshRenderer meshRenderer;

	[Token(Token = "0x4000C2C")]
	[FieldOffset(Offset = "0xB8")]
	private Color oldLightColor;

	[Token(Token = "0x4000C2D")]
	[FieldOffset(Offset = "0xC8")]
	private float oldLightIntensity;

	[Token(Token = "0x4000C2E")]
	[FieldOffset(Offset = "0xCC")]
	private int calculationFrame;

	[Token(Token = "0x4000C2F")]
	[FieldOffset(Offset = "0xD0")]
	private List<Vector3> verts;

	[Token(Token = "0x4000C30")]
	[FieldOffset(Offset = "0xD8")]
	private List<int> tris;

	[Token(Token = "0x4000C31")]
	[FieldOffset(Offset = "0xE0")]
	private List<Color> vertColor;

	[Token(Token = "0x4000C32")]
	[FieldOffset(Offset = "0xE8")]
	private Vector3[] worldVertices;

	[Token(Token = "0x4000C33")]
	[FieldOffset(Offset = "0xF0")]
	private Vector3[] relativeVertices;

	[Token(Token = "0x170001AD")]
	[Obsolete]
	public Island[] Islands
	{
		[Token(Token = "0x6000F24")]
		[Address(RVA = "0x21F1B80", Offset = "0x21EDB80", VA = "0x21F1B80")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000F25")]
		[Address(RVA = "0x21F1B8C", Offset = "0x21EDB8C", VA = "0x21F1B8C")]
		set
		{
		}
	}

	[Token(Token = "0x170001AE")]
	public VolumetricWindow[] Windows
	{
		[Token(Token = "0x6000F26")]
		[Address(RVA = "0x21F1E14", Offset = "0x21EDE14", VA = "0x21F1E14")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000F27")]
		[Address(RVA = "0x21F1E20", Offset = "0x21EDE20", VA = "0x21F1E20")]
		set
		{
		}
	}

	[Token(Token = "0x170001AF")]
	public Light LightSource
	{
		[Token(Token = "0x6000F28")]
		[Address(RVA = "0x21F1E44", Offset = "0x21EDE44", VA = "0x21F1E44")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000F29")]
		[Address(RVA = "0x21F1E50", Offset = "0x21EDE50", VA = "0x21F1E50")]
		set
		{
		}
	}

	[Token(Token = "0x170001B0")]
	public Transform OverrideTransform
	{
		[Token(Token = "0x6000F2A")]
		[Address(RVA = "0x21F1EEC", Offset = "0x21EDEEC", VA = "0x21F1EEC")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000F2B")]
		[Address(RVA = "0x21F1EF8", Offset = "0x21EDEF8", VA = "0x21F1EF8")]
		set
		{
		}
	}

	[Token(Token = "0x170001B1")]
	public float Intensity
	{
		[Token(Token = "0x6000F2C")]
		[Address(RVA = "0x21F1F94", Offset = "0x21EDF94", VA = "0x21F1F94")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001B2")]
	public Color Color
	{
		[Token(Token = "0x6000F2D")]
		[Address(RVA = "0x21F204C", Offset = "0x21EE04C", VA = "0x21F204C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001B3")]
	public LightType LightType
	{
		[Token(Token = "0x6000F2E")]
		[Address(RVA = "0x21F210C", Offset = "0x21EE10C", VA = "0x21F210C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001B4")]
	public Transform FinalTransform
	{
		[Token(Token = "0x6000F2F")]
		[Address(RVA = "0x21F219C", Offset = "0x21EE19C", VA = "0x21F219C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001B5")]
	public bool IsStatic
	{
		[Token(Token = "0x6000F30")]
		[Address(RVA = "0x21F222C", Offset = "0x21EE22C", VA = "0x21F222C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000F31")]
		[Address(RVA = "0x21F2238", Offset = "0x21EE238", VA = "0x21F2238")]
		set
		{
		}
	}

	[Token(Token = "0x170001B6")]
	public bool ForceUpdate
	{
		[Token(Token = "0x6000F32")]
		[Address(RVA = "0x21F225C", Offset = "0x21EE25C", VA = "0x21F225C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000F33")]
		[Address(RVA = "0x21F2268", Offset = "0x21EE268", VA = "0x21F2268")]
		set
		{
		}
	}

	[Token(Token = "0x170001B7")]
	public bool UsePhysics
	{
		[Token(Token = "0x6000F34")]
		[Address(RVA = "0x21F2274", Offset = "0x21EE274", VA = "0x21F2274")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000F35")]
		[Address(RVA = "0x21F2280", Offset = "0x21EE280", VA = "0x21F2280")]
		set
		{
		}
	}

	[Token(Token = "0x170001B8")]
	public float RayDist
	{
		[Token(Token = "0x6000F36")]
		[Address(RVA = "0x21F22A4", Offset = "0x21EE2A4", VA = "0x21F22A4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000F37")]
		[Address(RVA = "0x21F22B0", Offset = "0x21EE2B0", VA = "0x21F22B0")]
		set
		{
		}
	}

	[Token(Token = "0x170001B9")]
	public LayerMask LayerMask
	{
		[Token(Token = "0x6000F38")]
		[Address(RVA = "0x21F22D0", Offset = "0x21EE2D0", VA = "0x21F22D0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000F39")]
		[Address(RVA = "0x21F22DC", Offset = "0x21EE2DC", VA = "0x21F22DC")]
		set
		{
		}
	}

	[Token(Token = "0x170001BA")]
	public Material Material
	{
		[Token(Token = "0x6000F3A")]
		[Address(RVA = "0x21F2340", Offset = "0x21EE340", VA = "0x21F2340")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000F3B")]
		[Address(RVA = "0x21F234C", Offset = "0x21EE34C", VA = "0x21F234C")]
		set
		{
		}
	}

	[Token(Token = "0x170001BB")]
	public bool UseLightColor
	{
		[Token(Token = "0x6000F3C")]
		[Address(RVA = "0x21F23E8", Offset = "0x21EE3E8", VA = "0x21F23E8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000F3D")]
		[Address(RVA = "0x21F23F4", Offset = "0x21EE3F4", VA = "0x21F23F4")]
		set
		{
		}
	}

	[Token(Token = "0x170001BC")]
	public bool UseLightIntensity
	{
		[Token(Token = "0x6000F3E")]
		[Address(RVA = "0x21F2418", Offset = "0x21EE418", VA = "0x21F2418")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000F3F")]
		[Address(RVA = "0x21F2424", Offset = "0x21EE424", VA = "0x21F2424")]
		set
		{
		}
	}

	[Token(Token = "0x170001BD")]
	public float LightIntensityMultiplier
	{
		[Token(Token = "0x6000F40")]
		[Address(RVA = "0x21F2448", Offset = "0x21EE448", VA = "0x21F2448")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000F41")]
		[Address(RVA = "0x21F2454", Offset = "0x21EE454", VA = "0x21F2454")]
		set
		{
		}
	}

	[Token(Token = "0x170001BE")]
	public float LightIntensityClamp
	{
		[Token(Token = "0x6000F42")]
		[Address(RVA = "0x21F2474", Offset = "0x21EE474", VA = "0x21F2474")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000F43")]
		[Address(RVA = "0x21F2480", Offset = "0x21EE480", VA = "0x21F2480")]
		set
		{
		}
	}

	[Token(Token = "0x170001BF")]
	public Color StartColor
	{
		[Token(Token = "0x6000F44")]
		[Address(RVA = "0x21F24A0", Offset = "0x21EE4A0", VA = "0x21F24A0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000F45")]
		[Address(RVA = "0x21F24B0", Offset = "0x21EE4B0", VA = "0x21F24B0")]
		set
		{
		}
	}

	[Token(Token = "0x170001C0")]
	public Color EndColor
	{
		[Token(Token = "0x6000F46")]
		[Address(RVA = "0x21F250C", Offset = "0x21EE50C", VA = "0x21F250C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000F47")]
		[Address(RVA = "0x21F251C", Offset = "0x21EE51C", VA = "0x21F251C")]
		set
		{
		}
	}

	[Token(Token = "0x6000F48")]
	[Address(RVA = "0x21F2578", Offset = "0x21EE578", VA = "0x21F2578")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000F49")]
	[Address(RVA = "0x21F27F4", Offset = "0x21EE7F4", VA = "0x21F27F4")]
	private void OnValidate()
	{
	}

	[Token(Token = "0x6000F4A")]
	[Address(RVA = "0x21F2888", Offset = "0x21EE888", VA = "0x21F2888")]
	private void Update()
	{
	}

	[Token(Token = "0x6000F4B")]
	[Address(RVA = "0x21F2A1C", Offset = "0x21EEA1C", VA = "0x21F2A1C")]
	private void CreateMeshComponents()
	{
	}

	[Token(Token = "0x6000F4C")]
	[Address(RVA = "0x21F2BB4", Offset = "0x21EEBB4", VA = "0x21F2BB4")]
	private void CalculateTriangles()
	{
	}

	[Token(Token = "0x6000F4D")]
	[Address(RVA = "0x21F41F4", Offset = "0x21F01F4", VA = "0x21F41F4")]
	private void UpdateVisuals()
	{
	}

	[Token(Token = "0x6000F4E")]
	[Address(RVA = "0x21F1BB0", Offset = "0x21EDBB0", VA = "0x21F1BB0")]
	public void UpdateMesh(bool onlyVisuals)
	{
	}

	[Token(Token = "0x6000F4F")]
	[Address(RVA = "0x21F4588", Offset = "0x21F0588", VA = "0x21F4588")]
	public VolumetricWindow AddWindow()
	{
		return null;
	}

	[Token(Token = "0x6000F50")]
	[Address(RVA = "0x21F479C", Offset = "0x21F079C", VA = "0x21F479C")]
	public VolumetricWindow AddWindow(Vector3[] vertices)
	{
		return null;
	}

	[Token(Token = "0x6000F51")]
	[Address(RVA = "0x21F47C4", Offset = "0x21F07C4", VA = "0x21F47C4")]
	public VolumetricWindow AddWindow(VolumetricWindow original)
	{
		return null;
	}

	[Token(Token = "0x6000F52")]
	[Address(RVA = "0x21F4924", Offset = "0x21F0924", VA = "0x21F4924")]
	public VolumetricWindow AddWindow(Mesh mesh)
	{
		return null;
	}

	[Token(Token = "0x6000F53")]
	[Address(RVA = "0x21F4A4C", Offset = "0x21F0A4C", VA = "0x21F4A4C")]
	public VolumetricWindow AddWindow(MeshFilter meshFilter)
	{
		return null;
	}

	[Token(Token = "0x6000F54")]
	[Address(RVA = "0x21F4BB4", Offset = "0x21F0BB4", VA = "0x21F4BB4")]
	[Obsolete]
	public VolumetricWindow AddWindow(Island island)
	{
		return null;
	}

	[Token(Token = "0x6000F55")]
	[Address(RVA = "0x21F4BE8", Offset = "0x21F0BE8", VA = "0x21F4BE8")]
	[Obsolete]
	public void ConvertIslandsToWindows()
	{
	}

	[Token(Token = "0x6000F56")]
	[Address(RVA = "0x21F4C74", Offset = "0x21F0C74", VA = "0x21F4C74")]
	public VolumetricProbe()
	{
	}
}
