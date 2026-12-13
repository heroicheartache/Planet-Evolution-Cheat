using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x200028C")]
public class SimpleParticleSystemWrapper : MonoBehaviour
{
	[Token(Token = "0x4000F64")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private ParticleSystem mParticleSystem;

	[Token(Token = "0x4000F65")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Transform mTransform;

	[Token(Token = "0x4000F66")]
	[FieldOffset(Offset = "0x30")]
	private float cuj;

	[Token(Token = "0x4000F67")]
	[FieldOffset(Offset = "0x34")]
	private int cuk;

	[Token(Token = "0x4000F68")]
	[FieldOffset(Offset = "0x38")]
	private int cul;

	[Token(Token = "0x600158B")]
	[Address(RVA = "0x225FDB0", Offset = "0x225BDB0", VA = "0x225FDB0")]
	private void Awake()
	{
	}

	[Token(Token = "0x600158C")]
	[Address(RVA = "0x225FDFC", Offset = "0x225BDFC", VA = "0x225FDFC")]
	internal void bbk(Vector3 a, Vector3 b)
	{
	}

	[Token(Token = "0x600158D")]
	[Address(RVA = "0x2260038", Offset = "0x225C038", VA = "0x2260038")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600158E")]
	[Address(RVA = "0x22600B0", Offset = "0x225C0B0", VA = "0x22600B0")]
	public SimpleParticleSystemWrapper()
	{
	}

	[Token(Token = "0x600158F")]
	[Address(RVA = "0x22600C4", Offset = "0x225C0C4", VA = "0x22600C4")]
	[CompilerGenerated]
	private void bbl()
	{
	}
}
