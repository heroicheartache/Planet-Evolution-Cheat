using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000094")]
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class CameraFit : MonoBehaviour
{
	[Token(Token = "0x2000095")]
	public enum CameraType
	{
		[Token(Token = "0x4000383")]
		Orthographic,
		[Token(Token = "0x4000384")]
		Perspective
	}

	[Token(Token = "0x2000096")]
	public enum Mode
	{
		[Token(Token = "0x4000386")]
		FixedHeight,
		[Token(Token = "0x4000387")]
		FixedWidth,
		[Token(Token = "0x4000388")]
		Dynamic
	}

	[Token(Token = "0x2000097")]
	public enum VecticalSnapMode
	{
		[Token(Token = "0x400038A")]
		Top,
		[Token(Token = "0x400038B")]
		Middle,
		[Token(Token = "0x400038C")]
		Bottom
	}

	[Token(Token = "0x2000098")]
	public enum HorizontalSnapMode
	{
		[Token(Token = "0x400038E")]
		Left,
		[Token(Token = "0x400038F")]
		Center,
		[Token(Token = "0x4000390")]
		Right
	}

	[Token(Token = "0x400036C")]
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	private CameraType _ct;

	[Token(Token = "0x400036D")]
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	private Mode _adjustMode;

	[Token(Token = "0x400036E")]
	[FieldOffset(Offset = "0x28")]
	private Mode _prevMode;

	[Token(Token = "0x400036F")]
	[FieldOffset(Offset = "0x2C")]
	[SerializeField]
	private VecticalSnapMode _verticalSnapMode;

	[Token(Token = "0x4000370")]
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	private HorizontalSnapMode _horizontalSnapMode;

	[Token(Token = "0x4000371")]
	[FieldOffset(Offset = "0x34")]
	private float _prevWidth;

	[Token(Token = "0x4000372")]
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	private float _mainAreaWidth;

	[Token(Token = "0x4000373")]
	[FieldOffset(Offset = "0x3C")]
	private float _prevHeight;

	[Token(Token = "0x4000374")]
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	private float _mainAreaHeight;

	[Token(Token = "0x4000375")]
	[FieldOffset(Offset = "0x48")]
	private Camera _aspectCamera;

	[Token(Token = "0x4000376")]
	[FieldOffset(Offset = "0x50")]
	private float _prevVFOV;

	[Token(Token = "0x4000377")]
	[FieldOffset(Offset = "0x54")]
	[SerializeField]
	[Range(1f, 179f)]
	private float _verticalFOV;

	[Token(Token = "0x4000378")]
	[FieldOffset(Offset = "0x58")]
	private float _prevHFOV;

	[Token(Token = "0x4000379")]
	[FieldOffset(Offset = "0x5C")]
	[SerializeField]
	[Range(1f, 179f)]
	private float _horizontalFOV;

	[Token(Token = "0x400037A")]
	[FieldOffset(Offset = "0x60")]
	private float _prevVSize;

	[Token(Token = "0x400037B")]
	[FieldOffset(Offset = "0x64")]
	[SerializeField]
	private float _verticalSize;

	[Token(Token = "0x400037C")]
	[FieldOffset(Offset = "0x68")]
	private float _prevHSize;

	[Token(Token = "0x400037D")]
	[FieldOffset(Offset = "0x6C")]
	[SerializeField]
	private float _horizontalSize;

	[Token(Token = "0x400037E")]
	[FieldOffset(Offset = "0x70")]
	private float _cameraPrevSize;

	[Token(Token = "0x400037F")]
	[FieldOffset(Offset = "0x74")]
	private float _cameraPrevFOV;

	[Token(Token = "0x4000380")]
	[FieldOffset(Offset = "0x78")]
	private float _cameraPrevPixelWidth;

	[Token(Token = "0x4000381")]
	[FieldOffset(Offset = "0x7C")]
	private float _cameraPrevPixelHeight;

	[Token(Token = "0x17000035")]
	public float mainAreaWidth
	{
		[Token(Token = "0x60005FF")]
		[Address(RVA = "0x243FBF0", Offset = "0x243BBF0", VA = "0x243FBF0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000600")]
		[Address(RVA = "0x243FBFC", Offset = "0x243BBFC", VA = "0x243FBFC")]
		set
		{
		}
	}

	[Token(Token = "0x17000036")]
	public float mainAreaHeight
	{
		[Token(Token = "0x6000601")]
		[Address(RVA = "0x243FD98", Offset = "0x243BD98", VA = "0x243FD98")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000602")]
		[Address(RVA = "0x243FDA4", Offset = "0x243BDA4", VA = "0x243FDA4")]
		set
		{
		}
	}

	[Token(Token = "0x17000037")]
	private float mainAreaAspectRatio
	{
		[Token(Token = "0x6000604")]
		[Address(RVA = "0x243FF5C", Offset = "0x243BF5C", VA = "0x243FF5C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000603")]
		[Address(RVA = "0x243FF38", Offset = "0x243BF38", VA = "0x243FF38")]
		set
		{
		}
	}

	[Token(Token = "0x17000038")]
	private float screenAspect
	{
		[Token(Token = "0x6000605")]
		[Address(RVA = "0x243FF70", Offset = "0x243BF70", VA = "0x243FF70")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000039")]
	public float verticalFOV
	{
		[Token(Token = "0x6000606")]
		[Address(RVA = "0x243FFC0", Offset = "0x243BFC0", VA = "0x243FFC0")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000607")]
		[Address(RVA = "0x243FC80", Offset = "0x243BC80", VA = "0x243FC80")]
		set
		{
		}
	}

	[Token(Token = "0x1700003A")]
	public float horizontalFOV
	{
		[Token(Token = "0x6000608")]
		[Address(RVA = "0x244018C", Offset = "0x243C18C", VA = "0x244018C")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000609")]
		[Address(RVA = "0x243FE28", Offset = "0x243BE28", VA = "0x243FE28")]
		set
		{
		}
	}

	[Token(Token = "0x1700003B")]
	public float verticalSize
	{
		[Token(Token = "0x600060A")]
		[Address(RVA = "0x2440198", Offset = "0x243C198", VA = "0x2440198")]
		get
		{
			return default;
		}
		[Token(Token = "0x600060B")]
		[Address(RVA = "0x243FC38", Offset = "0x243BC38", VA = "0x243FC38")]
		set
		{
		}
	}

	[Token(Token = "0x1700003C")]
	public float horizontalSize
	{
		[Token(Token = "0x600060C")]
		[Address(RVA = "0x24402C8", Offset = "0x243C2C8", VA = "0x24402C8")]
		get
		{
			return default;
		}
		[Token(Token = "0x600060D")]
		[Address(RVA = "0x243FDE0", Offset = "0x243BDE0", VA = "0x243FDE0")]
		set
		{
		}
	}

	[Token(Token = "0x600060E")]
	[Address(RVA = "0x24402D4", Offset = "0x243C2D4", VA = "0x24402D4")]
	public void Reset()
	{
	}

	[Token(Token = "0x600060F")]
	[Address(RVA = "0x24402DC", Offset = "0x243C2DC", VA = "0x24402DC")]
	private void ResetPublicFields()
	{
	}

	[Token(Token = "0x6000610")]
	[Address(RVA = "0x24403F0", Offset = "0x243C3F0", VA = "0x24403F0")]
	public void Awake()
	{
	}

	[Token(Token = "0x6000611")]
	[Address(RVA = "0x24404CC", Offset = "0x243C4CC", VA = "0x24404CC")]
	public void Start()
	{
	}

	[Token(Token = "0x6000612")]
	[Address(RVA = "0x243FFCC", Offset = "0x243BFCC", VA = "0x243FFCC")]
	private float AngleConversionByRatio(float degreeAngle, float ratio)
	{
		return default;
	}

	[Token(Token = "0x6000613")]
	[Address(RVA = "0x2440518", Offset = "0x243C518", VA = "0x2440518")]
	public void OnValidate()
	{
	}

	[Token(Token = "0x6000614")]
	[Address(RVA = "0x24404D4", Offset = "0x243C4D4", VA = "0x24404D4")]
	private void ChangeViewForCamera()
	{
	}

	[Token(Token = "0x6000615")]
	[Address(RVA = "0x24401A4", Offset = "0x243C1A4", VA = "0x24401A4")]
	private void ChangeViewForOrthographicCamera()
	{
	}

	[Token(Token = "0x6000616")]
	[Address(RVA = "0x244001C", Offset = "0x243C01C", VA = "0x244001C")]
	private void ChangeViewForPerspectiveCamera()
	{
	}

	[Token(Token = "0x6000617")]
	[Address(RVA = "0x24406F8", Offset = "0x243C6F8", VA = "0x24406F8")]
	private void SetScissorRectForAllModes(float aspectDifference, float aspectDifferenceInverted, Camera camera)
	{
	}

	[Token(Token = "0x6000618")]
	[Address(RVA = "0x2440934", Offset = "0x243C934", VA = "0x2440934")]
	private Matrix4x4 SetScissorRect(Rect targetScissor, Matrix4x4 initialCameraProjectionMatrix)
	{
		return default;
	}

	[Token(Token = "0x6000619")]
	[Address(RVA = "0x2440B80", Offset = "0x243CB80", VA = "0x2440B80")]
	public CameraFit()
	{
	}
}
