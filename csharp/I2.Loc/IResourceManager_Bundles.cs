using System;
using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x20001BF")]
public interface IResourceManager_Bundles
{
	[Token(Token = "0x6000C1B")]
	UnityEngine.Object LoadFromBundle(string path, Type assetType);
}
