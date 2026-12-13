using Il2CppDummyDll;
using UnityEngine;

namespace RainbowMagic;

[Token(Token = "0x2000152")]
public class RainbowFireProjectile : MonoBehaviour
{
	[Token(Token = "0x4000824")]
	[FieldOffset(Offset = "0x20")]
	private RaycastHit hit;

	[Token(Token = "0x4000825")]
	[FieldOffset(Offset = "0x50")]
	public GameObject[] projectiles;

	[Token(Token = "0x4000826")]
	[FieldOffset(Offset = "0x58")]
	public Transform spawnPosition;

	[Token(Token = "0x4000827")]
	[FieldOffset(Offset = "0x60")]
	[HideInInspector]
	public int currentProjectile;

	[Token(Token = "0x4000828")]
	[FieldOffset(Offset = "0x64")]
	public float speed;

	[Token(Token = "0x4000829")]
	[FieldOffset(Offset = "0x68")]
	private RainbowButtonScript selectedProjectileButton;

	[Token(Token = "0x6000977")]
	[Address(RVA = "0x24918DC", Offset = "0x248D8DC", VA = "0x24918DC")]
	private void Start()
	{
	}

	[Token(Token = "0x6000978")]
	[Address(RVA = "0x249196C", Offset = "0x248D96C", VA = "0x249196C")]
	private void Update()
	{
	}

	[Token(Token = "0x6000979")]
	[Address(RVA = "0x2491D18", Offset = "0x248DD18", VA = "0x2491D18")]
	public void nextEffect()
	{
	}

	[Token(Token = "0x600097A")]
	[Address(RVA = "0x2491D5C", Offset = "0x248DD5C", VA = "0x2491D5C")]
	public void previousEffect()
	{
	}

	[Token(Token = "0x600097B")]
	[Address(RVA = "0x2491DA0", Offset = "0x248DDA0", VA = "0x2491DA0")]
	public void AdjustSpeed(float newSpeed)
	{
	}

	[Token(Token = "0x600097C")]
	[Address(RVA = "0x2491DAC", Offset = "0x248DDAC", VA = "0x2491DAC")]
	public RainbowFireProjectile()
	{
	}
}
