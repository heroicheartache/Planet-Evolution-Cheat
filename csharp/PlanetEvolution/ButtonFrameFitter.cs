using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x20002B3")]
public class ButtonFrameFitter : MonoBehaviour
{
	[Token(Token = "0x4001070")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private RectTransform mRectTransform;

	[Token(Token = "0x4001071")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private RectTransform buttonRectTransform;

	[Token(Token = "0x4001072")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private float adaptedWitdh;

	[Token(Token = "0x4001073")]
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	private float adaptedHeight;

	[Token(Token = "0x60017A7")]
	[Address(RVA = "0x2293CB8", Offset = "0x228FCB8", VA = "0x2293CB8")]
	public void OnButtonLayoutChanged()
	{
	}

	[Token(Token = "0x60017A8")]
	[Address(RVA = "0x2293D28", Offset = "0x228FD28", VA = "0x2293D28")]
	public ButtonFrameFitter()
	{
	}
}
