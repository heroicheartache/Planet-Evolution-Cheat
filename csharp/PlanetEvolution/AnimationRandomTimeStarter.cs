using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x2000316")]
[RequireComponent(typeof(Animator))]
public class AnimationRandomTimeStarter : MonoBehaviour
{
	[Token(Token = "0x4001347")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Animator mAnimator;

	[Token(Token = "0x6001A89")]
	[Address(RVA = "0x22F50C4", Offset = "0x22F10C4", VA = "0x22F50C4")]
	private void Start()
	{
	}

	[Token(Token = "0x6001A8A")]
	[Address(RVA = "0x22F50FC", Offset = "0x22F10FC", VA = "0x22F50FC")]
	public AnimationRandomTimeStarter()
	{
	}
}
