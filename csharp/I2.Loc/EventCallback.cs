using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace I2.Loc;

[Serializable]
[Token(Token = "0x2000162")]
public class EventCallback
{
	[Token(Token = "0x4000843")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	public MonoBehaviour Target;

	[Token(Token = "0x4000844")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public string MethodName;

	[Token(Token = "0x60009C1")]
	[Address(RVA = "0x2496B28", Offset = "0x2492B28", VA = "0x2496B28")]
	public void Execute([Optional] UnityEngine.Object Sender)
	{
	}

	[Token(Token = "0x60009C2")]
	[Address(RVA = "0x2496BD4", Offset = "0x2492BD4", VA = "0x2496BD4")]
	public bool HasCallback()
	{
		return default;
	}

	[Token(Token = "0x60009C3")]
	[Address(RVA = "0x2496C60", Offset = "0x2492C60", VA = "0x2496C60")]
	public EventCallback()
	{
	}
}
