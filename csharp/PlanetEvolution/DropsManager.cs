using System;
using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x200025B")]
public class DropsManager : MonoBehaviour
{
	[Token(Token = "0x4000E06")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private RectTransform DropsParent;

	[Token(Token = "0x4000E07")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private InstantRewardDrop InstantRewardDropPrefab;

	[Token(Token = "0x4000E08")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private GravityMultiplicatorDrop GravityMultiplicatorDropPrefab;

	[Token(Token = "0x4000E09")]
	[FieldOffset(Offset = "0x38")]
	public Sprite[] ParachuteSprites;

	[Token(Token = "0x4000E0A")]
	[FieldOffset(Offset = "0x40")]
	public Color[] AdBackgroundColors;

	[Token(Token = "0x4000E0B")]
	[FieldOffset(Offset = "0x48")]
	private float cnl;

	[Token(Token = "0x4000E0C")]
	[FieldOffset(Offset = "0x4C")]
	private bool cnm;

	[Token(Token = "0x4000E0D")]
	[FieldOffset(Offset = "0x4D")]
	private bool cnn;

	[Token(Token = "0x60010F7")]
	[Address(RVA = "0x22266C0", Offset = "0x22226C0", VA = "0x22266C0")]
	internal void lg()
	{
	}

	[Token(Token = "0x60010F8")]
	[Address(RVA = "0x22267FC", Offset = "0x22227FC", VA = "0x22267FC")]
	private void lh(object a, float b)
	{
	}

	[Token(Token = "0x60010F9")]
	[Address(RVA = "0x2226824", Offset = "0x2222824", VA = "0x2226824")]
	private void li()
	{
	}

	[Token(Token = "0x60010FA")]
	[Address(RVA = "0x2226A4C", Offset = "0x2222A4C", VA = "0x2226A4C")]
	private void lj(object a, EventArgs b)
	{
	}

	[Token(Token = "0x60010FB")]
	[Address(RVA = "0x2226B64", Offset = "0x2222B64", VA = "0x2226B64")]
	private void lk(object a, bn b)
	{
	}

	[Token(Token = "0x60010FC")]
	[Address(RVA = "0x2226BA0", Offset = "0x2222BA0", VA = "0x2226BA0")]
	public DropsManager()
	{
	}
}
