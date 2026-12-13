using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PlanetEvolution;

[Token(Token = "0x2000247")]
public abstract class AbstractDrop : MonoBehaviour
{
	[Token(Token = "0x2000248")]
	protected enum DropType
	{
		[Token(Token = "0x4000DBB")]
		INSTANT_REWARD,
		[Token(Token = "0x4000DBC")]
		GRAVITY_MULTIPLICATOR
	}

	[Token(Token = "0x4000D9D")]
	private const float ckw = 150f;

	[Token(Token = "0x4000D9E")]
	private const float ckx = 0.8f;

	[Token(Token = "0x4000D9F")]
	[FieldOffset(Offset = "0x0")]
	private static readonly Quaternion cky;

	[Token(Token = "0x4000DA0")]
	[FieldOffset(Offset = "0x10")]
	private static readonly Quaternion ckz;

	[Token(Token = "0x4000DA1")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private RectTransform MyRectTransform;

	[Token(Token = "0x4000DA2")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Image ParachuteImage;

	[Token(Token = "0x4000DA3")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Material MyShinyMaterial;

	[Token(Token = "0x4000DA4")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	protected TextMeshProUGUI ValueText;

	[Token(Token = "0x4000DA5")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	protected TextMeshProEffect ValueTextEffect;

	[Token(Token = "0x4000DA6")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private ContentSizeFitterWithMax ContentSizeFitterWithMax;

	[Token(Token = "0x4000DA7")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private Image AdIconBackgroundFrameImage;

	[Token(Token = "0x4000DA8")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private Color[] AdIconBackgroundFrameColors;

	[Token(Token = "0x4000DA9")]
	[FieldOffset(Offset = "0x60")]
	[CompilerGenerated]
	private EventHandler m_cla;

	[Token(Token = "0x4000DAA")]
	[FieldOffset(Offset = "0x68")]
	private float clb;

	[Token(Token = "0x4000DAB")]
	[FieldOffset(Offset = "0x6C")]
	private bool clc;

	[Token(Token = "0x4000DAC")]
	[FieldOffset(Offset = "0x6D")]
	private bool cld;

	[Token(Token = "0x4000DAD")]
	[FieldOffset(Offset = "0x70")]
	private float cle;

	[Token(Token = "0x4000DAE")]
	[FieldOffset(Offset = "0x74")]
	private float clf;

	[Token(Token = "0x4000DAF")]
	[FieldOffset(Offset = "0x78")]
	private float clg;

	[Token(Token = "0x4000DB0")]
	[FieldOffset(Offset = "0x7C")]
	private bool clh;

	[Token(Token = "0x4000DB1")]
	[FieldOffset(Offset = "0x80")]
	private float cli;

	[Token(Token = "0x4000DB2")]
	[FieldOffset(Offset = "0x84")]
	private float clj;

	[Token(Token = "0x4000DB3")]
	[FieldOffset(Offset = "0x88")]
	private bool clk;

	[Token(Token = "0x4000DB4")]
	[FieldOffset(Offset = "0x8C")]
	private float cll;

	[Token(Token = "0x4000DB5")]
	[FieldOffset(Offset = "0x90")]
	private bool clm;

	[Token(Token = "0x4000DB6")]
	[FieldOffset(Offset = "0x91")]
	private bool cln;

	[Token(Token = "0x4000DB7")]
	[FieldOffset(Offset = "0x92")]
	private bool clo;

	[Token(Token = "0x4000DB8")]
	[FieldOffset(Offset = "0x94")]
	private int clp;

	[Token(Token = "0x4000DB9")]
	[FieldOffset(Offset = "0x98")]
	private int clq;

	[Token(Token = "0x14000014")]
	internal event EventHandler cla
	{
		[Token(Token = "0x600101E")]
		[Address(RVA = "0x22058FC", Offset = "0x22018FC", VA = "0x22058FC")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x600101F")]
		[Address(RVA = "0x22059A0", Offset = "0x22019A0", VA = "0x22059A0")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x6001020")]
	[Address(RVA = "0x2205A44", Offset = "0x2201A44", VA = "0x2205A44", Slot = "4")]
	internal virtual void hz()
	{
	}

	[Token(Token = "0x6001021")]
	[Address(RVA = "0x2205E1C", Offset = "0x2201E1C", VA = "0x2205E1C")]
	private void ia(object a, float b)
	{
	}

	[Token(Token = "0x6001022")]
	[Address(RVA = "0x220632C", Offset = "0x220232C", VA = "0x220632C")]
	private void ib(object a, EventArgs b)
	{
	}

	[Token(Token = "0x6001023")]
	[Address(RVA = "0x220633C", Offset = "0x220233C", VA = "0x220633C")]
	public void OnPointerDown()
	{
	}

	[Token(Token = "0x6001024")]
	[Address(RVA = "0x2206590", Offset = "0x2202590", VA = "0x2206590")]
	public void OnPointerExit()
	{
	}

	[Token(Token = "0x6001025")]
	[Address(RVA = "0x22067E0", Offset = "0x22027E0", VA = "0x22067E0")]
	public void OnPointerClick()
	{
	}

	[Token(Token = "0x6001026")]
	[Address(RVA = "0x2206A94", Offset = "0x2202A94", VA = "0x2206A94")]
	protected void ic()
	{
	}

	[Token(Token = "0x6001027")]
	protected abstract void ie();

	[Token(Token = "0x6001028")]
	protected abstract void @if();

	[Token(Token = "0x6001029")]
	protected abstract DropType ig();

	[Token(Token = "0x600102A")]
	[Address(RVA = "0x2206B6C", Offset = "0x2202B6C", VA = "0x2206B6C")]
	private void ih(bool a)
	{
	}

	[Token(Token = "0x600102B")]
	[Address(RVA = "0x2206BF8", Offset = "0x2202BF8", VA = "0x2206BF8")]
	protected AbstractDrop()
	{
	}
}
