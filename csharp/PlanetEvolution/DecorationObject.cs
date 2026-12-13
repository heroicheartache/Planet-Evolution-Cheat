using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace PlanetEvolution;

[Token(Token = "0x2000317")]
public class DecorationObject : MonoBehaviour
{
	[Token(Token = "0x4001348")]
	[FieldOffset(Offset = "0x20")]
	public int AssetGroupIndex;

	[Token(Token = "0x4001349")]
	[FieldOffset(Offset = "0x24")]
	public bool UseWindShader;

	[Token(Token = "0x400134A")]
	[FieldOffset(Offset = "0x25")]
	public bool ForceParentMeshRenderer;

	[Token(Token = "0x400134B")]
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	private Transform _mTransform;

	[Token(Token = "0x400134C")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private Renderer _mRenderer;

	[Token(Token = "0x400134D")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private DecorationObjectAdditionalRenderers _additionalRenderers;

	[Token(Token = "0x400134E")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private Renderer _mWindMaterialMeshRenderer;

	[Token(Token = "0x400134F")]
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	private Mesh _mMesh;

	[Token(Token = "0x4001350")]
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	private float _mScaleOffset;

	[Token(Token = "0x4001351")]
	[FieldOffset(Offset = "0x54")]
	[SerializeField]
	private Vector3 _mOffsetPosition;

	[Token(Token = "0x4001352")]
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	private bool _skipPivotAdjust;

	[Token(Token = "0x4001353")]
	[FieldOffset(Offset = "0x61")]
	[SerializeField]
	private bool _rotateBy90Degrees;

	[Token(Token = "0x4001354")]
	[FieldOffset(Offset = "0x62")]
	[SerializeField]
	private bool _rotateBy45Degrees;

	[Token(Token = "0x4001356")]
	[FieldOffset(Offset = "0x68")]
	[CompilerGenerated]
	private Action m_dkq;

	[Token(Token = "0x4001357")]
	[FieldOffset(Offset = "0x70")]
	private Vector3 dkr;

	[Token(Token = "0x4001359")]
	[FieldOffset(Offset = "0x88")]
	private Vector3 dkt;

	[Token(Token = "0x400135A")]
	[FieldOffset(Offset = "0x94")]
	private Vector3 dku;

	[Token(Token = "0x1700020A")]
	internal Renderer dro
	{
		[Token(Token = "0x6001A8B")]
		[Address(RVA = "0x22F5108", Offset = "0x22F1108", VA = "0x22F5108")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700020B")]
	internal DecorationObjectAdditionalRenderers drp
	{
		[Token(Token = "0x6001A8C")]
		[Address(RVA = "0x22F5114", Offset = "0x22F1114", VA = "0x22F5114")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700020C")]
	internal Mesh drq
	{
		[Token(Token = "0x6001A8D")]
		[Address(RVA = "0x22F5120", Offset = "0x22F1120", VA = "0x22F5120")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700020D")]
	internal float drr
	{
		[Token(Token = "0x6001A8E")]
		[Address(RVA = "0x22F512C", Offset = "0x22F112C", VA = "0x22F512C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6001A8F")]
		[Address(RVA = "0x22F5138", Offset = "0x22F1138", VA = "0x22F5138")]
		set
		{
		}
	}

	[Token(Token = "0x1700020E")]
	internal Vector3 drs
	{
		[Token(Token = "0x6001A90")]
		[Address(RVA = "0x22F5144", Offset = "0x22F1144", VA = "0x22F5144")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700020F")]
	internal bool drt
	{
		[Token(Token = "0x6001A91")]
		[Address(RVA = "0x22F5154", Offset = "0x22F1154", VA = "0x22F5154")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000210")]
	internal bool dru
	{
		[Token(Token = "0x6001A92")]
		[Address(RVA = "0x22F5160", Offset = "0x22F1160", VA = "0x22F5160")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000211")]
	internal bool drv
	{
		[Token(Token = "0x6001A93")]
		[Address(RVA = "0x22F516C", Offset = "0x22F116C", VA = "0x22F516C")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000212")]
	internal bool dkp
	{
		[Token(Token = "0x6001A94")]
		[Address(RVA = "0x22F5178", Offset = "0x22F1178", VA = "0x22F5178")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x6001A95")]
		[Address(RVA = "0x22F5184", Offset = "0x22F1184", VA = "0x22F5184")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x17000213")]
	internal Vector3 dks
	{
		[Token(Token = "0x6001A98")]
		[Address(RVA = "0x22F52D8", Offset = "0x22F12D8", VA = "0x22F52D8")]
		[CompilerGenerated]
		get
		{
			return default;
		}
		[Token(Token = "0x6001A99")]
		[Address(RVA = "0x22F52E8", Offset = "0x22F12E8", VA = "0x22F52E8")]
		[CompilerGenerated]
		private set
		{
		}
	}

	[Token(Token = "0x14000044")]
	internal event Action dkq
	{
		[Token(Token = "0x6001A96")]
		[Address(RVA = "0x22F5190", Offset = "0x22F1190", VA = "0x22F5190")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6001A97")]
		[Address(RVA = "0x22F5234", Offset = "0x22F1234", VA = "0x22F5234")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x6001A9A")]
	[Address(RVA = "0x22F52F8", Offset = "0x22F12F8", VA = "0x22F52F8")]
	private void Awake()
	{
	}

	[Token(Token = "0x6001A9B")]
	[Address(RVA = "0x22F53D0", Offset = "0x22F13D0", VA = "0x22F53D0")]
	internal void bwb(bool a)
	{
	}

	[Token(Token = "0x6001A9C")]
	[Address(RVA = "0x22F5648", Offset = "0x22F1648", VA = "0x22F5648")]
	internal void bwc(float a)
	{
	}

	[Token(Token = "0x6001A9D")]
	[Address(RVA = "0x22F573C", Offset = "0x22F173C", VA = "0x22F573C")]
	internal void bwd(Material a)
	{
	}

	[Token(Token = "0x6001A9E")]
	[Address(RVA = "0x22F575C", Offset = "0x22F175C", VA = "0x22F575C")]
	internal void bwe()
	{
	}

	[Token(Token = "0x6001A9F")]
	[Address(RVA = "0x22F57D0", Offset = "0x22F17D0", VA = "0x22F57D0")]
	private void OnValidate()
	{
	}

	[Token(Token = "0x6001AA0")]
	[Address(RVA = "0x22F5A84", Offset = "0x22F1A84", VA = "0x22F5A84")]
	public DecorationObject()
	{
	}
}
