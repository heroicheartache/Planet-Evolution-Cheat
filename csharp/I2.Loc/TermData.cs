using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Serializable]
[Token(Token = "0x20001A8")]
public class TermData
{
	[Token(Token = "0x400094D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	public string Term;

	[Token(Token = "0x400094E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public eTermType TermType;

	[NonSerialized]
	[Token(Token = "0x400094F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	public string Description;

	[Token(Token = "0x4000950")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	public string[] Languages;

	[Token(Token = "0x4000951")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	public byte[] Flags;

	[Token(Token = "0x4000952")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	[SerializeField]
	private string[] Languages_Touch;

	[Token(Token = "0x6000BC6")]
	[Address(RVA = "0x21D3758", Offset = "0x21CF758", VA = "0x21D3758")]
	public string GetTranslation(int idx, [Optional] string specialization, bool editMode = false)
	{
		return null;
	}

	[Token(Token = "0x6000BC7")]
	[Address(RVA = "0x21D389C", Offset = "0x21CF89C", VA = "0x21D389C")]
	public void SetTranslation(int idx, string translation, [Optional] string specialization)
	{
	}

	[Token(Token = "0x6000BC8")]
	[Address(RVA = "0x21D3958", Offset = "0x21CF958", VA = "0x21D3958")]
	public void RemoveSpecialization(string specialization)
	{
	}

	[Token(Token = "0x6000BC9")]
	[Address(RVA = "0x21D39B4", Offset = "0x21CF9B4", VA = "0x21D39B4")]
	public void RemoveSpecialization(int idx, string specialization)
	{
	}

	[Token(Token = "0x6000BCA")]
	[Address(RVA = "0x21D3B3C", Offset = "0x21CFB3C", VA = "0x21D3B3C")]
	public bool IsAutoTranslated(int idx, bool IsTouch)
	{
		return default;
	}

	[Token(Token = "0x6000BCB")]
	[Address(RVA = "0x21D3B78", Offset = "0x21CFB78", VA = "0x21D3B78")]
	public void Validate()
	{
	}

	[Token(Token = "0x6000BCC")]
	[Address(RVA = "0x21D3D08", Offset = "0x21CFD08", VA = "0x21D3D08")]
	public bool IsTerm(string name, bool allowCategoryMistmatch)
	{
		return default;
	}

	[Token(Token = "0x6000BCD")]
	[Address(RVA = "0x21D3D98", Offset = "0x21CFD98", VA = "0x21D3D98")]
	public bool HasSpecializations()
	{
		return default;
	}

	[Token(Token = "0x6000BCE")]
	[Address(RVA = "0x21D3E8C", Offset = "0x21CFE8C", VA = "0x21D3E8C")]
	public List<string> GetAllSpecializations()
	{
		return null;
	}

	[Token(Token = "0x6000BCF")]
	[Address(RVA = "0x21D3F78", Offset = "0x21CFF78", VA = "0x21D3F78")]
	public TermData()
	{
	}
}
