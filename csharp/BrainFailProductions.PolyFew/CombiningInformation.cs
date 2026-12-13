using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFew;

[Token(Token = "0x20000CB")]
public class CombiningInformation
{
	[Token(Token = "0x20000CC")]
	public enum DiffuseColorSpace
	{
		[Token(Token = "0x40004E6")]
		NON_LINEAR,
		[Token(Token = "0x40004E7")]
		LINEAR
	}

	[Token(Token = "0x20000CD")]
	public enum CompressionType
	{
		[Token(Token = "0x40004E9")]
		UNCOMPRESSED,
		[Token(Token = "0x40004EA")]
		DXT1,
		[Token(Token = "0x40004EB")]
		ETC2_RGB,
		[Token(Token = "0x40004EC")]
		PVRTC_RGB4,
		[Token(Token = "0x40004ED")]
		ASTC_RGB
	}

	[Token(Token = "0x20000CE")]
	public enum CompressionQuality
	{
		[Token(Token = "0x40004EF")]
		LOW,
		[Token(Token = "0x40004F0")]
		MEDIUM,
		[Token(Token = "0x40004F1")]
		HIGH
	}

	[Serializable]
	[Token(Token = "0x20000CF")]
	public struct Resolution
	{
		[Token(Token = "0x40004F2")]
		[FieldOffset(Offset = "0x0")]
		public int width;

		[Token(Token = "0x40004F3")]
		[FieldOffset(Offset = "0x4")]
		public int height;
	}

	[Serializable]
	[Token(Token = "0x20000D0")]
	public class TextureArrayUserSettings
	{
		[Token(Token = "0x40004F4")]
		[FieldOffset(Offset = "0x10")]
		public Resolution resolution;

		[Token(Token = "0x40004F5")]
		[FieldOffset(Offset = "0x18")]
		public FilterMode filteringMode;

		[Token(Token = "0x40004F6")]
		[FieldOffset(Offset = "0x1C")]
		public CompressionType compressionType;

		[Token(Token = "0x40004F7")]
		[FieldOffset(Offset = "0x20")]
		public CompressionQuality compressionQuality;

		[Token(Token = "0x40004F8")]
		[FieldOffset(Offset = "0x24")]
		public int anisotropicFilteringLevel;

		[Token(Token = "0x40004F9")]
		[FieldOffset(Offset = "0x28")]
		public int choiceResolutionW;

		[Token(Token = "0x40004FA")]
		[FieldOffset(Offset = "0x2C")]
		public int choiceResolutionH;

		[Token(Token = "0x40004FB")]
		[FieldOffset(Offset = "0x30")]
		public int choiceFilteringMode;

		[Token(Token = "0x40004FC")]
		[FieldOffset(Offset = "0x34")]
		public int choiceCompressionQuality;

		[Token(Token = "0x40004FD")]
		[FieldOffset(Offset = "0x38")]
		public int choiceCompressionType;

		[Token(Token = "0x60006F9")]
		[Address(RVA = "0x245ED38", Offset = "0x245AD38", VA = "0x245ED38")]
		public TextureArrayUserSettings(Resolution resolution, FilterMode filteringMode, CompressionType compressionType, CompressionQuality compressionQuality = CompressionQuality.MEDIUM, int anisotropicFilteringLevel = 1)
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000D1")]
	public class TextureArrayGroup
	{
		[Token(Token = "0x40004FE")]
		[FieldOffset(Offset = "0x10")]
		public TextureArrayUserSettings diffuseArraySettings;

		[Token(Token = "0x40004FF")]
		[FieldOffset(Offset = "0x18")]
		public TextureArrayUserSettings metallicArraySettings;

		[Token(Token = "0x4000500")]
		[FieldOffset(Offset = "0x20")]
		public TextureArrayUserSettings specularArraySettings;

		[Token(Token = "0x4000501")]
		[FieldOffset(Offset = "0x28")]
		public TextureArrayUserSettings normalArraySettings;

