using System.Runtime.CompilerServices;
using Com.TheFallenGames.OSA.Core;
using Com.TheFallenGames.OSA.CustomParams;
using Com.TheFallenGames.OSA.DataHelpers;
using Il2CppDummyDll;

namespace PlanetEvolution;

[Token(Token = "0x20002FC")]
public class UpgradesListAdapter : OSA<BaseParamsWithPrefab, dk>
{
	[Token(Token = "0x400128C")]
	[FieldOffset(Offset = "0x130")]
	private bool dhm;

	[Token(Token = "0x17000203")]
	public SimpleDataHelper<dj> dhl
	{
		[Token(Token = "0x600199D")]
		[Address(RVA = "0x22C807C", Offset = "0x22C407C", VA = "0x22C807C")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x600199E")]
		[Address(RVA = "0x22C8088", Offset = "0x22C4088", VA = "0x22C8088")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x600199F")]
	[Address(RVA = "0x22C8094", Offset = "0x22C4094", VA = "0x22C8094", Slot = "77")]
	protected override void Start()
	{
	}

	[Token(Token = "0x60019A0")]
	[Address(RVA = "0x22C8150", Offset = "0x22C4150", VA = "0x22C8150", Slot = "111")]
	protected override dk CreateViewsHolder(int itemIndex)
	{
		return null;
	}

	[Token(Token = "0x60019A1")]
	[Address(RVA = "0x22C8360", Offset = "0x22C4360", VA = "0x22C8360", Slot = "110")]
	protected override void CollectItemsSizes(ItemCountChangeMode changeMode, int count, int indexIfInsertingOrRemoving, ItemsDescriptor itemsDesc)
	{
	}

	[Token(Token = "0x60019A2")]
	[Address(RVA = "0x22C841C", Offset = "0x22C441C", VA = "0x22C841C", Slot = "112")]
	protected override void UpdateViewsHolder(dk newOrRecycled)
	{
	}

	[Token(Token = "0x60019A3")]
	[Address(RVA = "0x22C8CF8", Offset = "0x22C4CF8", VA = "0x22C8CF8", Slot = "116")]
	protected override void OnBeforeRecycleOrDisableViewsHolder(dk inRecycleBinOrVisible, int newItemIndex)
	{
	}

	[Token(Token = "0x60019A4")]
	[Address(RVA = "0x22C8D60", Offset = "0x22C4D60", VA = "0x22C8D60")]
	internal void bsj()
	{
	}

	[Token(Token = "0x60019A5")]
	[Address(RVA = "0x22C8DD4", Offset = "0x22C4DD4", VA = "0x22C8DD4")]
	private void bsk()
	{
	}

	[Token(Token = "0x60019A6")]
	[Address(RVA = "0x22C9EE0", Offset = "0x22C5EE0", VA = "0x22C9EE0")]
	private void bsl(dj[] a)
	{
	}

	[Token(Token = "0x60019A7")]
	[Address(RVA = "0x22C9F44", Offset = "0x22C5F44", VA = "0x22C9F44")]
	internal void bsm(int a, bool b = false, int c = -99)
	{
	}

	[Token(Token = "0x60019A8")]
	[Address(RVA = "0x22CA874", Offset = "0x22C6874", VA = "0x22CA874")]
	public UpgradesListAdapter()
	{
	}
}
