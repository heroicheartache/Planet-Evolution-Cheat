using System.Collections;
using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Token(Token = "0x20001AB")]
public class CoroutineManager : MonoBehaviour
{
	[Token(Token = "0x4000954")]
	[FieldOffset(Offset = "0x0")]
	private static CoroutineManager mInstance;

	[Token(Token = "0x17000099")]
	private static CoroutineManager pInstance
	{
		[Token(Token = "0x6000BD5")]
		[Address(RVA = "0x21D415C", Offset = "0x21D015C", VA = "0x21D415C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000BD6")]
	[Address(RVA = "0x21D42E8", Offset = "0x21D02E8", VA = "0x21D42E8")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000BD7")]
	[Address(RVA = "0x21D439C", Offset = "0x21D039C", VA = "0x21D439C")]
	public static Coroutine Start(IEnumerator coroutine)
	{
		return null;
	}

	[Token(Token = "0x6000BD8")]
	[Address(RVA = "0x21D43C8", Offset = "0x21D03C8", VA = "0x21D43C8")]
	public CoroutineManager()
	{
	}
}
