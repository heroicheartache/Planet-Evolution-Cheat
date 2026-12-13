using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x2000345")]
internal sealed class PendingServerAcknowledgements
{
	[Token(Token = "0x4001476")]
	[FieldOffset(Offset = "0x10")]
	public List<string> EventIds;

	[Token(Token = "0x4001477")]
	[FieldOffset(Offset = "0x18")]
	public float TotalIapRevenue;

	[Token(Token = "0x6001C01")]
	[Address(RVA = "0x2344538", Offset = "0x2340538", VA = "0x2344538")]
	public PendingServerAcknowledgements()
	{
	}
}
