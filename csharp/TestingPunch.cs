using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000022")]
public class TestingPunch : MonoBehaviour
{
	[Token(Token = "0x4000090")]
	[FieldOffset(Offset = "0x20")]
	public AnimationCurve exportCurve;

	[Token(Token = "0x4000091")]
	[FieldOffset(Offset = "0x28")]
	public float overShootValue;

	[Token(Token = "0x4000092")]
	[FieldOffset(Offset = "0x30")]
	private LTDescr descr;

	[Token(Token = "0x6000062")]
	[Address(RVA = "0x21B196C", Offset = "0x21AD96C", VA = "0x21B196C")]
	private void Start()
	{
	}

	[Token(Token = "0x6000063")]
	[Address(RVA = "0x21B1C9C", Offset = "0x21ADC9C", VA = "0x21B1C9C")]
	private void Update()
	{
	}

	[Token(Token = "0x6000064")]
	[Address(RVA = "0x21B2BA8", Offset = "0x21AEBA8", VA = "0x21B2BA8")]
	private static void tweenStatically(GameObject gameObject)
	{
	}

	[Token(Token = "0x6000065")]
	[Address(RVA = "0x21B2D38", Offset = "0x21AED38", VA = "0x21B2D38")]
	private void enterMiniGameStart(object val)
	{
	}

	[Token(Token = "0x6000066")]
	[Address(RVA = "0x21B2E8C", Offset = "0x21AEE8C", VA = "0x21B2E8C")]
	private void updateColor(Color c)
	{
	}

	[Token(Token = "0x6000067")]
	[Address(RVA = "0x21B2F58", Offset = "0x21AEF58", VA = "0x21B2F58")]
	private void delayedMethod(object myVal)
	{
	}

	[Token(Token = "0x6000068")]
	[Address(RVA = "0x21B3058", Offset = "0x21AF058", VA = "0x21B3058")]
	private void destroyOnComp(object p)
	{
	}

	[Token(Token = "0x6000069")]
	[Address(RVA = "0x21B1A1C", Offset = "0x21ADA1C", VA = "0x21B1A1C")]
	private string curveToString(AnimationCurve curve)
	{
		return null;
	}

	[Token(Token = "0x600006A")]
	[Address(RVA = "0x21B30F0", Offset = "0x21AF0F0", VA = "0x21B30F0")]
	public TestingPunch()
	{
	}
}
