using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace I2.Loc;

[Token(Token = "0x20001C0")]
public class ResourceManager : MonoBehaviour
{
	[Token(Token = "0x40009C4")]
	[FieldOffset(Offset = "0x0")]
	private static ResourceManager mInstance;

	[Token(Token = "0x40009C5")]
	[FieldOffset(Offset = "0x20")]
	public List<IResourceManager_Bundles> mBundleManagers;

	[Token(Token = "0x40009C6")]
	[FieldOffset(Offset = "0x28")]
	public Object[] Assets;

	[Token(Token = "0x40009C7")]
	[FieldOffset(Offset = "0x30")]
	private readonly Dictionary<string, Object> mResourcesCache;

	[Token(Token = "0x1700009B")]
	public static ResourceManager pInstance
	{
		[Token(Token = "0x6000C1C")]
		[Address(RVA = "0x21DA220", Offset = "0x21D6220", VA = "0x21DA220")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000C1D")]
	[Address(RVA = "0x21DA60C", Offset = "0x21D660C", VA = "0x21DA60C")]
	public static void MyOnLevelWasLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	[Token(Token = "0x6000C1E")]
	public T GetAsset<T>(string Name) where T : Object
	{
		return null;
	}

	[Token(Token = "0x6000C1F")]
	[Address(RVA = "0x21DA6E4", Offset = "0x21D66E4", VA = "0x21DA6E4")]
	private Object FindAsset(string Name)
	{
		return null;
	}

	[Token(Token = "0x6000C20")]
	[Address(RVA = "0x21DA80C", Offset = "0x21D680C", VA = "0x21DA80C")]
	public bool HasAsset(Object Obj)
	{
		return default;
	}

	[Token(Token = "0x6000C21")]
	public T LoadFromResources<T>(string Path) where T : Object
	{
		return null;
	}

	[Token(Token = "0x6000C22")]
	public T LoadFromBundle<T>(string path) where T : Object
	{
		return null;
	}

	[Token(Token = "0x6000C23")]
	[Address(RVA = "0x21DA670", Offset = "0x21D6670", VA = "0x21DA670")]
	public void CleanResourceCache(bool unloadResources = false)
	{
	}

	[Token(Token = "0x6000C24")]
	[Address(RVA = "0x21DA874", Offset = "0x21D6874", VA = "0x21DA874")]
	public ResourceManager()
	{
	}
}
