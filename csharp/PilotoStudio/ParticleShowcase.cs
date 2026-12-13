using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace PilotoStudio;

[Token(Token = "0x200012E")]
public class ParticleShowcase : MonoBehaviour
{
	[Token(Token = "0x4000748")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private List<GameObject> particles;

	[Token(Token = "0x4000749")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private int currentlyActive;

	[Token(Token = "0x400074A")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Text displayName;

	[Token(Token = "0x60008A4")]
	[Address(RVA = "0x2483780", Offset = "0x247F780", VA = "0x2483780")]
	private void Start()
	{
	}

	[Token(Token = "0x60008A5")]
	[Address(RVA = "0x2483AE4", Offset = "0x247FAE4", VA = "0x2483AE4")]
	private void UpdateDisplayName()
	{
	}

	[Token(Token = "0x60008A6")]
	[Address(RVA = "0x2483B6C", Offset = "0x247FB6C", VA = "0x2483B6C")]
	public void ActivateNext()
	{
	}

	[Token(Token = "0x60008A7")]
	[Address(RVA = "0x2483C58", Offset = "0x247FC58", VA = "0x2483C58")]
	public void ActivatePrevious()
	{
	}

	[Token(Token = "0x60008A8")]
	[Address(RVA = "0x2483D44", Offset = "0x247FD44", VA = "0x2483D44")]
	private void Update()
	{
	}

	[Token(Token = "0x60008A9")]
	[Address(RVA = "0x2483E1C", Offset = "0x247FE1C", VA = "0x2483E1C")]
	public ParticleShowcase()
	{
	}
}
