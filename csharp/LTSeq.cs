using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200004F")]
public class LTSeq
{
	[Token(Token = "0x400019A")]
	[FieldOffset(Offset = "0x10")]
	public LTSeq previous;

	[Token(Token = "0x400019B")]
	[FieldOffset(Offset = "0x18")]
	public LTSeq current;

	[Token(Token = "0x400019C")]
	[FieldOffset(Offset = "0x20")]
	public LTDescr tween;

	[Token(Token = "0x400019D")]
	[FieldOffset(Offset = "0x28")]
	public float totalDelay;

	[Token(Token = "0x400019E")]
	[FieldOffset(Offset = "0x2C")]
	public float timeScale;

	[Token(Token = "0x400019F")]
	[FieldOffset(Offset = "0x30")]
	private int debugIter;

	[Token(Token = "0x40001A0")]
	[FieldOffset(Offset = "0x34")]
	public uint counter;

	[Token(Token = "0x40001A1")]
	[FieldOffset(Offset = "0x38")]
	public bool toggle;

	[Token(Token = "0x40001A2")]
	[FieldOffset(Offset = "0x3C")]
	private uint _id;

	[Token(Token = "0x17000020")]
	public int id
	{
		[Token(Token = "0x600029A")]
		[Address(RVA = "0x22D1640", Offset = "0x22CD640", VA = "0x22D1640")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x600029B")]
	[Address(RVA = "0x22D1654", Offset = "0x22CD654", VA = "0x22D1654")]
	public void reset()
	{
	}

	[Token(Token = "0x600029C")]
	[Address(RVA = "0x22D1668", Offset = "0x22CD668", VA = "0x22D1668")]
	public void init(uint id, uint global_counter)
	{
	}

	[Token(Token = "0x600029D")]
	[Address(RVA = "0x22D1684", Offset = "0x22CD684", VA = "0x22D1684")]
	private LTSeq addOn()
	{
		return null;
	}

	[Token(Token = "0x600029E")]
	[Address(RVA = "0x22D1948", Offset = "0x22CD948", VA = "0x22D1948")]
	private float addPreviousDelays()
	{
		return default;
	}

	[Token(Token = "0x600029F")]
	[Address(RVA = "0x22D1988", Offset = "0x22CD988", VA = "0x22D1988")]
	public LTSeq append(float delay)
	{
		return null;
	}

	[Token(Token = "0x60002A0")]
	[Address(RVA = "0x22D19B0", Offset = "0x22CD9B0", VA = "0x22D19B0")]
	public LTSeq append(Action callback)
	{
		return null;
	}

	[Token(Token = "0x60002A1")]
	[Address(RVA = "0x22D1B6C", Offset = "0x22CDB6C", VA = "0x22D1B6C")]
	public LTSeq append(Action<object> callback, object obj)
	{
		return null;
	}

	[Token(Token = "0x60002A2")]
	[Address(RVA = "0x22D1CEC", Offset = "0x22CDCEC", VA = "0x22D1CEC")]
	public LTSeq append(GameObject gameObject, Action callback)
	{
		return null;
	}

	[Token(Token = "0x60002A3")]
	[Address(RVA = "0x22D1E60", Offset = "0x22CDE60", VA = "0x22D1E60")]
	public LTSeq append(GameObject gameObject, Action<object> callback, object obj)
	{
		return null;
	}

	[Token(Token = "0x60002A4")]
	[Address(RVA = "0x22D1B10", Offset = "0x22CDB10", VA = "0x22D1B10")]
	public LTSeq append(LTDescr tween)
	{
		return null;
	}

	[Token(Token = "0x60002A5")]
	[Address(RVA = "0x22D1FF4", Offset = "0x22CDFF4", VA = "0x22D1FF4")]
	public LTSeq insert(LTDescr tween)
	{
		return null;
	}

	[Token(Token = "0x60002A6")]
	[Address(RVA = "0x22D2040", Offset = "0x22CE040", VA = "0x22D2040")]
	public LTSeq setScale(float timeScale)
	{
		return null;
	}

	[Token(Token = "0x60002A7")]
	[Address(RVA = "0x22D2068", Offset = "0x22CE068", VA = "0x22D2068")]
	private void setScaleRecursive(LTSeq seq, float timeScale, int count)
	{
	}

	[Token(Token = "0x60002A8")]
	[Address(RVA = "0x22D2104", Offset = "0x22CE104", VA = "0x22D2104")]
	public LTSeq reverse()
	{
		return null;
	}

	[Token(Token = "0x60002A9")]
	[Address(RVA = "0x22D210C", Offset = "0x22CE10C", VA = "0x22D210C")]
	public LTSeq()
	{
	}
}
