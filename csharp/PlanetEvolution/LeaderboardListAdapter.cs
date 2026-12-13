using System.Runtime.CompilerServices;
using Com.TheFallenGames.OSA.Core;
using Com.TheFallenGames.OSA.CustomParams;
using Com.TheFallenGames.OSA.DataHelpers;
using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x20002D4")]
public class LeaderboardListAdapter : OSA<BaseParamsWithPrefab, dd>
{
	[Token(Token = "0x400118B")]
	[FieldOffset(Offset = "0x130")]
	public Color[] LocalGlobalPlayerColors;

	[Token(Token = "0x400118C")]
	[FieldOffset(Offset = "0x138")]
	public Sprite[] BestRanksSprites;

	[Token(Token = "0x170001FF")]
	public SimpleDataHelper<RankItemModel> dez
	{
		[Token(Token = "0x6001866")]
		[Address(RVA = "0x22AC8E0", Offset = "0x22A88E0", VA = "0x22AC8E0")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x6001867")]
		[Address(RVA = "0x22AC8EC", Offset = "0x22A88EC", VA = "0x22AC8EC")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x6001868")]
	[Address(RVA = "0x22AC8F8", Offset = "0x22A88F8", VA = "0x22AC8F8", Slot = "77")]
	protected override void Start()
	{
	}

	[Token(Token = "0x6001869")]
	[Address(RVA = "0x22AC998", Offset = "0x22A8998", VA = "0x22AC998", Slot = "111")]
	protected override dd CreateViewsHolder(int itemIndex)
	{
		return null;
	}

	[Token(Token = "0x600186A")]
	[Address(RVA = "0x22ACA40", Offset = "0x22A8A40", VA = "0x22ACA40", Slot = "112")]
	protected override void UpdateViewsHolder(dd newOrRecycled)
	{
	}

	[Token(Token = "0x600186B")]
	[Address(RVA = "0x22AD090", Offset = "0x22A9090", VA = "0x22AD090", Slot = "116")]
	protected override void OnBeforeRecycleOrDisableViewsHolder(dd inRecycleBinOrVisible, int newItemIndex)
	{
	}

	[Token(Token = "0x600186C")]
	[Address(RVA = "0x22AB124", Offset = "0x22A7124", VA = "0x22AB124")]
	public void bog(int a, bool b)
	{
	}

	[Token(Token = "0x600186D")]
	[Address(RVA = "0x22AB204", Offset = "0x22A7204", VA = "0x22AB204")]
	public void boh(int a, bool b)
	{
	}

	[Token(Token = "0x600186E")]
	[Address(RVA = "0x22AAAD0", Offset = "0x22A6AD0", VA = "0x22AAAD0")]
	public void boi(int a, int b, bool c)
	{
	}

	[Token(Token = "0x600186F")]
	[Address(RVA = "0x22AA940", Offset = "0x22A6940", VA = "0x22AA940")]
	public void boj(int a, int b)
	{
	}

	[Token(Token = "0x6001870")]
	[Address(RVA = "0x22AD25C", Offset = "0x22A925C", VA = "0x22AD25C")]
	public LeaderboardListAdapter()
	{
	}
}
