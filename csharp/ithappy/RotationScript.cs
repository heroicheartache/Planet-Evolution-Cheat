using Il2CppDummyDll;
using UnityEngine;

namespace ithappy;

[Token(Token = "0x2000149")]
public class RotationScript : MonoBehaviour
{
	[Token(Token = "0x200014A")]
	public enum RotationAxis
	{
		[Token(Token = "0x4000805")]
		X,
		[Token(Token = "0x4000806")]
		Y,
		[Token(Token = "0x4000807")]
		Z
	}

	[Token(Token = "0x4000802")]
	[FieldOffset(Offset = "0x20")]
	public RotationAxis rotationAxis;

	[Token(Token = "0x4000803")]
	[FieldOffset(Offset = "0x24")]
	public float rotationSpeed;

	[Token(Token = "0x6000955")]
	[Address(RVA = "0x24903E4", Offset = "0x248C3E4", VA = "0x24903E4")]
	private void Update()
	{
	}

	[Token(Token = "0x6000956")]
	[Address(RVA = "0x2490550", Offset = "0x248C550", VA = "0x2490550")]
	public RotationScript()
	{
	}
}
