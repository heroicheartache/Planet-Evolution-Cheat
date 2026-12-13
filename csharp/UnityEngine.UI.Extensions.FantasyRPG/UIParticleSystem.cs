using Il2CppDummyDll;

namespace UnityEngine.UI.Extensions.FantasyRPG;

[Token(Token = "0x2000225")]
[ExecuteInEditMode]
[RequireComponent(typeof(CanvasRenderer), typeof(ParticleSystem))]
public class UIParticleSystem : MaskableGraphic
{
	[Token(Token = "0x4000C07")]
	[FieldOffset(Offset = "0xD8")]
	public bool fixedTime;

	[Token(Token = "0x4000C08")]
	[FieldOffset(Offset = "0xD9")]
	public bool use3dRotation;

	[Token(Token = "0x4000C09")]
	[FieldOffset(Offset = "0xE0")]
	private Transform _transform;

	[Token(Token = "0x4000C0A")]
	[FieldOffset(Offset = "0xE8")]
	private ParticleSystem pSystem;

	[Token(Token = "0x4000C0B")]
	[FieldOffset(Offset = "0xF0")]
	private ParticleSystem.Particle[] particles;

	[Token(Token = "0x4000C0C")]
	[FieldOffset(Offset = "0xF8")]
	private UIVertex[] _quad;

	[Token(Token = "0x4000C0D")]
	[FieldOffset(Offset = "0x100")]
	private Vector4 imageUV;

	[Token(Token = "0x4000C0E")]
	[FieldOffset(Offset = "0x110")]
	private ParticleSystem.TextureSheetAnimationModule textureSheetAnimation;

	[Token(Token = "0x4000C0F")]
	[FieldOffset(Offset = "0x118")]
	private int textureSheetAnimationFrames;

	[Token(Token = "0x4000C10")]
	[FieldOffset(Offset = "0x11C")]
	private Vector2 textureSheetAnimationFrameSize;

	[Token(Token = "0x4000C11")]
	[FieldOffset(Offset = "0x128")]
	private ParticleSystemRenderer pRenderer;

	[Token(Token = "0x4000C12")]
	[FieldOffset(Offset = "0x130")]
	private bool isInitialised;

	[Token(Token = "0x4000C13")]
	[FieldOffset(Offset = "0x138")]
	private Material currentMaterial;

	[Token(Token = "0x4000C14")]
	[FieldOffset(Offset = "0x140")]
	private Texture currentTexture;

	[Token(Token = "0x4000C15")]
	[FieldOffset(Offset = "0x148")]
	private ParticleSystem.MainModule mainModule;

	[Token(Token = "0x170001AC")]
	public override Texture mainTexture
	{
		[Token(Token = "0x6000F19")]
		[Address(RVA = "0x21F054C", Offset = "0x21EC54C", VA = "0x21F054C", Slot = "35")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000F1A")]
	[Address(RVA = "0x21F0558", Offset = "0x21EC558", VA = "0x21F0558")]
	protected bool Initialize()
	{
		return default;
	}

	[Token(Token = "0x6000F1B")]
	[Address(RVA = "0x21F09F8", Offset = "0x21EC9F8", VA = "0x21F09F8", Slot = "4")]
	protected override void Awake()
	{
	}

	[Token(Token = "0x6000F1C")]
	[Address(RVA = "0x21F0A3C", Offset = "0x21ECA3C", VA = "0x21F0A3C", Slot = "44")]
	protected override void OnPopulateMesh(VertexHelper vh)
	{
	}

	[Token(Token = "0x6000F1D")]
	[Address(RVA = "0x21F15D0", Offset = "0x21ED5D0", VA = "0x21F15D0")]
	private void Update()
	{
	}

	[Token(Token = "0x6000F1E")]
	[Address(RVA = "0x21F17E8", Offset = "0x21ED7E8", VA = "0x21F17E8")]
	private void LateUpdate()
	{
	}

	[Token(Token = "0x6000F1F")]
	[Address(RVA = "0x21F1A68", Offset = "0x21EDA68", VA = "0x21F1A68", Slot = "8")]
	protected override void OnDestroy()
	{
	}

	[Token(Token = "0x6000F20")]
	[Address(RVA = "0x21F1A74", Offset = "0x21EDA74", VA = "0x21F1A74")]
	public void StartParticleEmission()
	{
	}

	[Token(Token = "0x6000F21")]
	[Address(RVA = "0x21F1A94", Offset = "0x21EDA94", VA = "0x21F1A94")]
	public void StopParticleEmission()
	{
	}

	[Token(Token = "0x6000F22")]
	[Address(RVA = "0x21F1ABC", Offset = "0x21EDABC", VA = "0x21F1ABC")]
	public void PauseParticleEmission()
	{
	}

	[Token(Token = "0x6000F23")]
	[Address(RVA = "0x21F1AE4", Offset = "0x21EDAE4", VA = "0x21F1AE4")]
	public UIParticleSystem()
	{
	}
}
