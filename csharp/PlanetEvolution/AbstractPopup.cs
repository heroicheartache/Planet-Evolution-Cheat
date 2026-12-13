using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x20002DB")]
public abstract class AbstractPopup : MonoBehaviour
{
	[Token(Token = "0x20002DC")]
	public enum PopupTypes
	{
		[Token(Token = "0x40011E4")]
		SETTINGS,
		[Token(Token = "0x40011E5")]
		RECOVER_TRANSFER,
		[Token(Token = "0x40011E6")]
		LOGGED_OUT,
		[Token(Token = "0x40011E7")]
		OFFLINE_REWARD,
		[Token(Token = "0x40011E8")]
		NEW_VERSION_AVAILABLE,
		[Token(Token = "0x40011E9")]
		PRESTIGE,
		[Token(Token = "0x40011EA")]
		DELETE_ACCOUNT,
		[Token(Token = "0x40011EB")]
		DELETE_ACCOUNT_SUCCEEDED,
		[Token(Token = "0x40011EC")]
		UNUSED_AD_TICKETS_EXCHANGE,
		[Token(Token = "0x40011ED")]
		QUIT_GAME,
		[Token(Token = "0x40011EE")]
		PRIVACY_APP_RESTART,
		[Token(Token = "0x40011EF")]
		CROSS_PROMO
	}

	[Token(Token = "0x20002DD")]
	public abstract class PopupArgs
	{
		[Token(Token = "0x60018E8")]
		[Address(RVA = "0x22BA42C", Offset = "0x22B642C", VA = "0x22BA42C")]
		protected PopupArgs()
		{
		}
	}

	[Token(Token = "0x40011DF")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	internal RectTransform mRectTransform;

	[Token(Token = "0x40011E2")]
	[FieldOffset(Offset = "0x2C")]
	protected int dgj;

	[Token(Token = "0x17000201")]
	protected internal bool dgh
	{
		[Token(Token = "0x60018DD")]
		[Address(RVA = "0x22BA004", Offset = "0x22B6004", VA = "0x22BA004")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x60018DE")]
		[Address(RVA = "0x22BA010", Offset = "0x22B6010", VA = "0x22BA010")]
		[CompilerGenerated]
		protected set
		{
		}
	}

	[Token(Token = "0x17000202")]
	protected internal bool dgi
	{
		[Token(Token = "0x60018DF")]
		[Address(RVA = "0x22BA01C", Offset = "0x22B601C", VA = "0x22BA01C")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x60018E0")]
		[Address(RVA = "0x22BA028", Offset = "0x22B6028", VA = "0x22BA028")]
		[CompilerGenerated]
		protected set
		{
		}
	}

	[Token(Token = "0x60018E1")]
	[Address(RVA = "0x22BA034", Offset = "0x22B6034", VA = "0x22BA034", Slot = "4")]
	protected virtual void Start()
	{
	}

	[Token(Token = "0x60018E2")]
	[Address(RVA = "0x22BA03C", Offset = "0x22B603C", VA = "0x22BA03C", Slot = "5")]
	internal virtual void Show(PopupArgs popupArgs)
	{
	}

	[Token(Token = "0x60018E3")]
	[Address(RVA = "0x22BA22C", Offset = "0x22B622C", VA = "0x22BA22C", Slot = "6")]
	internal virtual void Hide()
	{
	}

	[Token(Token = "0x60018E4")]
	[Address(RVA = "0x22BA2BC", Offset = "0x22B62BC", VA = "0x22BA2BC", Slot = "7")]
	public virtual void OnButtonPressed(string buttonName)
	{
	}

	[Token(Token = "0x60018E5")]
	public abstract PopupTypes bqb();

	[Token(Token = "0x60018E6")]
	[Address(RVA = "0x22BA400", Offset = "0x22B6400", VA = "0x22BA400")]
	protected AbstractPopup()
	{
	}

	[Token(Token = "0x60018E7")]
	[Address(RVA = "0x22BA41C", Offset = "0x22B641C", VA = "0x22BA41C")]
	[CompilerGenerated]
	private void bqc()
	{
	}
}
