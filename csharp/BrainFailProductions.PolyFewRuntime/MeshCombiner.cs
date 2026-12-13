using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Rendering;

namespace BrainFailProductions.PolyFewRuntime;

[Token(Token = "0x200009B")]
public static class MeshCombiner
{
	[Token(Token = "0x200009C")]
	public struct StaticRenderer
	{
		[Token(Token = "0x4000397")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public string name;

		[Token(Token = "0x4000398")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public bool isNewMesh;

		[Token(Token = "0x4000399")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public Transform transform;

		[Token(Token = "0x400039A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public Mesh mesh;

		[Token(Token = "0x400039B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Material[] materials;
	}

	[Token(Token = "0x200009D")]
	public struct SkinnedRenderer
	{
		[Token(Token = "0x400039C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public bool hasBlendShapes;

		[Token(Token = "0x400039D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public string name;

		[Token(Token = "0x400039E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public bool isNewMesh;

		[Token(Token = "0x400039F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public Transform transform;

		[Token(Token = "0x40003A0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Mesh mesh;

		[Token(Token = "0x40003A1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public Material[] materials;

		[Token(Token = "0x40003A2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public Transform rootBone;

		[Token(Token = "0x40003A3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public Transform[] bones;
	}

	[Serializable]
	[Token(Token = "0x200009E")]
	public struct BlendShape
	{
		[Token(Token = "0x40003A4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public string ShapeName;

		[Token(Token = "0x40003A5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public BlendShapeFrame[] Frames;

		[Token(Token = "0x6000635")]
		[Address(RVA = "0x24467F8", Offset = "0x24427F8", VA = "0x24467F8")]
		public BlendShape(string shapeName, BlendShapeFrame[] frames)
		{
		}
	}

	[Serializable]
	[Token(Token = "0x200009F")]
	public struct BlendShapeFrame
	{
		[Token(Token = "0x40003A6")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public string shapeName;

		[Token(Token = "0x40003A7")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public float frameWeight;

		[Token(Token = "0x40003A8")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public Vector3[] deltaVertices;

		[Token(Token = "0x40003A9")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public Vector3[] deltaNormals;

		[Token(Token = "0x40003AA")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Vector3[] deltaTangents;

		[Token(Token = "0x40003AB")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public int vertexOffset;

		[Token(Token = "0x6000636")]
		[Address(RVA = "0x2446804", Offset = "0x2442804", VA = "0x2446804")]
		public BlendShapeFrame(float frameWeight, Vector3[] deltaVertices, Vector3[] deltaNormals, Vector3[] deltaTangents)
		{
		}

		[Token(Token = "0x6000637")]
		[Address(RVA = "0x2444524", Offset = "0x2440524", VA = "0x2444524")]
		public BlendShapeFrame(string shapeName, float frameWeight, Vector3[] deltaVertices, Vector3[] deltaNormals, Vector3[] deltaTangents, int vertexOffset)
		{
		}
	}

	[Token(Token = "0x20000A0")]
	public static class MeshUtils
	{
		[Token(Token = "0x40003AC")]
		public const int UVChannelCount = 8;

		[Token(Token = "0x6000638")]
		[Address(RVA = "0x24468A4", Offset = "0x24428A4", VA = "0x24468A4")]
		public static Mesh CreateMesh(Vector3[] vertices, int[][] indices, Vector3[] normals, Vector4[] tangents, Color[] colors, BoneWeight[] boneWeights, List<Vector2>[] uvs, Matrix4x4[] bindposes, BlendShape[] blendShapes)
		{
			return null;
		}

		[Token(Token = "0x6000639")]
		[Address(RVA = "0x2446380", Offset = "0x2442380", VA = "0x2446380")]
		public static Mesh CreateMesh(Vector3[] vertices, int[][] indices, Vector3[] normals, Vector4[] tangents, Color[] colors, BoneWeight[] boneWeights, List<Vector4>[] uvs, Matrix4x4[] bindposes, BlendShape[] blendShapes)
		{
			return null;
		}

		[Token(Token = "0x600063A")]
		[Address(RVA = "0x24468D8", Offset = "0x24428D8", VA = "0x24468D8")]
		public static Mesh CreateMesh(Vector3[] vertices, int[][] indices, Vector3[] normals, Vector4[] tangents, Color[] colors, BoneWeight[] boneWeights, List<Vector2>[] uvs2D, List<Vector3>[] uvs3D, List<Vector4>[] uvs4D, Matrix4x4[] bindposes, BlendShape[] blendShapes)
		{
			return null;
		}

		[Token(Token = "0x600063B")]
		[Address(RVA = "0x2446F90", Offset = "0x2442F90", VA = "0x2446F90")]
		public static BlendShape[] GetMeshBlendShapes(Mesh mesh)
		{
			return null;
		}

		[Token(Token = "0x600063C")]
		[Address(RVA = "0x2446E0C", Offset = "0x2442E0C", VA = "0x2446E0C")]
		public static void ApplyMeshBlendShapes(Mesh mesh, BlendShape[] blendShapes)
		{
		}

		[Token(Token = "0x600063D")]
		[Address(RVA = "0x2445C3C", Offset = "0x2441C3C", VA = "0x2445C3C")]
		public static List<Vector4>[] GetMeshUVs(Mesh mesh)
		{
			return null;
		}

		[Token(Token = "0x600063E")]
		[Address(RVA = "0x2447258", Offset = "0x2443258", VA = "0x2447258")]
		public static List<Vector4> GetMeshUVs(Mesh mesh, int channel)
		{
			return null;
		}

		[Token(Token = "0x600063F")]
		[Address(RVA = "0x24473E0", Offset = "0x24433E0", VA = "0x24473E0")]
		public static int GetUsedUVComponents(List<Vector4> uvs)
		{
			return default;
		}

		[Token(Token = "0x6000640")]
		[Address(RVA = "0x2447568", Offset = "0x2443568", VA = "0x2447568")]
		public static Vector2[] ConvertUVsTo2D(List<Vector4> uvs)
		{
			return null;
		}

		[Token(Token = "0x6000641")]
		[Address(RVA = "0x244764C", Offset = "0x244364C", VA = "0x244764C")]
		public static Vector3[] ConvertUVsTo3D(List<Vector4> uvs)
		{
			return null;
		}

		[Token(Token = "0x6000642")]
		[Address(RVA = "0x2446C78", Offset = "0x2442C78", VA = "0x2446C78")]
		public static Vector2Int[] GetSubMeshIndexMinMax(int[][] indices, out IndexFormat indexFormat)
		{
			return null;
		}

		[Token(Token = "0x6000643")]
		[Address(RVA = "0x2447730", Offset = "0x2443730", VA = "0x2447730")]
		private static void GetIndexMinMax(int[] indices, out int minIndex, out int maxIndex)
		{
		}
	}

	[Token(Token = "0x4000393")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	private static MeshRenderer[] unityCombinedMeshRenderers;

	[Token(Token = "0x4000394")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	private static Material[] unityCombinedMeshesMats;

	[Token(Token = "0x4000395")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private static bool didUseUnityCombine;

	[Token(Token = "0x4000396")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x11")]
	public static bool generateUV2;

	[Token(Token = "0x600061F")]
	[Address(RVA = "0x2441078", Offset = "0x243D078", VA = "0x2441078")]
	public static StaticRenderer[] GetStaticRenderers(MeshRenderer[] renderers)
	{
		return null;
	}

	[Token(Token = "0x6000620")]
	[Address(RVA = "0x2441368", Offset = "0x243D368", VA = "0x2441368")]
	public static SkinnedRenderer[] GetSkinnedRenderers(SkinnedMeshRenderer[] renderers)
	{
		return null;
	}

	[Token(Token = "0x6000621")]
	[Address(RVA = "0x24415F4", Offset = "0x243D5F4", VA = "0x24415F4")]
	public static StaticRenderer[] CombineStaticMeshes(Transform transform, int levelIndex, MeshRenderer[] renderers, bool autoName = true, string combinedBaseName = "")
	{
		return null;
	}

	[Token(Token = "0x6000622")]
	[Address(RVA = "0x2442FE8", Offset = "0x243EFE8", VA = "0x2442FE8")]
	public static SkinnedRenderer[] CombineSkinnedMeshes(Transform transform, int levelIndex, SkinnedMeshRenderer[] renderers, ref SkinnedMeshRenderer[] renderersActuallyCombined, bool autoName = true, string combinedBaseName = "")
	{
		return null;
	}

	[Token(Token = "0x6000623")]
	[Address(RVA = "0x2442870", Offset = "0x243E870", VA = "0x2442870")]
	public static Mesh CombineMeshes(Transform rootTransform, MeshRenderer[] renderers, out Material[] resultMaterials, [Optional] Dictionary<Transform, Transform> topLevelParents, [Optional] Dictionary<string, BlendShapeFrame> blendShapes)
	{
		return null;
	}

	[Token(Token = "0x6000624")]
	[Address(RVA = "0x24436B0", Offset = "0x243F6B0", VA = "0x24436B0")]
	public static Mesh CombineMeshes(Transform rootTransform, SkinnedMeshRenderer[] renderers, out Material[] resultMaterials, out Transform[] resultBones)
	{
		return null;
	}

	[Token(Token = "0x6000625")]
	[Address(RVA = "0x2444454", Offset = "0x2440454", VA = "0x2444454")]
	public static Mesh CombineMeshes(Mesh[] meshes, Matrix4x4[] transforms, Tuple<Matrix4x4, bool>[] normalsTransforms, Material[][] materials, out Material[] resultMaterials, [Optional] Dictionary<string, BlendShapeFrame> blendShapes)
	{
		return null;
	}

	[Token(Token = "0x6000626")]
	[Address(RVA = "0x2444540", Offset = "0x2440540", VA = "0x2444540")]
	public static Mesh CombineMeshes(Mesh[] meshes, Matrix4x4[] transforms, Tuple<Matrix4x4, bool>[] normalsTransforms, Material[][] materials, Transform[][] bones, out Material[] resultMaterials, out Transform[] resultBones, [Optional] Dictionary<string, BlendShapeFrame> blendShapes)
	{
		return null;
	}

	[Token(Token = "0x6000627")]
	[Address(RVA = "0x24463BC", Offset = "0x24423BC", VA = "0x24463BC")]
	private static void ParentAndResetTransform(Transform transform, Transform parentTransform)
	{
	}

	[Token(Token = "0x6000628")]
	[Address(RVA = "0x24464AC", Offset = "0x24424AC", VA = "0x24464AC")]
	private static void ParentAndOffsetTransform(Transform transform, Transform parentTransform, Transform originalTransform)
	{
	}

	[Token(Token = "0x6000629")]
	[Address(RVA = "0x24442AC", Offset = "0x24402AC", VA = "0x24442AC")]
	private static Transform FindBestRootBone(Transform transform, SkinnedMeshRenderer[] skinnedMeshRenderers)
	{
		return null;
	}

	[Token(Token = "0x600062A")]
	[Address(RVA = "0x2446538", Offset = "0x2442538", VA = "0x2446538")]
	private static Transform FindBestRootBone(Dictionary<Transform, Transform> topLevelParents, SkinnedMeshRenderer[] skinnedMeshRenderers)
	{
		return null;
	}

	[Token(Token = "0x600062B")]
	[Address(RVA = "0x2446730", Offset = "0x2442730", VA = "0x2446730")]
	private static Transform GetTopLevelParent(Transform forObject)
	{
		return null;
	}

	[Token(Token = "0x600062C")]
	[Address(RVA = "0x2446280", Offset = "0x2442280", VA = "0x2446280")]
	private static void CopyVertexPositions(List<Vector3> list, Vector3[] arr)
	{
	}

	[Token(Token = "0x600062D")]
	private static void CopyVertexAttributes<T>(ref List<T> dest, IEnumerable<T> src, int previousVertexCount, int meshVertexCount, int totalVertexCount, T defaultValue)
	{
	}

	[Token(Token = "0x600062E")]
	private static T[] MergeArrays<T>(T[] arr1, T[] arr2)
	{
		return null;
	}

	[Token(Token = "0x600062F")]
	[Address(RVA = "0x2445F90", Offset = "0x2441F90", VA = "0x2445F90")]
	private static void TransformVertices(Vector3[] vertices, ref Matrix4x4 transform)
	{
	}

	[Token(Token = "0x6000630")]
	[Address(RVA = "0x2446040", Offset = "0x2442040", VA = "0x2446040")]
	private static void TransformNormals(Vector3[] normals, ref Tuple<Matrix4x4, bool> transform)
	{
	}

	[Token(Token = "0x6000631")]
	[Address(RVA = "0x24461A4", Offset = "0x24421A4", VA = "0x24461A4")]
	private static void TransformTangents(Vector4[] tangents, ref Tuple<Matrix4x4, bool> transform)
	{
	}

	[Token(Token = "0x6000632")]
	[Address(RVA = "0x2445D90", Offset = "0x2441D90", VA = "0x2445D90")]
	private static void RemapBones(BoneWeight[] boneWeights, int[] boneIndices)
	{
	}

	[Token(Token = "0x6000633")]
	[Address(RVA = "0x24467D0", Offset = "0x24427D0", VA = "0x24467D0")]
	private static Matrix4x4 ScaleMatrix(ref Matrix4x4 matrix, float scale)
	{
		return default;
	}

	[Token(Token = "0x6000634")]
	[Address(RVA = "0x2441BEC", Offset = "0x243DBEC", VA = "0x2441BEC")]
	private static void CombineMeshesUnity(Transform parentTransform, MeshFilter[] meshFilters)
	{
	}
}
