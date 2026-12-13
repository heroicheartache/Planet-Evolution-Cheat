using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFew.AsImpL;

[Token(Token = "0x2000127")]
public class PathSettings : MonoBehaviour
{
	[Token(Token = "0x4000732")]
	[FieldOffset(Offset = "0x20")]
	public RootPathEnum defaultRootPath;

	[Token(Token = "0x4000733")]
	[FieldOffset(Offset = "0x24")]
	public RootPathEnum mobileRootPath;

	[Token(Token = "0x17000071")]
	public string RootPath
	{
		[Token(Token = "0x6000871")]
		[Address(RVA = "0x247DB88", Offset = "0x2479B88", VA = "0x247DB88")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000872")]
	[Address(RVA = "0x2480B84", Offset = "0x247CB84", VA = "0x2480B84")]
	public static PathSettings FindPathComponent(GameObject obj)
	{
		return null;
	}

	[Token(Token = "0x6000873")]
	[Address(RVA = "0x2480CA4", Offset = "0x247CCA4", VA = "0x2480CA4")]
	public string FullPath(string path)
	{
		return null;
	}

	[Token(Token = "0x6000874")]
	[Address(RVA = "0x2480D40", Offset = "0x247CD40", VA = "0x2480D40")]
	public PathSettings()
	{
	}
}
