using System;
using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x200015A")]
public class RegisterBundlesManager : MonoBehaviour, IResourceManager_Bundles
{
	[Token(Token = "0x6000997")]
	[Address(RVA = "0x2493F74", Offset = "0x248FF74", VA = "0x2493F74")]
	public void OnEnable()
	{
	}

	[Token(Token = "0x6000998")]
	[Address(RVA = "0x2494064", Offset = "0x2490064", VA = "0x2494064")]
	public void OnDisable()
	{
	}

	[Token(Token = "0x6000999")]
	[Address(RVA = "0x24940CC", Offset = "0x24900CC", VA = "0x24940CC", Slot = "5")]
	public virtual UnityEngine.Object LoadFromBundle(string path, Type assetType)
	{
		return null;
	}

	[Token(Token = "0x600099A")]
	[Address(RVA = "0x24940D8", Offset = "0x24900D8", VA = "0x24940D8")]
	public RegisterBundlesManager()
	{
	}
}
