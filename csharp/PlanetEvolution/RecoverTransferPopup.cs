using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlanetEvolution;

[Token(Token = "0x20002EE")]
public class RecoverTransferPopup : AbstractPopup
{
	[Token(Token = "0x400122D")]
	private const int dgs = 12;

	[Token(Token = "0x400122E")]
	[FieldOffset(Offset = "0x30")]
	public TMP_InputField RecoverCodeInputField;

	[Token(Token = "0x400122F")]
	[FieldOffset(Offset = "0x38")]
	public Button RecoverButton;

	[Token(Token = "0x4001230")]
	[FieldOffset(Offset = "0x40")]
	public Button ExitButton;

	[Token(Token = "0x4001231")]
	[FieldOffset(Offset = "0x48")]
	public RectTransform RecoverTextRectTransform;

	[Token(Token = "0x4001232")]
	[FieldOffset(Offset = "0x50")]
	public RectTransform RecoverButtonLoadingRectTransform;

	[Token(Token = "0x4001233")]
	[FieldOffset(Offset = "0x58")]
	public RectTransform RecoverButtonCompletedRectTransform;

	[Token(Token = "0x4001234")]
	[FieldOffset(Offset = "0x60")]
	public RectTransform RecoverButtonErrorRectTransform;

	[Token(Token = "0x4001235")]
	[FieldOffset(Offset = "0x68")]
	public TextMeshProUGUI YourRecoveryCodeText;

	[Token(Token = "0x4001236")]
	[FieldOffset(Offset = "0x70")]
	private int dgt;

	[Token(Token = "0x4001237")]
	[FieldOffset(Offset = "0x74")]
	private int dgu;

	[Token(Token = "0x4001238")]
	[FieldOffset(Offset = "0x78")]
	private bool dgv;

	[Token(Token = "0x600192F")]
	[Address(RVA = "0x22BF984", Offset = "0x22BB984", VA = "0x22BF984", Slot = "5")]
	internal override void Show(PopupArgs popupArgs)
	{
	}

	[Token(Token = "0x6001930")]
	[Address(RVA = "0x22BFA34", Offset = "0x22BBA34", VA = "0x22BFA34", Slot = "6")]
	internal override void Hide()
	{
	}

	[Token(Token = "0x6001931")]
	[Address(RVA = "0x22BFA3C", Offset = "0x22BBA3C", VA = "0x22BFA3C", Slot = "8")]
	public override PopupTypes bqb()
	{
		return default;
	}

	[Token(Token = "0x6001932")]
	[Address(RVA = "0x22BFA48", Offset = "0x22BBA48", VA = "0x22BFA48")]
	internal void bqp()
	{
	}

	[Token(Token = "0x6001933")]
	[Address(RVA = "0x22BFAF0", Offset = "0x22BBAF0", VA = "0x22BFAF0", Slot = "7")]
	public override void OnButtonPressed(string buttonName)
	{
	}

	[Token(Token = "0x6001934")]
	[Address(RVA = "0x22C0200", Offset = "0x22BC200", VA = "0x22C0200")]
	internal void bqq()
	{
	}

	[Token(Token = "0x6001935")]
	[Address(RVA = "0x22BFFAC", Offset = "0x22BBFAC", VA = "0x22BFFAC")]
	private void bqr(bool a)
	{
	}

	[Token(Token = "0x6001936")]
	[Address(RVA = "0x22C02CC", Offset = "0x22BC2CC", VA = "0x22C02CC")]
	private void bqs()
	{
	}

	[Token(Token = "0x6001937")]
	[Address(RVA = "0x22C04F0", Offset = "0x22BC4F0", VA = "0x22C04F0")]
	public RecoverTransferPopup()
	{
	}

	[Token(Token = "0x6001938")]
	[Address(RVA = "0x22C0514", Offset = "0x22BC514", VA = "0x22C0514")]
	[CompilerGenerated]
	private void bqt(ek.StatusTypes a, RecoveryResponse b)
	{
	}

	[Token(Token = "0x6001939")]
	[Address(RVA = "0x22C0620", Offset = "0x22BC620", VA = "0x22C0620")]
	[CompilerGenerated]
	private void bqu()
	{
	}
}
