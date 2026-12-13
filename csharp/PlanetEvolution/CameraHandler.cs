using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x200024E")]
public class CameraHandler : MonoBehaviour
{
	[Token(Token = "0x4000DC5")]
	[FieldOffset(Offset = "0x0")]
	internal static readonly Vector3 cls;

	[Token(Token = "0x4000DC6")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	internal Transform mCameraTransform;

	[Token(Token = "0x4000DC7")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Transform mPlanetAdjustTransform;

	[Token(Token = "0x4000DC8")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Transform mCameraShakeTransform;

	[Token(Token = "0x6001041")]
	[Address(RVA = "0x2207930", Offset = "0x2203930", VA = "0x2207930")]
	internal void ii()
	{
	}

	[Token(Token = "0x6001042")]
	[Address(RVA = "0x22079AC", Offset = "0x22039AC", VA = "0x22079AC")]
	public CameraHandler()
	{
	}
}
