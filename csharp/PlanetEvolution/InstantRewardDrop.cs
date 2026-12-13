using CodeStage.AntiCheat.ObscuredTypes;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Token(Token = "0x200024D")]
public class InstantRewardDrop : AbstractDrop
{
	[Token(Token = "0x4000DC4")]
	[FieldOffset(Offset = "0xA0")]
	private ObscuredDouble clr;

	[Token(Token = "0x600103C")]
	[Address(RVA = "0x22075C4", Offset = "0x22035C4", VA = "0x22075C4", Slot = "4")]
	internal override void hz()
	{
	}

	[Token(Token = "0x600103D")]
	[Address(RVA = "0x22075EC", Offset = "0x22035EC", VA = "0x22075EC", Slot = "5")]
	protected override void ie()
	{
	}

	[Token(Token = "0x600103E")]
	[Address(RVA = "0x2207704", Offset = "0x2203704", VA = "0x2207704", Slot = "6")]
	protected override void @if()
	{
	}

	[Token(Token = "0x600103F")]
	[Address(RVA = "0x22078B0", Offset = "0x22038B0", VA = "0x22078B0", Slot = "7")]
	protected override DropType ig()
	{
		return default;
	}

	[Token(Token = "0x6001040")]
	[Address(RVA = "0x22078BC", Offset = "0x22038BC", VA = "0x22078BC")]
	public InstantRewardDrop()
	{
	}
}
