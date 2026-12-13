using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200006B")]
[RequireComponent(typeof(Camera))]
public class RenderParticlesEffect : MonoBehaviour
{
	[Token(Token = "0x400029B")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Camera particlesCamera;

	[Token(Token = "0x400029C")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Vector2Int imageResolution;

	[Token(Token = "0x400029D")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private RawImage targetImage;

	[Token(Token = "0x400029E")]
	[FieldOffset(Offset = "0x38")]
	private RenderTexture renderTexture;

	[Token(Token = "0x6000481")]
	[Address(RVA = "0x242D484", Offset = "0x2429484", VA = "0x242D484")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000482")]
	[Address(RVA = "0x242D580", Offset = "0x2429580", VA = "0x242D580")]
	public RenderParticlesEffect()
	{
	}
}
