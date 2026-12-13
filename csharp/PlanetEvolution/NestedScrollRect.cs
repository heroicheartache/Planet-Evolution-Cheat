using Il2CppDummyDll;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PlanetEvolution;

[Token(Token = "0x2000286")]
public class NestedScrollRect : ScrollRect
{
	[Token(Token = "0x4000F20")]
	[FieldOffset(Offset = "0x130")]
	private bool csv;

	[Token(Token = "0x6001554")]
	[Address(RVA = "0x2259B24", Offset = "0x2255B24", VA = "0x2259B24", Slot = "43")]
	public override void OnInitializePotentialDrag(PointerEventData eventData)
	{
	}

	[Token(Token = "0x6001555")]
	[Address(RVA = "0x2259C24", Offset = "0x2255C24", VA = "0x2259C24", Slot = "46")]
	public override void OnDrag(PointerEventData eventData)
	{
	}

	[Token(Token = "0x6001556")]
	[Address(RVA = "0x2259D3C", Offset = "0x2255D3C", VA = "0x2259D3C", Slot = "44")]
	public override void OnBeginDrag(PointerEventData eventData)
	{
	}

	[Token(Token = "0x6001557")]
	[Address(RVA = "0x2259EF4", Offset = "0x2255EF4", VA = "0x2259EF4", Slot = "45")]
	public override void OnEndDrag(PointerEventData eventData)
	{
	}

	[Token(Token = "0x6001558")]
	[Address(RVA = "0x225A008", Offset = "0x2256008", VA = "0x225A008")]
	public NestedScrollRect()
	{
	}
}