		[Token(Token = "0x4000502")]
		[FieldOffset(Offset = "0x30")]
		public TextureArrayUserSettings heightArraySettings;

		[Token(Token = "0x4000503")]
		[FieldOffset(Offset = "0x38")]
		public TextureArrayUserSettings occlusionArraySettings;

		[Token(Token = "0x4000504")]
		[FieldOffset(Offset = "0x40")]
		public TextureArrayUserSettings emissiveArraySettings;

		[Token(Token = "0x4000505")]
		[FieldOffset(Offset = "0x48")]
		public TextureArrayUserSettings detailMaskArraySettings;

		[Token(Token = "0x4000506")]
		[FieldOffset(Offset = "0x50")]
		public TextureArrayUserSettings detailAlbedoArraySettings;

		[Token(Token = "0x4000507")]
		[FieldOffset(Offset = "0x58")]
		public TextureArrayUserSettings detailNormalArraySettings;

		[Token(Token = "0x60006FA")]
		[Address(RVA = "0x245EDA0", Offset = "0x245ADA0", VA = "0x245EDA0")]
		public void InitializeDefaultArraySettings(Resolution resolution, FilterMode filteringMode, CompressionType compressionType, CompressionQuality compressionQuality = CompressionQuality.MEDIUM, int anisotropicFilteringLevel = 1)
		{
		}

		[Token(Token = "0x60006FB")]
		[Address(RVA = "0x245ED2C", Offset = "0x245AD2C", VA = "0x245ED2C")]
		public TextureArrayGroup()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000D2")]
	public class MaterialProperties
	{
		[Token(Token = "0x4000508")]
		[FieldOffset(Offset = "0x10")]
		public bool foldOut;

		[Token(Token = "0x4000509")]
		[FieldOffset(Offset = "0x14")]
		public int texArrIndex;

		[Token(Token = "0x400050A")]
		[FieldOffset(Offset = "0x18")]
		public int matIndex;

		[Token(Token = "0x400050B")]
		[FieldOffset(Offset = "0x20")]
		public string materialName;

		[Token(Token = "0x400050C")]
		[FieldOffset(Offset = "0x28")]
		public Material originalMaterial;

		[Token(Token = "0x400050D")]
		[FieldOffset(Offset = "0x30")]
		public Color albedoTint;

		[Token(Token = "0x400050E")]
		[FieldOffset(Offset = "0x40")]
		public Vector4 uvTileOffset;

		[Token(Token = "0x400050F")]
		[FieldOffset(Offset = "0x50")]
		public float normalIntensity;

		[Token(Token = "0x4000510")]
		[FieldOffset(Offset = "0x54")]
		public float occlusionIntensity;

		[Token(Token = "0x4000511")]
		[FieldOffset(Offset = "0x58")]
		public float smoothnessIntensity;

		[Token(Token = "0x4000512")]
		[FieldOffset(Offset = "0x5C")]
		public float glossMapScale;

		[Token(Token = "0x4000513")]
		[FieldOffset(Offset = "0x60")]
		public float metalIntensity;

		[Token(Token = "0x4000514")]
		[FieldOffset(Offset = "0x64")]
		public Color emissionColor;

		[Token(Token = "0x4000515")]
		[FieldOffset(Offset = "0x74")]
		public Vector4 detailUVTileOffset;

		[Token(Token = "0x4000516")]
		[FieldOffset(Offset = "0x84")]
		public float alphaCutoff;

		[Token(Token = "0x4000517")]
		[FieldOffset(Offset = "0x88")]
		public Color specularColor;

		[Token(Token = "0x4000518")]
		[FieldOffset(Offset = "0x98")]
		public float detailNormalScale;

		[Token(Token = "0x4000519")]
		[FieldOffset(Offset = "0x9C")]
		public float heightIntensity;

		[Token(Token = "0x400051A")]
		[FieldOffset(Offset = "0xA0")]
		public float uvSec;

		[Token(Token = "0x400051B")]
		[FieldOffset(Offset = "0xA4")]
		public int alphaMode;

