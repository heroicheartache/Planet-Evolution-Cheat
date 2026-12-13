using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x2000238")]
public class FerrisWheel : MonoBehaviour
{
	[Token(Token = "0x4000CEB")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform wheel;

	[Token(Token = "0x4000CEC")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private float rotationSpeed;

	[Token(Token = "0x4000CED")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Transform[] gondolas;

	[Token(Token = "0x4000CEE")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float maxSwingAngle;

	[Token(Token = "0x4000CEF")]
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	private float swingSpeed;

	[Token(Token = "0x4000CF0")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private float rotationSmoothness;

	[Token(Token = "0x4000CF1")]
	[FieldOffset(Offset = "0x48")]
	private float[] cis;

	[Token(Token = "0x4000CF2")]
	[FieldOffset(Offset = "0x50")]
	private float[] cit;

	[Token(Token = "0x6000FDE")]
	[Address(RVA = "0x22002F4", Offset = "0x21FC2F4", VA = "0x22002F4")]
	private void Start()
	{
	}

	[Token(Token = "0x6000FDF")]
	[Address(RVA = "0x2200400", Offset = "0x21FC400", VA = "0x2200400")]
	private void Update()
	{
	}

	[Token(Token = "0x6000FE0")]
	[Address(RVA = "0x2200420", Offset = "0x21FC420", VA = "0x2200420")]
	private void gj()
	{
	}

	[Token(Token = "0x6000FE1")]
	[Address(RVA = "0x220046C", Offset = "0x21FC46C", VA = "0x220046C")]
	private void gk()
	{
	}

	[Token(Token = "0x6000FE2")]
	[Address(RVA = "0x2200654", Offset = "0x21FC654", VA = "0x2200654")]
	private float gl(float a)
	{
		return default;
	}

	[Token(Token = "0x6000FE3")]
	[Address(RVA = "0x2200678", Offset = "0x21FC678", VA = "0x2200678")]
	public FerrisWheel()
	{
	}
}
