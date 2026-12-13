using Il2CppDummyDll;
using UnityEngine;

namespace LayerLab.FantasyRPG;

[Token(Token = "0x2000222")]
public class PanelFantasyRPG : MonoBehaviour
{
	[Token(Token = "0x4000BFC")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject[] otherPanels;

	[Token(Token = "0x6000F07")]
	[Address(RVA = "0x21F0058", Offset = "0x21EC058", VA = "0x21F0058")]
	public void OnEnable()
	{
	}

	[Token(Token = "0x6000F08")]
	[Address(RVA = "0x21F00C4", Offset = "0x21EC0C4", VA = "0x21F00C4")]
	public void OnDisable()
	{
	}

	[Token(Token = "0x6000F09")]
	[Address(RVA = "0x21F0130", Offset = "0x21EC130", VA = "0x21F0130")]
	public PanelFantasyRPG()
	{
	}
}
