using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x2000243")]
public class TopSpin : MonoBehaviour
{
	[Token(Token = "0x2000244")]
	public enum RideState
	{
		[Token(Token = "0x4000D92")]
		Waiting,
		[Token(Token = "0x4000D93")]
		Running,
		[Token(Token = "0x4000D94")]
		Returning
	}

	[Token(Token = "0x4000D6E")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform mainArm;

	[Token(Token = "0x4000D6F")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Transform gondola;

	[Token(Token = "0x4000D70")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private float[] rideDurations;

	[Token(Token = "0x4000D71")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float waitTimeAfterRide;

	[Token(Token = "0x4000D72")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	private float armSwingAmount;

	[Token(Token = "0x4000D73")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private float armSwingSpeed;

	[Token(Token = "0x4000D74")]
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	private float armSwingSmoothness;

	[Token(Token = "0x4000D75")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private float gondolaWeightInfluence;

	[Token(Token = "0x4000D76")]
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	private float armAmplitudeRandomness;

	[Token(Token = "0x4000D77")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private float armVelocityRandomness;

	[Token(Token = "0x4000D78")]
	[FieldOffset(Offset = "0x54")]
	[SerializeField]
	private float gondolaVelocityRandomness;

	[Token(Token = "0x4000D79")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private float swingRandomness;

	[Token(Token = "0x4000D7A")]
	[FieldOffset(Offset = "0x5C")]
	[SerializeField]
	private float timeRandomness;

	[Token(Token = "0x4000D7B")]
	[FieldOffset(Offset = "0x60")]
	public RideState currentState;

	[Token(Token = "0x4000D7C")]
	[FieldOffset(Offset = "0x64")]
	private float cjz;

	[Token(Token = "0x4000D7D")]
	[FieldOffset(Offset = "0x68")]
	private float cka;

	[Token(Token = "0x4000D7E")]
	[FieldOffset(Offset = "0x6C")]
	private float ckb;

	[Token(Token = "0x4000D7F")]
	[FieldOffset(Offset = "0x70")]
	private float ckc;

	[Token(Token = "0x4000D80")]
	[FieldOffset(Offset = "0x74")]
	private float ckd;

	[Token(Token = "0x4000D81")]
	[FieldOffset(Offset = "0x78")]
	private float cke;

	[Token(Token = "0x4000D82")]
	[FieldOffset(Offset = "0x7C")]
	private float ckf;

	[Token(Token = "0x4000D83")]
	[FieldOffset(Offset = "0x80")]
	private float ckg;

	[Token(Token = "0x4000D84")]
	[FieldOffset(Offset = "0x84")]
	private float ckh;

	[Token(Token = "0x4000D85")]
	[FieldOffset(Offset = "0x88")]
	private float cki;

	[Token(Token = "0x4000D86")]
	[FieldOffset(Offset = "0x8C")]
	private float ckj;

	[Token(Token = "0x4000D87")]
	[FieldOffset(Offset = "0x90")]
	private int ckk;

	[Token(Token = "0x4000D88")]
	[FieldOffset(Offset = "0x94")]
	private float ckl;

	[Token(Token = "0x4000D89")]
	[FieldOffset(Offset = "0x98")]
	private float ckm;

	[Token(Token = "0x4000D8A")]
	[FieldOffset(Offset = "0x9C")]
	private float ckn;

	[Token(Token = "0x4000D8B")]
	[FieldOffset(Offset = "0xA0")]
	private float cko;

	[Token(Token = "0x4000D8C")]
	[FieldOffset(Offset = "0xA4")]
	private float ckp;

	[Token(Token = "0x4000D8D")]
	[FieldOffset(Offset = "0xA8")]
	private float ckq;

	[Token(Token = "0x4000D8E")]
	[FieldOffset(Offset = "0xAC")]
	private float ckr;

	[Token(Token = "0x4000D8F")]
	[FieldOffset(Offset = "0xB0")]
	private float cks;

	[Token(Token = "0x4000D90")]
	[FieldOffset(Offset = "0xB4")]
	private float ckt;

	[Token(Token = "0x6001010")]
	[Address(RVA = "0x2202D04", Offset = "0x21FED04", VA = "0x2202D04")]
	private void Start()
	{
	}

	[Token(Token = "0x6001011")]
	[Address(RVA = "0x2202D24", Offset = "0x21FED24", VA = "0x2202D24")]
	private void Update()
	{
	}

	[Token(Token = "0x6001012")]
	[Address(RVA = "0x2202D14", Offset = "0x21FED14", VA = "0x2202D14")]
	private void hn()
	{
	}

	[Token(Token = "0x6001013")]
	[Address(RVA = "0x2202F2C", Offset = "0x21FEF2C", VA = "0x2202F2C")]
	private void ho()
	{
	}

	[Token(Token = "0x6001014")]
	[Address(RVA = "0x2203718", Offset = "0x21FF718", VA = "0x2203718")]
	private void hp()
	{
	}

	[Token(Token = "0x6001015")]
	[Address(RVA = "0x2202F64", Offset = "0x21FEF64", VA = "0x2202F64")]
	private void hq()
	{
	}

	[Token(Token = "0x6001016")]
	[Address(RVA = "0x22037FC", Offset = "0x21FF7FC", VA = "0x22037FC")]
	private void hr(float a)
	{
	}

	[Token(Token = "0x6001017")]
	[Address(RVA = "0x22038F4", Offset = "0x21FF8F4", VA = "0x22038F4")]
	public TopSpin()
	{
	}
}
