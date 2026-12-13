using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace I2.Loc;

[Token(Token = "0x20001AC")]
public class CustomLocalizeCallback : MonoBehaviour
{
	[Token(Token = "0x4000955")]
	[FieldOffset(Offset = "0x20")]
	public UnityEvent _OnLocalize;

	[Token(Token = "0x6000BD9")]
	[Address(RVA = "0x21D43D4", Offset = "0x21D03D4", VA = "0x21D43D4")]
	public void OnEnable()
	{
	}

	[Token(Token = "0x6000BDA")]
	[Address(RVA = "0x21D44A8", Offset = "0x21D04A8", VA = "0x21D44A8")]
	public void OnDisable()
	{
	}

	[Token(Token = "0x6000BDB")]
	[Address(RVA = "0x21D4554", Offset = "0x21D0554", VA = "0x21D4554")]
	public void OnLocalize()
	{
	}

	[Token(Token = "0x6000BDC")]
	[Address(RVA = "0x21D4574", Offset = "0x21D0574", VA = "0x21D4574")]
	public CustomLocalizeCallback()
	{
	}
}
