using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlanetEvolution;

[Token(Token = "0x20002B2")]
public class BuffViewHolder : MonoBehaviour
{
	[Token(Token = "0x4001062")]
	[FieldOffset(Offset = "0x20")]
	public int GameStartSortOrder;

	[Token(Token = "0x4001063")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	internal RectTransform MyRectTransform;

	[Token(Token = "0x4001064")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	internal RectTransform MyScalingParentRectTransform;

	[Token(Token = "0x4001065")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	internal RectTransform MyWobbleAnimationRectTransform;

	[Token(Token = "0x4001066")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	internal TextMeshProUGUI[] MyTexts;

	[Token(Token = "0x4001067")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	internal Image[] MyImages;

	[Token(Token = "0x4001069")]
	[FieldOffset(Offset = "0x54")]
	private bool dap;

	[Token(Token = "0x400106A")]
	[FieldOffset(Offset = "0x55")]
	private bool daq;

	[Token(Token = "0x400106B")]
	[FieldOffset(Offset = "0x58")]
	private int dar;

	[Token(Token = "0x400106C")]
	[FieldOffset(Offset = "0x5C")]
	private int das;

	[Token(Token = "0x400106D")]
	[FieldOffset(Offset = "0x60")]
	private int dat;

	[Token(Token = "0x400106E")]
	[FieldOffset(Offset = "0x64")]
	private int dau;

	[Token(Token = "0x400106F")]
	[FieldOffset(Offset = "0x68")]
	private int dav;

	[Token(Token = "0x170001F8")]
	internal int dao
	{
		[Token(Token = "0x6001795")]
		[Address(RVA = "0x2293718", Offset = "0x228F718", VA = "0x2293718")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x6001796")]
		[Address(RVA = "0x2293724", Offset = "0x228F724", VA = "0x2293724")]
		[CompilerGenerated]
		set
		{
		}
	}

	[Token(Token = "0x6001797")]
	[Address(RVA = "0x2293730", Offset = "0x228F730", VA = "0x2293730")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001798")]
	[Address(RVA = "0x228F04C", Offset = "0x228B04C", VA = "0x228F04C")]
	internal void Show(Vector2 position, Vector2 scale, bool animation)
	{
	}

	[Token(Token = "0x6001799")]
	[Address(RVA = "0x2292DC4", Offset = "0x228EDC4", VA = "0x2292DC4")]
	internal void bkh()
	{
	}

	[Token(Token = "0x600179A")]
	[Address(RVA = "0x228FE94", Offset = "0x228BE94", VA = "0x228FE94")]
	internal void bki()
	{
	}

	[Token(Token = "0x600179B")]
	[Address(RVA = "0x228DD0C", Offset = "0x2289D0C", VA = "0x228DD0C")]
	internal void bkj(Vector2 a, float b, bool c)
	{
	}

	[Token(Token = "0x600179C")]
	[Address(RVA = "0x228DF1C", Offset = "0x2289F1C", VA = "0x228DF1C")]
	internal void bkk(Vector2 a, float b, bool c)
	{
	}

	[Token(Token = "0x600179D")]
	[Address(RVA = "0x228D790", Offset = "0x2289790", VA = "0x228D790")]
	internal void bkl()
	{
	}

	[Token(Token = "0x600179E")]
	[Address(RVA = "0x2293814", Offset = "0x228F814", VA = "0x2293814")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x600179F")]
	[Address(RVA = "0x229391C", Offset = "0x228F91C", VA = "0x229391C")]
	public BuffViewHolder()
	{
	}

	[Token(Token = "0x60017A0")]
	[Address(RVA = "0x2293938", Offset = "0x228F938", VA = "0x2293938")]
	[CompilerGenerated]
	private void bkm(float a)
	{
	}

	[Token(Token = "0x60017A1")]
	[Address(RVA = "0x2293B0C", Offset = "0x228FB0C", VA = "0x2293B0C")]
	[CompilerGenerated]
	private void bkn()
	{
	}

	[Token(Token = "0x60017A2")]
	[Address(RVA = "0x2293B7C", Offset = "0x228FB7C", VA = "0x2293B7C")]
	[CompilerGenerated]
	private void bko()
	{
	}

	[Token(Token = "0x60017A3")]
	[Address(RVA = "0x2293B8C", Offset = "0x228FB8C", VA = "0x2293B8C")]
	[CompilerGenerated]
	private void bkp()
	{
	}

	[Token(Token = "0x60017A4")]
	[Address(RVA = "0x2293B9C", Offset = "0x228FB9C", VA = "0x2293B9C")]
	[CompilerGenerated]
	private void bkq()
	{
	}

	[Token(Token = "0x60017A5")]
	[Address(RVA = "0x2293BAC", Offset = "0x228FBAC", VA = "0x2293BAC")]
	[CompilerGenerated]
	private void bkr()
	{
	}

	[Token(Token = "0x60017A6")]
	[Address(RVA = "0x2293BBC", Offset = "0x228FBBC", VA = "0x2293BBC")]
	[CompilerGenerated]
	private void bks()
	{
	}
}
