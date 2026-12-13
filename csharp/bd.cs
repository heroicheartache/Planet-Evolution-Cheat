using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

[Token(Token = "0x2000256")]
public class bd : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerClickHandler
{
	[Token(Token = "0x4000DF2")]
	[FieldOffset(Offset = "0x20")]
	public UnityEvent<PointerEventData> OnPointerDownEvent;

	[Token(Token = "0x4000DF3")]
	[FieldOffset(Offset = "0x28")]
	public UnityEvent<PointerEventData> OnPointerClickEvent;

	[Token(Token = "0x60010CA")]
	[Address(RVA = "0x2210D24", Offset = "0x220CD24", VA = "0x2210D24", Slot = "4")]
	public void OnPointerDown(PointerEventData eventData)
	{
	}

	[Token(Token = "0x60010CB")]
	[Address(RVA = "0x2210D90", Offset = "0x220CD90", VA = "0x2210D90", Slot = "5")]
	public void OnPointerClick(PointerEventData eventData)
	{
	}

	[Token(Token = "0x60010CC")]
	[Address(RVA = "0x2210DFC", Offset = "0x220CDFC", VA = "0x2210DFC")]
	public bd()
	{
	}
}
