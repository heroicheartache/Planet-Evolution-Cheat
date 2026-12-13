using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x2000253")]
public struct InputEventArgs
{
	[Token(Token = "0x4000DE0")]
	[FieldOffset(Offset = "0x0")]
	public int fingerID;

	[Token(Token = "0x4000DE1")]
	[FieldOffset(Offset = "0x4")]
	public Vector2 screenPosition;
}
