using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFew.AsImpL.MathUtil;

[Token(Token = "0x200012B")]
public static class Triangulation
{
	[Token(Token = "0x6000886")]
	[Address(RVA = "0x2481228", Offset = "0x247D228", VA = "0x2481228")]
	public static List<Triangle> TriangulateConvexPolygon(List<Vertex> vertices, bool preserveOriginalVertices = true)
	{
		return null;
	}

	[Token(Token = "0x6000887")]
	[Address(RVA = "0x2481700", Offset = "0x247D700", VA = "0x2481700")]
	public static List<Triangle> TriangulateByEarClipping(List<Vertex> origVertices, Vector3 planeNormal, string meshName, bool preserveOriginalVertices = true)
	{
		return null;
	}

	[Token(Token = "0x6000888")]
	[Address(RVA = "0x2481628", Offset = "0x247D628", VA = "0x2481628")]
	public static Triangle ClipTriangle(Vertex vertex, List<Vertex> vertices)
	{
		return null;
	}

	[Token(Token = "0x6000889")]
	[Address(RVA = "0x2481D18", Offset = "0x247DD18", VA = "0x2481D18")]
	private static Triangle ClipEar(Vertex earVertex, List<Vertex> earVertices, List<Vertex> vertices, Vector3 planeNormal)
	{
		return null;
	}

	[Token(Token = "0x600088A")]
	[Address(RVA = "0x2481478", Offset = "0x247D478", VA = "0x2481478")]
	private static Vertex FindMaxAreaEarVertex(List<Vertex> earVertices)
	{
		return null;
	}

	[Token(Token = "0x600088B")]
	[Address(RVA = "0x2481B94", Offset = "0x247DB94", VA = "0x2481B94")]
	private static List<Vertex> FindEarVertices(List<Vertex> vertices, Vector3 planeNormal)
	{
		return null;
	}

	[Token(Token = "0x600088C")]
	[Address(RVA = "0x24820EC", Offset = "0x247E0EC", VA = "0x24820EC")]
	private static bool IsVertexReflex(Vertex v, Vector3 vNormal)
	{
		return default;
	}

	[Token(Token = "0x600088D")]
	[Address(RVA = "0x2481EEC", Offset = "0x247DEEC", VA = "0x2481EEC")]
	private static bool IsVertexEar(Vertex v, List<Vertex> vertices, Vector3 planeNormal)
	{
		return default;
	}
}
