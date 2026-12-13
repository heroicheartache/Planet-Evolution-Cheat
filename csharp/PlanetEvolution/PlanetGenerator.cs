using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CodeStage.AntiCheat.ObscuredTypes;
using HexasphereGrid;
using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x200031A")]
public class PlanetGenerator : MonoBehaviour
{
	[Token(Token = "0x200031B")]
	private struct TileSpawnContainer
	{
		[Token(Token = "0x4001391")]
		[FieldOffset(Offset = "0x0")]
		public int TileIndex;

		[Token(Token = "0x4001392")]
		[FieldOffset(Offset = "0x8")]
		public int[] TilesWithinSteps;

		[Token(Token = "0x4001393")]
		[FieldOffset(Offset = "0x10")]
		public DecorationObject DecorationObjectPrefab;

		[Token(Token = "0x4001394")]
		[FieldOffset(Offset = "0x18")]
		public bool IsWaterTile;

		[Token(Token = "0x4001395")]
		[FieldOffset(Offset = "0x19")]
		public bool IsEmptyTile;

		[Token(Token = "0x4001396")]
		[FieldOffset(Offset = "0x1A")]
		public bool IsPathTile;

		[Token(Token = "0x4001397")]
		[FieldOffset(Offset = "0x1B")]
		public bool IsAttraction;

		[Token(Token = "0x4001398")]
		[FieldOffset(Offset = "0x1C")]
		public bool IsPlanetAnimal;
	}

