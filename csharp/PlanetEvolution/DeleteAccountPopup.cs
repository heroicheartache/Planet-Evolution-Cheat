using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlanetEvolution;

[Token(Token = "0x20002E1")]
public class DeleteAccountPopup : AbstractPopup
{
	[Token(Token = "0x40011FF")]
	[FieldOffset(Offset = "0x30")]
	public TMP_InputField ConfirmationIDInputField;

	[Token(Token = "0x4001200")]
	[FieldOffset(Offset = "0x38")]
	public Button DeleteButton;

	[Token(Token = "0x4001201")]
	[FieldOffset(Offset = "0x40")]
	public Button CancelButton;

	[Token(Token = "0x4001202")]
	[FieldOffset(Offset = "0x48")]
	public Button ExitButton;

	[Token(Token = "0x4001203")]
	[FieldOffset(Offset = "0x50")]
	public RectTransform DeleteTextRectTransform;

	[Token(Token = "0x4001204")]
	[FieldOffset(Offset = "0x58")]
	public RectTransform DeleteButtonLoadingRectTransform;

	[Token(Token = "0x4001205")]
	[FieldOffset(Offset = "0x60")]
	public RectTransform DeleteButtonCompletedRectTransform;

	[Token(Token = "0x4001206")]
	[FieldOffset(Offset = "0x68")]
	public RectTransform DeleteButtonErrorRectTransform;

	[Token(Token = "0x4001207")]
	[FieldOffset(Offset = "0x70")]
	public RectTransform DeleteButtonErrorTextRectTransform;

	[Token(Token = "0x4001208")]
	[FieldOffset(Offset = "0x78")]
	public TextMeshProUGUI ErrorText;

	[Token(Token = "0x4001209")]
	[FieldOffset(Offset = "0x80")]
	public TextMeshProUGUI ConfirmationIDText;

	[Token(Token = "0x400120A")]
	[FieldOffset(Offset = "0x88")]
	private int dgk;

	[Token(Token = "0x400120B")]
	[FieldOffset(Offset = "0x8C")]
	private int dgl;

	[Token(Token = "0x400120C")]
	[FieldOffset(Offset = "0x90")]
	private bool dgm;

	[Token(Token = "0x60018F5")]
	[Address(RVA = "0x22BB40C", Offset = "0x22B740C", VA = "0x22BB40C", Slot = "5")]
	internal override void Show(PopupArgs popupArgs)
	{
	}

	[Token(Token = "0x60018F6")]
	[Address(RVA = "0x22BB540", Offset = "0x22B7540", VA = "0x22BB540", Slot = "8")]
	public override PopupTypes bqb()
	{
		return default;
	}

	[Token(Token = "0x60018F7")]
	[Address(RVA = "0x22BB54C", Offset = "0x22B754C", VA = "0x22BB54C", Slot = "7")]
	public override void OnButtonPressed(string buttonName)
	{
	}

	[Token(Token = "0x60018F8")]
	[Address(RVA = "0x22BBDE0", Offset = "0x22B7DE0", VA = "0x22BBDE0")]
	public void OnSelect()
	{
	}

	[Token(Token = "0x60018F9")]
	[Address(RVA = "0x22BBE58", Offset = "0x22B7E58", VA = "0x22BBE58")]
	public void OnDeselect()
	{
	}

	[Token(Token = "0x60018FA")]
	[Address(RVA = "0x22BB9FC", Offset = "0x22B79FC", VA = "0x22BB9FC")]
	internal void bqe(bool a, int b = -1)
	{
	}

	[Token(Token = "0x60018FB")]
	[Address(RVA = "0x22BBEBC", Offset = "0x22B7EBC", VA = "0x22BBEBC")]
	private void bqf()
	{
	}

	[Token(Token = "0x60018FC")]
	[Address(RVA = "0x22BC0F4", Offset = "0x22B80F4", VA = "0x22BC0F4")]
	public DeleteAccountPopup()
	{
	}

	[Token(Token = "0x60018FD")]
	[Address(RVA = "0x22BC118", Offset = "0x22B8118", VA = "0x22BC118")]
	[CompilerGenerated]
	private void bqg(ek.StatusTypes a, GameStateResponse b)
	{
	}

	[Token(Token = "0x60018FE")]
	[Address(RVA = "0x22BC290", Offset = "0x22B8290", VA = "0x22BC290")]
	[CompilerGenerated]
	private void bqh(ek.StatusTypes a, string b)
	{
	}

	[Token(Token = "0x60018FF")]
	[Address(RVA = "0x22BC394", Offset = "0x22B8394", VA = "0x22BC394")]
	[CompilerGenerated]
	private void bqi(float a)
	{
	}

	[Token(Token = "0x6001900")]
	[Address(RVA = "0x22BC3D0", Offset = "0x22B83D0", VA = "0x22BC3D0")]
	[CompilerGenerated]
	private void bqj()
	{
	}

	[Token(Token = "0x6001901")]
	[Address(RVA = "0x22BC588", Offset = "0x22B8588", VA = "0x22BC588")]
	[CompilerGenerated]
	private void bqk(float a)
	{
	}

	[Token(Token = "0x6001902")]
	[Address(RVA = "0x22BC5C4", Offset = "0x22B85C4", VA = "0x22BC5C4")]
	[CompilerGenerated]
	private void bql()
	{
	}

	[Token(Token = "0x6001903")]
	[Address(RVA = "0x22BC5D4", Offset = "0x22B85D4", VA = "0x22BC5D4")]
	[CompilerGenerated]
	private void bqm()
	{
	}
}
