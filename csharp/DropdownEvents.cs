using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

[Token(Token = "0x200006F")]
public class DropdownEvents : MonoBehaviour
{
	[Token(Token = "0x40002B5")]
	[FieldOffset(Offset = "0x20")]
	public UnityEvent<RectTransform> OnDropdownOpen;

	[Token(Token = "0x40002B6")]
	[FieldOffset(Offset = "0x28")]
	public UnityEvent<RectTransform> OnDropdownClose;

	[Token(Token = "0x40002B7")]
	[FieldOffset(Offset = "0x30")]
	private RectTransform mRectTransform;

	[Token(Token = "0x6000486")]
	[Address(RVA = "0x242D5B8", Offset = "0x24295B8", VA = "0x242D5B8")]
	private void Start()
	{
	}

	[Token(Token = "0x6000487")]
	[Address(RVA = "0x242D6A8", Offset = "0x24296A8", VA = "0x242D6A8")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000488")]
	[Address(RVA = "0x242D774", Offset = "0x2429774", VA = "0x242D774")]
	public DropdownEvents()
	{
	}
}
