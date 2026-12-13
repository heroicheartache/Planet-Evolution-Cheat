using Il2CppDummyDll;
using TMPro;

namespace PlanetEvolution;

[Token(Token = "0x20002F5")]
public class UnusedAdTicketsExchangePopup : AbstractPopup
{
	[Token(Token = "0x4001260")]
	[FieldOffset(Offset = "0x30")]
	public TextMeshProUGUI AdTicketsText;

	[Token(Token = "0x4001261")]
	[FieldOffset(Offset = "0x38")]
	public TextMeshProUGUI BlackHolesText;

	[Token(Token = "0x600195E")]
	[Address(RVA = "0x22C2EC0", Offset = "0x22BEEC0", VA = "0x22C2EC0", Slot = "5")]
	internal override void Show(PopupArgs popupArgs)
	{
	}

	[Token(Token = "0x600195F")]
	[Address(RVA = "0x22C3038", Offset = "0x22BF038", VA = "0x22C3038", Slot = "7")]
	public override void OnButtonPressed(string buttonName)
	{
	}

	[Token(Token = "0x6001960")]
	[Address(RVA = "0x22C327C", Offset = "0x22BF27C", VA = "0x22C327C", Slot = "8")]
	public override PopupTypes bqb()
	{
		return default;
	}

	[Token(Token = "0x6001961")]
	[Address(RVA = "0x22C3288", Offset = "0x22BF288", VA = "0x22C3288")]
	public UnusedAdTicketsExchangePopup()
	{
	}
}
