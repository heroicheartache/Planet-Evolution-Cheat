using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000066")]
public class LTGUI
{
	[Token(Token = "0x2000067")]
	public enum Element_Type
	{
		[Token(Token = "0x4000298")]
		Texture,
		[Token(Token = "0x4000299")]
		Label
	}

	[Token(Token = "0x400028B")]
	[FieldOffset(Offset = "0x0")]
	public static int RECT_LEVELS;

	[Token(Token = "0x400028C")]
	[FieldOffset(Offset = "0x4")]
	public static int RECTS_PER_LEVEL;

	[Token(Token = "0x400028D")]
	[FieldOffset(Offset = "0x8")]
	public static int BUTTONS_MAX;

	[Token(Token = "0x400028E")]
	[FieldOffset(Offset = "0x10")]
	private static LTRect[] levels;

	[Token(Token = "0x400028F")]
	[FieldOffset(Offset = "0x18")]
	private static int[] levelDepths;

	[Token(Token = "0x4000290")]
	[FieldOffset(Offset = "0x20")]
	private static Rect[] buttons;

	[Token(Token = "0x4000291")]
	[FieldOffset(Offset = "0x28")]
	private static int[] buttonLevels;

	[Token(Token = "0x4000292")]
	[FieldOffset(Offset = "0x30")]
	private static int[] buttonLastFrame;

	[Token(Token = "0x4000293")]
	[FieldOffset(Offset = "0x38")]
	private static LTRect r;

	[Token(Token = "0x4000294")]
	[FieldOffset(Offset = "0x40")]
	private static Color color;

	[Token(Token = "0x4000295")]
	[FieldOffset(Offset = "0x50")]
	private static bool isGUIEnabled;

	[Token(Token = "0x4000296")]
	[FieldOffset(Offset = "0x54")]
	private static int global_counter;

	[Token(Token = "0x6000408")]
	[Address(RVA = "0x2428410", Offset = "0x2424410", VA = "0x2428410")]
	public static void init()
	{
	}

	[Token(Token = "0x6000409")]
	[Address(RVA = "0x24284E8", Offset = "0x24244E8", VA = "0x24284E8")]
	public static void initRectCheck()
	{
	}

	[Token(Token = "0x600040A")]
	[Address(RVA = "0x242864C", Offset = "0x242464C", VA = "0x242864C")]
	public static void reset()
	{
	}

	[Token(Token = "0x600040B")]
	[Address(RVA = "0x242879C", Offset = "0x242479C", VA = "0x242879C")]
	public static void update(int updateLevel)
	{
	}

	[Token(Token = "0x600040C")]
	[Address(RVA = "0x2429068", Offset = "0x2425068", VA = "0x2429068")]
	public static bool checkOnScreen(Rect rect)
	{
		return default;
	}

	[Token(Token = "0x600040D")]
	[Address(RVA = "0x242911C", Offset = "0x242511C", VA = "0x242911C")]
	public static void destroy(int id)
	{
	}

	[Token(Token = "0x600040E")]
	[Address(RVA = "0x2429264", Offset = "0x2425264", VA = "0x2429264")]
	public static void destroyAll(int depth)
	{
	}

	[Token(Token = "0x600040F")]
	[Address(RVA = "0x2429340", Offset = "0x2425340", VA = "0x2429340")]
	public static LTRect label(Rect rect, string label, int depth)
	{
		return null;
	}

	[Token(Token = "0x6000410")]
	[Address(RVA = "0x2429408", Offset = "0x2425408", VA = "0x2429408")]
	public static LTRect label(LTRect rect, string label, int depth)
	{
		return null;
	}

	[Token(Token = "0x6000411")]
	[Address(RVA = "0x2429820", Offset = "0x2425820", VA = "0x2429820")]
	public static LTRect texture(Rect rect, Texture texture, int depth)
	{
		return null;
	}

	[Token(Token = "0x6000412")]
	[Address(RVA = "0x24298E8", Offset = "0x24258E8", VA = "0x24298E8")]
	public static LTRect texture(LTRect rect, Texture texture, int depth)
	{
		return null;
	}

	[Token(Token = "0x6000413")]
	[Address(RVA = "0x242948C", Offset = "0x242548C", VA = "0x242948C")]
	public static LTRect element(LTRect rect, int depth)
	{
		return null;
	}

	[Token(Token = "0x6000414")]
	[Address(RVA = "0x2429968", Offset = "0x2425968", VA = "0x2429968")]
	public static bool hasNoOverlap(Rect rect, int depth)
	{
		return default;
	}

	[Token(Token = "0x6000415")]
	[Address(RVA = "0x2429C40", Offset = "0x2425C40", VA = "0x2429C40")]
	public static bool pressedWithinRect(Rect rect)
	{
		return default;
	}

	[Token(Token = "0x6000416")]
	[Address(RVA = "0x2429DE4", Offset = "0x2425DE4", VA = "0x2429DE4")]
	public static bool checkWithinRect(Vector2 vec2, Rect rect)
	{
		return default;
	}

	[Token(Token = "0x6000417")]
	[Address(RVA = "0x2429D6C", Offset = "0x2425D6C", VA = "0x2429D6C")]
	public static Vector2 firstTouch()
	{
		return default;
	}

	[Token(Token = "0x6000418")]
	[Address(RVA = "0x2429EE0", Offset = "0x2425EE0", VA = "0x2429EE0")]
	public LTGUI()
	{
	}
}
