using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x2000157")]
public class Example_LocalizedString : MonoBehaviour
{
	[Token(Token = "0x4000834")]
	[FieldOffset(Offset = "0x20")]
	public LocalizedString _MyLocalizedString;

	[Token(Token = "0x4000835")]
	[FieldOffset(Offset = "0x38")]
	public string _NormalString;

	[Token(Token = "0x4000836")]
	[FieldOffset(Offset = "0x40")]
	[TermsPopup("")]
	public string _StringWithTermPopup;

	[Token(Token = "0x6000989")]
	[Address(RVA = "0x2492D1C", Offset = "0x248ED1C", VA = "0x2492D1C")]
	public void Start()
	{
	}

	[Token(Token = "0x600098A")]
	[Address(RVA = "0x2493048", Offset = "0x248F048", VA = "0x2493048")]
	public Example_LocalizedString()
	{
	}
}
