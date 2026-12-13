using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x200028E")]
public class UpgradesGravityObject : MonoBehaviour
{
	[Token(Token = "0x4000F6E")]
	private const int cur = 3;

	[Token(Token = "0x4000F6F")]
	private const float cus = 1.275f;

	[Token(Token = "0x4000F70")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform mTransform;

	[Token(Token = "0x4000F71")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private bool IsTouchDownObject;

	[Token(Token = "0x4000F72")]
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	private int upgradeIndex;

	[Token(Token = "0x4000F73")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private float flyingSpeedMin;

	[Token(Token = "0x4000F74")]
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	private float flyingSpeedMax;

	[Token(Token = "0x4000F75")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float sizeMin;

	[Token(Token = "0x4000F76")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	private float sizeMax;

	[Token(Token = "0x4000F77")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private float rotationSpeedMin;

	[Token(Token = "0x4000F78")]
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	private float rotationSpeedMax;

	[Token(Token = "0x4000F7A")]
	[FieldOffset(Offset = "0x4C")]
	private float cuu;

	[Token(Token = "0x4000F7B")]
	[FieldOffset(Offset = "0x50")]
	private Vector3 cuv;

	[Token(Token = "0x4000F7C")]
	[FieldOffset(Offset = "0x5C")]
	private Vector3 cuw;

	[Token(Token = "0x4000F7D")]
	[FieldOffset(Offset = "0x68")]
	private Vector3 cux;

	[Token(Token = "0x4000F7E")]
	[FieldOffset(Offset = "0x74")]
	private Vector3 cuy;

	[Token(Token = "0x4000F7F")]
	[FieldOffset(Offset = "0x80")]
	private float cuz;

	[Token(Token = "0x4000F80")]
	[FieldOffset(Offset = "0x84")]
	private int cva;

	[Token(Token = "0x170001E6")]
	internal bool cut
	{
		[Token(Token = "0x60015AF")]
		[Address(RVA = "0x22619BC", Offset = "0x225D9BC", VA = "0x22619BC")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x60015B0")]
		[Address(RVA = "0x22619C8", Offset = "0x225D9C8", VA = "0x22619C8")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x60015B1")]
	[Address(RVA = "0x22619D4", Offset = "0x225D9D4", VA = "0x22619D4")]
	private void Awake()
	{
	}

	[Token(Token = "0x60015B2")]
	[Address(RVA = "0x2261A6C", Offset = "0x225DA6C", VA = "0x2261A6C", Slot = "4")]
	internal virtual void bca()
	{
	}

	[Token(Token = "0x60015B3")]
	[Address(RVA = "0x2261ECC", Offset = "0x225DECC", VA = "0x2261ECC", Slot = "5")]
	internal virtual void bcb(float a)
	{
	}

	[Token(Token = "0x60015B4")]
	[Address(RVA = "0x22625A4", Offset = "0x225E5A4", VA = "0x22625A4")]
	internal void bcc()
	{
	}

	[Token(Token = "0x60015B5")]
	[Address(RVA = "0x22625D4", Offset = "0x225E5D4", VA = "0x22625D4")]
	public UpgradesGravityObject()
	{
	}
}
