using System;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000064")]
public class LTRect
{
	[Token(Token = "0x4000274")]
	[FieldOffset(Offset = "0x10")]
	public Rect _rect;

	[Token(Token = "0x4000275")]
	[FieldOffset(Offset = "0x20")]
	public float alpha;

	[Token(Token = "0x4000276")]
	[FieldOffset(Offset = "0x24")]
	public float rotation;

	[Token(Token = "0x4000277")]
	[FieldOffset(Offset = "0x28")]
	public Vector2 pivot;

	[Token(Token = "0x4000278")]
	[FieldOffset(Offset = "0x30")]
	public Vector2 margin;

	[Token(Token = "0x4000279")]
	[FieldOffset(Offset = "0x38")]
	public Rect relativeRect;

	[Token(Token = "0x400027A")]
	[FieldOffset(Offset = "0x48")]
	public bool rotateEnabled;

	[Token(Token = "0x400027B")]
	[FieldOffset(Offset = "0x49")]
	[HideInInspector]
	public bool rotateFinished;

	[Token(Token = "0x400027C")]
	[FieldOffset(Offset = "0x4A")]
	public bool alphaEnabled;

	[Token(Token = "0x400027D")]
	[FieldOffset(Offset = "0x50")]
	public string labelStr;

	[Token(Token = "0x400027E")]
	[FieldOffset(Offset = "0x58")]
	public LTGUI.Element_Type type;

	[Token(Token = "0x400027F")]
	[FieldOffset(Offset = "0x60")]
	public GUIStyle style;

	[Token(Token = "0x4000280")]
	[FieldOffset(Offset = "0x68")]
	public bool useColor;

	[Token(Token = "0x4000281")]
	[FieldOffset(Offset = "0x6C")]
	public Color color;

	[Token(Token = "0x4000282")]
	[FieldOffset(Offset = "0x7C")]
	public bool fontScaleToFit;

	[Token(Token = "0x4000283")]
	[FieldOffset(Offset = "0x7D")]
	public bool useSimpleScale;

	[Token(Token = "0x4000284")]
	[FieldOffset(Offset = "0x7E")]
	public bool sizeByHeight;

	[Token(Token = "0x4000285")]
	[FieldOffset(Offset = "0x80")]
	public Texture texture;

	[Token(Token = "0x4000286")]
	[FieldOffset(Offset = "0x88")]
	private int _id;

	[Token(Token = "0x4000287")]
	[FieldOffset(Offset = "0x8C")]
	[HideInInspector]
	public int counter;

	[Token(Token = "0x4000288")]
	[FieldOffset(Offset = "0x0")]
	public static bool colorTouched;

