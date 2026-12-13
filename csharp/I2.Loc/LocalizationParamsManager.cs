using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x20001B3")]
public class LocalizationParamsManager : MonoBehaviour, ILocalizationParamsManager
{
	[Serializable]
	[Token(Token = "0x20001B4")]
	public struct ParamValue
	{
		[Token(Token = "0x4000961")]
		[FieldOffset(Offset = "0x0")]
		public string Name;

		[Token(Token = "0x4000962")]
		[FieldOffset(Offset = "0x8")]
		public string Value;
	}

	[Token(Token = "0x400095F")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	public List<ParamValue> _Params;

	[Token(Token = "0x4000960")]
	[FieldOffset(Offset = "0x28")]
	public bool _IsGlobalManager;

	[Token(Token = "0x6000BF5")]
	[Address(RVA = "0x21D5AD4", Offset = "0x21D1AD4", VA = "0x21D5AD4", Slot = "4")]
	public string GetParameterValue(string ParamName)
	{
		return null;
	}

	[Token(Token = "0x6000BF6")]
	[Address(RVA = "0x21D5BA0", Offset = "0x21D1BA0", VA = "0x21D5BA0")]
	public void SetParameterValue(string ParamName, string ParamValue, bool localize = true)
	{
	}

	[Token(Token = "0x6000BF7")]
	[Address(RVA = "0x21D5D3C", Offset = "0x21D1D3C", VA = "0x21D5D3C")]
	public void OnLocalize()
	{
	}

	[Token(Token = "0x6000BF8")]
	[Address(RVA = "0x21D5E00", Offset = "0x21D1E00", VA = "0x21D5E00", Slot = "5")]
	public virtual void OnEnable()
	{
	}

	[Token(Token = "0x6000BF9")]
	[Address(RVA = "0x21D5E14", Offset = "0x21D1E14", VA = "0x21D5E14")]
	public void DoAutoRegister()
	{
	}

	[Token(Token = "0x6000BFA")]
	[Address(RVA = "0x21D5F40", Offset = "0x21D1F40", VA = "0x21D5F40")]
	public void OnDisable()
	{
	}

	[Token(Token = "0x6000BFB")]
	[Address(RVA = "0x21D5FC8", Offset = "0x21D1FC8", VA = "0x21D5FC8")]
	public LocalizationParamsManager()
	{
	}
}
