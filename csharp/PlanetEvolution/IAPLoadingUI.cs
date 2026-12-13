using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace PlanetEvolution;

[Token(Token = "0x20002BB")]
public class IAPLoadingUI : MonoBehaviour
{
	[Token(Token = "0x40010CF")]
	private const float dce = 0.785f;

	[Token(Token = "0x40010D0")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Image BackgroundImage;

	[Token(Token = "0x40010D1")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Image LoadingBarImage;

	[Token(Token = "0x40010D2")]
	[FieldOffset(Offset = "0x30")]
	private bool dcf;

	[Token(Token = "0x40010D3")]
	[FieldOffset(Offset = "0x34")]
	private int dcg;

	[Token(Token = "0x40010D4")]
	[FieldOffset(Offset = "0x38")]
	private int dch;

	[Token(Token = "0x60017DB")]
	[Address(RVA = "0x22982EC", Offset = "0x22942EC", VA = "0x22982EC")]
	internal void blw(bool a)
	{
	}

	[Token(Token = "0x60017DC")]
	[Address(RVA = "0x22986C4", Offset = "0x22946C4", VA = "0x22986C4")]
	public IAPLoadingUI()
	{
	}

	[Token(Token = "0x60017DD")]
	[Address(RVA = "0x22986D8", Offset = "0x22946D8", VA = "0x22986D8")]
	[CompilerGenerated]
	private void blx(float a)
	{
	}

	[Token(Token = "0x60017DE")]
	[Address(RVA = "0x2298720", Offset = "0x2294720", VA = "0x2298720")]
	[CompilerGenerated]
	private void bly()
	{
	}

	[Token(Token = "0x60017DF")]
	[Address(RVA = "0x2298730", Offset = "0x2294730", VA = "0x2298730")]
	[CompilerGenerated]
	private void blz(float a)
	{
	}

	[Token(Token = "0x60017E0")]
	[Address(RVA = "0x2298778", Offset = "0x2294778", VA = "0x2298778")]
	[CompilerGenerated]
	private void bma()
	{
	}
}
