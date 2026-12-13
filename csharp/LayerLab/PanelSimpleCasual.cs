using Il2CppDummyDll;
using UnityEngine;

namespace LayerLab;

[Token(Token = "0x2000220")]
public class PanelSimpleCasual : MonoBehaviour
{
	[Token(Token = "0x4000BF4")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject[] otherPanels;

	[Token(Token = "0x6000EFD")]
	[Address(RVA = "0x21EF660", Offset = "0x21EB660", VA = "0x21EF660")]
	public void OnEnable()
	{
	}

	[Token(Token = "0x6000EFE")]
	[Address(RVA = "0x21EF6CC", Offset = "0x21EB6CC", VA = "0x21EF6CC")]
	public void OnDisable()
	{
	}

	[Token(Token = "0x6000EFF")]
	[Address(RVA = "0x21EF738", Offset = "0x21EB738", VA = "0x21EF738")]
	public PanelSimpleCasual()
	{
	}
}