	[Token(Token = "0x200031C")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass86_0
	{
		[Token(Token = "0x4001399")]
		[FieldOffset(Offset = "0x10")]
		public PlanetGenerator _003C_003E4__this;

		[Token(Token = "0x400139A")]
		[FieldOffset(Offset = "0x18")]
		public bool animationsFinished;

		[Token(Token = "0x6001AD5")]
		[Address(RVA = "0x22FED54", Offset = "0x22FAD54", VA = "0x22FED54")]
		public _003C_003Ec__DisplayClass86_0()
		{
		}
	}

	[Token(Token = "0x200031D")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass86_1
	{
		[Token(Token = "0x400139B")]
		[FieldOffset(Offset = "0x10")]
		public TileSpawnContainer spawnContainer;

		[Token(Token = "0x400139C")]
		[FieldOffset(Offset = "0x30")]
		public _003C_003Ec__DisplayClass86_0 CS_0024_003C_003E8__locals1;

		[Token(Token = "0x6001AD6")]
		[Address(RVA = "0x22FED60", Offset = "0x22FAD60", VA = "0x22FED60")]
		public _003C_003Ec__DisplayClass86_1()
		{
		}
	}

	[Token(Token = "0x200031F")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass86_3
	{
		[Token(Token = "0x40013A1")]
		[FieldOffset(Offset = "0x10")]
		public float elevation;

		[Token(Token = "0x40013A2")]
		[FieldOffset(Offset = "0x18")]
		public _003C_003Ec__DisplayClass86_1 CS_0024_003C_003E8__locals3;

		[Token(Token = "0x6001ADB")]
		[Address(RVA = "0x22FF2D0", Offset = "0x22FB2D0", VA = "0x22FF2D0")]
		public _003C_003Ec__DisplayClass86_3()
		{
		}
	}

	[Token(Token = "0x2000321")]
	[CompilerGenerated]
	private sealed class _003CSpawnNextDecoration_003Ed__86 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x40013A7")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x40013A8")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x40013A9")]
		[FieldOffset(Offset = "0x20")]
		public PlanetGenerator _003C_003E4__this;

		[Token(Token = "0x40013AA")]
		[FieldOffset(Offset = "0x28")]
		public bool gameStart;

		[Token(Token = "0x40013AB")]
		[FieldOffset(Offset = "0x30")]
		private _003C_003Ec__DisplayClass86_0 _003C_003E8__1;

		[Token(Token = "0x40013AC")]
		[FieldOffset(Offset = "0x38")]
		public int count;

		[Token(Token = "0x40013AD")]
		[FieldOffset(Offset = "0x3C")]
		public int remainingSpawnEmptyTiles;

		[Token(Token = "0x40013AE")]
		[FieldOffset(Offset = "0x40")]
		private _003C_003Ec__DisplayClass86_1 _003C_003E8__2;

		[Token(Token = "0x40013AF")]
		[FieldOffset(Offset = "0x48")]
		private _003C_003Ec__DisplayClass86_3 _003C_003E8__3;

		[Token(Token = "0x40013B0")]
		[FieldOffset(Offset = "0x50")]
		private int _003CgameStartSpawnedDecorationTilesCount_003E5__2;

		[Token(Token = "0x40013B1")]
		[FieldOffset(Offset = "0x54")]
		private int _003Ci_003E5__3;

		[Token(Token = "0x40013B2")]
		[FieldOffset(Offset = "0x58")]
		private bool _003CspawnEmptyTiles_003E5__4;

		[Token(Token = "0x40013B3")]
		[FieldOffset(Offset = "0x60")]
		private DecorationObject _003Cdo_003E5__5;

		[Token(Token = "0x1700021C")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6001AE0")]
			[Address(RVA = "0x2300888", Offset = "0x22FC888", VA = "0x2300888", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700021D")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6001AE2")]
			[Address(RVA = "0x23008D0", Offset = "0x22FC8D0", VA = "0x23008D0", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6001ADD")]
		[Address(RVA = "0x22FF4B4", Offset = "0x22FB4B4", VA = "0x22FF4B4")]
		[DebuggerHidden]
		public _003CSpawnNextDecoration_003Ed__86(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6001ADE")]
		[Address(RVA = "0x22FF4E4", Offset = "0x22FB4E4", VA = "0x22FF4E4", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6001ADF")]
		[Address(RVA = "0x22FF4EC", Offset = "0x22FB4EC", VA = "0x22FF4EC", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6001AE1")]
		[Address(RVA = "0x2300894", Offset = "0x22FC894", VA = "0x2300894", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4001360")]
	private const int dkv = 50;

	[Token(Token = "0x4001361")]
	private const float dkw = 0.5f;

	[Token(Token = "0x4001362")]
	private const int dkx = 10;

	[Token(Token = "0x4001363")]
	private const int dky = 3;

	[Token(Token = "0x4001364")]
	private const int dkz = 1;

	[Token(Token = "0x4001365")]
	private const int dla = 3;

	[Token(Token = "0x4001366")]
	private const int dlb = 3;

	[Token(Token = "0x4001367")]
	private const int dlc = 3;

	[Token(Token = "0x4001368")]
	[FieldOffset(Offset = "0x0")]
	private static bool dld;

	[Token(Token = "0x4001369")]
	[FieldOffset(Offset = "0x8")]
	private static ObscuredInt[] dle;

	[Token(Token = "0x400136A")]
	[FieldOffset(Offset = "0x10")]
	private static int[] dlf;

	[Token(Token = "0x400136B")]
	[FieldOffset(Offset = "0x20")]
	public bool IsTestScene;

	[Token(Token = "0x400136C")]
	[FieldOffset(Offset = "0x28")]
	public PlanetSettings[] PlanetSettings;

	[Token(Token = "0x400136D")]
	[FieldOffset(Offset = "0x30")]
	[CompilerGenerated]
	private EventHandler m_dlg;

	[Token(Token = "0x400136E")]
	[FieldOffset(Offset = "0x38")]
	[CompilerGenerated]
	private EventHandler<float> m_dlh;

	[Token(Token = "0x400136F")]
	[FieldOffset(Offset = "0x40")]
	[CompilerGenerated]
	private EventHandler m_dli;

	[Token(Token = "0x4001370")]
	[FieldOffset(Offset = "0x48")]
	[CompilerGenerated]
	private EventHandler<float> m_dlj;

	[Token(Token = "0x4001371")]
	[FieldOffset(Offset = "0x18")]
	private static float[] dlk;

	[Token(Token = "0x4001375")]
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	internal Hexasphere HexaSphere;

	[Token(Token = "0x4001376")]
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	private MeshRenderer WaterMeshRenderer;

	[Token(Token = "0x4001377")]
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	private Planet Planet;

	[Token(Token = "0x4001379")]
	[FieldOffset(Offset = "0x90")]
	private System.Random dlp;

	[Token(Token = "0x400137A")]
	[FieldOffset(Offset = "0x98")]
	private HashSet<int> dlq;

	[Token(Token = "0x400137B")]
	[FieldOffset(Offset = "0xA0")]
	private HashSet<int> dlr;

	[Token(Token = "0x400137C")]
	[FieldOffset(Offset = "0xA8")]
	private List<int> dls;

	[Token(Token = "0x400137D")]
	[FieldOffset(Offset = "0xB0")]
	private List<int> dlt;

	[Token(Token = "0x400137E")]
	[FieldOffset(Offset = "0xB8")]
	private List<TileSpawnContainer> dlu;

	[Token(Token = "0x400137F")]
	[FieldOffset(Offset = "0xC0")]
	private List<TileSpawnContainer> dlv;

	[Token(Token = "0x4001380")]
	[FieldOffset(Offset = "0xC8")]
	private readonly HashSet<int> dlw;

	[Token(Token = "0x4001381")]
	[FieldOffset(Offset = "0xD0")]
	private Dictionary<int, HashSet<int>> dlx;

	[Token(Token = "0x4001382")]
	[FieldOffset(Offset = "0xD8")]
	private Dictionary<int, HashSet<int>> dly;

	[Token(Token = "0x4001383")]
	[FieldOffset(Offset = "0xE0")]
	private Dictionary<int, List<int>> dlz;

	[Token(Token = "0x4001384")]
	[FieldOffset(Offset = "0xE8")]
	private readonly List<int> dma;

	[Token(Token = "0x4001385")]
	[FieldOffset(Offset = "0xF0")]
	private ObscuredInt dmb;

	[Token(Token = "0x4001386")]
	[FieldOffset(Offset = "0x100")]
	private int dmc;

	[Token(Token = "0x4001387")]
	[FieldOffset(Offset = "0x104")]
	private int dmd;

	[Token(Token = "0x4001388")]
	[FieldOffset(Offset = "0x108")]
	private Action<Planet> dme;

	[Token(Token = "0x4001389")]
	[FieldOffset(Offset = "0x110")]
	private bool dmf;

	[Token(Token = "0x400138A")]
	[FieldOffset(Offset = "0x111")]
	private bool dmg;

	[Token(Token = "0x400138B")]
	[FieldOffset(Offset = "0x118")]
	private int[] dmh;

	[Token(Token = "0x400138C")]
	[FieldOffset(Offset = "0x120")]
	private List<PlanetAnimal> dmi;

	[Token(Token = "0x400138E")]
	[FieldOffset(Offset = "0x130")]
	private readonly WaitForFixedUpdate dmk;

	[Token(Token = "0x400138F")]
	[FieldOffset(Offset = "0x138")]
	private readonly WaitForEndOfFrame dml;

	[Token(Token = "0x4001390")]
	[FieldOffset(Offset = "0x20")]
	private static readonly HashSet<int> dmm;

	[Token(Token = "0x17000215")]
	internal static float[] drx
	{
		[Token(Token = "0x6001AAE")]
		[Address(RVA = "0x22F6290", Offset = "0x22F2290", VA = "0x22F6290")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000216")]
	internal Transform dll
	{
		[Token(Token = "0x6001AAF")]
		[Address(RVA = "0x22F6410", Offset = "0x22F2410", VA = "0x22F6410")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x6001AB0")]
		[Address(RVA = "0x22F641C", Offset = "0x22F241C", VA = "0x22F641C")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000217")]
	internal PlanetSettings dlm
	{
		[Token(Token = "0x6001AB1")]
		[Address(RVA = "0x22F6428", Offset = "0x22F2428", VA = "0x22F6428")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x6001AB2")]
		[Address(RVA = "0x22F6434", Offset = "0x22F2434", VA = "0x22F6434")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000218")]
	internal int dln
	{
		[Token(Token = "0x6001AB3")]
		[Address(RVA = "0x22F6440", Offset = "0x22F2440", VA = "0x22F6440")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x6001AB4")]
		[Address(RVA = "0x22F644C", Offset = "0x22F244C", VA = "0x22F644C")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000219")]
	internal ObscuredInt dlo
	{
		[Token(Token = "0x6001AB5")]
		[Address(RVA = "0x22F6458", Offset = "0x22F2458", VA = "0x22F6458")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x6001AB6")]
		[Address(RVA = "0x22F6468", Offset = "0x22F2468", VA = "0x22F6468")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x1700021A")]
	internal bool dry
	{
		[Token(Token = "0x6001AB7")]
		[Address(RVA = "0x22F6474", Offset = "0x22F2474", VA = "0x22F6474")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700021B")]
	internal AudioSource dmj
	{
		[Token(Token = "0x6001AB8")]
		[Address(RVA = "0x22F64A0", Offset = "0x22F24A0", VA = "0x22F64A0")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x6001AB9")]
		[Address(RVA = "0x22F64AC", Offset = "0x22F24AC", VA = "0x22F64AC")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x14000045")]
	internal event EventHandler dlg
	{
		[Token(Token = "0x6001AA6")]
		[Address(RVA = "0x22F5DD8", Offset = "0x22F1DD8", VA = "0x22F5DD8")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6001AA7")]
		[Address(RVA = "0x22F5E7C", Offset = "0x22F1E7C", VA = "0x22F5E7C")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000046")]
	internal event EventHandler<float> dlh
	{
		[Token(Token = "0x6001AA8")]
		[Address(RVA = "0x22F5F20", Offset = "0x22F1F20", VA = "0x22F5F20")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6001AA9")]
		[Address(RVA = "0x22F5FD8", Offset = "0x22F1FD8", VA = "0x22F5FD8")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000047")]
	internal event EventHandler dli
	{
		[Token(Token = "0x6001AAA")]
		[Address(RVA = "0x22F6090", Offset = "0x22F2090", VA = "0x22F6090")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6001AAB")]
		[Address(RVA = "0x22F6134", Offset = "0x22F2134", VA = "0x22F6134")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000048")]
	internal event EventHandler<float> dlj
	{
		[Token(Token = "0x6001AAC")]
		[Address(RVA = "0x22E5B58", Offset = "0x22E1B58", VA = "0x22E5B58")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6001AAD")]
		[Address(RVA = "0x22F61D8", Offset = "0x22F21D8", VA = "0x22F61D8")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x6001ABA")]
	[Address(RVA = "0x22F64B8", Offset = "0x22F24B8", VA = "0x22F64B8")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001ABB")]
	[Address(RVA = "0x22F490C", Offset = "0x22F090C", VA = "0x22F490C")]
	internal void bxa(int a, int b, int c, Action<Planet> d)
	{
	}

	[Token(Token = "0x6001ABC")]
	[Address(RVA = "0x22F6534", Offset = "0x22F2534", VA = "0x22F6534")]
	private void bxb(object a, float b)
	{
	}

	[Token(Token = "0x6001ABD")]
	[Address(RVA = "0x22F65D8", Offset = "0x22F25D8", VA = "0x22F65D8")]
	private void bxc(object a, EventArgs b)
	{
	}

	[Token(Token = "0x6001ABE")]
	[Address(RVA = "0x22F64E8", Offset = "0x22F24E8", VA = "0x22F64E8")]
	private void bxd(int a, int b)
	{
	}

	[Token(Token = "0x6001ABF")]
	[Address(RVA = "0x22F6668", Offset = "0x22F2668", VA = "0x22F6668")]
	private void bxe(int a)
	{
	}

	[Token(Token = "0x6001AC0")]
	[Address(RVA = "0x22FD08C", Offset = "0x22F908C", VA = "0x22FD08C")]
	private void bxf()
	{
	}

	[Token(Token = "0x6001AC1")]
	[Address(RVA = "0x22FCDCC", Offset = "0x22F8DCC", VA = "0x22FCDCC")]
	private void bxg()
	{
	}

	[Token(Token = "0x6001AC2")]
	[Address(RVA = "0x22F6A44", Offset = "0x22F2A44", VA = "0x22F6A44")]
	private void bxh()
	{
	}

	[Token(Token = "0x6001AC3")]
	[Address(RVA = "0x22FD118", Offset = "0x22F9118", VA = "0x22FD118")]
	private void bxi(int[] a)
	{
	}

	[Token(Token = "0x6001AC4")]
	[Address(RVA = "0x22FD5C4", Offset = "0x22F95C4", VA = "0x22FD5C4")]
	private void bxj(int[] a, bool b = false)
	{
	}

	[Token(Token = "0x6001AC5")]
	[Address(RVA = "0x22F69AC", Offset = "0x22F29AC", VA = "0x22F69AC")]
	[IteratorStateMachine(typeof(_003CSpawnNextDecoration_003Ed__86))]
	private IEnumerator bxk(int a, bool b = false, int c = -1)
	{
		return null;
	}

	[Token(Token = "0x6001AC6")]
	[Address(RVA = "0x22F85E0", Offset = "0x22F45E0", VA = "0x22F85E0")]
	private List<TileSpawnContainer> bxl()
	{
		return null;
	}

	[Token(Token = "0x6001AC7")]
	[Address(RVA = "0x22FB6E0", Offset = "0x22F76E0", VA = "0x22FB6E0")]
	private void bxm(List<TileSpawnContainer> a)
	{
	}

	[Token(Token = "0x6001AC8")]
	[Address(RVA = "0x22F8D6C", Offset = "0x22F4D6C", VA = "0x22F8D6C")]
	private void bxn(List<TileSpawnContainer> a)
	{
	}

	[Token(Token = "0x6001AC9")]
	[Address(RVA = "0x22FDF74", Offset = "0x22F9F74", VA = "0x22FDF74")]
	private void bxo(object a, UpgradePurchasedEventArgs b)
	{
	}

	[Token(Token = "0x6001ACA")]
	[Address(RVA = "0x22FE13C", Offset = "0x22FA13C", VA = "0x22FE13C")]
	internal int bxp(Vector3 a)
	{
		return default;
	}

	[Token(Token = "0x6001ACB")]
	[Address(RVA = "0x22FE15C", Offset = "0x22FA15C", VA = "0x22FE15C")]
	internal bool bxq(int a)
	{
		return default;
	}

	[Token(Token = "0x6001ACC")]
	[Address(RVA = "0x22FE1BC", Offset = "0x22FA1BC", VA = "0x22FE1BC")]
	internal float bxr(int a)
	{
		return default;
	}

	[Token(Token = "0x6001ACD")]
	[Address(RVA = "0x22FE290", Offset = "0x22FA290", VA = "0x22FE290")]
	internal bool bxs(int a, int b, List<int> c)
	{
		return default;
	}

	[Token(Token = "0x6001ACE")]
	[Address(RVA = "0x22FE728", Offset = "0x22FA728", VA = "0x22FE728")]
	internal void bxt(int a, int b)
	{
	}

	[Token(Token = "0x6001ACF")]
	[Address(RVA = "0x22FE80C", Offset = "0x22FA80C", VA = "0x22FE80C")]
	internal Vector3 bxu(int a)
	{
		return default;
	}

	[Token(Token = "0x6001AD0")]
	[Address(RVA = "0x22FE970", Offset = "0x22FA970", VA = "0x22FE970")]
	internal static int[] bxv()
	{
		return null;
	}

	[Token(Token = "0x6001AD1")]
	[Address(RVA = "0x22FEB90", Offset = "0x22FAB90", VA = "0x22FEB90")]
	public PlanetGenerator()
	{
	}
}
