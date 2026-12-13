using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFew.AsImpL;

[Token(Token = "0x2000120")]
public class MultiObjectImporter : ObjectImporter
{
	[Token(Token = "0x40006F7")]
	[FieldOffset(Offset = "0x68")]
	public bool autoLoadOnStart;

	[Token(Token = "0x40006F8")]
	[FieldOffset(Offset = "0x70")]
	public List<ModelImportInfo> objectsList;

	[Token(Token = "0x40006F9")]
	[FieldOffset(Offset = "0x78")]
	public ImportOptions defaultImportOptions;

	[Token(Token = "0x40006FA")]
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	private PathSettings pathSettings;

	[Token(Token = "0x1700006F")]
	public string RootPath
	{
		[Token(Token = "0x600084C")]
		[Address(RVA = "0x247DAD4", Offset = "0x2479AD4", VA = "0x247DAD4")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x600084D")]
	[Address(RVA = "0x247DCE0", Offset = "0x2479CE0", VA = "0x247DCE0")]
	public void ImportModelListAsync(ModelImportInfo[] modelsInfo)
	{
	}

	[Token(Token = "0x600084E")]
	[Address(RVA = "0x247E04C", Offset = "0x247A04C", VA = "0x247E04C", Slot = "10")]
	protected virtual void Start()
	{
	}

	[Token(Token = "0x600084F")]
	[Address(RVA = "0x247E0C8", Offset = "0x247A0C8", VA = "0x247E0C8")]
	public MultiObjectImporter()
	{
	}
}
