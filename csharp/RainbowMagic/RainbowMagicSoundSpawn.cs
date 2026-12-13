using Il2CppDummyDll;
using UnityEngine;

namespace RainbowMagic;

[Token(Token = "0x2000154")]
public class RainbowMagicSoundSpawn : MonoBehaviour
{
	[Token(Token = "0x4000830")]
	[FieldOffset(Offset = "0x20")]
	public GameObject prefabSound;

	[Token(Token = "0x4000831")]
	[FieldOffset(Offset = "0x28")]
	public bool destroyWhenDone;

	[Token(Token = "0x4000832")]
	[FieldOffset(Offset = "0x29")]
	public bool soundPrefabIsChild;

	[Token(Token = "0x4000833")]
	[FieldOffset(Offset = "0x2C")]
	[Range(0.01f, 10f)]
	public float pitchRandomMultiplier;

	[Token(Token = "0x6000980")]
	[Address(RVA = "0x2492790", Offset = "0x248E790", VA = "0x2492790")]
	private void Start()
	{
	}

	[Token(Token = "0x6000981")]
	[Address(RVA = "0x2492A08", Offset = "0x248EA08", VA = "0x2492A08")]
	public RainbowMagicSoundSpawn()
	{
	}
}
