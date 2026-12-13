using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000071")]
public class MainThreadDispatcher : MonoBehaviour
{
	[Token(Token = "0x40002C3")]
	[FieldOffset(Offset = "0x0")]
	private static readonly Queue<Action> actions;

	[Token(Token = "0x40002C4")]
	[FieldOffset(Offset = "0x8")]
	private static readonly object lockObject;

	[Token(Token = "0x40002C5")]
	[FieldOffset(Offset = "0x10")]
	private static readonly List<Action> actionsTmp;

	[Token(Token = "0x6000489")]
	[Address(RVA = "0x242D780", Offset = "0x2429780", VA = "0x242D780")]
	private void Awake()
	{
	}

	[Token(Token = "0x600048A")]
	[Address(RVA = "0x242D7F4", Offset = "0x24297F4", VA = "0x242D7F4")]
	public static void Enqueue(Action action)
	{
	}

	[Token(Token = "0x600048B")]
	[Address(RVA = "0x242D944", Offset = "0x2429944", VA = "0x242D944")]
	private void Update()
	{
	}

	[Token(Token = "0x600048C")]
	[Address(RVA = "0x242DC30", Offset = "0x2429C30", VA = "0x242DC30")]
	public MainThreadDispatcher()
	{
	}
}
