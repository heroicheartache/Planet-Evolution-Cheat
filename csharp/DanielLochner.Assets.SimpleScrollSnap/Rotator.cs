using Il2CppDummyDll;
using UnityEngine;

namespace DanielLochner.Assets.SimpleScrollSnap;

[Token(Token = "0x200014E")]
public class Rotator : MonoBehaviour
{
	[Token(Token = "0x4000815")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private float rotationSpeed;

	[Token(Token = "0x6000966")]
	[Address(RVA = "0x2490DE8", Offset = "0x248CDE8", VA = "0x2490DE8")]
	private void Update()
	{
	}

	[Token(Token = "0x6000967")]
	[Address(RVA = "0x2490E8C", Offset = "0x248CE8C", VA = "0x2490E8C")]
	public Rotator()
	{
	}
}
