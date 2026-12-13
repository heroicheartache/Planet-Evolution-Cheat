using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000031")]
public class GeneralEasingTypes : MonoBehaviour
{
	[Token(Token = "0x40000C8")]
	[FieldOffset(Offset = "0x20")]
	public float lineDrawScale;

	[Token(Token = "0x40000C9")]
	[FieldOffset(Offset = "0x28")]
	public AnimationCurve animationCurve;

	[Token(Token = "0x40000CA")]
	[FieldOffset(Offset = "0x30")]
	private string[] easeTypes;

	[Token(Token = "0x600009B")]
	[Address(RVA = "0x21B7484", Offset = "0x21B3484", VA = "0x21B7484")]
	private void Start()
	{
	}

	[Token(Token = "0x600009C")]
	[Address(RVA = "0x21B748C", Offset = "0x21B348C", VA = "0x21B748C")]
	private void demoEaseTypes()
	{
	}

	[Token(Token = "0x600009D")]
	[Address(RVA = "0x21B786C", Offset = "0x21B386C", VA = "0x21B786C")]
	private void resetLines()
	{
	}

	[Token(Token = "0x600009E")]
	[Address(RVA = "0x21B7958", Offset = "0x21B3958", VA = "0x21B7958")]
	public GeneralEasingTypes()
	{
	}
}
