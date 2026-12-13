using Il2CppDummyDll;
using UnityEngine;

namespace DentedPixel.LTExamples;

[Token(Token = "0x2000138")]
public class PathBezier : MonoBehaviour
{
	[Token(Token = "0x4000774")]
	[FieldOffset(Offset = "0x20")]
	public Transform[] trans;

	[Token(Token = "0x4000775")]
	[FieldOffset(Offset = "0x28")]
	private LTBezierPath cr;

	[Token(Token = "0x4000776")]
	[FieldOffset(Offset = "0x30")]
	private GameObject avatar1;

	[Token(Token = "0x4000777")]
	[FieldOffset(Offset = "0x38")]
	private float iter;

	[Token(Token = "0x60008E0")]
	[Address(RVA = "0x2486E1C", Offset = "0x2482E1C", VA = "0x2486E1C")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60008E1")]
	[Address(RVA = "0x2487068", Offset = "0x2483068", VA = "0x2487068")]
	private void Start()
	{
	}

	[Token(Token = "0x60008E2")]
	[Address(RVA = "0x24871EC", Offset = "0x24831EC", VA = "0x24871EC")]
	private void Update()
	{
	}

	[Token(Token = "0x60008E3")]
	[Address(RVA = "0x248723C", Offset = "0x248323C", VA = "0x248723C")]
	private void OnDrawGizmos()
	{
	}

	[Token(Token = "0x60008E4")]
	[Address(RVA = "0x2487298", Offset = "0x2483298", VA = "0x2487298")]
	public PathBezier()
	{
	}
}
