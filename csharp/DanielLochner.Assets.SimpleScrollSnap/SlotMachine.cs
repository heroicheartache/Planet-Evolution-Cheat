using Il2CppDummyDll;
using UnityEngine;

namespace DanielLochner.Assets.SimpleScrollSnap;

[Token(Token = "0x200014C")]
public class SlotMachine : MonoBehaviour
{
	[Token(Token = "0x400080D")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private SimpleScrollSnap[] slots;

	[Token(Token = "0x600095A")]
	[Address(RVA = "0x2490700", Offset = "0x248C700", VA = "0x2490700")]
	public void Spin()
	{
	}

	[Token(Token = "0x600095B")]
	[Address(RVA = "0x24907DC", Offset = "0x248C7DC", VA = "0x24907DC")]
	public SlotMachine()
	{
	}
}
