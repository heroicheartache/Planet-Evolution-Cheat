using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000029")]
public class GeneralAdvancedTechniques : MonoBehaviour
{
	[Token(Token = "0x40000B2")]
	[FieldOffset(Offset = "0x20")]
	public GameObject avatarRecursive;

	[Token(Token = "0x40000B3")]
	[FieldOffset(Offset = "0x28")]
	public GameObject avatar2dRecursive;

	[Token(Token = "0x40000B4")]
	[FieldOffset(Offset = "0x30")]
	public RectTransform wingPersonPanel;

	[Token(Token = "0x40000B5")]
	[FieldOffset(Offset = "0x38")]
	public RectTransform textField;

	[Token(Token = "0x40000B6")]
	[FieldOffset(Offset = "0x40")]
	public GameObject avatarMove;

	[Token(Token = "0x40000B7")]
	[FieldOffset(Offset = "0x48")]
	public Transform[] movePts;

	[Token(Token = "0x40000B8")]
	[FieldOffset(Offset = "0x50")]
	public GameObject[] avatarSpeed;

	[Token(Token = "0x40000B9")]
	[FieldOffset(Offset = "0x58")]
	public GameObject[] avatarSpeed2;

	[Token(Token = "0x40000BA")]
	[FieldOffset(Offset = "0x60")]
	private Vector3[] circleSm;

	[Token(Token = "0x40000BB")]
	[FieldOffset(Offset = "0x68")]
	private Vector3[] circleLrg;

	[Token(Token = "0x6000081")]
	[Address(RVA = "0x21B44D0", Offset = "0x21B04D0", VA = "0x21B44D0")]
	private void Start()
	{
	}

	[Token(Token = "0x6000082")]
	[Address(RVA = "0x21B4874", Offset = "0x21B0874", VA = "0x21B4874")]
	public GeneralAdvancedTechniques()
	{
	}
}