		[Token(Token = "0x400051C")]
		[FieldOffset(Offset = "0xA8")]
		public bool specularWorkflow;

		[Token(Token = "0x60006FC")]
		[Address(RVA = "0x245EFDC", Offset = "0x245AFDC", VA = "0x245EFDC")]
		public bool IsSameAs(MaterialProperties toCompare)
		{
			return default;
		}

		[Token(Token = "0x60006FD")]
		[Address(RVA = "0x245F230", Offset = "0x245B230", VA = "0x245F230")]
		public static Texture2D NewTexture()
		{
			return null;
		}

		[Token(Token = "0x60006FE")]
		[Address(RVA = "0x245F2F8", Offset = "0x245B2F8", VA = "0x245F2F8")]
		public void BurnAttrToImg(ref Texture2D burnOn, int index, int textureArrayIndex)
		{
		}

		[Token(Token = "0x60006FF")]
		[Address(RVA = "0x245F644", Offset = "0x245B644", VA = "0x245F644")]
		public void FillPropertiesFromMaterial(Material material, CombiningInformation combineInfo)
		{
		}

		[Token(Token = "0x6000700")]
		[Address(RVA = "0x245FE20", Offset = "0x245BE20", VA = "0x245FE20")]
		public MaterialProperties()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000D3")]
	public class MeshData
	{
		[Token(Token = "0x400051D")]
		[FieldOffset(Offset = "0x10")]
		public List<MeshFilter> meshFilters;

		[Token(Token = "0x400051E")]
		[FieldOffset(Offset = "0x18")]
		public List<MeshRenderer> meshRenderers;

		[Token(Token = "0x400051F")]
		[FieldOffset(Offset = "0x20")]
		public List<SkinnedMeshRenderer> skinnedMeshRenderers;

		[Token(Token = "0x4000520")]
		[FieldOffset(Offset = "0x28")]
		public Material[] originalMaterials;

		[Token(Token = "0x4000521")]
		[FieldOffset(Offset = "0x30")]
		public Mesh[] outputMeshes;

		[Token(Token = "0x4000522")]
		[FieldOffset(Offset = "0x38")]
		public Matrix4x4[] outputMatrices;

		[Token(Token = "0x6000701")]
		[Address(RVA = "0x245FE6C", Offset = "0x245BE6C", VA = "0x245FE6C")]
		public MeshData()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000D4")]
	public class CombineMetaData
	{
		[Token(Token = "0x4000523")]
		[FieldOffset(Offset = "0x10")]
		public Material material;

		[Token(Token = "0x4000524")]
		[FieldOffset(Offset = "0x18")]
		public MaterialProperties materialProperties;

		[Token(Token = "0x4000525")]
		[FieldOffset(Offset = "0x20")]
		public MaterialProperties tempMaterialProperties;

		[Token(Token = "0x4000526")]
		[FieldOffset(Offset = "0x28")]
		public List<MeshData> meshesData;

		[Token(Token = "0x6000702")]
		[Address(RVA = "0x245FE78", Offset = "0x245BE78", VA = "0x245FE78")]
		public CombineMetaData()
		{
		}
	}

	[Serializable]
	[Token(Token = "0x20000D5")]
	public class MaterialEntity
	{
		[Token(Token = "0x4000527")]
		[FieldOffset(Offset = "0x10")]
		public List<CombineMetaData> combinedMats;

		[Token(Token = "0x4000528")]
		[FieldOffset(Offset = "0x18")]
		public int textArrIndex;

		[Token(Token = "0x4000529")]
		[FieldOffset(Offset = "0x20")]
		public Texture2D diffuseMap;

		[Token(Token = "0x400052A")]
		[FieldOffset(Offset = "0x28")]
		public Texture2D metallicMap;

		[Token(Token = "0x400052B")]
		[FieldOffset(Offset = "0x30")]
		public Texture2D specularMap;

		[Token(Token = "0x400052C")]
		[FieldOffset(Offset = "0x38")]
		public Texture2D normalMap;

