using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Token(Token = "0x200022E")]
public class AlreadyInitializedException : Exception
{
	[Token(Token = "0x6000FB5")]
	[Address(RVA = "0x21FC608", Offset = "0x21F8608", VA = "0x21FC608")]
	public AlreadyInitializedException()
	{
	}

	[Token(Token = "0x6000FB6")]
	[Address(RVA = "0x21FC668", Offset = "0x21F8668", VA = "0x21FC668")]
	public AlreadyInitializedException(string message)
	{
	}

	[Token(Token = "0x6000FB7")]
	[Address(RVA = "0x21FC6D8", Offset = "0x21F86D8", VA = "0x21FC6D8")]
	public AlreadyInitializedException(string message, Exception exception)
	{
	}
}
