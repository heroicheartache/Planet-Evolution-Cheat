using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.SceneManagement;

[Token(Token = "0x200005B")]
public class LeanTween : MonoBehaviour
{
	[Token(Token = "0x400022A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static bool throwErrors;

	[Token(Token = "0x400022B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
	public static float tau;

	[Token(Token = "0x400022C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	public static float PI_DIV2;

	[Token(Token = "0x400022D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	private static LTSeq[] sequences;

	[Token(Token = "0x400022E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	private static LTDescr[] tweens;

	[Token(Token = "0x400022F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	private static int[] tweensFinished;

	[Token(Token = "0x4000230")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	private static int[] tweensFinishedIds;

	[Token(Token = "0x4000231")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	private static LTDescr tween;

	[Token(Token = "0x4000232")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	private static int tweenMaxSearch;

	[Token(Token = "0x4000233")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
	private static int maxTweens;

	[Token(Token = "0x4000234")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	private static readonly int maxSequences;

	[Token(Token = "0x4000235")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x44")]
	private static int frameRendered;

	[Token(Token = "0x4000236")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	private static GameObject _tweenEmpty;

	[Token(Token = "0x4000237")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	public static float dtEstimated;

	[Token(Token = "0x4000238")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x54")]
	public static float dtManual;

	[Token(Token = "0x4000239")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	public static float dtActual;

	[Token(Token = "0x400023A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
	private static uint global_counter;

	[Token(Token = "0x400023B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	private static int i;

	[Token(Token = "0x400023C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x64")]
	private static int j;

	[Token(Token = "0x400023D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
	private static int finishedCnt;

	[Token(Token = "0x400023E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
	public static AnimationCurve punch;

	[Token(Token = "0x400023F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
	public static AnimationCurve shake;

	[Token(Token = "0x4000240")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x80")]
	private static bool tweensLimitExceededServerNotified;

	[Token(Token = "0x4000241")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x84")]
	private static int maxTweenReached;

	[Token(Token = "0x4000242")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x88")]
	public static int startSearch;

	[Token(Token = "0x4000243")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
	public static LTDescr d;

	[Token(Token = "0x4000244")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x98")]
	private static Action<LTEvent>[] eventListeners;

	[Token(Token = "0x4000245")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
	private static GameObject[] goListeners;

	[Token(Token = "0x4000246")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
	private static int eventsMaxSearch;

	[Token(Token = "0x4000247")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
	public static int EVENTS_MAX;

	[Token(Token = "0x4000248")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
	public static int LISTENERS_MAX;

	[Token(Token = "0x4000249")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xB4")]
	private static int INIT_LISTENERS_MAX;

	[Token(Token = "0x17000023")]
	public static int maxSearch
	{
		[Token(Token = "0x60002E7")]
		[Address(RVA = "0x22D5084", Offset = "0x22D1084", VA = "0x22D5084")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000024")]
	public static int maxSimulataneousTweens
	{
		[Token(Token = "0x60002E8")]
		[Address(RVA = "0x22D50E4", Offset = "0x22D10E4", VA = "0x22D50E4")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000025")]
	public static int tweensRunning
	{
		[Token(Token = "0x60002E9")]
		[Address(RVA = "0x22D5144", Offset = "0x22D1144", VA = "0x22D5144")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000026")]
	public static GameObject tweenEmpty
	{
		[Token(Token = "0x6000314")]
		[Address(RVA = "0x22D8D48", Offset = "0x22D4D48", VA = "0x22D8D48")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x60002E6")]
	[Address(RVA = "0x22D4FBC", Offset = "0x22D0FBC", VA = "0x22D4FBC")]
	public static void init()
	{
	}

	[Token(Token = "0x60002EA")]
	[Address(RVA = "0x22D501C", Offset = "0x22D101C", VA = "0x22D501C")]
	public static void init(int maxSimultaneousTweens)
	{
	}

	[Token(Token = "0x60002EB")]
	[Address(RVA = "0x22D5204", Offset = "0x22D1204", VA = "0x22D5204")]
	public static void init(int maxSimultaneousTweens, int maxSimultaneousSequences)
	{
	}

	[Token(Token = "0x60002EC")]
	[Address(RVA = "0x22D5654", Offset = "0x22D1654", VA = "0x22D5654")]
	public static void reset()
	{
	}

	[Token(Token = "0x60002ED")]
	[Address(RVA = "0x22D57A8", Offset = "0x22D17A8", VA = "0x22D57A8")]
	public void Update()
	{
	}

	[Token(Token = "0x60002EE")]
	[Address(RVA = "0x22D5C2C", Offset = "0x22D1C2C", VA = "0x22D5C2C")]
	private static void onLevelWasLoaded54(Scene scene, LoadSceneMode mode)
	{
	}

	[Token(Token = "0x60002EF")]
	[Address(RVA = "0x22D5C94", Offset = "0x22D1C94", VA = "0x22D5C94")]
	private static void internalOnLevelWasLoaded(int lvl)
	{
	}

	[Token(Token = "0x60002F0")]
	[Address(RVA = "0x22D57FC", Offset = "0x22D17FC", VA = "0x22D57FC")]
	public static void update()
	{
	}

	[Token(Token = "0x60002F1")]
	[Address(RVA = "0x22D6038", Offset = "0x22D2038", VA = "0x22D6038")]
	public static void removeTween(int i, int uniqueId)
	{
	}

	[Token(Token = "0x60002F2")]
	[Address(RVA = "0x22D5CEC", Offset = "0x22D1CEC", VA = "0x22D5CEC")]
	public static void removeTween(int i)
	{
	}

	[Token(Token = "0x60002F3")]
	[Address(RVA = "0x22D6114", Offset = "0x22D2114", VA = "0x22D6114")]
	public static Vector3[] add(Vector3[] a, Vector3 b)
	{
		return null;
	}

	[Token(Token = "0x60002F4")]
	[Address(RVA = "0x22D6284", Offset = "0x22D2284", VA = "0x22D6284")]
	public static float closestRot(float from, float to)
	{
		return default;
	}

	[Token(Token = "0x60002F5")]
	[Address(RVA = "0x22D62C4", Offset = "0x22D22C4", VA = "0x22D62C4")]
	public static void cancelAll()
	{
	}

	[Token(Token = "0x60002F6")]
	[Address(RVA = "0x22D631C", Offset = "0x22D231C", VA = "0x22D631C")]
	public static void cancelAll(bool callComplete)
	{
	}

	[Token(Token = "0x60002F7")]
	[Address(RVA = "0x22D64EC", Offset = "0x22D24EC", VA = "0x22D64EC")]
	public static void cancel(GameObject gameObject)
	{
	}

	[Token(Token = "0x60002F8")]
	[Address(RVA = "0x22D654C", Offset = "0x22D254C", VA = "0x22D654C")]
	public static void cancel(GameObject gameObject, bool callOnComplete)
	{
	}

	[Token(Token = "0x60002F9")]
	[Address(RVA = "0x22D66BC", Offset = "0x22D26BC", VA = "0x22D66BC")]
	public static void cancel(RectTransform rect)
	{
	}

	[Token(Token = "0x60002FA")]
	[Address(RVA = "0x22D6738", Offset = "0x22D2738", VA = "0x22D6738")]
	public static void cancel(GameObject gameObject, int uniqueId, bool callOnComplete = false)
	{
	}

	[Token(Token = "0x60002FB")]
	[Address(RVA = "0x22D69A8", Offset = "0x22D29A8", VA = "0x22D69A8")]
	public static void cancel(LTRect ltRect, int uniqueId)
	{
	}

	[Token(Token = "0x60002FC")]
	[Address(RVA = "0x22D6AC4", Offset = "0x22D2AC4", VA = "0x22D6AC4")]
	public static void cancel(int uniqueId)
	{
	}

	[Token(Token = "0x60002FD")]
	[Address(RVA = "0x22D6B24", Offset = "0x22D2B24", VA = "0x22D6B24")]
	public static void cancel(int uniqueId, bool callOnComplete)
	{
	}

	[Token(Token = "0x60002FE")]
	[Address(RVA = "0x22D6D84", Offset = "0x22D2D84", VA = "0x22D6D84")]
	public static LTDescr descr(int uniqueId)
	{
		return null;
	}

	[Token(Token = "0x60002FF")]
	[Address(RVA = "0x22D6FD0", Offset = "0x22D2FD0", VA = "0x22D6FD0")]
	public static LTDescr description(int uniqueId)
	{
		return null;
	}

	[Token(Token = "0x6000300")]
	[Address(RVA = "0x22D702C", Offset = "0x22D302C", VA = "0x22D702C")]
	public static LTDescr[] descriptions([Optional] GameObject gameObject)
	{
		return null;
	}

	[Token(Token = "0x6000301")]
	[Address(RVA = "0x22D72C4", Offset = "0x22D32C4", VA = "0x22D72C4")]
	[Obsolete("Use 'pause( id )' instead")]
	public static void pause(GameObject gameObject, int uniqueId)
	{
	}

	[Token(Token = "0x6000302")]
	[Address(RVA = "0x22D7320", Offset = "0x22D3320", VA = "0x22D7320")]
	public static void pause(int uniqueId)
	{
	}

	[Token(Token = "0x6000303")]
	[Address(RVA = "0x22D7404", Offset = "0x22D3404", VA = "0x22D7404")]
	public static void pause(GameObject gameObject)
	{
	}

	[Token(Token = "0x6000304")]
	[Address(RVA = "0x22D755C", Offset = "0x22D355C", VA = "0x22D755C")]
	public static void pauseAll()
	{
	}

	[Token(Token = "0x6000305")]
	[Address(RVA = "0x22D7628", Offset = "0x22D3628", VA = "0x22D7628")]
	public static void resumeAll()
	{
	}

	[Token(Token = "0x6000306")]
	[Address(RVA = "0x22D76F4", Offset = "0x22D36F4", VA = "0x22D76F4")]
	[Obsolete("Use 'resume( id )' instead")]
	public static void resume(GameObject gameObject, int uniqueId)
	{
	}

	[Token(Token = "0x6000307")]
	[Address(RVA = "0x22D7750", Offset = "0x22D3750", VA = "0x22D7750")]
	public static void resume(int uniqueId)
	{
	}

	[Token(Token = "0x6000308")]
	[Address(RVA = "0x22D7834", Offset = "0x22D3834", VA = "0x22D7834")]
	public static void resume(GameObject gameObject)
	{
	}

	[Token(Token = "0x6000309")]
	[Address(RVA = "0x22D798C", Offset = "0x22D398C", VA = "0x22D798C")]
	public static bool isPaused([Optional] GameObject gameObject)
	{
		return default;
	}

	[Token(Token = "0x600030A")]
	[Address(RVA = "0x22D7BFC", Offset = "0x22D3BFC", VA = "0x22D7BFC")]
	public static bool isPaused(RectTransform rect)
	{
		return default;
	}

	[Token(Token = "0x600030B")]
	[Address(RVA = "0x22D7E64", Offset = "0x22D3E64", VA = "0x22D7E64")]
	public static bool isPaused(int uniqueId)
	{
		return default;
	}

	[Token(Token = "0x600030C")]
	[Address(RVA = "0x22D7C74", Offset = "0x22D3C74", VA = "0x22D7C74")]
	public static bool isTweening([Optional] GameObject gameObject)
	{
		return default;
	}

	[Token(Token = "0x600030D")]
	[Address(RVA = "0x22D7FB0", Offset = "0x22D3FB0", VA = "0x22D7FB0")]
	public static bool isTweening(RectTransform rect)
	{
		return default;
	}

	[Token(Token = "0x600030E")]
	[Address(RVA = "0x22D8028", Offset = "0x22D4028", VA = "0x22D8028")]
	public static bool isTweening(int uniqueId)
	{
		return default;
	}

	[Token(Token = "0x600030F")]
	[Address(RVA = "0x22D812C", Offset = "0x22D412C", VA = "0x22D812C")]
	public static bool isTweening(LTRect ltRect)
	{
		return default;
	}

	[Token(Token = "0x6000310")]
	[Address(RVA = "0x22D8244", Offset = "0x22D4244", VA = "0x22D8244")]
	public static void drawBezierPath(Vector3 a, Vector3 b, Vector3 c, Vector3 d, [Optional][DefaultParameterValue(0f)] float arrowSize, [Optional] Transform arrowTransform)
	{
	}

	[Token(Token = "0x6000311")]
	[Address(RVA = "0x22D87AC", Offset = "0x22D47AC", VA = "0x22D87AC")]
	public static object logError(string error)
	{
		return null;
	}

	[Token(Token = "0x6000312")]
	[Address(RVA = "0x22D8860", Offset = "0x22D4860", VA = "0x22D8860")]
	public static LTDescr options(LTDescr seed)
	{
		return null;
	}

	[Token(Token = "0x6000313")]
	[Address(RVA = "0x22D88F8", Offset = "0x22D48F8", VA = "0x22D88F8")]
	public static LTDescr options()
	{
		return null;
	}

	[Token(Token = "0x6000315")]
	[Address(RVA = "0x22D8DB8", Offset = "0x22D4DB8", VA = "0x22D8DB8")]
	private static LTDescr pushNewTween(GameObject gameObject, Vector3 to, float time, LTDescr tween)
	{
		return null;
	}

	[Token(Token = "0x6000316")]
	[Address(RVA = "0x22D8ECC", Offset = "0x22D4ECC", VA = "0x22D8ECC")]
	public static LTDescr play(RectTransform rectTransform, Sprite[] sprites)
	{
		return null;
	}

	[Token(Token = "0x6000317")]
	[Address(RVA = "0x22D171C", Offset = "0x22CD71C", VA = "0x22D171C")]
	public static LTSeq sequence(bool initSequence = true)
	{
		return null;
	}

	[Token(Token = "0x6000318")]
	[Address(RVA = "0x22D8FB8", Offset = "0x22D4FB8", VA = "0x22D8FB8")]
	public static LTDescr alpha(GameObject gameObject, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000319")]
	[Address(RVA = "0x22D9088", Offset = "0x22D5088", VA = "0x22D9088")]
	public static LTDescr alpha(LTRect ltRect, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x600031A")]
	[Address(RVA = "0x22D9140", Offset = "0x22D5140", VA = "0x22D9140")]
	public static LTDescr textAlpha(RectTransform rectTransform, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x600031B")]
	[Address(RVA = "0x22D91EC", Offset = "0x22D51EC", VA = "0x22D91EC")]
	public static LTDescr alphaText(RectTransform rectTransform, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x600031C")]
	[Address(RVA = "0x22D9298", Offset = "0x22D5298", VA = "0x22D9298")]
	public static LTDescr alphaCanvas(CanvasGroup canvasGroup, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x600031D")]
	[Address(RVA = "0x22D9344", Offset = "0x22D5344", VA = "0x22D9344")]
	public static LTDescr alphaVertex(GameObject gameObject, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x600031E")]
	[Address(RVA = "0x22D93D8", Offset = "0x22D53D8", VA = "0x22D93D8")]
	public static LTDescr color(GameObject gameObject, Color to, float time)
	{
		return null;
	}

	[Token(Token = "0x600031F")]
	[Address(RVA = "0x22D94DC", Offset = "0x22D54DC", VA = "0x22D94DC")]
	public static LTDescr textColor(RectTransform rectTransform, Color to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000320")]
	[Address(RVA = "0x22D95BC", Offset = "0x22D55BC", VA = "0x22D95BC")]
	public static LTDescr colorText(RectTransform rectTransform, Color to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000321")]
	[Address(RVA = "0x22D1A28", Offset = "0x22CDA28", VA = "0x22D1A28")]
	public static LTDescr delayedCall(float delayTime, Action callback)
	{
		return null;
	}

	[Token(Token = "0x6000322")]
	[Address(RVA = "0x22D1C04", Offset = "0x22CDC04", VA = "0x22D1C04")]
	public static LTDescr delayedCall(float delayTime, Action<object> callback)
	{
		return null;
	}

	[Token(Token = "0x6000323")]
	[Address(RVA = "0x22D1D74", Offset = "0x22CDD74", VA = "0x22D1D74")]
	public static LTDescr delayedCall(GameObject gameObject, float delayTime, Action callback)
	{
		return null;
	}

	[Token(Token = "0x6000324")]
	[Address(RVA = "0x22D1F08", Offset = "0x22CDF08", VA = "0x22D1F08")]
	public static LTDescr delayedCall(GameObject gameObject, float delayTime, Action<object> callback)
	{
		return null;
	}

	[Token(Token = "0x6000325")]
	[Address(RVA = "0x22D969C", Offset = "0x22D569C", VA = "0x22D969C")]
	public static LTDescr destroyAfter(LTRect rect, float delayTime)
	{
		return null;
	}

	[Token(Token = "0x6000326")]
	[Address(RVA = "0x22D9794", Offset = "0x22D5794", VA = "0x22D9794")]
	public static LTDescr move(GameObject gameObject, Vector3 to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000327")]
	[Address(RVA = "0x22D9838", Offset = "0x22D5838", VA = "0x22D9838")]
	public static LTDescr move(GameObject gameObject, Vector2 to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000328")]
	[Address(RVA = "0x22D98F8", Offset = "0x22D58F8", VA = "0x22D98F8")]
	public static LTDescr move(GameObject gameObject, Vector3[] to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000329")]
	[Address(RVA = "0x22D9DF8", Offset = "0x22D5DF8", VA = "0x22D9DF8")]
	public static LTDescr move(GameObject gameObject, LTBezierPath to, float time)
	{
		return null;
	}

	[Token(Token = "0x600032A")]
	[Address(RVA = "0x22D9EB0", Offset = "0x22D5EB0", VA = "0x22D9EB0")]
	public static LTDescr move(GameObject gameObject, LTSpline to, float time)
	{
		return null;
	}

	[Token(Token = "0x600032B")]
	[Address(RVA = "0x22D9F68", Offset = "0x22D5F68", VA = "0x22D9F68")]
	public static LTDescr moveSpline(GameObject gameObject, Vector3[] to, float time)
	{
		return null;
	}

	[Token(Token = "0x600032C")]
	[Address(RVA = "0x22DA0A8", Offset = "0x22D60A8", VA = "0x22DA0A8")]
	public static LTDescr moveSpline(GameObject gameObject, LTSpline to, float time)
	{
		return null;
	}

	[Token(Token = "0x600032D")]
	[Address(RVA = "0x22DA160", Offset = "0x22D6160", VA = "0x22DA160")]
	public static LTDescr moveSplineLocal(GameObject gameObject, Vector3[] to, float time)
	{
		return null;
	}

	[Token(Token = "0x600032E")]
	[Address(RVA = "0x22DA260", Offset = "0x22D6260", VA = "0x22DA260")]
	public static LTDescr move(LTRect ltRect, Vector2 to, float time)
	{
		return null;
	}

	[Token(Token = "0x600032F")]
	[Address(RVA = "0x22DA318", Offset = "0x22D6318", VA = "0x22DA318")]
	public static LTDescr moveMargin(LTRect ltRect, Vector2 to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000330")]
	[Address(RVA = "0x22DA3D0", Offset = "0x22D63D0", VA = "0x22DA3D0")]
	public static LTDescr moveX(GameObject gameObject, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000331")]
	[Address(RVA = "0x22DA464", Offset = "0x22D6464", VA = "0x22DA464")]
	public static LTDescr moveY(GameObject gameObject, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000332")]
	[Address(RVA = "0x22DA4F8", Offset = "0x22D64F8", VA = "0x22DA4F8")]
	public static LTDescr moveZ(GameObject gameObject, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000333")]
	[Address(RVA = "0x22DA58C", Offset = "0x22D658C", VA = "0x22DA58C")]
	public static LTDescr moveLocal(GameObject gameObject, Vector3 to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000334")]
	[Address(RVA = "0x22DA630", Offset = "0x22D6630", VA = "0x22DA630")]
	public static LTDescr moveLocal(GameObject gameObject, Vector3[] to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000335")]
	[Address(RVA = "0x22DA79C", Offset = "0x22D679C", VA = "0x22DA79C")]
	public static LTDescr moveLocalX(GameObject gameObject, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000336")]
	[Address(RVA = "0x22DA830", Offset = "0x22D6830", VA = "0x22DA830")]
	public static LTDescr moveLocalY(GameObject gameObject, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000337")]
	[Address(RVA = "0x22DA8C4", Offset = "0x22D68C4", VA = "0x22DA8C4")]
	public static LTDescr moveLocalZ(GameObject gameObject, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000338")]
	[Address(RVA = "0x22DA958", Offset = "0x22D6958", VA = "0x22DA958")]
	public static LTDescr moveLocal(GameObject gameObject, LTBezierPath to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000339")]
	[Address(RVA = "0x22DAA10", Offset = "0x22D6A10", VA = "0x22DAA10")]
	public static LTDescr moveLocal(GameObject gameObject, LTSpline to, float time)
	{
		return null;
	}

	[Token(Token = "0x600033A")]
	[Address(RVA = "0x22DAAC8", Offset = "0x22D6AC8", VA = "0x22DAAC8")]
	public static LTDescr move(GameObject gameObject, Transform to, float time)
	{
		return null;
	}

	[Token(Token = "0x600033B")]
	[Address(RVA = "0x22DABB4", Offset = "0x22D6BB4", VA = "0x22DABB4")]
	public static LTDescr rotate(GameObject gameObject, Vector3 to, float time)
	{
		return null;
	}

	[Token(Token = "0x600033C")]
	[Address(RVA = "0x22DAC58", Offset = "0x22D6C58", VA = "0x22DAC58")]
	public static LTDescr rotate(LTRect ltRect, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x600033D")]
	[Address(RVA = "0x22DAD04", Offset = "0x22D6D04", VA = "0x22DAD04")]
	public static LTDescr rotateLocal(GameObject gameObject, Vector3 to, float time)
	{
		return null;
	}

	[Token(Token = "0x600033E")]
	[Address(RVA = "0x22DADA8", Offset = "0x22D6DA8", VA = "0x22DADA8")]
	public static LTDescr rotateX(GameObject gameObject, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x600033F")]
	[Address(RVA = "0x22DAE3C", Offset = "0x22D6E3C", VA = "0x22DAE3C")]
	public static LTDescr rotateY(GameObject gameObject, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000340")]
	[Address(RVA = "0x22DAED0", Offset = "0x22D6ED0", VA = "0x22DAED0")]
	public static LTDescr rotateZ(GameObject gameObject, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000341")]
	[Address(RVA = "0x22DAF64", Offset = "0x22D6F64", VA = "0x22DAF64")]
	public static LTDescr rotateAround(GameObject gameObject, Vector3 axis, float add, float time)
	{
		return null;
	}

	[Token(Token = "0x6000342")]
	[Address(RVA = "0x22DB02C", Offset = "0x22D702C", VA = "0x22DB02C")]
	public static LTDescr rotateAroundLocal(GameObject gameObject, Vector3 axis, float add, float time)
	{
		return null;
	}

	[Token(Token = "0x6000343")]
	[Address(RVA = "0x22DB0F4", Offset = "0x22D70F4", VA = "0x22DB0F4")]
	public static LTDescr scale(GameObject gameObject, Vector3 to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000344")]
	[Address(RVA = "0x22DB198", Offset = "0x22D7198", VA = "0x22DB198")]
	public static LTDescr scale(LTRect ltRect, Vector2 to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000345")]
	[Address(RVA = "0x22DB250", Offset = "0x22D7250", VA = "0x22DB250")]
	public static LTDescr scaleX(GameObject gameObject, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000346")]
	[Address(RVA = "0x22DB2E4", Offset = "0x22D72E4", VA = "0x22DB2E4")]
	public static LTDescr scaleY(GameObject gameObject, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000347")]
	[Address(RVA = "0x22DB378", Offset = "0x22D7378", VA = "0x22DB378")]
	public static LTDescr scaleZ(GameObject gameObject, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000348")]
	[Address(RVA = "0x22DB40C", Offset = "0x22D740C", VA = "0x22DB40C")]
	public static LTDescr value(GameObject gameObject, float from, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000349")]
	[Address(RVA = "0x22DB4C4", Offset = "0x22D74C4", VA = "0x22DB4C4")]
	public static LTDescr value(float from, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x600034A")]
	[Address(RVA = "0x22DB580", Offset = "0x22D7580", VA = "0x22DB580")]
	public static LTDescr value(GameObject gameObject, Vector2 from, Vector2 to, float time)
	{
		return null;
	}

	[Token(Token = "0x600034B")]
	[Address(RVA = "0x22DB660", Offset = "0x22D7660", VA = "0x22DB660")]
	public static LTDescr value(GameObject gameObject, Vector3 from, Vector3 to, float time)
	{
		return null;
	}

	[Token(Token = "0x600034C")]
	[Address(RVA = "0x22DB738", Offset = "0x22D7738", VA = "0x22DB738")]
	public static LTDescr value(GameObject gameObject, Color from, Color to, float time)
	{
		return null;
	}

	[Token(Token = "0x600034D")]
	[Address(RVA = "0x22DB880", Offset = "0x22D7880", VA = "0x22DB880")]
	public static LTDescr value(GameObject gameObject, Action<float> callOnUpdate, float from, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x600034E")]
	[Address(RVA = "0x22DB96C", Offset = "0x22D796C", VA = "0x22DB96C")]
	public static LTDescr value(GameObject gameObject, Action<float, float> callOnUpdateRatio, float from, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x600034F")]
	[Address(RVA = "0x22DBA58", Offset = "0x22D7A58", VA = "0x22DBA58")]
	public static LTDescr value(GameObject gameObject, Action<Color> callOnUpdate, Color from, Color to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000350")]
	[Address(RVA = "0x22DBB94", Offset = "0x22D7B94", VA = "0x22DBB94")]
	public static LTDescr value(GameObject gameObject, Action<Color, object> callOnUpdate, Color from, Color to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000351")]
	[Address(RVA = "0x22DBCD0", Offset = "0x22D7CD0", VA = "0x22DBCD0")]
	public static LTDescr value(GameObject gameObject, Action<Vector2> callOnUpdate, Vector2 from, Vector2 to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000352")]
	[Address(RVA = "0x22DBDCC", Offset = "0x22D7DCC", VA = "0x22DBDCC")]
	public static LTDescr value(GameObject gameObject, Action<Vector3> callOnUpdate, Vector3 from, Vector3 to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000353")]
	[Address(RVA = "0x22DBED8", Offset = "0x22D7ED8", VA = "0x22DBED8")]
	public static LTDescr value(GameObject gameObject, Action<float, object> callOnUpdate, float from, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000354")]
	[Address(RVA = "0x22DBFC8", Offset = "0x22D7FC8", VA = "0x22DBFC8")]
	public static LTDescr delayedSound(AudioClip audio, Vector3 pos, float volume)
	{
		return null;
	}

	[Token(Token = "0x6000355")]
	[Address(RVA = "0x22DC0B4", Offset = "0x22D80B4", VA = "0x22DC0B4")]
	public static LTDescr delayedSound(GameObject gameObject, AudioClip audio, Vector3 pos, float volume)
	{
		return null;
	}

	[Token(Token = "0x6000356")]
	[Address(RVA = "0x22DC1A4", Offset = "0x22D81A4", VA = "0x22DC1A4")]
	public static LTDescr move(RectTransform rectTrans, Vector3 to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000357")]
	[Address(RVA = "0x22DC270", Offset = "0x22D8270", VA = "0x22DC270")]
	public static LTDescr moveX(RectTransform rectTrans, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000358")]
	[Address(RVA = "0x22DC32C", Offset = "0x22D832C", VA = "0x22DC32C")]
	public static LTDescr moveY(RectTransform rectTrans, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000359")]
	[Address(RVA = "0x22DC3E8", Offset = "0x22D83E8", VA = "0x22DC3E8")]
	public static LTDescr moveZ(RectTransform rectTrans, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x600035A")]
	[Address(RVA = "0x22DC4A4", Offset = "0x22D84A4", VA = "0x22DC4A4")]
	public static LTDescr rotate(RectTransform rectTrans, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x600035B")]
	[Address(RVA = "0x22DC5AC", Offset = "0x22D85AC", VA = "0x22DC5AC")]
	public static LTDescr rotate(RectTransform rectTrans, Vector3 to, float time)
	{
		return null;
	}

	[Token(Token = "0x600035C")]
	[Address(RVA = "0x22DC6C4", Offset = "0x22D86C4", VA = "0x22DC6C4")]
	public static LTDescr rotateAround(RectTransform rectTrans, Vector3 axis, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x600035D")]
	[Address(RVA = "0x22DC7B4", Offset = "0x22D87B4", VA = "0x22DC7B4")]
	public static LTDescr rotateAroundLocal(RectTransform rectTrans, Vector3 axis, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x600035E")]
	[Address(RVA = "0x22DC8A4", Offset = "0x22D88A4", VA = "0x22DC8A4")]
	public static LTDescr scale(RectTransform rectTrans, Vector3 to, float time)
	{
		return null;
	}

	[Token(Token = "0x600035F")]
	[Address(RVA = "0x22DC970", Offset = "0x22D8970", VA = "0x22DC970")]
	public static LTDescr size(RectTransform rectTrans, Vector2 to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000360")]
	[Address(RVA = "0x22DCA38", Offset = "0x22D8A38", VA = "0x22DCA38")]
	public static LTDescr alpha(RectTransform rectTrans, float to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000361")]
	[Address(RVA = "0x22DCAF4", Offset = "0x22D8AF4", VA = "0x22DCAF4")]
	public static LTDescr color(RectTransform rectTrans, Color to, float time)
	{
		return null;
	}

	[Token(Token = "0x6000362")]
	[Address(RVA = "0x22DCBE4", Offset = "0x22D8BE4", VA = "0x22DCBE4")]
	public static float tweenOnCurve(LTDescr tweenDescr, float ratioPassed)
	{
		return default;
	}

	[Token(Token = "0x6000363")]
	[Address(RVA = "0x22DCC34", Offset = "0x22D8C34", VA = "0x22DCC34")]
	public static Vector3 tweenOnCurveVector(LTDescr tweenDescr, float ratioPassed)
	{
		return default;
	}

	[Token(Token = "0x6000364")]
	[Address(RVA = "0x22DCD14", Offset = "0x22D8D14", VA = "0x22DCD14")]
	public static float easeOutQuadOpt(float start, float diff, float ratioPassed)
	{
		return default;
	}

	[Token(Token = "0x6000365")]
	[Address(RVA = "0x22DCD30", Offset = "0x22D8D30", VA = "0x22DCD30")]
	public static float easeInQuadOpt(float start, float diff, float ratioPassed)
	{
		return default;
	}

	[Token(Token = "0x6000366")]
	[Address(RVA = "0x22DCD44", Offset = "0x22D8D44", VA = "0x22DCD44")]
	public static float easeInOutQuadOpt(float start, float diff, float ratioPassed)
	{
		return default;
	}

	[Token(Token = "0x6000367")]
	[Address(RVA = "0x22DCD94", Offset = "0x22D8D94", VA = "0x22DCD94")]
	public static Vector3 easeInOutQuadOpt(Vector3 start, Vector3 diff, float ratioPassed)
	{
		return default;
	}

	[Token(Token = "0x6000368")]
	[Address(RVA = "0x22DCE18", Offset = "0x22D8E18", VA = "0x22DCE18")]
	public static float linear(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x6000369")]
	[Address(RVA = "0x22DCE44", Offset = "0x22D8E44", VA = "0x22DCE44")]
	public static float clerp(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x600036A")]
	[Address(RVA = "0x22DCEA8", Offset = "0x22D8EA8", VA = "0x22DCEA8")]
	public static float spring(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x600036B")]
	[Address(RVA = "0x22DCF68", Offset = "0x22D8F68", VA = "0x22DCF68")]
	public static float easeInQuad(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x600036C")]
	[Address(RVA = "0x22DCF80", Offset = "0x22D8F80", VA = "0x22DCF80")]
	public static float easeOutQuad(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x600036D")]
	[Address(RVA = "0x22DCFA0", Offset = "0x22D8FA0", VA = "0x22DCFA0")]
	public static float easeInOutQuad(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x600036E")]
	[Address(RVA = "0x22DCFF4", Offset = "0x22D8FF4", VA = "0x22DCFF4")]
	public static float easeInOutQuadOpt2(float start, float diffBy2, float val, float val2)
	{
		return default;
	}

	[Token(Token = "0x600036F")]
	[Address(RVA = "0x22DD02C", Offset = "0x22D902C", VA = "0x22DD02C")]
	public static float easeInCubic(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x6000370")]
	[Address(RVA = "0x22DD048", Offset = "0x22D9048", VA = "0x22DD048")]
	public static float easeOutCubic(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x6000371")]
	[Address(RVA = "0x22DD074", Offset = "0x22D9074", VA = "0x22DD074")]
	public static float easeInOutCubic(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x6000372")]
	[Address(RVA = "0x22DD0C4", Offset = "0x22D90C4", VA = "0x22DD0C4")]
	public static float easeInQuart(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x6000373")]
	[Address(RVA = "0x22DD0E4", Offset = "0x22D90E4", VA = "0x22DD0E4")]
	public static float easeOutQuart(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x6000374")]
	[Address(RVA = "0x22DD110", Offset = "0x22D9110", VA = "0x22DD110")]
	public static float easeInOutQuart(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x6000375")]
	[Address(RVA = "0x22DD16C", Offset = "0x22D916C", VA = "0x22DD16C")]
	public static float easeInQuint(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x6000376")]
	[Address(RVA = "0x22DD190", Offset = "0x22D9190", VA = "0x22DD190")]
	public static float easeOutQuint(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x6000377")]
	[Address(RVA = "0x22DD1C4", Offset = "0x22D91C4", VA = "0x22DD1C4")]
	public static float easeInOutQuint(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x6000378")]
	[Address(RVA = "0x22DD224", Offset = "0x22D9224", VA = "0x22DD224")]
	public static float easeInSine(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x6000379")]
	[Address(RVA = "0x22DD264", Offset = "0x22D9264", VA = "0x22DD264")]
	public static float easeOutSine(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x600037A")]
	[Address(RVA = "0x22DD2A0", Offset = "0x22D92A0", VA = "0x22DD2A0")]
	public static float easeInOutSine(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x600037B")]
	[Address(RVA = "0x22DD2EC", Offset = "0x22D92EC", VA = "0x22DD2EC")]
	public static float easeInExpo(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x600037C")]
	[Address(RVA = "0x22DD32C", Offset = "0x22D932C", VA = "0x22DD32C")]
	public static float easeOutExpo(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x600037D")]
	[Address(RVA = "0x22DD36C", Offset = "0x22D936C", VA = "0x22DD36C")]
	public static float easeInOutExpo(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x600037E")]
	[Address(RVA = "0x22DD3E0", Offset = "0x22D93E0", VA = "0x22DD3E0")]
	public static float easeInCirc(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x600037F")]
	[Address(RVA = "0x22DD40C", Offset = "0x22D940C", VA = "0x22DD40C")]
	public static float easeOutCirc(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x6000380")]
	[Address(RVA = "0x22DD438", Offset = "0x22D9438", VA = "0x22DD438")]
	public static float easeInOutCirc(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x6000381")]
	[Address(RVA = "0x22DD490", Offset = "0x22D9490", VA = "0x22DD490")]
	public static float easeInBounce(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x6000382")]
	[Address(RVA = "0x22DD520", Offset = "0x22D9520", VA = "0x22DD520")]
	public static float easeOutBounce(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x6000383")]
	[Address(RVA = "0x22DD5EC", Offset = "0x22D95EC", VA = "0x22DD5EC")]
	public static float easeInOutBounce(float start, float end, float val)
	{
		return default;
	}

	[Token(Token = "0x6000384")]
	[Address(RVA = "0x22DD6BC", Offset = "0x22D96BC", VA = "0x22DD6BC")]
	public static float easeInBack(float start, float end, float val, float overshoot = 1f)
	{
		return default;
	}

	[Token(Token = "0x6000385")]
	[Address(RVA = "0x22DD6F4", Offset = "0x22D96F4", VA = "0x22DD6F4")]
	public static float easeOutBack(float start, float end, float val, float overshoot = 1f)
	{
		return default;
	}

	[Token(Token = "0x6000386")]
	[Address(RVA = "0x22DD738", Offset = "0x22D9738", VA = "0x22DD738")]
	public static float easeInOutBack(float start, float end, float val, float overshoot = 1f)
	{
		return default;
	}

	[Token(Token = "0x6000387")]
	[Address(RVA = "0x22DD7C4", Offset = "0x22D97C4", VA = "0x22DD7C4")]
	public static float easeInElastic(float start, float end, float val, float overshoot = 1f, float period = 0.3f)
	{
		return default;
	}

	[Token(Token = "0x6000388")]
	[Address(RVA = "0x22DD8A8", Offset = "0x22D98A8", VA = "0x22DD8A8")]
	public static float easeOutElastic(float start, float end, float val, float overshoot = 1f, float period = 0.3f)
	{
		return default;
	}

	[Token(Token = "0x6000389")]
	[Address(RVA = "0x22DD980", Offset = "0x22D9980", VA = "0x22DD980")]
	public static float easeInOutElastic(float start, float end, float val, float overshoot = 1f, float period = 0.3f)
	{
		return default;
	}

	[Token(Token = "0x600038A")]
	[Address(RVA = "0x22DDAC0", Offset = "0x22D9AC0", VA = "0x22DDAC0")]
	public static LTDescr followDamp(Transform trans, Transform target, LeanProp prop, float smoothTime, float maxSpeed = -1f)
	{
		return null;
	}

	[Token(Token = "0x600038B")]
	[Address(RVA = "0x22DDE7C", Offset = "0x22D9E7C", VA = "0x22DDE7C")]
	public static LTDescr followSpring(Transform trans, Transform target, LeanProp prop, float smoothTime, float maxSpeed = -1f, float friction = 2f, float accelRate = 0.5f)
	{
		return null;
	}

	[Token(Token = "0x600038C")]
	[Address(RVA = "0x22DE244", Offset = "0x22DA244", VA = "0x22DE244")]
	public static LTDescr followBounceOut(Transform trans, Transform target, LeanProp prop, float smoothTime, float maxSpeed = -1f, float friction = 2f, float accelRate = 0.5f, float hitDamping = 0.9f)
	{
		return null;
	}

	[Token(Token = "0x600038D")]
	[Address(RVA = "0x22DE5FC", Offset = "0x22DA5FC", VA = "0x22DE5FC")]
	public static LTDescr followLinear(Transform trans, Transform target, LeanProp prop, float moveSpeed)
	{
		return null;
	}

	[Token(Token = "0x600038E")]
	[Address(RVA = "0x22DE994", Offset = "0x22DA994", VA = "0x22DE994")]
	public static void addListener(int eventId, Action<LTEvent> callback)
	{
	}

	[Token(Token = "0x600038F")]
	[Address(RVA = "0x22DEA04", Offset = "0x22DAA04", VA = "0x22DEA04")]
	public static void addListener(GameObject caller, int eventId, Action<LTEvent> callback)
	{
	}

	[Token(Token = "0x6000390")]
	[Address(RVA = "0x22DEE18", Offset = "0x22DAE18", VA = "0x22DEE18")]
	public static bool removeListener(int eventId, Action<LTEvent> callback)
	{
		return default;
	}

	[Token(Token = "0x6000391")]
	[Address(RVA = "0x22DF08C", Offset = "0x22DB08C", VA = "0x22DF08C")]
	public static bool removeListener(int eventId)
	{
		return default;
	}

	[Token(Token = "0x6000392")]
	[Address(RVA = "0x22DEE88", Offset = "0x22DAE88", VA = "0x22DEE88")]
	public static bool removeListener(GameObject caller, int eventId, Action<LTEvent> callback)
	{
		return default;
	}

	[Token(Token = "0x6000393")]
	[Address(RVA = "0x22DF148", Offset = "0x22DB148", VA = "0x22DF148")]
	public static void dispatchEvent(int eventId)
	{
	}

	[Token(Token = "0x6000394")]
	[Address(RVA = "0x22DF1A8", Offset = "0x22DB1A8", VA = "0x22DF1A8")]
	public static void dispatchEvent(int eventId, object data)
	{
	}

	[Token(Token = "0x6000395")]
	[Address(RVA = "0x22DF398", Offset = "0x22DB398", VA = "0x22DF398")]
	public LeanTween()
	{
	}
}
