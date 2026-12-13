using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace NorthLab;

[Token(Token = "0x2000228")]
[ExecuteInEditMode]
public class VolumetricWindow : MonoBehaviour
{
	[Token(Token = "0x2000229")]
	public enum WindowTypes
	{
		[Token(Token = "0x4000C40")]
		Empty,
		[Token(Token = "0x4000C41")]
		Duplicate,
		[Token(Token = "0x4000C42")]
		Rect,
		[Token(Token = "0x4000C43")]
		Circle,
		[Token(Token = "0x4000C44")]
		Mesh,
		[Token(Token = "0x4000C45")]
		MeshFilter
	}

	[Token(Token = "0x4000C35")]
	[FieldOffset(Offset = "0x0")]
	public static readonly Vector3[] RectangleShape;

	[Token(Token = "0x4000C36")]
	[FieldOffset(Offset = "0x8")]
	public static readonly Vector3[] CircleShape;

	[Token(Token = "0x4000C37")]
	[FieldOffset(Offset = "0x10")]
	private static readonly Color[] WindowsColors;

	[Token(Token = "0x4000C38")]
	[FieldOffset(Offset = "0x18")]
	private static int c;

	[Token(Token = "0x4000C39")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private VolumetricProbe probe;

	[Token(Token = "0x4000C3A")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Vector3[] vertices;

	[Token(Token = "0x4000C3C")]
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	private Color gizmoColor;

	[Token(Token = "0x4000C3D")]
	[FieldOffset(Offset = "0x48")]
	private Vector3[] worldVertices;

	[Token(Token = "0x4000C3E")]
	[FieldOffset(Offset = "0x50")]
	private Vector3[] relativeVertices;

	[Token(Token = "0x170001C1")]
	public VolumetricProbe Probe
	{
		[Token(Token = "0x6000F5D")]
		[Address(RVA = "0x21F5494", Offset = "0x21F1494", VA = "0x21F5494")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001C2")]
	public int VertexCount
	{
		[Token(Token = "0x6000F5E")]
		[Address(RVA = "0x21F41D4", Offset = "0x21F01D4", VA = "0x21F41D4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x170001C3")]
	public bool Changed
	{
		[Token(Token = "0x6000F61")]
		[Address(RVA = "0x21F5538", Offset = "0x21F1538", VA = "0x21F5538")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x6000F62")]
		[Address(RVA = "0x21F5544", Offset = "0x21F1544", VA = "0x21F5544")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x6000F5F")]
	[Address(RVA = "0x21F54A0", Offset = "0x21F14A0", VA = "0x21F54A0")]
	public Vector3[] GetVertices()
	{
		return null;
	}

	[Token(Token = "0x6000F60")]
	[Address(RVA = "0x21F5524", Offset = "0x21F1524", VA = "0x21F5524")]
	public void SetVertices(Vector3[] vertices)
	{
	}

	[Token(Token = "0x6000F63")]
	[Address(RVA = "0x21F5550", Offset = "0x21F1550", VA = "0x21F5550")]
	private void OnValidate()
	{
	}

	[Token(Token = "0x6000F64")]
	[Address(RVA = "0x21F561C", Offset = "0x21F161C", VA = "0x21F561C")]
	private void Update()
	{
	}

	[Token(Token = "0x6000F65")]
	[Address(RVA = "0x21F56E8", Offset = "0x21F16E8", VA = "0x21F56E8")]
	private void OnDrawGizmos()
	{
	}

	[Token(Token = "0x6000F66")]
	[Address(RVA = "0x21F57C8", Offset = "0x21F17C8", VA = "0x21F57C8")]
	private void Reset()
	{
	}

	[Token(Token = "0x6000F67")]
	[Address(RVA = "0x21F3FB8", Offset = "0x21EFFB8", VA = "0x21F3FB8")]
	public Vector3[] WorldVertices()
	{
		return null;
	}

	[Token(Token = "0x6000F68")]
	[Address(RVA = "0x21F40C8", Offset = "0x21F00C8", VA = "0x21F40C8")]
	public Vector3[] RelativeVertices(Transform relativeTo)
	{
		return null;
	}

	[Token(Token = "0x6000F69")]
	[Address(RVA = "0x21F5890", Offset = "0x21F1890", VA = "0x21F5890")]
	public void SetProbe(VolumetricProbe probe)
	{
	}

	[Token(Token = "0x6000F6A")]
	[Address(RVA = "0x21F589C", Offset = "0x21F189C", VA = "0x21F589C")]
	public void Fill(Vector3[] vertices)
	{
	}

	[Token(Token = "0x6000F6B")]
	[Address(RVA = "0x21F48A4", Offset = "0x21F08A4", VA = "0x21F48A4")]
	public void Fill(VolumetricWindow window)
	{
	}

	[Token(Token = "0x6000F6C")]
	[Address(RVA = "0x21F4960", Offset = "0x21F0960", VA = "0x21F4960")]
	public void Fill(Mesh mesh)
	{
	}

	[Token(Token = "0x6000F6D")]
	[Address(RVA = "0x21F4A88", Offset = "0x21F0A88", VA = "0x21F4A88")]
	public void Fill(MeshFilter meshFilter)
	{
	}

	[Token(Token = "0x6000F6E")]
	[Address(RVA = "0x21F4BDC", Offset = "0x21F0BDC", VA = "0x21F4BDC")]
	[Obsolete]
	public void Fill(VolumetricProbe.Island island)
	{
	}

	[Token(Token = "0x6000F6F")]
	[Address(RVA = "0x21F58A8", Offset = "0x21F18A8", VA = "0x21F58A8")]
	public void Swap(int a, int b)
	{
	}

	[Token(Token = "0x6000F70")]
	[Address(RVA = "0x21F5930", Offset = "0x21F1930", VA = "0x21F5930")]
	public void SetPivot(Vector3 position)
	{
	}

	[Token(Token = "0x6000F71")]
	[Address(RVA = "0x21F5A18", Offset = "0x21F1A18", VA = "0x21F5A18")]
	public VolumetricWindow()
	{
	}
}
