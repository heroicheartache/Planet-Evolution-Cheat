using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace RainbowMagic;

[Token(Token = "0x2000151")]
public class RainbowButtonScript : MonoBehaviour
{
	[Token(Token = "0x400081A")]
	[FieldOffset(Offset = "0x20")]
	public GameObject Button;

	[Token(Token = "0x400081B")]
	[FieldOffset(Offset = "0x28")]
	private Text MyButtonText;

	[Token(Token = "0x400081C")]
	[FieldOffset(Offset = "0x30")]
	private string projectileParticleName;

	[Token(Token = "0x400081D")]
	[FieldOffset(Offset = "0x38")]
	private RainbowFireProjectile effectScript;

	[Token(Token = "0x400081E")]
	[FieldOffset(Offset = "0x40")]
	private RainbowProjectileScript projectileScript;

	[Token(Token = "0x400081F")]
	[FieldOffset(Offset = "0x48")]
	public float buttonsX;

	[Token(Token = "0x4000820")]
	[FieldOffset(Offset = "0x4C")]
	public float buttonsY;

	[Token(Token = "0x4000821")]
	[FieldOffset(Offset = "0x50")]
	public float buttonsSizeX;

	[Token(Token = "0x4000822")]
	[FieldOffset(Offset = "0x54")]
	public float buttonsSizeY;

	[Token(Token = "0x4000823")]
	[FieldOffset(Offset = "0x58")]
	public float buttonsDistance;

	[Token(Token = "0x6000972")]
	[Address(RVA = "0x24914FC", Offset = "0x248D4FC", VA = "0x24914FC")]
	private void Start()
	{
	}

	[Token(Token = "0x6000973")]
	[Address(RVA = "0x249169C", Offset = "0x248D69C", VA = "0x249169C")]
	private void Update()
	{
	}

	[Token(Token = "0x6000974")]
	[Address(RVA = "0x24915FC", Offset = "0x248D5FC", VA = "0x24915FC")]
	public void getProjectileNames()
	{
	}

	[Token(Token = "0x6000975")]
	[Address(RVA = "0x24916CC", Offset = "0x248D6CC", VA = "0x24916CC")]
	public bool overButton()
	{
		return default;
	}

	[Token(Token = "0x6000976")]
	[Address(RVA = "0x24918D0", Offset = "0x248D8D0", VA = "0x24918D0")]
	public RainbowButtonScript()
	{
	}
}
