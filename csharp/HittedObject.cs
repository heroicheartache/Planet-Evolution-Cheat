using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200000D")]
public class HittedObject : MonoBehaviour
{
	[Token(Token = "0x400001E")]
	[FieldOffset(Offset = "0x20")]
	public float startHealth;

	[Token(Token = "0x400001F")]
	[FieldOffset(Offset = "0x24")]
	private float health;

	[Token(Token = "0x4000020")]
	[FieldOffset(Offset = "0x28")]
	public Image healthBar;

	[Token(Token = "0x6000015")]
	[Address(RVA = "0x21AA934", Offset = "0x21A6934", VA = "0x21AA934")]
	private void Start()
	{
	}

	[Token(Token = "0x6000016")]
	[Address(RVA = "0x21AA944", Offset = "0x21A6944", VA = "0x21AA944")]
	private void Update()
	{
	}

	[Token(Token = "0x6000017")]
	[Address(RVA = "0x21AA94C", Offset = "0x21A694C", VA = "0x21AA94C")]
	public void TakeDamage(float amount)
	{
	}

	[Token(Token = "0x6000018")]
	[Address(RVA = "0x21AAA14", Offset = "0x21A6A14", VA = "0x21AAA14")]
	public HittedObject()
	{
	}
}
