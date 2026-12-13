using System.Collections.Generic;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LayerLab.FantasyRPG;

[Token(Token = "0x2000221")]
public class PanelControlFantasyRPG : MonoBehaviour
{
	[Token(Token = "0x4000BF5")]
	[FieldOffset(Offset = "0x20")]
	private int page;

	[Token(Token = "0x4000BF6")]
	[FieldOffset(Offset = "0x24")]
	private bool isReady;

	[Token(Token = "0x4000BF7")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private List<GameObject> panels;

	[Token(Token = "0x4000BF8")]
	[FieldOffset(Offset = "0x30")]
	private TextMeshProUGUI textTitle;

	[Token(Token = "0x4000BF9")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private Transform panelTransform;

	[Token(Token = "0x4000BFA")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Button buttonPrev;

	[Token(Token = "0x4000BFB")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Button buttonNext;

	[Token(Token = "0x6000F00")]
	[Address(RVA = "0x21EF744", Offset = "0x21EB744", VA = "0x21EF744")]
	private void Start()
	{
	}

	[Token(Token = "0x6000F01")]
	[Address(RVA = "0x21EFCC0", Offset = "0x21EBCC0", VA = "0x21EFCC0")]
	private void Update()
	{
	}

	[Token(Token = "0x6000F02")]
	[Address(RVA = "0x21EFD68", Offset = "0x21EBD68", VA = "0x21EFD68")]
	public void Click_Prev()
	{
	}

	[Token(Token = "0x6000F03")]
	[Address(RVA = "0x21EFE68", Offset = "0x21EBE68", VA = "0x21EFE68")]
	public void Click_Next()
	{
	}

	[Token(Token = "0x6000F04")]
	[Address(RVA = "0x21EFF34", Offset = "0x21EBF34", VA = "0x21EFF34")]
	private void SetArrowActive()
	{
	}

	[Token(Token = "0x6000F05")]
	[Address(RVA = "0x21EFBD0", Offset = "0x21EBBD0", VA = "0x21EFBD0")]
	private void CheckControl()
	{
	}

	[Token(Token = "0x6000F06")]
	[Address(RVA = "0x21EFFD4", Offset = "0x21EBFD4", VA = "0x21EFFD4")]
	public PanelControlFantasyRPG()
	{
	}
}
