using DigitalOpus.MB.Core;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000012")]
public class BakeTexturesAtRuntime : MonoBehaviour
{
	[Token(Token = "0x4000058")]
	[FieldOffset(Offset = "0x20")]
	public GameObject target;

	[Token(Token = "0x4000059")]
	[FieldOffset(Offset = "0x28")]
	private float elapsedTime;

	[Token(Token = "0x400005A")]
	[FieldOffset(Offset = "0x30")]
	private MB3_TextureCombiner.CreateAtlasesCoroutineResult result;

	[Token(Token = "0x600002C")]
	[Address(RVA = "0x21AD13C", Offset = "0x21A913C", VA = "0x21AD13C")]
	public string GetShaderNameForPipeline()
	{
		return null;
	}

	[Token(Token = "0x600002D")]
	[Address(RVA = "0x21AD1E8", Offset = "0x21A91E8", VA = "0x21AD1E8")]
	private void OnGUI()
	{
	}

	[Token(Token = "0x600002E")]
	[Address(RVA = "0x21AD748", Offset = "0x21A9748", VA = "0x21AD748")]
	private void OnBuiltAtlasesSuccess()
	{
	}

	[Token(Token = "0x600002F")]
	[Address(RVA = "0x21AD968", Offset = "0x21A9968", VA = "0x21AD968")]
	public BakeTexturesAtRuntime()
	{
	}
}
