using System.Collections.Generic;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LayerLab;

[Token(Token = "0x200021F")]
public class PanelControlSimpleCasual : MonoBehaviour
{
	[Token(Token = "0x4000BEA")]
	[FieldOffset(Offset = "0x20")]
	private int page;

	[Token(Token = "0x4000BEB")]
	[FieldOffset(Offset = "0x24")]
	private bool isReady;

	[Token(Token = "0x4000BEC")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private List<GameObject> panelLight;

	[Token(Token = "0x4000BED")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private List<GameObject> panelDark;

	[Token(Token = "0x4000BEE")]
	[FieldOffset(Offset = "0x38")]
	private TextMeshProUGUI textTitle;

	[Token(Token = "0x4000BEF")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Transform panelTransformLight;

	[Token(Token = "0x4000BF0")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Transform panelTransformDark;

	[Token(Token = "0x4000BF1")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private Button buttonPrev;

	[Token(Token = "0x4000BF2")]
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	private Button buttonNext;

	[Token(Token = "0x4000BF3")]
	[FieldOffset(Offset = "0x60")]
	private bool isDarakMode;

	[Token(Token = "0x6000EF4")]
	[Address(RVA = "0x21EE934", Offset = "0x21EA934", VA = "0x21EE934")]
	private void Start()
	{
	}

	[Token(Token = "0x6000EF5")]
	[Address(RVA = "0x21EF228", Offset = "0x21EB228", VA = "0x21EF228")]
	private void Update()
	{
	}

	[Token(Token = "0x6000EF6")]
	[Address(RVA = "0x21EF288", Offset = "0x21EB288", VA = "0x21EF288")]
	public void Click_Prev()
	{
	}

	[Token(Token = "0x6000EF7")]
	[Address(RVA = "0x21EF3E4", Offset = "0x21EB3E4", VA = "0x21EF3E4")]
	public void Click_Next()
	{
	}

	[Token(Token = "0x6000EF8")]
	[Address(RVA = "0x21EF4F8", Offset = "0x21EB4F8", VA = "0x21EF4F8")]
	private void SetArrowActive()
	{
	}

	[Token(Token = "0x6000EF9")]
	[Address(RVA = "0x21EF08C", Offset = "0x21EB08C", VA = "0x21EF08C")]
	private void CheckControl()
	{
	}

	[Token(Token = "0x6000EFA")]
	[Address(RVA = "0x21EF598", Offset = "0x21EB598", VA = "0x21EF598")]
	public void Click_Mode()
	{
	}

	[Token(Token = "0x6000EFB")]
	[Address(RVA = "0x21EF190", Offset = "0x21EB190", VA = "0x21EF190")]
	private void SetMode()
	{
	}

	[Token(Token = "0x6000EFC")]
	[Address(RVA = "0x21EF5C4", Offset = "0x21EB5C4", VA = "0x21EF5C4")]
	public PanelControlSimpleCasual()
	{
	}
}
