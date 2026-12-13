using Il2CppDummyDll;
using UnityEngine;

namespace ithappy;

[Token(Token = "0x2000148")]
public class Rnd_Animation : MonoBehaviour
{
	[Token(Token = "0x40007FF")]
	[FieldOffset(Offset = "0x20")]
	private Animator anim;

	[Token(Token = "0x4000800")]
	[FieldOffset(Offset = "0x28")]
	private float offsetAnim;

	[Token(Token = "0x4000801")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private string titleAnim;

	[Token(Token = "0x6000952")]
	[Address(RVA = "0x249034C", Offset = "0x248C34C", VA = "0x249034C")]
	private void Start()
	{
	}

	[Token(Token = "0x6000953")]
	[Address(RVA = "0x24903D0", Offset = "0x248C3D0", VA = "0x24903D0")]
	private void Update()
	{
	}

	[Token(Token = "0x6000954")]
	[Address(RVA = "0x24903D8", Offset = "0x248C3D8", VA = "0x24903D8")]
	public Rnd_Animation()
	{
	}
}
