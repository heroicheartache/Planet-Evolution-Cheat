using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Token(Token = "0x200022D")]
public class AlreadyAssignedException : Exception
{
	[Token(Token = "0x6000FB2")]
	[Address(RVA = "0x21FC4C0", Offset = "0x21F84C0", VA = "0x21FC4C0")]
	public AlreadyAssignedException()
	{
	}

	[Token(Token = "0x6000FB3")]
	[Address(RVA = "0x21FC520", Offset = "0x21F8520", VA = "0x21FC520")]
	public AlreadyAssignedException(string message)
	{
	}

	[Token(Token = "0x6000FB4")]
	[Address(RVA = "0x21FC590", Offset = "0x21F8590", VA = "0x21FC590")]
	public AlreadyAssignedException(string message, Exception exception)
	{
	}
}
