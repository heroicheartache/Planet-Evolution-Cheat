using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200001C")]
public class MB_SkinnedMeshSceneController : MonoBehaviour
{
	[Token(Token = "0x4000069")]
	[FieldOffset(Offset = "0x20")]
	public GameObject swordPrefab;

	[Token(Token = "0x400006A")]
	[FieldOffset(Offset = "0x28")]
	public GameObject hatPrefab;

	[Token(Token = "0x400006B")]
	[FieldOffset(Offset = "0x30")]
	public GameObject glassesPrefab;

	[Token(Token = "0x400006C")]
	[FieldOffset(Offset = "0x38")]
	public GameObject workerPrefab;

	[Token(Token = "0x400006D")]
	[FieldOffset(Offset = "0x40")]
	public GameObject targetCharacter;

	[Token(Token = "0x400006E")]
	[FieldOffset(Offset = "0x48")]
	public MB3_MeshBaker skinnedMeshBaker;

	[Token(Token = "0x400006F")]
	[FieldOffset(Offset = "0x50")]
	private GameObject swordInstance;

	[Token(Token = "0x4000070")]
	[FieldOffset(Offset = "0x58")]
	private GameObject glassesInstance;

	[Token(Token = "0x4000071")]
	[FieldOffset(Offset = "0x60")]
	private GameObject hatInstance;

	[Token(Token = "0x600004C")]
	[Address(RVA = "0x21AF09C", Offset = "0x21AB09C", VA = "0x21AF09C")]
	private void Start()
	{
	}

	[Token(Token = "0x600004D")]
	[Address(RVA = "0x21AF27C", Offset = "0x21AB27C", VA = "0x21AF27C")]
	private void OnGUI()
	{
	}

	[Token(Token = "0x600004E")]
	[Address(RVA = "0x21AFEA8", Offset = "0x21ABEA8", VA = "0x21AFEA8")]
	public Transform SearchHierarchyForBone(Transform current, string name)
	{
		return null;
	}

	[Token(Token = "0x600004F")]
	[Address(RVA = "0x21AFFBC", Offset = "0x21ABFBC", VA = "0x21AFFBC")]
	public MB_SkinnedMeshSceneController()
	{
	}
}
