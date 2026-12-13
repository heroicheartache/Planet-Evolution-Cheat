using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200000E")]
public class Hovl_DemoLasers : MonoBehaviour
{
	[Token(Token = "0x4000021")]
	[FieldOffset(Offset = "0x20")]
	public GameObject FirePoint;

	[Token(Token = "0x4000022")]
	[FieldOffset(Offset = "0x28")]
	public Camera Cam;

	[Token(Token = "0x4000023")]
	[FieldOffset(Offset = "0x30")]
	public float MaxLength;

	[Token(Token = "0x4000024")]
	[FieldOffset(Offset = "0x38")]
	public GameObject[] Prefabs;

	[Token(Token = "0x4000025")]
	[FieldOffset(Offset = "0x40")]
	private Ray RayMouse;

	[Token(Token = "0x4000026")]
	[FieldOffset(Offset = "0x58")]
	private Vector3 direction;

	[Token(Token = "0x4000027")]
	[FieldOffset(Offset = "0x64")]
	private Quaternion rotation;

	[Token(Token = "0x4000028")]
	[FieldOffset(Offset = "0x74")]
	private float windowDpi;

	[Token(Token = "0x4000029")]
	[FieldOffset(Offset = "0x78")]
	public int Prefab;

	[Token(Token = "0x400002A")]
	[FieldOffset(Offset = "0x80")]
	private GameObject Instance;

	[Token(Token = "0x400002B")]
	[FieldOffset(Offset = "0x88")]
	private Hovl_Laser LaserScript;

	[Token(Token = "0x400002C")]
	[FieldOffset(Offset = "0x90")]
	private Hovl_Laser2 LaserScript2;

	[Token(Token = "0x400002D")]
	[FieldOffset(Offset = "0x98")]
	private float buttonSaver;

	[Token(Token = "0x6000019")]
	[Address(RVA = "0x21AAA28", Offset = "0x21A6A28", VA = "0x21AAA28")]
	private void Start()
	{
	}

	[Token(Token = "0x600001A")]
	[Address(RVA = "0x21AAB10", Offset = "0x21A6B10", VA = "0x21AAB10")]
	private void Update()
	{
	}

	[Token(Token = "0x600001B")]
	[Address(RVA = "0x21AB35C", Offset = "0x21A735C", VA = "0x21AB35C")]
	private void OnGUI()
	{
	}

	[Token(Token = "0x600001C")]
	[Address(RVA = "0x21AAAC4", Offset = "0x21A6AC4", VA = "0x21AAAC4")]
	private void Counter(int count)
	{
	}

	[Token(Token = "0x600001D")]
	[Address(RVA = "0x21AB21C", Offset = "0x21A721C", VA = "0x21AB21C")]
	private void RotateToMouseDirection(GameObject obj, Vector3 destination)
	{
	}

	[Token(Token = "0x600001E")]
	[Address(RVA = "0x21AB458", Offset = "0x21A7458", VA = "0x21AB458")]
	public Hovl_DemoLasers()
	{
	}
}
