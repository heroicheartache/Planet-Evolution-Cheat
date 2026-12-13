using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200000F")]
public class Hovl_Laser : MonoBehaviour
{
	[Token(Token = "0x400002E")]
	[FieldOffset(Offset = "0x20")]
	public int damageOverTime;

	[Token(Token = "0x400002F")]
	[FieldOffset(Offset = "0x28")]
	public GameObject HitEffect;

	[Token(Token = "0x4000030")]
	[FieldOffset(Offset = "0x30")]
	public float HitOffset;

	[Token(Token = "0x4000031")]
	[FieldOffset(Offset = "0x34")]
	public bool useLaserRotation;

	[Token(Token = "0x4000032")]
	[FieldOffset(Offset = "0x38")]
	public float MaxLength;

	[Token(Token = "0x4000033")]
	[FieldOffset(Offset = "0x40")]
	private LineRenderer Laser;

	[Token(Token = "0x4000034")]
	[FieldOffset(Offset = "0x48")]
	public float MainTextureLength;

	[Token(Token = "0x4000035")]
	[FieldOffset(Offset = "0x4C")]
	public float NoiseTextureLength;

	[Token(Token = "0x4000036")]
	[FieldOffset(Offset = "0x50")]
	private Vector4 Length;

	[Token(Token = "0x4000037")]
	[FieldOffset(Offset = "0x60")]
	private bool LaserSaver;

	[Token(Token = "0x4000038")]
	[FieldOffset(Offset = "0x61")]
	private bool UpdateSaver;

	[Token(Token = "0x4000039")]
	[FieldOffset(Offset = "0x68")]
	private ParticleSystem[] Effects;

	[Token(Token = "0x400003A")]
	[FieldOffset(Offset = "0x70")]
	private ParticleSystem[] Hit;

	[Token(Token = "0x600001F")]
	[Address(RVA = "0x21AB464", Offset = "0x21A7464", VA = "0x21AB464")]
	private void Start()
	{
	}

	[Token(Token = "0x6000020")]
	[Address(RVA = "0x21AB518", Offset = "0x21A7518", VA = "0x21AB518")]
	private void Update()
	{
	}

	[Token(Token = "0x6000021")]
	[Address(RVA = "0x21AB018", Offset = "0x21A7018", VA = "0x21AB018")]
	public void DisablePrepare()
	{
	}

	[Token(Token = "0x6000022")]
	[Address(RVA = "0x21ABC44", Offset = "0x21A7C44", VA = "0x21ABC44")]
	public Hovl_Laser()
	{
	}
}
