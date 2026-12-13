using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200002E")]
public class GeneralCameraShake : MonoBehaviour
{
	[Token(Token = "0x40000C1")]
	[FieldOffset(Offset = "0x20")]
	private GameObject avatarBig;

	[Token(Token = "0x40000C2")]
	[FieldOffset(Offset = "0x28")]
	private float jumpIter;

	[Token(Token = "0x40000C3")]
	[FieldOffset(Offset = "0x30")]
	private AudioClip boomAudioClip;

	[Token(Token = "0x6000093")]
	[Address(RVA = "0x21B6920", Offset = "0x21B2920", VA = "0x21B6920")]
	private void Start()
	{
	}

	[Token(Token = "0x6000094")]
	[Address(RVA = "0x21B6CD4", Offset = "0x21B2CD4", VA = "0x21B6CD4")]
	private void bigGuyJump()
	{
	}

	[Token(Token = "0x6000095")]
	[Address(RVA = "0x21B6E44", Offset = "0x21B2E44", VA = "0x21B6E44")]
	public GeneralCameraShake()
	{
	}
}
