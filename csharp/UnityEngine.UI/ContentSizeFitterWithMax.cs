using System;
using Il2CppDummyDll;
using UnityEngine.Events;

namespace UnityEngine.UI;

[Token(Token = "0x2000224")]
[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class ContentSizeFitterWithMax : ContentSizeFitter
{
	[NonSerialized]
	[Token(Token = "0x4000C01")]
	[FieldOffset(Offset = "0x38")]
	private RectTransform m_Rect;

	[Token(Token = "0x4000C02")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private float m_MaxWidth;

	[Token(Token = "0x4000C03")]
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	private float m_MaxHeight;

	[Token(Token = "0x4000C04")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private float m_MinWidth;

	[Token(Token = "0x4000C05")]
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	private float m_MinHeight;

	[Token(Token = "0x4000C06")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private UnityEvent OnLayoutChanged;

	[Token(Token = "0x170001A7")]
	private RectTransform rectTransform
	{
		[Token(Token = "0x6000F0D")]
		[Address(RVA = "0x21F02DC", Offset = "0x21EC2DC", VA = "0x21F02DC")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x170001A8")]
	public float maxWidth
	{
		[Token(Token = "0x6000F0E")]
		[Address(RVA = "0x21F0378", Offset = "0x21EC378", VA = "0x21F0378")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000F0F")]
		[Address(RVA = "0x21F0384", Offset = "0x21EC384", VA = "0x21F0384")]
		set
		{
		}
	}

	[Token(Token = "0x170001A9")]
	public float maxHeight
	{
		[Token(Token = "0x6000F10")]
		[Address(RVA = "0x21F0390", Offset = "0x21EC390", VA = "0x21F0390")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000F11")]
		[Address(RVA = "0x21F039C", Offset = "0x21EC39C", VA = "0x21F039C")]
		set
		{
		}
	}

	[Token(Token = "0x170001AA")]
	public float minWidth
	{
		[Token(Token = "0x6000F12")]
		[Address(RVA = "0x21F03A8", Offset = "0x21EC3A8", VA = "0x21F03A8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000F13")]
		[Address(RVA = "0x21F03B4", Offset = "0x21EC3B4", VA = "0x21F03B4")]
		set
		{
		}
	}

	[Token(Token = "0x170001AB")]
	public float minHeight
	{
		[Token(Token = "0x6000F14")]
		[Address(RVA = "0x21F03C0", Offset = "0x21EC3C0", VA = "0x21F03C0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000F15")]
		[Address(RVA = "0x21F03CC", Offset = "0x21EC3CC", VA = "0x21F03CC")]
		set
		{
		}
	}

	[Token(Token = "0x6000F16")]
	[Address(RVA = "0x21F03D8", Offset = "0x21EC3D8", VA = "0x21F03D8", Slot = "19")]
	public override void SetLayoutHorizontal()
	{
	}

	[Token(Token = "0x6000F17")]
	[Address(RVA = "0x21F0488", Offset = "0x21EC488", VA = "0x21F0488", Slot = "20")]
	public override void SetLayoutVertical()
	{
	}

	[Token(Token = "0x6000F18")]
	[Address(RVA = "0x21F0538", Offset = "0x21EC538", VA = "0x21F0538")]
	public ContentSizeFitterWithMax()
	{
	}
}
