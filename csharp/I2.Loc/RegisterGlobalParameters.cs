using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x20001BE")]
public class RegisterGlobalParameters : MonoBehaviour, ILocalizationParamsManager
{
	[Token(Token = "0x6000C17")]
	[Address(RVA = "0x21DA054", Offset = "0x21D6054", VA = "0x21DA054", Slot = "5")]
	public virtual void OnEnable()
	{
	}

	[Token(Token = "0x6000C18")]
	[Address(RVA = "0x21DA180", Offset = "0x21D6180", VA = "0x21DA180", Slot = "6")]
	public virtual void OnDisable()
	{
	}

	[Token(Token = "0x6000C19")]
	[Address(RVA = "0x21DA208", Offset = "0x21D6208", VA = "0x21DA208", Slot = "7")]
	public virtual string GetParameterValue(string ParamName)
	{
		return null;
	}

	[Token(Token = "0x6000C1A")]
	[Address(RVA = "0x21DA214", Offset = "0x21D6214", VA = "0x21DA214")]
	public RegisterGlobalParameters()
	{
	}
}
