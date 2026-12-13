using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000021")]
public class OldGUIExamplesCS : MonoBehaviour
{
	[Token(Token = "0x4000086")]
	[FieldOffset(Offset = "0x20")]
	public Texture2D grumpy;

	[Token(Token = "0x4000087")]
	[FieldOffset(Offset = "0x28")]
	public Texture2D beauty;

	[Token(Token = "0x4000088")]
	[FieldOffset(Offset = "0x30")]
	private float w;

	[Token(Token = "0x4000089")]
	[FieldOffset(Offset = "0x34")]
	private float h;

	[Token(Token = "0x400008A")]
	[FieldOffset(Offset = "0x38")]
	private LTRect buttonRect1;

	[Token(Token = "0x400008B")]
	[FieldOffset(Offset = "0x40")]
	private LTRect buttonRect2;

	[Token(Token = "0x400008C")]
	[FieldOffset(Offset = "0x48")]
	private LTRect buttonRect3;

	[Token(Token = "0x400008D")]
	[FieldOffset(Offset = "0x50")]
	private LTRect buttonRect4;

	[Token(Token = "0x400008E")]
	[FieldOffset(Offset = "0x58")]
	private LTRect grumpyRect;

	[Token(Token = "0x400008F")]
	[FieldOffset(Offset = "0x60")]
	private LTRect beautyTileRect;

	[Token(Token = "0x600005E")]
	[Address(RVA = "0x21B0C10", Offset = "0x21ACC10", VA = "0x21B0C10")]
	private void Start()
	{
	}

	[Token(Token = "0x600005F")]
	[Address(RVA = "0x21B0F18", Offset = "0x21ACF18", VA = "0x21B0F18")]
	public void catMoved()
	{
	}

	[Token(Token = "0x6000060")]
	[Address(RVA = "0x21B0FA8", Offset = "0x21ACFA8", VA = "0x21B0FA8")]
	private void OnGUI()
	{
	}

	[Token(Token = "0x6000061")]
	[Address(RVA = "0x21B1960", Offset = "0x21AD960", VA = "0x21B1960")]
	public OldGUIExamplesCS()
	{
	}
}
