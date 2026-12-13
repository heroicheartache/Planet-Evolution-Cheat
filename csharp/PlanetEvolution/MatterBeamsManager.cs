using System;
using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x2000245")]
public class MatterBeamsManager : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x2000246")]
	public struct MatterParticleSystemsContainer
	{
		[Token(Token = "0x4000D99")]
		[FieldOffset(Offset = "0x0")]
		public int MatterParticleSystemIndex;

		[Token(Token = "0x4000D9A")]
		[FieldOffset(Offset = "0x8")]
		public GameObject ParentGameObject;

		[Token(Token = "0x4000D9B")]
		[FieldOffset(Offset = "0x10")]
		public LineRenderer[] LineRenderers;

		[Token(Token = "0x4000D9C")]
		[FieldOffset(Offset = "0x18")]
		public ParticleSystem[] ParticleSystems;
	}

	[Token(Token = "0x4000D95")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private MatterParticleSystemsContainer[] MatterParticleSystems;

	[Token(Token = "0x4000D96")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Camera[] MatterBeamsCameras;

	[Token(Token = "0x4000D97")]
	[FieldOffset(Offset = "0x30")]
	private bool[] cku;

	[Token(Token = "0x4000D98")]
	[FieldOffset(Offset = "0x38")]
	private bool ckv;

	[Token(Token = "0x6001018")]
	[Address(RVA = "0x220392C", Offset = "0x21FF92C", VA = "0x220392C")]
	internal void hs()
	{
	}

	[Token(Token = "0x6001019")]
	[Address(RVA = "0x2205758", Offset = "0x2201758", VA = "0x2205758")]
	private void ht(object a, UpgradePurchasedEventArgs b)
	{
	}

	[Token(Token = "0x600101A")]
	[Address(RVA = "0x220579C", Offset = "0x220179C", VA = "0x220579C")]
	private void hu(object a, bool b)
	{
	}

	[Token(Token = "0x600101B")]
	[Address(RVA = "0x2203C10", Offset = "0x21FFC10", VA = "0x2203C10")]
	private void hv(int a)
	{
	}

	[Token(Token = "0x600101C")]
	[Address(RVA = "0x22058AC", Offset = "0x22018AC", VA = "0x22058AC")]
	internal void hw(int a, RenderTexture b)
	{
	}

	[Token(Token = "0x600101D")]
	[Address(RVA = "0x22058F0", Offset = "0x22018F0", VA = "0x22058F0")]
	public MatterBeamsManager()
	{
	}
}
