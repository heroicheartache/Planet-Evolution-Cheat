using Il2CppDummyDll;
using Solo.MOST_IN_ONE;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x200030E")]
public class MyCustomHaptics : MonoBehaviour
{
	[Token(Token = "0x4001323")]
	[FieldOffset(Offset = "0x0")]
	internal static MyCustomHaptics dkd;

	[Token(Token = "0x4001324")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	internal MOST_HapticFeedback.CustomHapticPattern FailureHapticPattern;

	[Token(Token = "0x6001A60")]
	[Address(RVA = "0x22F32DC", Offset = "0x22EF2DC", VA = "0x22F32DC")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001A61")]
	[Address(RVA = "0x22F3418", Offset = "0x22EF418", VA = "0x22F3418")]
	public MyCustomHaptics()
	{
	}
}
