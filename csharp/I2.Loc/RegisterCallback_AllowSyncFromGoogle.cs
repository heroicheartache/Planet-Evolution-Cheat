using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x20001BD")]
public class RegisterCallback_AllowSyncFromGoogle : MonoBehaviour
{
	[Token(Token = "0x6000C12")]
	[Address(RVA = "0x21D9E9C", Offset = "0x21D5E9C", VA = "0x21D9E9C")]
	public void Awake()
	{
	}

	[Token(Token = "0x6000C13")]
	[Address(RVA = "0x21D9F3C", Offset = "0x21D5F3C", VA = "0x21D9F3C")]
	public void OnEnable()
	{
	}

	[Token(Token = "0x6000C14")]
	[Address(RVA = "0x21D9FDC", Offset = "0x21D5FDC", VA = "0x21D9FDC")]
	public void OnDisable()
	{
	}

	[Token(Token = "0x6000C15")]
	[Address(RVA = "0x21DA03C", Offset = "0x21D603C", VA = "0x21DA03C", Slot = "4")]
	public virtual bool AllowSyncFromGoogle(LanguageSourceData Source)
	{
		return default;
	}

	[Token(Token = "0x6000C16")]
	[Address(RVA = "0x21DA048", Offset = "0x21D6048", VA = "0x21DA048")]
	public RegisterCallback_AllowSyncFromGoogle()
	{
	}
}
