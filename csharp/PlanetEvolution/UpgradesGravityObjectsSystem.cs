using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x20002A6")]
public class UpgradesGravityObjectsSystem : MonoBehaviour
{
	[Serializable]
	[Token(Token = "0x20002A7")]
	public struct UpgradesGravityObjectPair
	{
		[Token(Token = "0x4001027")]
		[FieldOffset(Offset = "0x0")]
		public int UpgradeIndex;

		[Token(Token = "0x4001028")]
		[FieldOffset(Offset = "0x8")]
		public UpgradesGravityObject UpgradesGravityObject;
	}

	[Serializable]
	[Token(Token = "0x20002A8")]
	public struct LaserPair
	{
		[Token(Token = "0x4001029")]
		[FieldOffset(Offset = "0x0")]
		public int UpgradeIndex;

		[Token(Token = "0x400102A")]
		[FieldOffset(Offset = "0x8")]
		public UpgradesLaser UpgradesLaser;
	}

	[Token(Token = "0x4001018")]
	private const int czb = 1000;

	[Token(Token = "0x4001019")]
	[FieldOffset(Offset = "0x20")]
	public Transform UpgradesGravityObjectsParent;

	[Token(Token = "0x400101A")]
	[FieldOffset(Offset = "0x28")]
	public Transform FinalPositionHelperTransform;

	[Token(Token = "0x400101B")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private UpgradesGravityObject[] PlanetTouchDownGravityObjects;

	[Token(Token = "0x400101C")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private UpgradesGravityObjectPair[] GravityObjectsPrefabs;

	[Token(Token = "0x400101D")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private LaserPair[] LaserPrefabs;

	[Token(Token = "0x400101E")]
	[FieldOffset(Offset = "0x48")]
	private cj[] czc;

	[Token(Token = "0x400101F")]
	[FieldOffset(Offset = "0x50")]
	private readonly Dictionary<int, UpgradesGravityObject> czd;

	[Token(Token = "0x4001020")]
	[FieldOffset(Offset = "0x58")]
	private readonly Dictionary<int, UpgradesLaser> cze;

	[Token(Token = "0x4001021")]
	[FieldOffset(Offset = "0x60")]
	private readonly Dictionary<int, cj> czf;

	[Token(Token = "0x4001022")]
	[FieldOffset(Offset = "0x68")]
	private readonly Dictionary<int, UpgradesLaser> czg;

	[Token(Token = "0x4001025")]
	[FieldOffset(Offset = "0x0")]
	private static int czj;

	[Token(Token = "0x4001026")]
	[FieldOffset(Offset = "0x72")]
	private bool czk;

	[Token(Token = "0x170001F5")]
	internal bool czh
	{
		[Token(Token = "0x600170B")]
		[Address(RVA = "0x2281700", Offset = "0x227D700", VA = "0x2281700")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x600170C")]
		[Address(RVA = "0x228170C", Offset = "0x227D70C", VA = "0x228170C")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x170001F6")]
	internal bool czi
	{
		[Token(Token = "0x600170D")]
		[Address(RVA = "0x2281718", Offset = "0x227D718", VA = "0x2281718")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x600170E")]
		[Address(RVA = "0x2281724", Offset = "0x227D724", VA = "0x2281724")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x600170F")]
	[Address(RVA = "0x2281730", Offset = "0x227D730", VA = "0x2281730")]
	internal void bie()
	{
	}

	[Token(Token = "0x6001710")]
	[Address(RVA = "0x2281E3C", Offset = "0x227DE3C", VA = "0x2281E3C")]
	private void bif(object a, UpgradePurchasedEventArgs b)
	{
	}

	[Token(Token = "0x6001711")]
	[Address(RVA = "0x2282360", Offset = "0x227E360", VA = "0x2282360")]
	private void big(object a, InputEventArgs b)
	{
	}

	[Token(Token = "0x6001712")]
	[Address(RVA = "0x2282450", Offset = "0x227E450", VA = "0x2282450")]
	internal void bih(bool a)
	{
	}

	[Token(Token = "0x6001713")]
	[Address(RVA = "0x228260C", Offset = "0x227E60C", VA = "0x228260C")]
	internal void bii(bool a)
	{
	}

	[Token(Token = "0x6001714")]
	[Address(RVA = "0x22827D4", Offset = "0x227E7D4", VA = "0x22827D4")]
	public UpgradesGravityObjectsSystem()
	{
	}
}
