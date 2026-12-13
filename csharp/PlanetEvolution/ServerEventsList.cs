using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Serializable]
[Token(Token = "0x2000343")]
public class ServerEventsList
{
	[Token(Token = "0x4001471")]
	[FieldOffset(Offset = "0x10")]
	public List<ServerEvent> serverEventList;

	[Token(Token = "0x6001BFA")]
	[Address(RVA = "0x2315618", Offset = "0x2311618", VA = "0x2315618")]
	public ServerEventsList()
	{
	}
}
