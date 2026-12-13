using System;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Token(Token = "0x20002EB")]
public class PrivacyAppRestartPopup : AbstractPopup
{
	[Token(Token = "0x20002EC")]
	public class PrivacyAppRestartPopupArgs : PopupArgs
	{
		[Token(Token = "0x400122C")]
		[FieldOffset(Offset = "0x10")]
		public Action FinishedCallback;

		[Token(Token = "0x600192B")]
		[Address(RVA = "0x22BF79C", Offset = "0x22BB79C", VA = "0x22BF79C")]
		public PrivacyAppRestartPopupArgs(Action onFinished)
		{
		}
	}

	[Token(Token = "0x400122A")]
	[FieldOffset(Offset = "0x30")]
	private PrivacyAppRestartPopupArgs dgq;

	[Token(Token = "0x400122B")]
	[FieldOffset(Offset = "0x38")]
	private bool dgr;

	[Token(Token = "0x6001927")]
	[Address(RVA = "0x22BF590", Offset = "0x22BB590", VA = "0x22BF590", Slot = "5")]
	internal override void Show(PopupArgs popupArgs)
	{
	}

	[Token(Token = "0x6001928")]
	[Address(RVA = "0x22BF648", Offset = "0x22BB648", VA = "0x22BF648", Slot = "7")]
	public override void OnButtonPressed(string buttonName)
	{
	}

	[Token(Token = "0x6001929")]
	[Address(RVA = "0x22BF774", Offset = "0x22BB774", VA = "0x22BF774", Slot = "8")]
	public override PopupTypes bqb()
	{
		return default;
	}

	[Token(Token = "0x600192A")]
	[Address(RVA = "0x22BF780", Offset = "0x22BB780", VA = "0x22BF780")]
	public PrivacyAppRestartPopup()
	{
	}
}