	[Token(Token = "0x17000028")]
	public bool hasInitiliazed
	{
		[Token(Token = "0x60003EF")]
		[Address(RVA = "0x22E3FE4", Offset = "0x22DFFE4", VA = "0x22E3FE4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000029")]
	public int id
	{
		[Token(Token = "0x60003F0")]
		[Address(RVA = "0x22D6104", Offset = "0x22D2104", VA = "0x22D6104")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700002A")]
	public float x
	{
		[Token(Token = "0x60003F4")]
		[Address(RVA = "0x22E4004", Offset = "0x22E0004", VA = "0x22E4004")]
		get
		{
			return default;
		}
		[Token(Token = "0x60003F5")]
		[Address(RVA = "0x22E4060", Offset = "0x22E0060", VA = "0x22E4060")]
		set
		{
		}
	}

	[Token(Token = "0x1700002B")]
	public float y
	{
		[Token(Token = "0x60003F6")]
		[Address(RVA = "0x22E40C8", Offset = "0x22E00C8", VA = "0x22E40C8")]
		get
		{
			return default;
		}
		[Token(Token = "0x60003F7")]
		[Address(RVA = "0x22E4124", Offset = "0x22E0124", VA = "0x22E4124")]
		set
		{
		}
	}

	[Token(Token = "0x1700002C")]
	public float width
	{
		[Token(Token = "0x60003F8")]
		[Address(RVA = "0x22E418C", Offset = "0x22E018C", VA = "0x22E418C")]
		get
		{
			return default;
		}
		[Token(Token = "0x60003F9")]
		[Address(RVA = "0x22E41E8", Offset = "0x22E01E8", VA = "0x22E41E8")]
		set
		{
		}
	}

	[Token(Token = "0x1700002D")]
	public float height
	{
		[Token(Token = "0x60003FA")]
		[Address(RVA = "0x22E4250", Offset = "0x22E0250", VA = "0x22E4250")]
		get
		{
			return default;
		}
		[Token(Token = "0x60003FB")]
		[Address(RVA = "0x22E42AC", Offset = "0x22E02AC", VA = "0x22E42AC")]
		set
		{
		}
	}

	[Token(Token = "0x1700002E")]
	public Rect rect
	{
		[Token(Token = "0x60003FC")]
		[Address(RVA = "0x22E4314", Offset = "0x22E0314", VA = "0x22E4314")]
		get
		{
			return default;
		}
		[Token(Token = "0x60003FD")]
		[Address(RVA = "0x22E4558", Offset = "0x22E0558", VA = "0x22E4558")]
		set
		{
		}
	}

	[Token(Token = "0x60003EA")]
	[Address(RVA = "0x22E3B54", Offset = "0x22DFB54", VA = "0x22E3B54")]
	public LTRect()
	{
	}

	[Token(Token = "0x60003EB")]
	[Address(RVA = "0x22E3C2C", Offset = "0x22DFC2C", VA = "0x22E3C2C")]
	public LTRect(Rect rect)
	{
	}

	[Token(Token = "0x60003EC")]
	[Address(RVA = "0x22E3C9C", Offset = "0x22DFC9C", VA = "0x22E3C9C")]
	public LTRect(float x, float y, float width, float height)
	{
	}

	[Token(Token = "0x60003ED")]
	[Address(RVA = "0x22E3D1C", Offset = "0x22DFD1C", VA = "0x22E3D1C")]
	public LTRect(float x, float y, float width, float height, float alpha)
	{
	}

	[Token(Token = "0x60003EE")]
	[Address(RVA = "0x22E3DA4", Offset = "0x22DFDA4", VA = "0x22E3DA4")]
	public LTRect(float x, float y, float width, float height, float alpha, float rotation)
	{
	}

	[Token(Token = "0x60003F1")]
	[Address(RVA = "0x22E3FF8", Offset = "0x22DFFF8", VA = "0x22E3FF8")]
	public void setId(int id, int counter)
	{
	}

	[Token(Token = "0x60003F2")]
	[Address(RVA = "0x22E3BB8", Offset = "0x22DFBB8", VA = "0x22E3BB8")]
	public void reset()
	{
	}

	[Token(Token = "0x60003F3")]
	[Address(RVA = "0x22E3E58", Offset = "0x22DFE58", VA = "0x22E3E58")]
	public void resetForRotation()
	{
	}

	[Token(Token = "0x60003FE")]
	[Address(RVA = "0x22E4568", Offset = "0x22E0568", VA = "0x22E4568")]
	public LTRect setStyle(GUIStyle style)
	{
		return null;
	}

	[Token(Token = "0x60003FF")]
	[Address(RVA = "0x22E4574", Offset = "0x22E0574", VA = "0x22E4574")]
	public LTRect setFontScaleToFit(bool fontScaleToFit)
	{
		return null;
	}

	[Token(Token = "0x6000400")]
	[Address(RVA = "0x22E4580", Offset = "0x22E0580", VA = "0x22E4580")]
	public LTRect setColor(Color color)
	{
		return null;
	}

	[Token(Token = "0x6000401")]
	[Address(RVA = "0x22E4598", Offset = "0x22E0598", VA = "0x22E4598")]
	public LTRect setAlpha(float alpha)
	{
		return null;
	}

	[Token(Token = "0x6000402")]
	[Address(RVA = "0x22E45A4", Offset = "0x22E05A4", VA = "0x22E45A4")]
	public LTRect setLabel(string str)
	{
		return null;
	}

	[Token(Token = "0x6000403")]
	[Address(RVA = "0x22E45B0", Offset = "0x22E05B0", VA = "0x22E45B0")]
	public LTRect setUseSimpleScale(bool useSimpleScale, Rect relativeRect)
	{
		return null;
	}

	[Token(Token = "0x6000404")]
	[Address(RVA = "0x22E45C4", Offset = "0x22E05C4", VA = "0x22E45C4")]
	public LTRect setUseSimpleScale(bool useSimpleScale)
	{
		return null;
	}

	[Token(Token = "0x6000405")]
	[Address(RVA = "0x22E4610", Offset = "0x22E0610", VA = "0x22E4610")]
	public LTRect setSizeByHeight(bool sizeByHeight)
	{
		return null;
	}

	[Token(Token = "0x6000406")]
	[Address(RVA = "0x22E461C", Offset = "0x22E061C", VA = "0x22E461C", Slot = "3")]
	public override string ToString()
	{
		return null;
	}
}
