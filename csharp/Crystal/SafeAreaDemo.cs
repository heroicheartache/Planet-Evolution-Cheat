using Il2CppDummyDll;
using UnityEngine;

namespace Crystal;

[Token(Token = "0x200036A")]
public class SafeAreaDemo : MonoBehaviour
{
	[Token(Token = "0x400156B")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private KeyCode KeySafeArea;

	[Token(Token = "0x400156C")]
	[FieldOffset(Offset = "0x28")]
	private SafeArea.SimDevice[] Sims;

	[Token(Token = "0x400156D")]
	[FieldOffset(Offset = "0x30")]
	private int SimIdx;

	[Token(Token = "0x6001D2E")]
	[Address(RVA = "0x2425FD4", Offset = "0x2421FD4", VA = "0x2425FD4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001D2F")]
	[Address(RVA = "0x2426124", Offset = "0x2422124", VA = "0x2426124")]
	private void Update()
	{
	}

	[Token(Token = "0x6001D30")]
	[Address(RVA = "0x242615C", Offset = "0x242215C", VA = "0x242615C")]
	private void ToggleSafeArea()
	{
	}

	[Token(Token = "0x6001D31")]
	[Address(RVA = "0x2426368", Offset = "0x2422368", VA = "0x2426368")]
	public SafeAreaDemo()
	{
	}
}
