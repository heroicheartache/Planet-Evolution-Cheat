using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;

[Token(Token = "0x20002CA")]
public class dc : MonoBehaviour
{
	[Token(Token = "0x20002CB")]
	public enum ScoreType
	{
		[Token(Token = "0x400113A")]
		PLANET_CLICKED,
		[Token(Token = "0x400113B")]
		BIG_REWARD,
		[Token(Token = "0x400113C")]
		WORLD_MAP_PLANET
	}

	[Token(Token = "0x4001133")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	public RectTransform mTransform;

	[Token(Token = "0x4001134")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	public TextMeshProUGUI mText;

	[Token(Token = "0x4001135")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private double ddf;

	[Token(Token = "0x4001136")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private int ddg;

	[Token(Token = "0x4001137")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
	private int ddh;

	[Token(Token = "0x4001138")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private int ddi;

	[Token(Token = "0x600182D")]
	[Address(RVA = "0x22A4BD8", Offset = "0x22A0BD8", VA = "0x22A4BD8")]
	[CompilerGenerated]
	private void bmr()
	{
	}

	[Token(Token = "0x600182E")]
	[Address(RVA = "0x22A4CB8", Offset = "0x22A0CB8", VA = "0x22A4CB8")]
	[CompilerGenerated]
	private void bms()
	{
	}

	[Token(Token = "0x600182F")]
	[Address(RVA = "0x22A4D98", Offset = "0x22A0D98", VA = "0x22A4D98")]
	internal void Show(ScoreType type, double score, [Optional][DefaultParameterValue(false)] bool forceGoldenColor, [Optional] RectTransform temporaryParent, float yOffset = 0f)
	{
	}

	[Token(Token = "0x6001830")]
	[Address(RVA = "0x22A59E8", Offset = "0x22A19E8", VA = "0x22A59E8")]
	public dc()
	{
	}

	[Token(Token = "0x6001831")]
	[Address(RVA = "0x22A5A0C", Offset = "0x22A1A0C", VA = "0x22A5A0C")]
	[CompilerGenerated]
	private void bmt()
	{
	}

	[Token(Token = "0x6001832")]
	[Address(RVA = "0x22A5B2C", Offset = "0x22A1B2C", VA = "0x22A5B2C")]
	private void jpr()
	{
	}

	[Token(Token = "0x6001833")]
	[Address(RVA = "0x22A5BA4", Offset = "0x22A1BA4", VA = "0x22A5BA4")]
	private void ffj()
	{
	}

	[Token(Token = "0x6001834")]
	[Address(RVA = "0x22A5C1C", Offset = "0x22A1C1C", VA = "0x22A5C1C")]
	private void OnDestroy()
	{
	}
}
