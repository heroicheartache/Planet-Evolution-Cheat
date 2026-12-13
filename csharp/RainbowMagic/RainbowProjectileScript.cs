using Il2CppDummyDll;
using UnityEngine;

namespace RainbowMagic;

[Token(Token = "0x2000153")]
public class RainbowProjectileScript : MonoBehaviour
{
	[Token(Token = "0x400082A")]
	[FieldOffset(Offset = "0x20")]
	public GameObject impactParticle;

	[Token(Token = "0x400082B")]
	[FieldOffset(Offset = "0x28")]
	public GameObject projectileParticle;

	[Token(Token = "0x400082C")]
	[FieldOffset(Offset = "0x30")]
	public GameObject muzzleParticle;

	[Token(Token = "0x400082D")]
	[FieldOffset(Offset = "0x38")]
	public GameObject[] trailParticles;

	[Token(Token = "0x400082E")]
	[FieldOffset(Offset = "0x40")]
	public float colliderRadius;

	[Token(Token = "0x400082F")]
	[FieldOffset(Offset = "0x44")]
	[Range(0f, 1f)]
	public float collideOffset;

	[Token(Token = "0x600097D")]
	[Address(RVA = "0x2491DC0", Offset = "0x248DDC0", VA = "0x2491DC0")]
	private void Start()
	{
	}

	[Token(Token = "0x600097E")]
	[Address(RVA = "0x2491FCC", Offset = "0x248DFCC", VA = "0x2491FCC")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x600097F")]
	[Address(RVA = "0x2492778", Offset = "0x248E778", VA = "0x2492778")]
	public RainbowProjectileScript()
	{
	}
}
