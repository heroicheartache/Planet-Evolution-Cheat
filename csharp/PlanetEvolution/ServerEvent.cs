using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x2000340")]
public class ServerEvent
{
	[Token(Token = "0x400146A")]
	[FieldOffset(Offset = "0x10")]
	public string UU_ID;

	[Token(Token = "0x400146B")]
	[FieldOffset(Offset = "0x18")]
	public string Type;

	[Token(Token = "0x400146C")]
	[FieldOffset(Offset = "0x20")]
	public string Description;

	[Token(Token = "0x400146D")]
	[FieldOffset(Offset = "0x28")]
	public string Payload;

	[Token(Token = "0x6001BD3")]
	[Address(RVA = "0x23143B0", Offset = "0x23103B0", VA = "0x23143B0", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6001BD4")]
	[Address(RVA = "0x2314514", Offset = "0x2310514", VA = "0x2314514")]
	public ServerEvent()
	{
	}
}
