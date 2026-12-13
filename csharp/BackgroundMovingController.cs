using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000007")]
public class BackgroundMovingController : MonoBehaviour
{
	[Token(Token = "0x4000009")]
	[FieldOffset(Offset = "0x20")]
	public BackgroundLayer[] backgroundLayers;

	[Token(Token = "0x400000A")]
	[FieldOffset(Offset = "0x28")]
	public CameraMode cameraMode;

	[Token(Token = "0x400000B")]
	[FieldOffset(Offset = "0x2C")]
	public Vector2 scrollingSpeed;

	[Token(Token = "0x400000C")]
	[FieldOffset(Offset = "0x38")]
	public Transform usedCamera;

	[Token(Token = "0x400000D")]
	[FieldOffset(Offset = "0x40")]
	private Material[] materials;

	[Token(Token = "0x6000006")]
	[Address(RVA = "0x21A9D40", Offset = "0x21A5D40", VA = "0x21A9D40")]
	private void Start()
	{
	}

	[Token(Token = "0x6000007")]
	[Address(RVA = "0x21A9E6C", Offset = "0x21A5E6C", VA = "0x21A9E6C")]
	private void Update()
	{
	}

	[Token(Token = "0x6000008")]
	[Address(RVA = "0x21AA1D0", Offset = "0x21A61D0", VA = "0x21AA1D0")]
	public BackgroundMovingController()
	{
	}
}
