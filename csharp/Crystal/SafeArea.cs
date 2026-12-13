using Il2CppDummyDll;
using UnityEngine;

namespace Crystal;

[Token(Token = "0x200036B")]
public class SafeArea : MonoBehaviour
{
	[Token(Token = "0x200036C")]
	public enum SimDevice
	{
		[Token(Token = "0x400157F")]
		None,
		[Token(Token = "0x4001580")]
		iPhoneX,
		[Token(Token = "0x4001581")]
		iPhoneXsMax,
		[Token(Token = "0x4001582")]
		Pixel3XL_LSL,
		[Token(Token = "0x4001583")]
		Pixel3XL_LSR,
		[Token(Token = "0x4001584")]
		GALAXY_A51,
		[Token(Token = "0x4001585")]
		MyTest
	}

	[Token(Token = "0x400156E")]
	[FieldOffset(Offset = "0x0")]
	public static SimDevice Sim;

	[Token(Token = "0x400156F")]
	[FieldOffset(Offset = "0x8")]
	private static Rect[] NSA_iPhoneX;

	[Token(Token = "0x4001570")]
	[FieldOffset(Offset = "0x10")]
	private static Rect[] NSA_iPhoneXsMax;

	[Token(Token = "0x4001571")]
	[FieldOffset(Offset = "0x18")]
	private static Rect[] NSA_Pixel3XL_LSL;

	[Token(Token = "0x4001572")]
	[FieldOffset(Offset = "0x20")]
	private static Rect[] NSA_Pixel3XL_LSR;

	[Token(Token = "0x4001573")]
	[FieldOffset(Offset = "0x28")]
	private static Rect[] NSA_GalaxyA51;

	[Token(Token = "0x4001574")]
	[FieldOffset(Offset = "0x30")]
	private static Rect MyTestRect;

	[Token(Token = "0x4001575")]
	[FieldOffset(Offset = "0x40")]
	public static Rect TheSafeArea;

	[Token(Token = "0x4001576")]
	[FieldOffset(Offset = "0x20")]
	public bool FirstRefreshed;

	[Token(Token = "0x4001577")]
	[FieldOffset(Offset = "0x28")]
	private RectTransform Panel;

	[Token(Token = "0x4001578")]
	[FieldOffset(Offset = "0x30")]
	private Rect LastSafeArea;

	[Token(Token = "0x4001579")]
	[FieldOffset(Offset = "0x40")]
	private Vector2Int LastScreenSize;

	[Token(Token = "0x400157A")]
	[FieldOffset(Offset = "0x48")]
	private ScreenOrientation LastOrientation;

	[Token(Token = "0x400157B")]
	[FieldOffset(Offset = "0x4C")]
	[SerializeField]
	private bool ConformX;

	[Token(Token = "0x400157C")]
	[FieldOffset(Offset = "0x4D")]
	[SerializeField]
	private bool ConformY;

	[Token(Token = "0x400157D")]
	[FieldOffset(Offset = "0x4E")]
	[SerializeField]
	private bool Logging;

	[Token(Token = "0x6001D32")]
	[Address(RVA = "0x242637C", Offset = "0x242237C", VA = "0x242637C")]
	private void Start()
	{
	}

	[Token(Token = "0x6001D33")]
	[Address(RVA = "0x2426684", Offset = "0x2422684", VA = "0x2426684")]
	public void OnScreenSafeAreaChanged()
	{
	}

	[Token(Token = "0x6001D34")]
	[Address(RVA = "0x24264E4", Offset = "0x24224E4", VA = "0x24264E4")]
	private void Refresh()
	{
	}

	[Token(Token = "0x6001D35")]
	[Address(RVA = "0x242668C", Offset = "0x242268C", VA = "0x242668C")]
	private static Rect GetSafeArea()
	{
		return default;
	}

	[Token(Token = "0x6001D36")]
	[Address(RVA = "0x2426A54", Offset = "0x2422A54", VA = "0x2426A54")]
	private void ApplySafeArea(Rect r)
	{
	}

	[Token(Token = "0x6001D37")]
	[Address(RVA = "0x24270C8", Offset = "0x24230C8", VA = "0x24270C8")]
	public SafeArea()
	{
	}
}
