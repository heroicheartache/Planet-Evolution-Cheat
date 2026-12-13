using System.Collections.Generic;
using BrainFailProductions.PolyFewRuntime;
using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFew;

[Token(Token = "0x20000D6")]
[ExecuteInEditMode]
public class ObjectMaterialLinks : MonoBehaviour
{
	[Token(Token = "0x4000533")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private List<CombiningInformation.MaterialEntity> linkedEntities;

	[Token(Token = "0x4000534")]
	[FieldOffset(Offset = "0x28")]
	public List<PolyfewRuntime.MaterialProperties> materialsProperties;

	[Token(Token = "0x4000535")]
	[FieldOffset(Offset = "0x30")]
	public Texture2D linkedAttrImg;

	[Token(Token = "0x17000042")]
	public List<CombiningInformation.MaterialEntity> linkedMaterialEntities
	{
		[Token(Token = "0x6000705")]
		[Address(RVA = "0x2460164", Offset = "0x245C164", VA = "0x2460164")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000706")]
		[Address(RVA = "0x2460170", Offset = "0x245C170", VA = "0x2460170")]
		set
		{
		}
	}

	[Token(Token = "0x6000707")]
	[Address(RVA = "0x2460474", Offset = "0x245C474", VA = "0x2460474")]
	private void Start()
	{
	}

	[Token(Token = "0x6000708")]
	[Address(RVA = "0x24607A8", Offset = "0x245C7A8", VA = "0x24607A8")]
	public ObjectMaterialLinks()
	{
	}
}
