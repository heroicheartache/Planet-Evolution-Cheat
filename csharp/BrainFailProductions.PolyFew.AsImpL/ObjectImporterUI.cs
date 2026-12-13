using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace BrainFailProductions.PolyFew.AsImpL;

[Token(Token = "0x2000125")]
[RequireComponent(typeof(ObjectImporter))]
public class ObjectImporterUI : MonoBehaviour
{
	[Token(Token = "0x4000728")]
	[FieldOffset(Offset = "0x20")]
	public Text progressText;

	[Token(Token = "0x4000729")]
	[FieldOffset(Offset = "0x28")]
	public Slider progressSlider;

	[Token(Token = "0x400072A")]
	[FieldOffset(Offset = "0x30")]
	public Image progressImage;

	[Token(Token = "0x400072B")]
	[FieldOffset(Offset = "0x38")]
	private ObjectImporter objImporter;

	[Token(Token = "0x600086A")]
	[Address(RVA = "0x247FF20", Offset = "0x247BF20", VA = "0x247FF20")]
	private void Awake()
	{
	}

	[Token(Token = "0x600086B")]
	[Address(RVA = "0x2480080", Offset = "0x247C080", VA = "0x2480080")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x600086C")]
	[Address(RVA = "0x2480158", Offset = "0x247C158", VA = "0x2480158")]
	private void OnDisable()
	{
	}

	[Token(Token = "0x600086D")]
	[Address(RVA = "0x2480230", Offset = "0x247C230", VA = "0x2480230")]
	private void Update()
	{
	}

	[Token(Token = "0x600086E")]
	[Address(RVA = "0x24809EC", Offset = "0x247C9EC", VA = "0x24809EC")]
	private void OnImportStart()
	{
	}

	[Token(Token = "0x600086F")]
	[Address(RVA = "0x248085C", Offset = "0x247C85C", VA = "0x248085C")]
	private void OnImportComplete()
	{
	}

	[Token(Token = "0x6000870")]
	[Address(RVA = "0x2480B78", Offset = "0x247CB78", VA = "0x2480B78")]
	public ObjectImporterUI()
	{
	}
}
