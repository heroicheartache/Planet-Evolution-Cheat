using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x2000318")]
public class DecorationObjectAdditionalRenderers : MonoBehaviour
{
	[Token(Token = "0x400135B")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private DecorationObject mDecorationObject;

	[Token(Token = "0x400135C")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Renderer[] mAdditionalRenderers;

	[Token(Token = "0x17000214")]
	public Renderer[] drw
	{
		[Token(Token = "0x6001AA1")]
		[Address(RVA = "0x22F5A98", Offset = "0x22F1A98", VA = "0x22F5A98")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6001AA2")]
	[Address(RVA = "0x22F5AA4", Offset = "0x22F1AA4", VA = "0x22F5AA4")]
	private void OnValidate()
	{
	}

	[Token(Token = "0x6001AA3")]
	[Address(RVA = "0x22F5D60", Offset = "0x22F1D60", VA = "0x22F5D60")]
	public DecorationObjectAdditionalRenderers()
	{
	}
}
