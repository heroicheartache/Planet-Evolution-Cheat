using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x2000241")]
public class ShipSwingRide : MonoBehaviour
{
	[Token(Token = "0x4000D5C")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private Transform swingTransform;

	[Token(Token = "0x4000D5D")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Vector3 localSwingAxis;

	[Token(Token = "0x4000D5E")]
	[FieldOffset(Offset = "0x34")]
	[SerializeField]
	private float maxAngle;

	[Token(Token = "0x4000D5F")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float period;

	[Token(Token = "0x4000D60")]
	[FieldOffset(Offset = "0x3C")]
	private Quaternion cju;

	[Token(Token = "0x4000D61")]
	[FieldOffset(Offset = "0x4C")]
	private float cjv;

	[Token(Token = "0x6001006")]
	[Address(RVA = "0x2202440", Offset = "0x21FE440", VA = "0x2202440")]
	private void Start()
	{
	}

	[Token(Token = "0x6001007")]
	[Address(RVA = "0x2202550", Offset = "0x21FE550", VA = "0x2202550")]
	private void Update()
	{
	}

	[Token(Token = "0x6001008")]
	[Address(RVA = "0x2202740", Offset = "0x21FE740", VA = "0x2202740")]
	public ShipSwingRide()
	{
	}
}
