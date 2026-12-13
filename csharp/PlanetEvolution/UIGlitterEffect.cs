using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x20002B5")]
public class UIGlitterEffect : MonoBehaviour
{
	[Token(Token = "0x400107A")]
	private const int dbb = 5;

	[Token(Token = "0x400107B")]
	private const float dbc = 1f;

	[Token(Token = "0x400107C")]
	private const float dbd = 1.5f;

	[Token(Token = "0x400107D")]
	private const float dbe = -75f;

	[Token(Token = "0x400107E")]
	private const float dbf = 75f;

	[Token(Token = "0x400107F")]
	private const float dbg = 0.9f;

	[Token(Token = "0x4001080")]
	private const float dbh = 1.1f;

	[Token(Token = "0x4001081")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private RectTransform mRectTransform;

	[Token(Token = "0x4001082")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private cy StarPrefab;

	[Token(Token = "0x4001083")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private bool DisableAfterStart;

	[Token(Token = "0x4001084")]
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	private float GlitterStarsScale;

	[Token(Token = "0x4001085")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Vector2 PositionOffsetY;

	[Token(Token = "0x4001086")]
	[FieldOffset(Offset = "0x40")]
	private cy[] dbi;

	[Token(Token = "0x4001087")]
	[FieldOffset(Offset = "0x48")]
	private float dbj;

	[Token(Token = "0x4001088")]
	[FieldOffset(Offset = "0x4C")]
	private bool dbk;

	[Token(Token = "0x60017AA")]
	[Address(RVA = "0x2293D40", Offset = "0x228FD40", VA = "0x2293D40")]
	private void Start()
	{
	}

	[Token(Token = "0x60017AB")]
	[Address(RVA = "0x2293D48", Offset = "0x228FD48", VA = "0x2293D48")]
	private void bkt()
	{
	}

	[Token(Token = "0x60017AC")]
	[Address(RVA = "0x2293EE8", Offset = "0x228FEE8", VA = "0x2293EE8")]
	private void Update()
	{
	}

	[Token(Token = "0x60017AD")]
	[Address(RVA = "0x2294464", Offset = "0x2290464", VA = "0x2294464")]
	public UIGlitterEffect()
	{
	}
}
