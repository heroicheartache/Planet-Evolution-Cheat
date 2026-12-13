using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TheWall;

[Token(Token = "0x200009A")]
public class OpenHyperLinks : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	[Token(Token = "0x4000391")]
	[FieldOffset(Offset = "0x20")]
	private TextMeshProUGUI theText;

	[Token(Token = "0x4000392")]
	[FieldOffset(Offset = "0x28")]
	public Camera TheCamera;

	[Token(Token = "0x600061C")]
	[Address(RVA = "0x2440E70", Offset = "0x243CE70", VA = "0x2440E70")]
	private void Start()
	{
	}

	[Token(Token = "0x600061D")]
	[Address(RVA = "0x2440EC8", Offset = "0x243CEC8", VA = "0x2440EC8", Slot = "4")]
	public void OnPointerClick(PointerEventData eventData)
	{
	}

	[Token(Token = "0x600061E")]
	[Address(RVA = "0x244106C", Offset = "0x243D06C", VA = "0x244106C")]
	public OpenHyperLinks()
	{
	}
}
