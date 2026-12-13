using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000011")]
public class Hovl_LaserDemo : MonoBehaviour
{
	[Token(Token = "0x400004B")]
	[FieldOffset(Offset = "0x20")]
	public int damageOverTime;

	[Token(Token = "0x400004C")]
	[FieldOffset(Offset = "0x28")]
	public GameObject HitEffect;

	[Token(Token = "0x400004D")]
	[FieldOffset(Offset = "0x30")]
	public float HitOffset;

	[Token(Token = "0x400004E")]
	[FieldOffset(Offset = "0x34")]
	public bool useLaserRotation;

	[Token(Token = "0x400004F")]
	[FieldOffset(Offset = "0x38")]
	public float MaxLength;

	[Token(Token = "0x4000050")]
	[FieldOffset(Offset = "0x40")]
	private LineRenderer Laser;

	[Token(Token = "0x4000051")]
	[FieldOffset(Offset = "0x48")]
	public float MainTextureLength;

	[Token(Token = "0x4000052")]
	[FieldOffset(Offset = "0x4C")]
	public float NoiseTextureLength;

	[Token(Token = "0x4000053")]
	[FieldOffset(Offset = "0x50")]
	private Vector4 Length;

	[Token(Token = "0x4000054")]
	[FieldOffset(Offset = "0x60")]
	private bool LaserSaver;

	[Token(Token = "0x4000055")]
	[FieldOffset(Offset = "0x61")]
	private bool UpdateSaver;

	[Token(Token = "0x4000056")]
	[FieldOffset(Offset = "0x68")]
	private ParticleSystem[] Effects;

	[Token(Token = "0x4000057")]
	[FieldOffset(Offset = "0x70")]
	private ParticleSystem[] Hit;

	[Token(Token = "0x6000028")]
	[Address(RVA = "0x21AC788", Offset = "0x21A8788", VA = "0x21AC788")]
	private void Start()
	{
	}

	[Token(Token = "0x6000029")]
	[Address(RVA = "0x21AC83C", Offset = "0x21A883C", VA = "0x21AC83C")]
	private void Update()
	{
	}

	[Token(Token = "0x600002A")]
	[Address(RVA = "0x21AD024", Offset = "0x21A9024", VA = "0x21AD024")]
	public void DisablePrepare()
	{
	}

	[Token(Token = "0x600002B")]
	[Address(RVA = "0x21AD118", Offset = "0x21A9118", VA = "0x21AD118")]
	public Hovl_LaserDemo()
	{
	}
}