		[Token(Token = "0x400052D")]
		[FieldOffset(Offset = "0x40")]
		public Texture2D heightMap;

		[Token(Token = "0x400052E")]
		[FieldOffset(Offset = "0x48")]
		public Texture2D occlusionMap;

		[Token(Token = "0x400052F")]
		[FieldOffset(Offset = "0x50")]
		public Texture2D emissionMap;

		[Token(Token = "0x4000530")]
		[FieldOffset(Offset = "0x58")]
		public Texture2D detailMaskMap;

		[Token(Token = "0x4000531")]
		[FieldOffset(Offset = "0x60")]
		public Texture2D detailAlbedoMap;

		[Token(Token = "0x4000532")]
		[FieldOffset(Offset = "0x68")]
		public Texture2D detailNormalMap;

		[Token(Token = "0x6000703")]
		[Address(RVA = "0x245FEFC", Offset = "0x245BEFC", VA = "0x245FEFC")]
		public bool HasAnyTextures()
		{
			return default;
		}

		[Token(Token = "0x6000704")]
		[Address(RVA = "0x24600E0", Offset = "0x245C0E0", VA = "0x24600E0")]
		public MaterialEntity()
		{
		}
	}

	[Token(Token = "0x40004E1")]
	[FieldOffset(Offset = "0x10")]
	public List<MaterialEntity> materialEntities;

	[Token(Token = "0x40004E2")]
	[FieldOffset(Offset = "0x18")]
	public TextureArrayGroup textureArraysSettings;

	[Token(Token = "0x40004E3")]
	[FieldOffset(Offset = "0x20")]
	public DiffuseColorSpace diffuseColorSpace;

	[Token(Token = "0x40004E4")]
	[FieldOffset(Offset = "0x28")]
	public Material[] combinedMaterials;

	[Token(Token = "0x60006EF")]
	[Address(RVA = "0x245DF20", Offset = "0x2459F20", VA = "0x245DF20")]
	public bool ShouldGenerateMetallicArray()
	{
		return default;
	}

	[Token(Token = "0x60006F0")]
	[Address(RVA = "0x245E09C", Offset = "0x245A09C", VA = "0x245E09C")]
	public bool ShouldGenerateSpecularArray()
	{
		return default;
	}

	[Token(Token = "0x60006F1")]
	[Address(RVA = "0x245E218", Offset = "0x245A218", VA = "0x245E218")]
	public bool ShouldGenerateNormalArray()
	{
		return default;
	}

	[Token(Token = "0x60006F2")]
	[Address(RVA = "0x245E394", Offset = "0x245A394", VA = "0x245E394")]
	public bool ShouldGenerateHeightArray()
	{
		return default;
	}

	[Token(Token = "0x60006F3")]
	[Address(RVA = "0x245E510", Offset = "0x245A510", VA = "0x245E510")]
	public bool ShouldGenerateOcclusionArray()
	{
		return default;
	}

	[Token(Token = "0x60006F4")]
	[Address(RVA = "0x245E68C", Offset = "0x245A68C", VA = "0x245E68C")]
	public bool ShouldGenerateEmissionArray()
	{
		return default;
	}

	[Token(Token = "0x60006F5")]
	[Address(RVA = "0x245E808", Offset = "0x245A808", VA = "0x245E808")]
	public bool ShouldGenerateDetailMaskArray()
	{
		return default;
	}

	[Token(Token = "0x60006F6")]
	[Address(RVA = "0x245E984", Offset = "0x245A984", VA = "0x245E984")]
	public bool ShouldGenerateDetailAlbedoArray()
	{
		return default;
	}

	[Token(Token = "0x60006F7")]
	[Address(RVA = "0x245EB00", Offset = "0x245AB00", VA = "0x245EB00")]
	public bool ShouldGenerateDetailNormalArray()
	{
		return default;
	}

	[Token(Token = "0x60006F8")]
	[Address(RVA = "0x245EC7C", Offset = "0x245AC7C", VA = "0x245EC7C")]
	public CombiningInformation()
	{
	}
}
