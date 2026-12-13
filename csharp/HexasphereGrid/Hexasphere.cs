using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using PlanetEvolution;
using UnityEngine;

namespace HexasphereGrid;

[Token(Token = "0x2000201")]
[ExecuteInEditMode]
public class Hexasphere : MonoBehaviour
{
	[Token(Token = "0x2000202")]
	public delegate float PathFindingEvent(int tileIndex);

	[Token(Token = "0x2000203")]
	public delegate void TileEvent(int tileIndex);

	[Token(Token = "0x2000204")]
	public delegate void HexasphereEvent();

	[Token(Token = "0x2000205")]
	[CompilerGenerated]
	private sealed class _003CFlyToSync_003Ed__428 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000B4D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000B4E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000B4F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Hexasphere _003C_003E4__this;

		[Token(Token = "0x4000B50")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public int destinationTileIndex;

		[Token(Token = "0x4000B51")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
		public float duration;

		[Token(Token = "0x4000B52")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public Vector3 offset;

		[Token(Token = "0x1700019A")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000E89")]
			[Address(RVA = "0x21E8950", Offset = "0x21E4950", VA = "0x21E8950", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700019B")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000E8B")]
			[Address(RVA = "0x21E8998", Offset = "0x21E4998", VA = "0x21E8998", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000E86")]
		[Address(RVA = "0x21E884C", Offset = "0x21E484C", VA = "0x21E884C")]
		[DebuggerHidden]
		public _003CFlyToSync_003Ed__428(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000E87")]
		[Address(RVA = "0x21E887C", Offset = "0x21E487C", VA = "0x21E887C", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000E88")]
		[Address(RVA = "0x21E8884", Offset = "0x21E4884", VA = "0x21E8884", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000E8A")]
		[Address(RVA = "0x21E895C", Offset = "0x21E495C", VA = "0x21E895C", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x4000A8B")]
	private const float MIN_FIELD_OF_VIEW = 10f;

	[Token(Token = "0x4000A8C")]
	private const float MAX_FIELD_OF_VIEW = 85f;

	[Token(Token = "0x4000A8D")]
	private const int MAX_TEXTURES = 255;

	[Token(Token = "0x4000A8E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	public Material _tileShadedFrameMatBevel;

	[Token(Token = "0x4000A8F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	public Material _tileShadedFrameMatExtrusion;

	[Token(Token = "0x4000A90")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	public Material _tileShadedFrameMatNoExtrusion;

	[Token(Token = "0x4000A91")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private Material _gridMatExtrusion;

	[Token(Token = "0x4000A92")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private Material _gridMatNoExtrusion;

	[Token(Token = "0x4000A93")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private Material _tileColoredMat;

	[Token(Token = "0x4000A94")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	private Material _tileTexturedMat;

	[Token(Token = "0x4000A95")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	private Material highlightMaterial;

	[Token(Token = "0x4000A96")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	private int currentDivisions;

	[Token(Token = "0x4000A97")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x64")]
	private int currentTextureSize;

	[Token(Token = "0x4000A98")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	private bool currentExtruded;

	[Token(Token = "0x4000A99")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x69")]
	private bool currentInvertedMode;

	[Token(Token = "0x4000A9A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x6A")]
	private bool currentWireframeColorFromTile;

	[Token(Token = "0x4000A9B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x6B")]
	private bool currentSmartEdges;

	[Token(Token = "0x4000A9C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
	private bool currentBevel;

	[Token(Token = "0x4000A9D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	private Color currentDefaultShadedColor;

	[Token(Token = "0x4000A9E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
	private bool pendingUVUpdateFast;

	[Token(Token = "0x4000A9F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x81")]
	private bool pendingTextureArrayUpdate;

	[Token(Token = "0x4000AA0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x82")]
	private bool pendingColorsUpdate;

	[Token(Token = "0x4000AA1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x84")]
	private STYLE currentStyle;

	[Token(Token = "0x4000AA2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
	private float currentTransparencyTiles;

	[Token(Token = "0x4000AA3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8C")]
	private bool mouseIsOver;

	[Token(Token = "0x4000AA4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8D")]
	private bool mouseStartedDragging;

	[Token(Token = "0x4000AA5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8E")]
	private bool hasDragged;

	[Token(Token = "0x4000AA6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
	private float clickStart;

	[Token(Token = "0x4000AA7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x94")]
	private Vector3 mouseDragStartLocalPosition;

	[Token(Token = "0x4000AA8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
	private float wheelAccel;

	[Token(Token = "0x4000AA9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
	private Quaternion flyingStartRotation;

	[Token(Token = "0x4000AAA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xB4")]
	private Quaternion flyingEndRotation;

	[Token(Token = "0x4000AAB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC4")]
	private bool flying;

	[Token(Token = "0x4000AAC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC5")]
	private bool flyingSync;

	[Token(Token = "0x4000AAD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
	private float flyingStartTime;

	[Token(Token = "0x4000AAE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xCC")]
	private float flyingDuration;

	[Token(Token = "0x4000AAF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
	private Texture2D defaultRampTexture;

	[Token(Token = "0x4000AB0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
	private SphereCollider sphereCollider;

	[Token(Token = "0x4000AB1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
	private int lastHitTileIndex;

	[Token(Token = "0x4000AB2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
	private Texture2D whiteTex;

	[Token(Token = "0x4000AB3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
	private int uvChunkCount;

	[Token(Token = "0x4000AB4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xF4")]
	private int wireChunkCount;

	[Token(Token = "0x4000AB5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
	private Vector3 currentRotationShift;

	[Token(Token = "0x4000AB6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x104")]
	private bool leftMouseButtonClick;

	[Token(Token = "0x4000AB7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x105")]
	private bool leftMouseButtonPressed;

	[Token(Token = "0x4000AB8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x106")]
	private bool leftMouseButtonRelease;

	[Token(Token = "0x4000AB9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x107")]
	private bool rightMouseButtonPressed;

	[Token(Token = "0x4000ABA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x108")]
	private bool allowedTextureArray;

	[Token(Token = "0x4000ABB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x109")]
	private bool useEditorRay;

	[Token(Token = "0x4000ABC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10C")]
	private Ray editorRay;

	[Token(Token = "0x4000ABD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x124")]
	private bool shouldUpdateMaterialProperties;

	[Token(Token = "0x4000ABE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x125")]
	private bool needRegenerate;

	[Token(Token = "0x4000ABF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x126")]
	private bool needRegenerateWireframe;

	[Token(Token = "0x4000AC0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x128")]
	private Texture2D bevelNormals;

	[Token(Token = "0x4000AC1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x130")]
	private Color[] bevelNormalsColors;

	[Token(Token = "0x4000AC2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x138")]
	private List<int> tmpList;

	[Token(Token = "0x4000AC3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x140")]
	private Dictionary<int, bool> tmpDict;

	[Token(Token = "0x4000AC4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x148")]
	private List<int> tmpCandidates;

	[Token(Token = "0x4000AC5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x150")]
	private int lastHoverTileIndex;

	[Token(Token = "0x4000AC6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x154")]
	private bool canInteract;

	[Token(Token = "0x4000AC7")]
	private const string HEXASPHERE_WIREFRAME = "WireFrame";

	[Token(Token = "0x4000AC8")]
	private const string HEXASPHERE_SHADEDFRAME = "ShadedFrame";

	[Token(Token = "0x4000AC9")]
	private const string HEXASPHERE_SHADEDFRAME_GO = "Shade";

	[Token(Token = "0x4000ACA")]
	private const string HEXASPHERE_TILESROOT = "TilesRoot";

	[Token(Token = "0x4000ACB")]
	private const int HEXASPHERE_MAX_PARTS = 100;

	[Token(Token = "0x4000ACC")]
	private const int MAX_VERTEX_COUNT_PER_CHUNK = 65500;

	[Token(Token = "0x4000ACD")]
	private const int VERTEX_ARRAY_SIZE = 65530;

	[Token(Token = "0x4000ACE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x158")]
	private Dictionary<Point, Point> points;

	[Token(Token = "0x4000ACF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x160")]
	private Dictionary<Point, int> verticesIdx;

	[Token(Token = "0x4000AD0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x168")]
	private List<Vector3>[] verticesWire;

	[Token(Token = "0x4000AD1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x170")]
	private List<int>[] indicesWire;

	[Token(Token = "0x4000AD2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x178")]
	private List<Vector2>[] uvWire;

	[Token(Token = "0x4000AD3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x180")]
	private List<Color32>[] colorWire;

	[Token(Token = "0x4000AD4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x188")]
	private List<Vector3>[] verticesShaded;

	[Token(Token = "0x4000AD5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x190")]
	private List<int>[] indicesShaded;

	[Token(Token = "0x4000AD6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x198")]
	private List<Vector4>[] uvShaded;

	[Token(Token = "0x4000AD7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
	private List<Vector4>[] uv2Shaded;

	[Token(Token = "0x4000AD8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
	private List<Color32>[] colorShaded;

	[Token(Token = "0x4000AD9")]
	private const float PHI = 1.618034f;

	[Token(Token = "0x4000ADA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
	private List<Texture2D> texArray;

	[Token(Token = "0x4000ADB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
	private Dictionary<Color, Texture2D> solidTexCache;

	[Token(Token = "0x4000ADC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
	private Mesh[] shadedMeshes;

	[Token(Token = "0x4000ADD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
	private MeshFilter[] shadedMFs;

	[Token(Token = "0x4000ADE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
	private MeshRenderer[] shadedMRs;

	[Token(Token = "0x4000ADF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
	private Mesh[] wiredMeshes;

	[Token(Token = "0x4000AE0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
	private MeshFilter[] wiredMFs;

	[Token(Token = "0x4000AE1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
	private MeshRenderer[] wiredMRs;

	[Token(Token = "0x4000AE2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1F0")]
	private bool[] colorShadedDirty;

	[Token(Token = "0x4000AE3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1F8")]
	private bool[] uvShadedDirty;

	[Token(Token = "0x4000AE4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x200")]
	private bool[] uvWireDirty;

	[Token(Token = "0x4000AE5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x208")]
	private bool[] colorWireDirty;

	[Token(Token = "0x4000AE6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x210")]
	[SerializeField]
	private Vector3 oldCameraPosition;

	[Token(Token = "0x4000AE7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x220")]
	private Texture2DArray finalTexArray;

	[Token(Token = "0x4000AE8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x228")]
	private Transform tilesRoot;

	[Token(Token = "0x4000AE9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x230")]
	private int[] hexagonIndices;

	[Token(Token = "0x4000AEA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x238")]
	private Vector2[] hexagonUVs;

	[Token(Token = "0x4000AEB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x240")]
	private Vector2[] hexagonUVsInverted;

	[Token(Token = "0x4000AEC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x248")]
	private int[] hexagonIndicesExtruded;

	[Token(Token = "0x4000AED")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x250")]
	private Vector2[] hexagonUVsExtruded;

	[Token(Token = "0x4000AEE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x258")]
	private int[] hexagonIndicesInverted;

	[Token(Token = "0x4000AEF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x260")]
	private int[] pentagonIndices;

	[Token(Token = "0x4000AF0")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x268")]
	private Vector2[] pentagonUVs;

	[Token(Token = "0x4000AF1")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x270")]
	private Vector2[] pentagonUVsInverted;

	[Token(Token = "0x4000AF2")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x278")]
	private int[] pentagonIndicesExtruded;

	[Token(Token = "0x4000AF3")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x280")]
	private Vector2[] pentagonUVsExtruded;

	[Token(Token = "0x4000AF4")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x288")]
	private int[] pentagonIndicesInverted;

	[Token(Token = "0x4000AF5")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x290")]
	private Dictionary<Color, Material> colorCache;

	[Token(Token = "0x4000AF6")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x298")]
	private Dictionary<int, Material> textureCache;

	[Token(Token = "0x4000AF7")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2A0")]
	private float lastTimeCheckVRPointers;

	[Token(Token = "0x4000AF8")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2A4")]
	private bool needRefreshRouteMatrix;

	[Token(Token = "0x4000AF9")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2A8")]
	private PQInt open;

	[Token(Token = "0x4000AFA")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2B0")]
	private PFNodeFast[] pfCalc;

	[Token(Token = "0x4000AFB")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2B8")]
	private byte openTileValue;

	[Token(Token = "0x4000AFC")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2B9")]
	private byte closeTileValue;

	[Token(Token = "0x4000AFD")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2C0")]
	private List<PFClosedNode> close;

	[Token(Token = "0x4000AFE")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2C8")]
	private int mSearchLimit;

	[Token(Token = "0x4000AFF")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2CC")]
	private bool mIgnoreTileCanCross;

	[Token(Token = "0x4000B00")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2D0")]
	private int lastRouteMatrixGroupMask;

	[Token(Token = "0x4000B01")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2D8")]
	private Color[] heights;

	[Token(Token = "0x4000B02")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2E0")]
	private Color[] waters;

	[Token(Token = "0x4000B03")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2E8")]
	private int heightMapWidth;

	[Token(Token = "0x4000B04")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2EC")]
	private int heightMapHeight;

	[Token(Token = "0x4000B05")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2F0")]
	private Color[] gradientColors;

	[Token(Token = "0x4000B06")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2F8")]
	private int rampWidth;

	[Token(Token = "0x4000B07")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2FC")]
	[SerializeField]
	private int _numDivisions;

	[Token(Token = "0x4000B08")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x300")]
	public Action OnMaterialUpdated;

	[Token(Token = "0x4000B09")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x308")]
	[SerializeField]
	private STYLE _style;

	[Token(Token = "0x4000B0A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30C")]
	[SerializeField]
	private bool _smartEdges;

	[Token(Token = "0x4000B0B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30D")]
	[SerializeField]
	private bool _transparent;

	[Token(Token = "0x4000B0C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30E")]
	[SerializeField]
	private bool _transparencyZWrite;

	[Token(Token = "0x4000B0D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x310")]
	[SerializeField]
	[Range(0f, 1f)]
	private float _transparencyTiles;

	[Token(Token = "0x4000B0E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x314")]
	[SerializeField]
	private bool _transparencyCull;

	[Token(Token = "0x4000B0F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x315")]
	[SerializeField]
	private bool _transparencyDoubleSided;

	[Token(Token = "0x4000B10")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x316")]
	[SerializeField]
	private bool _invertedMode;

	[Token(Token = "0x4000B11")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x317")]
	[SerializeField]
	private bool _lighting;

	[Token(Token = "0x4000B12")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x318")]
	[SerializeField]
	private bool _castShadows;

	[Token(Token = "0x4000B13")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x319")]
	[SerializeField]
	private bool _receiveShadows;

	[Token(Token = "0x4000B14")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x31C")]
	[SerializeField]
	[ColorUsage(true, true)]
	private Color _ambientColor;

	[Token(Token = "0x4000B15")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x32C")]
	[SerializeField]
	[Range(0f, 1f)]
	private float _minimumLight;

	[Token(Token = "0x4000B16")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x330")]
	[SerializeField]
	[ColorUsage(true, true)]
	private Color _specularTint;

	[Token(Token = "0x4000B17")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x340")]
	[SerializeField]
	[Range(0f, 16f)]
	private float _smoothness;

	[Token(Token = "0x4000B18")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x344")]
	[SerializeField]
	private bool _extruded;

	[Token(Token = "0x4000B19")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x345")]
	[SerializeField]
	private bool _bevel;

	[Token(Token = "0x4000B1A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x348")]
	[SerializeField]
	private int _tileTextureSize;

	[Token(Token = "0x4000B1B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x34C")]
	[SerializeField]
	[Range(0f, 1f)]
	private float _extrudeMultiplier;

	[Token(Token = "0x4000B1C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x350")]
	[SerializeField]
	private bool _VREnabled;

	[Token(Token = "0x4000B1D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x354")]
	[SerializeField]
	[Range(0f, 1f)]
	private float _gradientIntensity;

	[Token(Token = "0x4000B1E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x358")]
	[SerializeField]
	[ColorUsage(true, true)]
	private Color _wireframeColor;

	[Token(Token = "0x4000B1F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x368")]
	[SerializeField]
	private bool _wireframeColorFromTile;

	[Token(Token = "0x4000B20")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x36C")]
	[SerializeField]
	[Range(0f, 2f)]
	private float _wireframeIntensity;

	[Token(Token = "0x4000B21")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x370")]
	[SerializeField]
	[ColorUsage(true, true)]
	private Color _defaultShadedColor;

	[Token(Token = "0x4000B22")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x380")]
	[SerializeField]
	[ColorUsage(true, true)]
	private Color _tileTintColor;

	[Token(Token = "0x4000B23")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x390")]
	[SerializeField]
	private Vector3 _rotationShift;

	[Token(Token = "0x4000B24")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x39C")]
	[SerializeField]
	private bool _enableGridEditor;

	[Token(Token = "0x4000B25")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3A0")]
	public Texture2D[] textures;

	[Token(Token = "0x4000B26")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3A8")]
	[CompilerGenerated]
	private PathFindingEvent m_OnPathFindingCrossTile;

	[Token(Token = "0x4000B27")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3B0")]
	[CompilerGenerated]
	private TileEvent m_OnTileClick;

	[Token(Token = "0x4000B28")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3B8")]
	[CompilerGenerated]
	private TileEvent m_OnTileMouseOver;

	[Token(Token = "0x4000B29")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3C0")]
	[CompilerGenerated]
	private HexasphereEvent m_OnFlyStart;

	[Token(Token = "0x4000B2A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3C8")]
	[CompilerGenerated]
	private HexasphereEvent m_OnFlyEnd;

	[Token(Token = "0x4000B2B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3D0")]
	[CompilerGenerated]
	private HexasphereEvent m_OnDragStart;

	[Token(Token = "0x4000B2C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3D8")]
	[CompilerGenerated]
	private HexasphereEvent m_OnDragEnd;

	[Token(Token = "0x4000B2D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3E0")]
	[CompilerGenerated]
	private HexasphereEvent m_OnZoom;

	[Token(Token = "0x4000B2E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3E8")]
	[SerializeField]
	private Camera _cameraMain;

	[Token(Token = "0x4000B2F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3F0")]
	[SerializeField]
	private bool _respectOtherUI;

	[Token(Token = "0x4000B30")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3F1")]
	[SerializeField]
	private bool _rotationEnabled;

	[Token(Token = "0x4000B31")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3F4")]
	[SerializeField]
	[Range(0.01f, 1f)]
	private float _rotationSpeed;

	[Token(Token = "0x4000B32")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3F8")]
	[SerializeField]
	private ROTATION_AXIS_ALLOWED _rotationAxisAllowed;

	[Token(Token = "0x4000B33")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3FC")]
	[SerializeField]
	[Range(10f, 80f)]
	private float _rotationAxisVerticalThreshold;

	[Token(Token = "0x4000B34")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x400")]
	[SerializeField]
	private bool _zoomEnabled;

	[Token(Token = "0x4000B35")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x404")]
	[SerializeField]
	[Range(0.1f, 5f)]
	private float _zoomSpeed;

	[Token(Token = "0x4000B36")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x408")]
	[SerializeField]
	[Range(0f, 1f)]
	private float _zoomDamping;

	[Token(Token = "0x4000B37")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40C")]
	[SerializeField]
	private float _zoomMinDistance;

	[Token(Token = "0x4000B38")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x410")]
	[SerializeField]
	private float _zoomMaxDistance;

	[Token(Token = "0x4000B39")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x414")]
	[SerializeField]
	[ColorUsage(true, true)]
	private Color _highlightColor;

	[Token(Token = "0x4000B3A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x424")]
	[SerializeField]
	[Range(0.1f, 5f)]
	private float _highlightSpeed;

	[Token(Token = "0x4000B3B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x428")]
	[SerializeField]
	private bool _highlightEnabled;

	[Token(Token = "0x4000B3C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x429")]
	[SerializeField]
	private bool _raycast3D;

	[Token(Token = "0x4000B3D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x42C")]
	[SerializeField]
	private float _dragThreshold;

	[Token(Token = "0x4000B3E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x430")]
	[SerializeField]
	private float _clickDuration;

	[Token(Token = "0x4000B3F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x434")]
	[SerializeField]
	private bool _rightButtonDrag;

	[Token(Token = "0x4000B40")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x435")]
	[SerializeField]
	private bool _rightClickRotates;

	[Token(Token = "0x4000B41")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x436")]
	[SerializeField]
	private bool _rightClickRotatingClockwise;

	[Token(Token = "0x4000B42")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x438")]
	public int lastHighlightedTileIndex;

	[Token(Token = "0x4000B43")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x440")]
	public Tile lastHighlightedTile;

	[Token(Token = "0x4000B44")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x448")]
	public int lastClickedTile;

	[Token(Token = "0x4000B45")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x450")]
	private readonly WaitForEndOfFrame wfeof;

	[Token(Token = "0x4000B46")]
	public const int ALL_TILES = -1;

	[Token(Token = "0x4000B47")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x458")]
	[SerializeField]
	private HeuristicFormula _pathFindingHeuristicFormula;

	[Token(Token = "0x4000B48")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x45C")]
	[SerializeField]
	private int _pathFindingSearchLimit;

	[Token(Token = "0x4000B49")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x460")]
	[SerializeField]
	private bool _pathFindingUseExtrusion;

	[Token(Token = "0x4000B4A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x464")]
	[SerializeField]
	private int _pathFindingExtrusionWeight;

	[Token(Token = "0x4000B4B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x468")]
	public Tile[] tiles;

	[Token(Token = "0x4000B4C")]
	private const float EARTH_WATER_MASK_OCEAN_LEVEL_MAX_ALPHA = 16f / 255f;

	[Token(Token = "0x1700015D")]
	private Material gridMatExtrusion
	{
		[Token(Token = "0x6000D81")]
		[Address(RVA = "0x24BC168", Offset = "0x24B8168", VA = "0x24BC168")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700015E")]
	private Material gridMatNoExtrusion
	{
		[Token(Token = "0x6000D82")]
		[Address(RVA = "0x24BC260", Offset = "0x24B8260", VA = "0x24BC260")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700015F")]
	private Material tileShadedFrameMatBevel
	{
		[Token(Token = "0x6000D83")]
		[Address(RVA = "0x24BC374", Offset = "0x24B8374", VA = "0x24BC374")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000160")]
	private Material tileShadedFrameMatExtrusion
	{
		[Token(Token = "0x6000D84")]
		[Address(RVA = "0x24BC46C", Offset = "0x24B846C", VA = "0x24BC46C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000161")]
	private Material tileShadedFrameMatNoExtrusion
	{
		[Token(Token = "0x6000D85")]
		[Address(RVA = "0x24BC564", Offset = "0x24B8564", VA = "0x24BC564")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000162")]
	private Material tileColoredMat
	{
		[Token(Token = "0x6000D86")]
		[Address(RVA = "0x24BC678", Offset = "0x24B8678", VA = "0x24BC678")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000163")]
	private Material tileTexturedMat
	{
		[Token(Token = "0x6000D87")]
		[Address(RVA = "0x24BC78C", Offset = "0x24B878C", VA = "0x24BC78C")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000164")]
	public int numDivisions
	{
		[Token(Token = "0x6000DB5")]
		[Address(RVA = "0x24C4974", Offset = "0x24C0974", VA = "0x24C4974")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DB6")]
		[Address(RVA = "0x24C4980", Offset = "0x24C0980", VA = "0x24C4980")]
		set
		{
		}
	}

	[Token(Token = "0x17000165")]
	public STYLE style
	{
		[Token(Token = "0x6000DB7")]
		[Address(RVA = "0x24C4A14", Offset = "0x24C0A14", VA = "0x24C4A14")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DB8")]
		[Address(RVA = "0x24C4A20", Offset = "0x24C0A20", VA = "0x24C4A20")]
		set
		{
		}
	}

	[Token(Token = "0x17000166")]
	public bool smartEdges
	{
		[Token(Token = "0x6000DB9")]
		[Address(RVA = "0x24C4A3C", Offset = "0x24C0A3C", VA = "0x24C4A3C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DBA")]
		[Address(RVA = "0x24C4A48", Offset = "0x24C0A48", VA = "0x24C4A48")]
		set
		{
		}
	}

	[Token(Token = "0x17000167")]
	public bool transparent
	{
		[Token(Token = "0x6000DBB")]
		[Address(RVA = "0x24C4A68", Offset = "0x24C0A68", VA = "0x24C4A68")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DBC")]
		[Address(RVA = "0x24C4A74", Offset = "0x24C0A74", VA = "0x24C4A74")]
		set
		{
		}
	}

	[Token(Token = "0x17000168")]
	public bool transparencyZWrite
	{
		[Token(Token = "0x6000DBD")]
		[Address(RVA = "0x24C4A94", Offset = "0x24C0A94", VA = "0x24C4A94")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DBE")]
		[Address(RVA = "0x24C4AA0", Offset = "0x24C0AA0", VA = "0x24C4AA0")]
		set
		{
		}
	}

	[Token(Token = "0x17000169")]
	public float transparencyTiles
	{
		[Token(Token = "0x6000DBF")]
		[Address(RVA = "0x24C4AC0", Offset = "0x24C0AC0", VA = "0x24C4AC0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DC0")]
		[Address(RVA = "0x24C4ACC", Offset = "0x24C0ACC", VA = "0x24C4ACC")]
		set
		{
		}
	}

	[Token(Token = "0x1700016A")]
	public bool transparencyCull
	{
		[Token(Token = "0x6000DC1")]
		[Address(RVA = "0x24C4AE8", Offset = "0x24C0AE8", VA = "0x24C4AE8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DC2")]
		[Address(RVA = "0x24C4AF4", Offset = "0x24C0AF4", VA = "0x24C4AF4")]
		set
		{
		}
	}

	[Token(Token = "0x1700016B")]
	public bool transparencyDoubleSided
	{
		[Token(Token = "0x6000DC3")]
		[Address(RVA = "0x24C4B14", Offset = "0x24C0B14", VA = "0x24C4B14")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DC4")]
		[Address(RVA = "0x24C4B20", Offset = "0x24C0B20", VA = "0x24C4B20")]
		set
		{
		}
	}

	[Token(Token = "0x1700016C")]
	public bool invertedMode
	{
		[Token(Token = "0x6000DC5")]
		[Address(RVA = "0x24C4B40", Offset = "0x24C0B40", VA = "0x24C4B40")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DC6")]
		[Address(RVA = "0x24C4B4C", Offset = "0x24C0B4C", VA = "0x24C4B4C")]
		set
		{
		}
	}

	[Token(Token = "0x1700016D")]
	public bool lighting
	{
		[Token(Token = "0x6000DC7")]
		[Address(RVA = "0x24C4B74", Offset = "0x24C0B74", VA = "0x24C4B74")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DC8")]
		[Address(RVA = "0x24C4B80", Offset = "0x24C0B80", VA = "0x24C4B80")]
		set
		{
		}
	}

	[Token(Token = "0x1700016E")]
	public bool castShadows
	{
		[Token(Token = "0x6000DC9")]
		[Address(RVA = "0x24C4BA0", Offset = "0x24C0BA0", VA = "0x24C4BA0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DCA")]
		[Address(RVA = "0x24C4BAC", Offset = "0x24C0BAC", VA = "0x24C4BAC")]
		set
		{
		}
	}

	[Token(Token = "0x1700016F")]
	public bool receiveShadows
	{
		[Token(Token = "0x6000DCB")]
		[Address(RVA = "0x24C4BCC", Offset = "0x24C0BCC", VA = "0x24C4BCC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DCC")]
		[Address(RVA = "0x24C4BD8", Offset = "0x24C0BD8", VA = "0x24C4BD8")]
		set
		{
		}
	}

	[Token(Token = "0x17000170")]
	public Color ambientColor
	{
		[Token(Token = "0x6000DCD")]
		[Address(RVA = "0x24C4BF8", Offset = "0x24C0BF8", VA = "0x24C4BF8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DCE")]
		[Address(RVA = "0x24C4C10", Offset = "0x24C0C10", VA = "0x24C4C10")]
		set
		{
		}
	}

	[Token(Token = "0x17000171")]
	public float minimumLight
	{
		[Token(Token = "0x6000DCF")]
		[Address(RVA = "0x24C4C78", Offset = "0x24C0C78", VA = "0x24C4C78")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DD0")]
		[Address(RVA = "0x24C4C84", Offset = "0x24C0C84", VA = "0x24C4C84")]
		set
		{
		}
	}

	[Token(Token = "0x17000172")]
	public Color specularTint
	{
		[Token(Token = "0x6000DD1")]
		[Address(RVA = "0x24C4CA0", Offset = "0x24C0CA0", VA = "0x24C4CA0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DD2")]
		[Address(RVA = "0x24C4CB8", Offset = "0x24C0CB8", VA = "0x24C4CB8")]
		set
		{
		}
	}

	[Token(Token = "0x17000173")]
	public float smoothness
	{
		[Token(Token = "0x6000DD3")]
		[Address(RVA = "0x24C4D20", Offset = "0x24C0D20", VA = "0x24C4D20")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DD4")]
		[Address(RVA = "0x24C4D2C", Offset = "0x24C0D2C", VA = "0x24C4D2C")]
		set
		{
		}
	}

	[Token(Token = "0x17000174")]
	public bool extruded
	{
		[Token(Token = "0x6000DD5")]
		[Address(RVA = "0x24C4D48", Offset = "0x24C0D48", VA = "0x24C4D48")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DD6")]
		[Address(RVA = "0x24C4D54", Offset = "0x24C0D54", VA = "0x24C4D54")]
		set
		{
		}
	}

	[Token(Token = "0x17000175")]
	public bool bevel
	{
		[Token(Token = "0x6000DD7")]
		[Address(RVA = "0x24C4D8C", Offset = "0x24C0D8C", VA = "0x24C4D8C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DD8")]
		[Address(RVA = "0x24C4D98", Offset = "0x24C0D98", VA = "0x24C4D98")]
		set
		{
		}
	}

	[Token(Token = "0x17000176")]
	public int tileTextureSize
	{
		[Token(Token = "0x6000DD9")]
		[Address(RVA = "0x24C4DB8", Offset = "0x24C0DB8", VA = "0x24C4DB8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DDA")]
		[Address(RVA = "0x24C4DC4", Offset = "0x24C0DC4", VA = "0x24C4DC4")]
		set
		{
		}
	}

	[Token(Token = "0x17000177")]
	public float extrudeMultiplier
	{
		[Token(Token = "0x6000DDB")]
		[Address(RVA = "0x24C4DE8", Offset = "0x24C0DE8", VA = "0x24C4DE8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DDC")]
		[Address(RVA = "0x24C4DF4", Offset = "0x24C0DF4", VA = "0x24C4DF4")]
		set
		{
		}
	}

	[Token(Token = "0x17000178")]
	public bool VREnabled
	{
		[Token(Token = "0x6000DDD")]
		[Address(RVA = "0x24C4E30", Offset = "0x24C0E30", VA = "0x24C4E30")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DDE")]
		[Address(RVA = "0x24C4E3C", Offset = "0x24C0E3C", VA = "0x24C4E3C")]
		set
		{
		}
	}

	[Token(Token = "0x17000179")]
	public float gradientIntensity
	{
		[Token(Token = "0x6000DDF")]
		[Address(RVA = "0x24C4E5C", Offset = "0x24C0E5C", VA = "0x24C4E5C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DE0")]
		[Address(RVA = "0x24C4E68", Offset = "0x24C0E68", VA = "0x24C4E68")]
		set
		{
		}
	}

	[Token(Token = "0x1700017A")]
	public Color wireframeColor
	{
		[Token(Token = "0x6000DE1")]
		[Address(RVA = "0x24C4E84", Offset = "0x24C0E84", VA = "0x24C4E84")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DE2")]
		[Address(RVA = "0x24C4E9C", Offset = "0x24C0E9C", VA = "0x24C4E9C")]
		set
		{
		}
	}

	[Token(Token = "0x1700017B")]
	public bool wireframeColorFromTile
	{
		[Token(Token = "0x6000DE3")]
		[Address(RVA = "0x24C4F04", Offset = "0x24C0F04", VA = "0x24C4F04")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DE4")]
		[Address(RVA = "0x24C4F10", Offset = "0x24C0F10", VA = "0x24C4F10")]
		set
		{
		}
	}

	[Token(Token = "0x1700017C")]
	public float wireframeIntensity
	{
		[Token(Token = "0x6000DE5")]
		[Address(RVA = "0x24C4F30", Offset = "0x24C0F30", VA = "0x24C4F30")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DE6")]
		[Address(RVA = "0x24C4F3C", Offset = "0x24C0F3C", VA = "0x24C4F3C")]
		set
		{
		}
	}

	[Token(Token = "0x1700017D")]
	public Color defaultShadedColor
	{
		[Token(Token = "0x6000DE7")]
		[Address(RVA = "0x24C4F58", Offset = "0x24C0F58", VA = "0x24C4F58")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DE8")]
		[Address(RVA = "0x24C4F70", Offset = "0x24C0F70", VA = "0x24C4F70")]
		set
		{
		}
	}

	[Token(Token = "0x1700017E")]
	public Color tileTintColor
	{
		[Token(Token = "0x6000DE9")]
		[Address(RVA = "0x24C4FD8", Offset = "0x24C0FD8", VA = "0x24C4FD8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DEA")]
		[Address(RVA = "0x24C4FF0", Offset = "0x24C0FF0", VA = "0x24C4FF0")]
		set
		{
		}
	}

	[Token(Token = "0x1700017F")]
	public Vector3 rotationShift
	{
		[Token(Token = "0x6000DEB")]
		[Address(RVA = "0x24C5058", Offset = "0x24C1058", VA = "0x24C5058")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DEC")]
		[Address(RVA = "0x24C506C", Offset = "0x24C106C", VA = "0x24C506C")]
		set
		{
		}
	}

	[Token(Token = "0x17000180")]
	public bool enableGridEditor
	{
		[Token(Token = "0x6000DED")]
		[Address(RVA = "0x24C50C0", Offset = "0x24C10C0", VA = "0x24C50C0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000DEE")]
		[Address(RVA = "0x24C50CC", Offset = "0x24C10CC", VA = "0x24C50CC")]
		set
		{
		}
	}

	[Token(Token = "0x17000181")]
	public Camera cameraMain
	{
		[Token(Token = "0x6000E00")]
		[Address(RVA = "0x24C5C60", Offset = "0x24C1C60", VA = "0x24C5C60")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000E01")]
		[Address(RVA = "0x24C5C6C", Offset = "0x24C1C6C", VA = "0x24C5C6C")]
		set
		{
		}
	}

	[Token(Token = "0x17000182")]
	public bool respectOtherUI
	{
		[Token(Token = "0x6000E02")]
		[Address(RVA = "0x24C5C78", Offset = "0x24C1C78", VA = "0x24C5C78")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E03")]
		[Address(RVA = "0x24C5C84", Offset = "0x24C1C84", VA = "0x24C5C84")]
		set
		{
		}
	}

	[Token(Token = "0x17000183")]
	public bool rotationEnabled
	{
		[Token(Token = "0x6000E04")]
		[Address(RVA = "0x24C5CA0", Offset = "0x24C1CA0", VA = "0x24C5CA0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E05")]
		[Address(RVA = "0x24C5CAC", Offset = "0x24C1CAC", VA = "0x24C5CAC")]
		set
		{
		}
	}

	[Token(Token = "0x17000184")]
	public float rotationSpeed
	{
		[Token(Token = "0x6000E06")]
		[Address(RVA = "0x24C5CC8", Offset = "0x24C1CC8", VA = "0x24C5CC8")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E07")]
		[Address(RVA = "0x24C5CD4", Offset = "0x24C1CD4", VA = "0x24C5CD4")]
		set
		{
		}
	}

	[Token(Token = "0x17000185")]
	public ROTATION_AXIS_ALLOWED rotationAxisAllowed
	{
		[Token(Token = "0x6000E08")]
		[Address(RVA = "0x24C5CF0", Offset = "0x24C1CF0", VA = "0x24C5CF0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E09")]
		[Address(RVA = "0x24C5CFC", Offset = "0x24C1CFC", VA = "0x24C5CFC")]
		set
		{
		}
	}

	[Token(Token = "0x17000186")]
	public float rotationAxisVerticalThreshold
	{
		[Token(Token = "0x6000E0A")]
		[Address(RVA = "0x24C5D14", Offset = "0x24C1D14", VA = "0x24C5D14")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E0B")]
		[Address(RVA = "0x24C5D20", Offset = "0x24C1D20", VA = "0x24C5D20")]
		set
		{
		}
	}

	[Token(Token = "0x17000187")]
	public bool zoomEnabled
	{
		[Token(Token = "0x6000E0C")]
		[Address(RVA = "0x24C5D3C", Offset = "0x24C1D3C", VA = "0x24C5D3C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E0D")]
		[Address(RVA = "0x24C5D48", Offset = "0x24C1D48", VA = "0x24C5D48")]
		set
		{
		}
	}

	[Token(Token = "0x17000188")]
	public float zoomSpeed
	{
		[Token(Token = "0x6000E0E")]
		[Address(RVA = "0x24C5D64", Offset = "0x24C1D64", VA = "0x24C5D64")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E0F")]
		[Address(RVA = "0x24C5D70", Offset = "0x24C1D70", VA = "0x24C5D70")]
		set
		{
		}
	}

	[Token(Token = "0x17000189")]
	public float zoomDamping
	{
		[Token(Token = "0x6000E10")]
		[Address(RVA = "0x24C5D8C", Offset = "0x24C1D8C", VA = "0x24C5D8C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E11")]
		[Address(RVA = "0x24C5D98", Offset = "0x24C1D98", VA = "0x24C5D98")]
		set
		{
		}
	}

	[Token(Token = "0x1700018A")]
	public float zoomMinDistance
	{
		[Token(Token = "0x6000E12")]
		[Address(RVA = "0x24C5DB4", Offset = "0x24C1DB4", VA = "0x24C5DB4")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E13")]
		[Address(RVA = "0x24C5DC0", Offset = "0x24C1DC0", VA = "0x24C5DC0")]
		set
		{
		}
	}

	[Token(Token = "0x1700018B")]
	public float zoomMaxDistance
	{
		[Token(Token = "0x6000E14")]
		[Address(RVA = "0x24C5DDC", Offset = "0x24C1DDC", VA = "0x24C5DDC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E15")]
		[Address(RVA = "0x24C5DE8", Offset = "0x24C1DE8", VA = "0x24C5DE8")]
		set
		{
		}
	}

	[Token(Token = "0x1700018C")]
	public Color highlightColor
	{
		[Token(Token = "0x6000E16")]
		[Address(RVA = "0x24C5E04", Offset = "0x24C1E04", VA = "0x24C5E04")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E17")]
		[Address(RVA = "0x24C5E1C", Offset = "0x24C1E1C", VA = "0x24C5E1C")]
		set
		{
		}
	}

	[Token(Token = "0x1700018D")]
	public float highlightSpeed
	{
		[Token(Token = "0x6000E18")]
		[Address(RVA = "0x24C5E84", Offset = "0x24C1E84", VA = "0x24C5E84")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E19")]
		[Address(RVA = "0x24C5E90", Offset = "0x24C1E90", VA = "0x24C5E90")]
		set
		{
		}
	}

	[Token(Token = "0x1700018E")]
	public bool highlightEnabled
	{
		[Token(Token = "0x6000E1A")]
		[Address(RVA = "0x24C5EAC", Offset = "0x24C1EAC", VA = "0x24C5EAC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E1B")]
		[Address(RVA = "0x24C5EB8", Offset = "0x24C1EB8", VA = "0x24C5EB8")]
		set
		{
		}
	}

	[Token(Token = "0x1700018F")]
	public bool raycast3D
	{
		[Token(Token = "0x6000E1C")]
		[Address(RVA = "0x24C5EDC", Offset = "0x24C1EDC", VA = "0x24C5EDC")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E1D")]
		[Address(RVA = "0x24C5EE8", Offset = "0x24C1EE8", VA = "0x24C5EE8")]
		set
		{
		}
	}

	[Token(Token = "0x17000190")]
	public float dragThreshold
	{
		[Token(Token = "0x6000E1E")]
		[Address(RVA = "0x24C5F08", Offset = "0x24C1F08", VA = "0x24C5F08")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E1F")]
		[Address(RVA = "0x24C5F14", Offset = "0x24C1F14", VA = "0x24C5F14")]
		set
		{
		}
	}

	[Token(Token = "0x17000191")]
	public float clickDuration
	{
		[Token(Token = "0x6000E20")]
		[Address(RVA = "0x24C5F20", Offset = "0x24C1F20", VA = "0x24C5F20")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E21")]
		[Address(RVA = "0x24C5F2C", Offset = "0x24C1F2C", VA = "0x24C5F2C")]
		set
		{
		}
	}

	[Token(Token = "0x17000192")]
	public bool rightButtonDrag
	{
		[Token(Token = "0x6000E22")]
		[Address(RVA = "0x24C5F38", Offset = "0x24C1F38", VA = "0x24C5F38")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E23")]
		[Address(RVA = "0x24C5F44", Offset = "0x24C1F44", VA = "0x24C5F44")]
		set
		{
		}
	}

	[Token(Token = "0x17000193")]
	public bool rightClickRotates
	{
		[Token(Token = "0x6000E24")]
		[Address(RVA = "0x24C5F50", Offset = "0x24C1F50", VA = "0x24C5F50")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E25")]
		[Address(RVA = "0x24C5F5C", Offset = "0x24C1F5C", VA = "0x24C5F5C")]
		set
		{
		}
	}

	[Token(Token = "0x17000194")]
	public bool rightClickRotatingClockwise
	{
		[Token(Token = "0x6000E26")]
		[Address(RVA = "0x24C5F78", Offset = "0x24C1F78", VA = "0x24C5F78")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E27")]
		[Address(RVA = "0x24C5F84", Offset = "0x24C1F84", VA = "0x24C5F84")]
		set
		{
		}
	}

	[Token(Token = "0x17000195")]
	public bool isMouseOver
	{
		[Token(Token = "0x6000E2C")]
		[Address(RVA = "0x24C63F0", Offset = "0x24C23F0", VA = "0x24C63F0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000196")]
	public HeuristicFormula pathFindingHeuristicFormula
	{
		[Token(Token = "0x6000E2D")]
		[Address(RVA = "0x24C6414", Offset = "0x24C2414", VA = "0x24C6414")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E2E")]
		[Address(RVA = "0x24C6420", Offset = "0x24C2420", VA = "0x24C6420")]
		set
		{
		}
	}

	[Token(Token = "0x17000197")]
	public int pathFindingSearchLimit
	{
		[Token(Token = "0x6000E2F")]
		[Address(RVA = "0x24C6438", Offset = "0x24C2438", VA = "0x24C6438")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E30")]
		[Address(RVA = "0x24C6444", Offset = "0x24C2444", VA = "0x24C6444")]
		set
		{
		}
	}

	[Token(Token = "0x17000198")]
	public bool pathFindingUseExtrusion
	{
		[Token(Token = "0x6000E31")]
		[Address(RVA = "0x24C645C", Offset = "0x24C245C", VA = "0x24C645C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E32")]
		[Address(RVA = "0x24C6468", Offset = "0x24C2468", VA = "0x24C6468")]
		set
		{
		}
	}

	[Token(Token = "0x17000199")]
	public int pathFindingExtrusionWeight
	{
		[Token(Token = "0x6000E33")]
		[Address(RVA = "0x24C648C", Offset = "0x24C248C", VA = "0x24C648C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000E34")]
		[Address(RVA = "0x24C6498", Offset = "0x24C2498", VA = "0x24C6498")]
		set
		{
		}
	}

	[Token(Token = "0x1400000C")]
	public event PathFindingEvent OnPathFindingCrossTile
	{
		[Token(Token = "0x6000DF0")]
		[Address(RVA = "0x24C5220", Offset = "0x24C1220", VA = "0x24C5220")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000DF1")]
		[Address(RVA = "0x24C52C4", Offset = "0x24C12C4", VA = "0x24C52C4")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x1400000D")]
	public event TileEvent OnTileClick
	{
		[Token(Token = "0x6000DF2")]
		[Address(RVA = "0x24C5368", Offset = "0x24C1368", VA = "0x24C5368")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000DF3")]
		[Address(RVA = "0x24C540C", Offset = "0x24C140C", VA = "0x24C540C")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x1400000E")]
	public event TileEvent OnTileMouseOver
	{
		[Token(Token = "0x6000DF4")]
		[Address(RVA = "0x24C54B0", Offset = "0x24C14B0", VA = "0x24C54B0")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000DF5")]
		[Address(RVA = "0x24C5554", Offset = "0x24C1554", VA = "0x24C5554")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x1400000F")]
	public event HexasphereEvent OnFlyStart
	{
		[Token(Token = "0x6000DF6")]
		[Address(RVA = "0x24C55F8", Offset = "0x24C15F8", VA = "0x24C55F8")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000DF7")]
		[Address(RVA = "0x24C569C", Offset = "0x24C169C", VA = "0x24C569C")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000010")]
	public event HexasphereEvent OnFlyEnd
	{
		[Token(Token = "0x6000DF8")]
		[Address(RVA = "0x24C5740", Offset = "0x24C1740", VA = "0x24C5740")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000DF9")]
		[Address(RVA = "0x24C57E4", Offset = "0x24C17E4", VA = "0x24C57E4")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000011")]
	public event HexasphereEvent OnDragStart
	{
		[Token(Token = "0x6000DFA")]
		[Address(RVA = "0x24C5888", Offset = "0x24C1888", VA = "0x24C5888")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000DFB")]
		[Address(RVA = "0x24C592C", Offset = "0x24C192C", VA = "0x24C592C")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000012")]
	public event HexasphereEvent OnDragEnd
	{
		[Token(Token = "0x6000DFC")]
		[Address(RVA = "0x24C59D0", Offset = "0x24C19D0", VA = "0x24C59D0")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000DFD")]
		[Address(RVA = "0x24C5A74", Offset = "0x24C1A74", VA = "0x24C5A74")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x14000013")]
	public event HexasphereEvent OnZoom
	{
		[Token(Token = "0x6000DFE")]
		[Address(RVA = "0x24C5B18", Offset = "0x24C1B18", VA = "0x24C5B18")]
		[CompilerGenerated]
		add
		{
		}
		[Token(Token = "0x6000DFF")]
		[Address(RVA = "0x24C5BBC", Offset = "0x24C1BBC", VA = "0x24C5BBC")]
		[CompilerGenerated]
		remove
		{
		}
	}

	[Token(Token = "0x6000D74")]
	[Address(RVA = "0x24B71C4", Offset = "0x24B31C4", VA = "0x24B71C4")]
	private void OnEnable()
	{
	}

	[Token(Token = "0x6000D75")]
	[Address(RVA = "0x24B75D4", Offset = "0x24B35D4", VA = "0x24B75D4")]
	private void Start()
	{
	}

	[Token(Token = "0x6000D76")]
	[Address(RVA = "0x24B7634", Offset = "0x24B3634", VA = "0x24B7634")]
	private void OnDestroy()
	{
	}

	[Token(Token = "0x6000D77")]
	[Address(RVA = "0x24B78C8", Offset = "0x24B38C8", VA = "0x24B78C8")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000D78")]
	[Address(RVA = "0x24B738C", Offset = "0x24B338C", VA = "0x24B738C")]
	public void Init()
	{
	}

	[Token(Token = "0x6000D79")]
	[Address(RVA = "0x24B7234", Offset = "0x24B3234", VA = "0x24B7234")]
	private void CheckCamera()
	{
	}

	[Token(Token = "0x6000D7A")]
	[Address(RVA = "0x24B9428", Offset = "0x24B5428", VA = "0x24B9428")]
	public bool CheckRay(Ray ray)
	{
		return default;
	}

	[Token(Token = "0x6000D7B")]
	[Address(RVA = "0x24B995C", Offset = "0x24B595C", VA = "0x24B995C")]
	private void CheckUserInteractionNormalMode()
	{
	}

	[Token(Token = "0x6000D7C")]
	[Address(RVA = "0x24B9084", Offset = "0x24B5084", VA = "0x24B9084")]
	private void KeepStraight()
	{
	}

	[Token(Token = "0x6000D7D")]
	[Address(RVA = "0x24BA778", Offset = "0x24B6778", VA = "0x24BA778")]
	private float SignedAngleBetween(Vector3 a, Vector3 b, Vector3 n)
	{
		return default;
	}

	[Token(Token = "0x6000D7E")]
	[Address(RVA = "0x24BA8F4", Offset = "0x24B68F4", VA = "0x24BA8F4")]
	private void CheckUserInteractionInvertedMode()
	{
	}

	[Token(Token = "0x6000D7F")]
	[Address(RVA = "0x24B95D4", Offset = "0x24B55D4", VA = "0x24B95D4")]
	private void CheckMousePosNormalMode(out Vector3 position, out Ray ray)
	{
	}

	[Token(Token = "0x6000D80")]
	[Address(RVA = "0x24B94B0", Offset = "0x24B54B0", VA = "0x24B94B0")]
	private void CheckMousePosInvertedMode(out Vector3 position, out Ray ray)
	{
	}

	[Token(Token = "0x6000D88")]
	[Address(RVA = "0x24BC8A0", Offset = "0x24B88A0", VA = "0x24BC8A0")]
	private Point GetCachedPoint(Point point)
	{
		return null;
	}

	[Token(Token = "0x6000D89")]
	[Address(RVA = "0x24B7B28", Offset = "0x24B3B28", VA = "0x24B7B28")]
	public void UpdateMaterialProperties()
	{
	}

	[Token(Token = "0x6000D8A")]
	[Address(RVA = "0x24BE874", Offset = "0x24BA874", VA = "0x24BE874")]
	private void UpdateTilesTransparency()
	{
	}

	[Token(Token = "0x6000D8B")]
	[Address(RVA = "0x24BE68C", Offset = "0x24BA68C", VA = "0x24BE68C")]
	private void UpdateTransparencyAndLightingMode()
	{
	}

	[Token(Token = "0x6000D8C")]
	[Address(RVA = "0x24BEC90", Offset = "0x24BAC90", VA = "0x24BEC90")]
	private void UpdateTransparencyAndLightingMat(Material mat)
	{
	}

	[Token(Token = "0x6000D8D")]
	[Address(RVA = "0x24BE4D8", Offset = "0x24BA4D8", VA = "0x24BE4D8")]
	private void UpdateMeshRenderersShadowSupport()
	{
	}

	[Token(Token = "0x6000D8E")]
	[Address(RVA = "0x24BC950", Offset = "0x24B8950", VA = "0x24BC950")]
	public void Generate()
	{
	}

	[Token(Token = "0x6000D8F")]
	private List<T> CheckList<T>(ref List<T> l)
	{
		return null;
	}

	[Token(Token = "0x6000D90")]
	[Address(RVA = "0x24BE204", Offset = "0x24BA204", VA = "0x24BE204")]
	private void RebuildWireframe()
	{
	}

	[Token(Token = "0x6000D91")]
	[Address(RVA = "0x24BF09C", Offset = "0x24BB09C", VA = "0x24BF09C")]
	private void BuildWireframe()
	{
	}

	[Token(Token = "0x6000D92")]
	[Address(RVA = "0x24C0BB4", Offset = "0x24BCBB4", VA = "0x24C0BB4")]
	private void BuildWireframeExtruded()
	{
	}

	[Token(Token = "0x6000D93")]
	[Address(RVA = "0x24B8F4C", Offset = "0x24B4F4C", VA = "0x24B8F4C")]
	private void UpdateWireMaterialsFast()
	{
	}

	[Token(Token = "0x6000D94")]
	[Address(RVA = "0x24BE314", Offset = "0x24BA314", VA = "0x24BE314")]
	private void RebuildTiles()
	{
	}

	[Token(Token = "0x6000D95")]
	[Address(RVA = "0x24BFF48", Offset = "0x24BBF48", VA = "0x24BFF48")]
	private void BuildTiles()
	{
	}

	[Token(Token = "0x6000D96")]
	[Address(RVA = "0x24C1E94", Offset = "0x24BDE94", VA = "0x24C1E94")]
	private Material GetShadedFrameMat()
	{
		return null;
	}

	[Token(Token = "0x6000D97")]
	[Address(RVA = "0x24C1EB4", Offset = "0x24BDEB4", VA = "0x24C1EB4")]
	private void BuildShadedMaterials()
	{
	}

	[Token(Token = "0x6000D98")]
	[Address(RVA = "0x24B837C", Offset = "0x24B437C", VA = "0x24B837C")]
	private void UpdateShadedMaterials()
	{
	}

	[Token(Token = "0x6000D99")]
	[Address(RVA = "0x24C2C90", Offset = "0x24BEC90", VA = "0x24C2C90")]
	private void RotateUV(ref float x, ref float y, float cosTheta, float sinTheta)
	{
	}

	[Token(Token = "0x6000D9A")]
	[Address(RVA = "0x24B8DF4", Offset = "0x24B4DF4", VA = "0x24B8DF4")]
	private void UpdateShadedMaterialsFast()
	{
	}

	[Token(Token = "0x6000D9B")]
	[Address(RVA = "0x24C2A98", Offset = "0x24BEA98", VA = "0x24C2A98")]
	private Texture2D GetCachedSolidTex(Color color)
	{
		return null;
	}

	[Token(Token = "0x6000D9C")]
	[Address(RVA = "0x24C1CE4", Offset = "0x24BDCE4", VA = "0x24C1CE4")]
	private GameObject CreateGOandParent(Transform parent, string name)
	{
		return null;
	}

	[Token(Token = "0x6000D9D")]
	[Address(RVA = "0x24C2CE4", Offset = "0x24BECE4", VA = "0x24C2CE4")]
	private void UpdateTileMeshVertexPositions(int tileIndex)
	{
	}

	[Token(Token = "0x6000D9E")]
	[Address(RVA = "0x24C2F08", Offset = "0x24BEF08", VA = "0x24C2F08")]
	private void GenerateTileMesh(int tileIndex, Material mat)
	{
	}

	[Token(Token = "0x6000D9F")]
	[Address(RVA = "0x24C33C8", Offset = "0x24BF3C8", VA = "0x24C33C8")]
	private int CombineHash(int hash1, int hash2)
	{
		return default;
	}

	[Token(Token = "0x6000DA0")]
	[Address(RVA = "0x24C33E0", Offset = "0x24BF3E0", VA = "0x24C33E0")]
	private Material GetCachedMaterial(Color color, [Optional] Texture2D texture)
	{
		return null;
	}

	[Token(Token = "0x6000DA1")]
	[Address(RVA = "0x24B97AC", Offset = "0x24B57AC", VA = "0x24B97AC")]
	private void HideHighlightedTile()
	{
	}

	[Token(Token = "0x6000DA2")]
	[Address(RVA = "0x24C36EC", Offset = "0x24BF6EC", VA = "0x24C36EC")]
	private void TileRestoreTemporaryMaterial(int tileIndex)
	{
	}

	[Token(Token = "0x6000DA3")]
	[Address(RVA = "0x24C37A8", Offset = "0x24BF7A8", VA = "0x24C37A8")]
	private void ResetHighlightMaterial()
	{
	}

	[Token(Token = "0x6000DA4")]
	[Address(RVA = "0x24C38E8", Offset = "0x24BF8E8", VA = "0x24C38E8")]
	private void RefreshHighlightedTile()
	{
	}

	[Token(Token = "0x6000DA5")]
	[Address(RVA = "0x24BEF8C", Offset = "0x24BAF8C", VA = "0x24BEF8C")]
	private void DestroyCachedTiles(bool preserveMaterials)
	{
	}

	[Token(Token = "0x6000DA6")]
	[Address(RVA = "0x24C3924", Offset = "0x24BF924", VA = "0x24C3924")]
	private Tile GetNearestTileToPosition(Tile[] tiles, Vector3 localPosition, out float distance)
	{
		return null;
	}

	[Token(Token = "0x6000DA7")]
	[Address(RVA = "0x24BB7A4", Offset = "0x24B77A4", VA = "0x24BB7A4")]
	private int GetTileAtLocalPosition(Vector3 localPosition)
	{
		return default;
	}

	[Token(Token = "0x6000DA8")]
	[Address(RVA = "0x24BB304", Offset = "0x24B7304", VA = "0x24BB304")]
	private int GetTileInRayDirection(Ray ray, Vector3 worldPosition)
	{
		return default;
	}

	[Token(Token = "0x6000DA9")]
	[Address(RVA = "0x24B75F4", Offset = "0x24B35F4", VA = "0x24B75F4")]
	private void RegisterVRPointers()
	{
	}

	[Token(Token = "0x6000DAA")]
	[Address(RVA = "0x24BB024", Offset = "0x24B7024", VA = "0x24BB024")]
	private bool GetHitPoint(out Vector3 position, out Ray ray)
	{
		return default;
	}

	[Token(Token = "0x6000DAB")]
	[Address(RVA = "0x24C39D0", Offset = "0x24BF9D0", VA = "0x24C39D0")]
	private Ray GetRay()
	{
		return default;
	}

	[Token(Token = "0x6000DAC")]
	[Address(RVA = "0x24BEBB8", Offset = "0x24BABB8", VA = "0x24BEBB8")]
	private void UpdateBevel()
	{
	}

	[Token(Token = "0x6000DAD")]
	[Address(RVA = "0x24C3B90", Offset = "0x24BFB90", VA = "0x24C3B90")]
	private void GenerateBevenNormalsTexture()
	{
	}

	[Token(Token = "0x6000DAE")]
	[Address(RVA = "0x24C3E84", Offset = "0x24BFE84", VA = "0x24C3E84")]
	private float SqrDistanceToSegment(Vector2 v, Vector2 w, Vector2 p)
	{
		return default;
	}

	[Token(Token = "0x6000DAF")]
	private List<T> GetTempList<T>(ref List<T> list)
	{
		return null;
	}

	[Token(Token = "0x6000DB0")]
	private Dictionary<P, Q> GetTempDictionary<P, Q>(ref Dictionary<P, Q> dict)
	{
		return null;
	}

	[Token(Token = "0x6000DB1")]
	[Address(RVA = "0x24C3EFC", Offset = "0x24BFEFC", VA = "0x24C3EFC")]
	private void ComputeRouteMatrix(int groupMask)
	{
	}

	[Token(Token = "0x6000DB2")]
	[Address(RVA = "0x24C4114", Offset = "0x24C0114", VA = "0x24C4114")]
	private List<PFClosedNode> FindPathFast(int tileStartIndex, int tileEndIndex)
	{
		return null;
	}

	[Token(Token = "0x6000DB3")]
	[Address(RVA = "0x24C4788", Offset = "0x24C0788", VA = "0x24C4788")]
	private void LoadRampColors(Texture2D rampColors)
	{
	}

	[Token(Token = "0x6000DB4")]
	[Address(RVA = "0x24C48F0", Offset = "0x24C08F0", VA = "0x24C48F0")]
	private Vector3 GetSpherePointFromLatLon(float lat, float lon)
	{
		return default;
	}

	[Token(Token = "0x6000DEF")]
	[Address(RVA = "0x24C50EC", Offset = "0x24C10EC", VA = "0x24C50EC")]
	public static Hexasphere GetInstance(string gameObjectName)
	{
		return null;
	}

	[Token(Token = "0x6000E28")]
	[Address(RVA = "0x24C5FA0", Offset = "0x24C1FA0", VA = "0x24C5FA0")]
	public void FlyTo(int destinationTileIndex, [Optional] Vector3 offset)
	{
	}

	[Token(Token = "0x6000E29")]
	[Address(RVA = "0x24C5FC0", Offset = "0x24C1FC0", VA = "0x24C5FC0")]
	public void FlyTo(int destinationTileIndex, float duration, [Optional] Vector3 offset)
	{
	}

	[Token(Token = "0x6000E2A")]
	[Address(RVA = "0x24C6348", Offset = "0x24C2348", VA = "0x24C6348")]
	[IteratorStateMachine(typeof(_003CFlyToSync_003Ed__428))]
	public IEnumerator FlyToSync(int destinationTileIndex, float duration, [Optional] Vector3 offset)
	{
		return null;
	}

	[Token(Token = "0x6000E2B")]
	[Address(RVA = "0x24C6024", Offset = "0x24C2024", VA = "0x24C6024")]
	public void FlyTo(Vector3 destination, float duration, [Optional] Vector3 offset)
	{
	}

	[Token(Token = "0x6000E35")]
	[Address(RVA = "0x24C64B8", Offset = "0x24C24B8", VA = "0x24C64B8")]
	public int FindPath(int tileIndexStart, int tileIndexEnd, List<int> indices, int searchLimit = 0, int groupMask = -1, bool ignoreTileCanCross = false)
	{
		return default;
	}

	[Token(Token = "0x6000E36")]
	[Address(RVA = "0x24C6710", Offset = "0x24C2710", VA = "0x24C6710")]
	public List<int> FindPath(int tileIndexStart, int tileIndexEnd, int searchLimit = 0, int groupMask = -1, bool ignoreTileCanCross = false)
	{
		return null;
	}

	[Token(Token = "0x6000E37")]
	[Address(RVA = "0x24C67D4", Offset = "0x24C27D4", VA = "0x24C67D4")]
	public int GetTileIndex(Tile tile)
	{
		return default;
	}

	[Token(Token = "0x6000E38")]
	[Address(RVA = "0x24BB980", Offset = "0x24B7980", VA = "0x24BB980")]
	public bool SetTileMaterial(int tileIndex, Material mat, bool temporary = false)
	{
		return default;
	}

	[Token(Token = "0x6000E39")]
	[Address(RVA = "0x24C6800", Offset = "0x24C2800", VA = "0x24C6800")]
	public bool SetTileColor(int tileIndex, Color color, bool temporary = false)
	{
		return default;
	}

	[Token(Token = "0x6000E3A")]
	[Address(RVA = "0x24C6840", Offset = "0x24C2840", VA = "0x24C6840")]
	public void SetTileColor(List<int> tileIndices, Color color, bool temporary = false)
	{
	}

	[Token(Token = "0x6000E3B")]
	[Address(RVA = "0x24C6998", Offset = "0x24C2998", VA = "0x24C6998")]
	public bool SetTileTexture(int tileIndex, Texture2D texture, bool temporary = false)
	{
		return default;
	}

	[Token(Token = "0x6000E3C")]
	[Address(RVA = "0x24C69F8", Offset = "0x24C29F8", VA = "0x24C69F8")]
	public bool SetTileTexture(int tileIndex, Texture2D texture, Color tint, bool temporary = false)
	{
		return default;
	}

	[Token(Token = "0x6000E3D")]
	[Address(RVA = "0x24C6A38", Offset = "0x24C2A38", VA = "0x24C6A38")]
	public bool SetTileTexture(int tileIndex, int textureIndex, Color tint, bool temporary = false)
	{
		return default;
	}

	[Token(Token = "0x6000E3E")]
	[Address(RVA = "0x24C6AA4", Offset = "0x24C2AA4", VA = "0x24C6AA4")]
	public bool SetTileTextureRotation(int tileIndex, float rotation)
	{
		return default;
	}

	[Token(Token = "0x6000E3F")]
	[Address(RVA = "0x24C6C3C", Offset = "0x24C2C3C", VA = "0x24C6C3C")]
	public float GetTileTextureRotation(int tileIndex)
	{
		return default;
	}

	[Token(Token = "0x6000E40")]
	[Address(RVA = "0x24C6C80", Offset = "0x24C2C80", VA = "0x24C6C80")]
	public float GetTileVertex0Angle(int tileIndex, bool useVertexPoints = false)
	{
		return default;
	}

	[Token(Token = "0x6000E41")]
	[Address(RVA = "0x24C705C", Offset = "0x24C305C", VA = "0x24C705C")]
	public bool SetTileTextureRotationToNorth(int tileIndex)
	{
		return default;
	}

	[Token(Token = "0x6000E42")]
	[Address(RVA = "0x24C70D4", Offset = "0x24C30D4", VA = "0x24C70D4")]
	public int GetTileTextureIndex(int tileIndex)
	{
		return default;
	}

	[Token(Token = "0x6000E43")]
	[Address(RVA = "0x24C7264", Offset = "0x24C3264", VA = "0x24C7264")]
	public bool SetTileCanCross(int tileIndex, bool canCross)
	{
		return default;
	}

	[Token(Token = "0x6000E44")]
	[Address(RVA = "0x24C72BC", Offset = "0x24C32BC", VA = "0x24C72BC")]
	public bool SetTileCrossCost(int tileIndex, float crossCost)
	{
		return default;
	}

	[Token(Token = "0x6000E45")]
	[Address(RVA = "0x24C7310", Offset = "0x24C3310", VA = "0x24C7310")]
	public float GetTileCrossCost(int tileIndex)
	{
		return default;
	}

	[Token(Token = "0x6000E46")]
	[Address(RVA = "0x24C7354", Offset = "0x24C3354", VA = "0x24C7354")]
	public bool SetTileGroup(int tileIndex, int group)
	{
		return default;
	}

	[Token(Token = "0x6000E47")]
	[Address(RVA = "0x24C73A8", Offset = "0x24C33A8", VA = "0x24C73A8")]
	public int GetTileGroup(int tileIndex)
	{
		return default;
	}

	[Token(Token = "0x6000E48")]
	[Address(RVA = "0x24C73F0", Offset = "0x24C33F0", VA = "0x24C73F0")]
	public bool SetTileExtrudeAmount(int tileIndex, float extrudeAmount)
	{
		return default;
	}

	[Token(Token = "0x6000E49")]
	[Address(RVA = "0x24C76A8", Offset = "0x24C36A8", VA = "0x24C76A8")]
	public bool SetTileVertexElevation(int tileIndex, int vertexIndex, float elevation)
	{
		return default;
	}

	[Token(Token = "0x6000E4A")]
	[Address(RVA = "0x24C7728", Offset = "0x24C3728", VA = "0x24C7728")]
	public float GetTileVertexElevation(int tileIndex, int vertexIndex)
	{
		return default;
	}

	[Token(Token = "0x6000E4B")]
	[Address(RVA = "0x24C7790", Offset = "0x24C3790", VA = "0x24C7790")]
	public void SetTileExtrudeAmount(Tile[] tiles, float extrudeAmount)
	{
	}

	[Token(Token = "0x6000E4C")]
	[Address(RVA = "0x24C7A88", Offset = "0x24C3A88", VA = "0x24C7A88")]
	public void SetTileExtrudeAmount(List<int> tileIndices, float extrudeAmount)
	{
	}

	[Token(Token = "0x6000E4D")]
	[Address(RVA = "0x24C7DC4", Offset = "0x24C3DC4", VA = "0x24C7DC4")]
	public void SetTileExtrudeAmount(List<Tile> tiles, float extrudeAmount)
	{
	}

	[Token(Token = "0x6000E4E")]
	[Address(RVA = "0x24C7E3C", Offset = "0x24C3E3C", VA = "0x24C7E3C")]
	public bool SetTileTag(int tileIndex, string tag)
	{
		return default;
	}

	[Token(Token = "0x6000E4F")]
	[Address(RVA = "0x24C7E88", Offset = "0x24C3E88", VA = "0x24C7E88")]
	public bool SetTileTag(int tileIndex, int tag)
	{
		return default;
	}

	[Token(Token = "0x6000E50")]
	[Address(RVA = "0x24C7ED4", Offset = "0x24C3ED4", VA = "0x24C7ED4")]
	public string GetTileTag(int tileIndex)
	{
		return null;
	}

	[Token(Token = "0x6000E51")]
	[Address(RVA = "0x24C7F1C", Offset = "0x24C3F1C", VA = "0x24C7F1C")]
	public int GetTileTagInt(int tileIndex)
	{
		return default;
	}

	[Token(Token = "0x6000E52")]
	[Address(RVA = "0x24C7F64", Offset = "0x24C3F64", VA = "0x24C7F64")]
	public void ClearTilesExtrusion()
	{
	}

	[Token(Token = "0x6000E53")]
	[Address(RVA = "0x24C7F74", Offset = "0x24C3F74", VA = "0x24C7F74")]
	public bool GetTileCanCross(int tileIndex)
	{
		return default;
	}

	[Token(Token = "0x6000E54")]
	[Address(RVA = "0x24C7FC4", Offset = "0x24C3FC4", VA = "0x24C7FC4")]
	public Color GetTileColor(int tileIndex, bool ignoreTemporaryColor = false)
	{
		return default;
	}

	[Token(Token = "0x6000E55")]
	[Address(RVA = "0x24C80C4", Offset = "0x24C40C4", VA = "0x24C80C4")]
	public float GetTileExtrudeAmount(int tileIndex)
	{
		return default;
	}

	[Token(Token = "0x6000E56")]
	[Address(RVA = "0x24C8108", Offset = "0x24C4108", VA = "0x24C8108")]
	public int[] GetTileNeighbours(int tileIndex)
	{
		return null;
	}

	[Token(Token = "0x6000E57")]
	[Address(RVA = "0x24C8158", Offset = "0x24C4158", VA = "0x24C8158")]
	public Tile[] GetTileNeighboursTiles(int tileIndex)
	{
		return null;
	}

	[Token(Token = "0x6000E58")]
	[Address(RVA = "0x24C81A8", Offset = "0x24C41A8", VA = "0x24C81A8")]
	public int GetTileAtPolarOpposite(int tileIndex)
	{
		return default;
	}

	[Token(Token = "0x6000E59")]
	[Address(RVA = "0x24C8208", Offset = "0x24C4208", VA = "0x24C8208")]
	public List<int> GetTilesWithinDistance(int tileIndex, float distance, bool worldSpace = false)
	{
		return null;
	}

	[Token(Token = "0x6000E5A")]
	[Address(RVA = "0x24C87B8", Offset = "0x24C47B8", VA = "0x24C87B8")]
	public List<int> GetTilesWithinDistance(int tileIndex, float distance, bool worldSpace, Func<int, bool> criteria)
	{
		return null;
	}

	[Token(Token = "0x6000E5B")]
	[Address(RVA = "0x24C8964", Offset = "0x24C4964", VA = "0x24C8964")]
	public List<int> GetTilesWithinSteps(int tileIndex, int maxSteps)
	{
		return null;
	}

	[Token(Token = "0x6000E5C")]
	[Address(RVA = "0x24C8CD8", Offset = "0x24C4CD8", VA = "0x24C8CD8")]
	public List<int> GetTilesWithinSteps(int tileIndex, int maxSteps, Func<int, bool> criteria)
	{
		return null;
	}

	[Token(Token = "0x6000E5D")]
	[Address(RVA = "0x24C8E74", Offset = "0x24C4E74", VA = "0x24C8E74")]
	public int GetTilesWithinSteps(int tileIndex, int minSteps, int maxSteps, List<int> results)
	{
		return default;
	}

	[Token(Token = "0x6000E5E")]
	[Address(RVA = "0x24C9298", Offset = "0x24C5298", VA = "0x24C9298")]
	public List<int> GetTilesWithinSteps(int tileIndex, int minSteps, int maxSteps)
	{
		return null;
	}

	[Token(Token = "0x6000E5F")]
	[Address(RVA = "0x24C9344", Offset = "0x24C5344", VA = "0x24C9344")]
	public List<int> GetTilesWithinSteps(int tileIndex, int minSteps, int maxSteps, Func<int, bool> criteria)
	{
		return null;
	}

	[Token(Token = "0x6000E60")]
	[Address(RVA = "0x24C94E8", Offset = "0x24C54E8", VA = "0x24C94E8")]
	public List<int> GetTilesWithinTwoTiles(int tileIndex1, int tileIndex2)
	{
		return null;
	}

	[Token(Token = "0x6000E61")]
	[Address(RVA = "0x24C94FC", Offset = "0x24C54FC", VA = "0x24C94FC")]
	public void ClearTile(int tileIndex, bool clearTemporaryColor = false, bool clearAllColors = true, bool clearObstacles = true)
	{
	}

	[Token(Token = "0x6000E62")]
	[Address(RVA = "0x24C974C", Offset = "0x24C574C", VA = "0x24C974C")]
	public void ClearTiles(bool clearTemporaryColors = false, bool clearAllColors = true, bool clearObstacles = true)
	{
	}

	[Token(Token = "0x6000E63")]
	[Address(RVA = "0x24C97C0", Offset = "0x24C57C0", VA = "0x24C97C0")]
	public void DestroyTile(int tileIndex)
	{
	}

	[Token(Token = "0x6000E64")]
	[Address(RVA = "0x24C99B0", Offset = "0x24C59B0", VA = "0x24C99B0")]
	public bool ToggleTile(int tileIndex, bool visible)
	{
		return default;
	}

	[Token(Token = "0x6000E65")]
	[Address(RVA = "0x24C9A14", Offset = "0x24C5A14", VA = "0x24C9A14")]
	public bool HideTile(int tileIndex)
	{
		return default;
	}

	[Token(Token = "0x6000E66")]
	[Address(RVA = "0x24C9A70", Offset = "0x24C5A70", VA = "0x24C9A70")]
	public bool ShowTile(int tileIndex)
	{
		return default;
	}

	[Token(Token = "0x6000E67")]
	[Address(RVA = "0x24C8658", Offset = "0x24C4658", VA = "0x24C8658")]
	public Vector3 GetTileCenter(int tileIndex, bool worldSpace = true, bool includeExtrusion = true, bool fitToSphere = true)
	{
		return default;
	}

	[Token(Token = "0x6000E68")]
	[Address(RVA = "0x24C9AD0", Offset = "0x24C5AD0", VA = "0x24C9AD0")]
	public Vector3 GetTileVertexPosition(int tileIndex, int vertexIndex, bool worldSpace = false, bool includeExtrusion = false)
	{
		return default;
	}

	[Token(Token = "0x6000E69")]
	[Address(RVA = "0x24C9C50", Offset = "0x24C5C50", VA = "0x24C9C50")]
	public Vector2 GetTileLatLon(int tileIndex)
	{
		return default;
	}

	[Token(Token = "0x6000E6A")]
	[Address(RVA = "0x24C9D28", Offset = "0x24C5D28", VA = "0x24C9D28")]
	public Vector2 GetTileVertexLatLon(int tileIndex, int vertexIndex)
	{
		return default;
	}

	[Token(Token = "0x6000E6B")]
	[Address(RVA = "0x24C9E5C", Offset = "0x24C5E5C", VA = "0x24C9E5C")]
	public Vector2 GetTileUV(int tileIndex)
	{
		return default;
	}

	[Token(Token = "0x6000E6C")]
	[Address(RVA = "0x24C9F3C", Offset = "0x24C5F3C", VA = "0x24C9F3C")]
	public int GetTileAtUV(Vector2 uv)
	{
		return default;
	}

	[Token(Token = "0x6000E6D")]
	[Address(RVA = "0x24C9FF8", Offset = "0x24C5FF8", VA = "0x24C9FF8")]
	public int GetTileAtPos(Vector3 worldPosition)
	{
		return default;
	}

	[Token(Token = "0x6000E6E")]
	[Address(RVA = "0x24C9FF0", Offset = "0x24C5FF0", VA = "0x24C9FF0")]
	public int GetTileAtLocalPos(Vector3 localPosition)
	{
		return default;
	}

	[Token(Token = "0x6000E6F")]
	[Address(RVA = "0x24CA074", Offset = "0x24C6074", VA = "0x24CA074")]
	public string GetTilesConfigurationData()
	{
		return null;
	}

	[Token(Token = "0x6000E70")]
	[Address(RVA = "0x24CA2DC", Offset = "0x24C62DC", VA = "0x24CA2DC")]
	public void SetTilesConfigurationData(string json)
	{
	}

	[Token(Token = "0x6000E71")]
	[Address(RVA = "0x24CA3E8", Offset = "0x24C63E8", VA = "0x24CA3E8")]
	public bool IsTileVisibleFromCamera(int tileIndex, Camera cam)
	{
		return default;
	}

	[Token(Token = "0x6000E72")]
	[Address(RVA = "0x24CA6E0", Offset = "0x24C66E0", VA = "0x24CA6E0")]
	public void ApplyHeightMap(Texture2D heightMap, Texture2D waterMask, [Optional] Texture2D rampColors, bool replaceColors = true)
	{
	}

	[Token(Token = "0x6000E73")]
	[Address(RVA = "0x24CAA6C", Offset = "0x24C6A6C", VA = "0x24CAA6C")]
	public void ApplyHeightMap(Texture2D heightMap, [Optional][DefaultParameterValue(0.1f)] float seaLevel, [Optional] Texture2D rampColors, bool replaceColors = true)
	{
	}

	[Token(Token = "0x6000E74")]
	[Address(RVA = "0x24CA7EC", Offset = "0x24C67EC", VA = "0x24CA7EC")]
	public void UpdateHeightMap(bool replaceColors, float seaLevel = 0.1f)
	{
	}

	[Token(Token = "0x6000E75")]
	[Address(RVA = "0x24CAB0C", Offset = "0x24C6B0C", VA = "0x24CAB0C")]
	public void ApplyHeightMapToVertices(Texture2D heightMap, float elevationMultipler = 1f)
	{
	}

	[Token(Token = "0x6000E76")]
	[Address(RVA = "0x24CAD70", Offset = "0x24C6D70", VA = "0x24CAD70")]
	public void ApplyColors(Texture2D textureWithColors)
	{
	}

	[Token(Token = "0x6000E77")]
	[Address(RVA = "0x24C6EE0", Offset = "0x24C2EE0", VA = "0x24C6EE0")]
	public float SignedAngle(Vector3 from, Vector3 to, Vector3 axis)
	{
		return default;
	}

	[Token(Token = "0x6000E78")]
	[Address(RVA = "0x24CAFE0", Offset = "0x24C6FE0", VA = "0x24CAFE0")]
	public void ParentAndAlignToTile(DecorationObject @do, int tileIndex, float altitude = 0f, bool snapRotationToVertex0 = false, bool adjustScale = true, float scaleRatio = 1f, bool fitToSphereSurface = true, bool useVertexPoints = false, float scaleOffset = 1f)
	{
	}

	[Token(Token = "0x6000E79")]
	[Address(RVA = "0x24CB98C", Offset = "0x24C798C", VA = "0x24CB98C")]
	public Hexasphere()
	{
	}
}
