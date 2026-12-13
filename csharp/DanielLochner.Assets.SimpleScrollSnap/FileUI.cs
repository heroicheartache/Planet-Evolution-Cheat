using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace DanielLochner.Assets.SimpleScrollSnap;

[Token(Token = "0x200014B")]
public class FileUI : MonoBehaviour
{
	[Token(Token = "0x4000808")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Toggle toggle;

	[Token(Token = "0x4000809")]
	[FieldOffset(Offset = "0x28")]
	[Space]
	[SerializeField]
	private Text nameText;

	[Token(Token = "0x400080A")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Text dateModifiedText;

	[Token(Token = "0x400080B")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Text sizeText;

	[Token(Token = "0x400080C")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Text kindText;

	[Token(Token = "0x6000957")]
	[Address(RVA = "0x2490568", Offset = "0x248C568", VA = "0x2490568")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000958")]
	[Address(RVA = "0x2490614", Offset = "0x248C614", VA = "0x2490614")]
	public FileUI()
	{
	}
}
