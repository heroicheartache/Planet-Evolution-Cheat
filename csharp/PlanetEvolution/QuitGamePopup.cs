using Il2CppDummyDll;

namespace PlanetEvolution;

[Token(Token = "0x20002ED")]
public class QuitGamePopup : AbstractPopup
{
	[Token(Token = "0x600192C")]
	[Address(RVA = "0x22BF7CC", Offset = "0x22BB7CC", VA = "0x22BF7CC", Slot = "8")]
	public override PopupTypes bqb()
	{
		return default;
	}

	[Token(Token = "0x600192D")]
	[Address(RVA = "0x22BF7D8", Offset = "0x22BB7D8", VA = "0x22BF7D8", Slot = "7")]
	public override void OnButtonPressed(string buttonName)
	{
	}

	[Token(Token = "0x600192E")]
	[Address(RVA = "0x22BF968", Offset = "0x22BB968", VA = "0x22BF968")]
	public QuitGamePopup()
	{
	}
}
