using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000033")]
public class GeneralEventsListeners : MonoBehaviour
{
	[Token(Token = "0x2000034")]
	public enum MyEvents
	{
		[Token(Token = "0x40000D3")]
		CHANGE_COLOR,
		[Token(Token = "0x40000D4")]
		JUMP,
		[Token(Token = "0x40000D5")]
		LENGTH
	}

	[Token(Token = "0x40000CE")]
	[FieldOffset(Offset = "0x20")]
	private Vector3 towardsRotation;

	[Token(Token = "0x40000CF")]
	[FieldOffset(Offset = "0x2C")]
	private float turnForLength;

	[Token(Token = "0x40000D0")]
	[FieldOffset(Offset = "0x30")]
	private float turnForIter;

	[Token(Token = "0x40000D1")]
	[FieldOffset(Offset = "0x34")]
	private Color fromColor;

	[Token(Token = "0x60000A1")]
	[Address(RVA = "0x21B7DD0", Offset = "0x21B3DD0", VA = "0x21B7DD0")]
	private void Awake()
	{
	}

	[Token(Token = "0x60000A2")]
	[Address(RVA = "0x21B7E80", Offset = "0x21B3E80", VA = "0x21B7E80")]
	private void Start()
	{
	}

	[Token(Token = "0x60000A3")]
	[Address(RVA = "0x21B7FA8", Offset = "0x21B3FA8", VA = "0x21B7FA8")]
	private void jumpUp(LTEvent e)
	{
	}

	[Token(Token = "0x60000A4")]
	[Address(RVA = "0x21B8060", Offset = "0x21B4060", VA = "0x21B8060")]
	private void changeColor(LTEvent e)
	{
	}

	[Token(Token = "0x60000A5")]
	[Address(RVA = "0x21B82D4", Offset = "0x21B42D4", VA = "0x21B82D4")]
	private void OnCollisionEnter(Collision collision)
	{
	}

	[Token(Token = "0x60000A6")]
	[Address(RVA = "0x21B8334", Offset = "0x21B4334", VA = "0x21B8334")]
	private void OnCollisionStay(Collision collision)
	{
	}

	[Token(Token = "0x60000A7")]
	[Address(RVA = "0x21B838C", Offset = "0x21B438C", VA = "0x21B838C")]
	private void FixedUpdate()
	{
	}

	[Token(Token = "0x60000A8")]
	[Address(RVA = "0x21B8584", Offset = "0x21B4584", VA = "0x21B8584")]
	private void OnMouseDown()
	{
	}

	[Token(Token = "0x60000A9")]
	[Address(RVA = "0x21B8634", Offset = "0x21B4634", VA = "0x21B8634")]
	public GeneralEventsListeners()
	{
	}
}
