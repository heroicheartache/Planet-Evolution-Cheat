using Il2CppDummyDll;
using UnityEngine;

namespace DanielLochner.Assets.SimpleScrollSnap;

[Token(Token = "0x200014F")]
public class ExpandInformation : MonoBehaviour
{
	[Token(Token = "0x4000816")]
	[FieldOffset(Offset = "0x20")]
	private bool expanded;

	[Token(Token = "0x6000968")]
	[Address(RVA = "0x2490E98", Offset = "0x248CE98", VA = "0x2490E98")]
	public void Expand()
	{
	}

	[Token(Token = "0x6000969")]
	[Address(RVA = "0x2490F4C", Offset = "0x248CF4C", VA = "0x2490F4C")]
	public ExpandInformation()
	{
	}
}
