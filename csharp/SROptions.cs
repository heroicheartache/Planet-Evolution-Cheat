using System;
using System.Reflection;
using Il2CppDummyDll;
using UnityEngine.Rendering.Universal;

[Token(Token = "0x2000073")]
public class SROptions
{
	[Token(Token = "0x40002C7")]
	[FieldOffset(Offset = "0x10")]
	private Type universalRenderPipelineAssetType;

	[Token(Token = "0x40002C8")]
	[FieldOffset(Offset = "0x18")]
	private FieldInfo mainLightShadowmapResolutionFieldInfo;

	[Token(Token = "0x1700002F")]
	public ShadowResolution MainLightShadowResolution
	{
		[Token(Token = "0x6000492")]
		[Address(RVA = "0x242F06C", Offset = "0x242B06C", VA = "0x242F06C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000493")]
		[Address(RVA = "0x242F148", Offset = "0x242B148", VA = "0x242F148")]
		set
		{
		}
	}

	[Token(Token = "0x6000491")]
	[Address(RVA = "0x242EF60", Offset = "0x242AF60", VA = "0x242EF60")]
	private void InitializeShadowMapFieldInfo()
	{
	}

	[Token(Token = "0x6000494")]
	[Address(RVA = "0x242F218", Offset = "0x242B218", VA = "0x242F218")]
	public SROptions()
	{
	}
}
