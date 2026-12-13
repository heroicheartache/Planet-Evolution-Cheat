using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace DanielLochner.Assets.SimpleScrollSnap;

[Token(Token = "0x200014D")]
public class DynamicContent : MonoBehaviour
{
	[Token(Token = "0x400080E")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private GameObject panelPrefab;

	[Token(Token = "0x400080F")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Toggle togglePrefab;

	[Token(Token = "0x4000810")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private ToggleGroup toggleGroup;

	[Token(Token = "0x4000811")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private InputField addInputField;

	[Token(Token = "0x4000812")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private InputField removeInputField;

	[Token(Token = "0x4000813")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private SimpleScrollSnap scrollSnap;

	[Token(Token = "0x4000814")]
	[FieldOffset(Offset = "0x50")]
	private float toggleWidth;

	[Token(Token = "0x600095C")]
	[Address(RVA = "0x24907E8", Offset = "0x248C7E8", VA = "0x24907E8")]
	private void Awake()
	{
	}

	[Token(Token = "0x600095D")]
	[Address(RVA = "0x2490880", Offset = "0x248C880", VA = "0x2490880")]
	public void Add(int index)
	{
	}

	[Token(Token = "0x600095E")]
	[Address(RVA = "0x2490AF8", Offset = "0x248CAF8", VA = "0x2490AF8")]
	public void AddAtIndex()
	{
	}

	[Token(Token = "0x600095F")]
	[Address(RVA = "0x2490B74", Offset = "0x248CB74", VA = "0x2490B74")]
	public void AddToFront()
	{
	}

	[Token(Token = "0x6000960")]
	[Address(RVA = "0x2490B80", Offset = "0x248CB80", VA = "0x2490B80")]
	public void AddToBack()
	{
	}

	[Token(Token = "0x6000961")]
	[Address(RVA = "0x2490BB4", Offset = "0x248CBB4", VA = "0x2490BB4")]
	public void Remove(int index)
	{
	}

	[Token(Token = "0x6000962")]
	[Address(RVA = "0x2490D00", Offset = "0x248CD00", VA = "0x2490D00")]
	public void RemoveAtIndex()
	{
	}

	[Token(Token = "0x6000963")]
	[Address(RVA = "0x2490D7C", Offset = "0x248CD7C", VA = "0x2490D7C")]
	public void RemoveFromFront()
	{
	}

	[Token(Token = "0x6000964")]
	[Address(RVA = "0x2490D88", Offset = "0x248CD88", VA = "0x2490D88")]
	public void RemoveFromBack()
	{
	}

	[Token(Token = "0x6000965")]
	[Address(RVA = "0x2490DDC", Offset = "0x248CDDC", VA = "0x2490DDC")]
	public DynamicContent()
	{
	}
}
