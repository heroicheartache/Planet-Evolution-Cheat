using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Token(Token = "0x20002AB")]
public class UpgradePurchasedEventArgs : EventArgs
{
	[Token(Token = "0x4001037")]
	[FieldOffset(Offset = "0x10")]
	public int Index;

	[Token(Token = "0x4001038")]
	[FieldOffset(Offset = "0x14")]
	public int Count;

	[Token(Token = "0x600174D")]
	[Address(RVA = "0x2287D2C", Offset = "0x2283D2C", VA = "0x2287D2C")]
	public UpgradePurchasedEventArgs()
	{
	}
}
