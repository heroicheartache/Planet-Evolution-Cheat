using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000010")]
public class Hovl_Laser2 : MonoBehaviour
{
	[Token(Token = "0x400003B")]
	[FieldOffset(Offset = "0x20")]
	public float laserScale;

	[Token(Token = "0x400003C")]
	[FieldOffset(Offset = "0x24")]
	public Color laserColor;

	[Token(Token = "0x400003D")]
	[FieldOffset(Offset = "0x38")]
	public GameObject HitEffect;

	[Token(Token = "0x400003E")]
	[FieldOffset(Offset = "0x40")]
	public GameObject FlashEffect;

	[Token(Token = "0x400003F")]
	[FieldOffset(Offset = "0x48")]
	public float HitOffset;

	[Token(Token = "0x4000040")]
	[FieldOffset(Offset = "0x4C")]
	public float MaxLength;

	[Token(Token = "0x4000041")]
	[FieldOffset(Offset = "0x50")]
	private bool UpdateSaver;

	[Token(Token = "0x4000042")]
	[FieldOffset(Offset = "0x58")]
	private ParticleSystem laserPS;

	[Token(Token = "0x4000043")]
	[FieldOffset(Offset = "0x60")]
	private ParticleSystem[] Flash;

	[Token(Token = "0x4000044")]
	[FieldOffset(Offset = "0x68")]
	private ParticleSystem[] Hit;

	[Token(Token = "0x4000045")]
	[FieldOffset(Offset = "0x70")]
	private Material laserMat;

	[Token(Token = "0x4000046")]
	[FieldOffset(Offset = "0x78")]
	private int particleCount;

	[Token(Token = "0x4000047")]
	[FieldOffset(Offset = "0x80")]
	private ParticleSystem.Particle[] particles;

	[Token(Token = "0x4000048")]
	[FieldOffset(Offset = "0x88")]
	private Vector3[] particlesPositions;

	[Token(Token = "0x4000049")]
	[FieldOffset(Offset = "0x90")]
	private float dissovleTimer;

	[Token(Token = "0x400004A")]
	[FieldOffset(Offset = "0x94")]
	private bool startDissovle;

	[Token(Token = "0x6000023")]
	[Address(RVA = "0x21ABC68", Offset = "0x21A7C68", VA = "0x21ABC68")]
	private void Start()
	{
	}

	[Token(Token = "0x6000024")]
	[Address(RVA = "0x21ABD88", Offset = "0x21A7D88", VA = "0x21ABD88")]
	private void Update()
	{
	}

	[Token(Token = "0x6000025")]
	[Address(RVA = "0x21AC5B8", Offset = "0x21A85B8", VA = "0x21AC5B8")]
	private void AddParticles()
	{
	}

	[Token(Token = "0x6000026")]
	[Address(RVA = "0x21AB10C", Offset = "0x21A710C", VA = "0x21AB10C")]
	public void DisablePrepare()
	{
	}

	[Token(Token = "0x6000027")]
	[Address(RVA = "0x21AC76C", Offset = "0x21A876C", VA = "0x21AC76C")]
	public Hovl_Laser2()
	{
	}
}
