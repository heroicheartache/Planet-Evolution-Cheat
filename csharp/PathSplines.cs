using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000041")]
public class PathSplines : MonoBehaviour
{
	[Token(Token = "0x4000121")]
	[FieldOffset(Offset = "0x20")]
	public Transform[] trans;

	[Token(Token = "0x4000122")]
	[FieldOffset(Offset = "0x28")]
	private LTSpline cr;

	[Token(Token = "0x4000123")]
	[FieldOffset(Offset = "0x30")]
	private GameObject avatar1;

	[Token(Token = "0x4000124")]
	[FieldOffset(Offset = "0x38")]
	private float iter;

	[Token(Token = "0x60000DA")]
	[Address(RVA = "0x21BD300", Offset = "0x21B9300", VA = "0x21BD300")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x60000DB")]
	[Address(RVA = "0x21BD4A4", Offset = "0x21B94A4", VA = "0x21BD4A4")]
	private void Start()
	{
	}

	[Token(Token = "0x60000DC")]
	[Address(RVA = "0x21BD610", Offset = "0x21B9610", VA = "0x21BD610")]
	private void Update()
	{
	}

	[Token(Token = "0x60000DD")]
	[Address(RVA = "0x21BD660", Offset = "0x21B9660", VA = "0x21BD660")]
	private void OnDrawGizmos()
	{
	}

	[Token(Token = "0x60000DE")]
	[Address(RVA = "0x21BD6BC", Offset = "0x21B96BC", VA = "0x21BD6BC")]
	public PathSplines()
	{
	}
}
