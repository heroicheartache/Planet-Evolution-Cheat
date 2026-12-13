using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

[Token(Token = "0x2000257")]
public class be : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
{
	[Token(Token = "0x4000DF4")]
	[FieldOffset(Offset = "0x20")]
	public UnityEvent<PointerEventData> OnPointerDownEvent;

	[Token(Token = "0x4000DF5")]
	[FieldOffset(Offset = "0x28")]
	public UnityEvent<PointerEventData> OnPointerUpEvent;

	[Token(Token = "0x60010CD")]
	[Address(RVA = "0x2210E08", Offset = "0x220CE08", VA = "0x2210E08", Slot = "4")]
	public void OnPointerDown(PointerEventData eventData)
	{
	}

	[Token(Token = "0x60010CE")]
	[Address(RVA = "0x2210E68", Offset = "0x220CE68", VA = "0x2210E68", Slot = "5")]
	public void OnPointerUp(PointerEventData eventData)
	{
	}

	[Token(Token = "0x60010CF")]
	[Address(RVA = "0x2210EC8", Offset = "0x220CEC8", VA = "0x2210EC8")]
	public be()
	{
	}
}
