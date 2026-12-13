using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000042")]
public class TestingZLegacy : MonoBehaviour
{
	[Token(Token = "0x2000043")]
	public delegate void NextFunc();

	[Token(Token = "0x2000044")]
	public enum TimingType
	{
		[Token(Token = "0x4000133")]
		SteadyNormalTime,
		[Token(Token = "0x4000134")]
		IgnoreTimeScale,
		[Token(Token = "0x4000135")]
		HalfTimeScale,
		[Token(Token = "0x4000136")]
		VariableTimeScale,
		[Token(Token = "0x4000137")]
		Length
	}

	[Token(Token = "0x4000125")]
	[FieldOffset(Offset = "0x20")]
	public AnimationCurve customAnimationCurve;

	[Token(Token = "0x4000126")]
	[FieldOffset(Offset = "0x28")]
	public Transform pt1;

	[Token(Token = "0x4000127")]
	[FieldOffset(Offset = "0x30")]
	public Transform pt2;

	[Token(Token = "0x4000128")]
	[FieldOffset(Offset = "0x38")]
	public Transform pt3;

	[Token(Token = "0x4000129")]
	[FieldOffset(Offset = "0x40")]
	public Transform pt4;

	[Token(Token = "0x400012A")]
	[FieldOffset(Offset = "0x48")]
	public Transform pt5;

	[Token(Token = "0x400012B")]
	[FieldOffset(Offset = "0x50")]
	private int exampleIter;

	[Token(Token = "0x400012C")]
	[FieldOffset(Offset = "0x58")]
	private string[] exampleFunctions;

	[Token(Token = "0x400012D")]
	[FieldOffset(Offset = "0x60")]
	public bool useEstimatedTime;

	[Token(Token = "0x400012E")]
	[FieldOffset(Offset = "0x68")]
	private GameObject ltLogo;

	[Token(Token = "0x400012F")]
	[FieldOffset(Offset = "0x70")]
	private TimingType timingType;

	[Token(Token = "0x4000130")]
	[FieldOffset(Offset = "0x74")]
	private int descrTimeScaleChangeId;

	[Token(Token = "0x4000131")]
	[FieldOffset(Offset = "0x78")]
	private Vector3 origin;

	[Token(Token = "0x60000E0")]
	[Address(RVA = "0x21BD874", Offset = "0x21B9874", VA = "0x21BD874")]
	private void Awake()
	{
	}

	[Token(Token = "0x60000E1")]
	[Address(RVA = "0x21BD87C", Offset = "0x21B987C", VA = "0x21BD87C")]
	private void Start()
	{
	}

	[Token(Token = "0x60000E2")]
	[Address(RVA = "0x21BD994", Offset = "0x21B9994", VA = "0x21BD994")]
	private void pauseNow()
	{
	}

	[Token(Token = "0x60000E3")]
	[Address(RVA = "0x21BDA30", Offset = "0x21B9A30", VA = "0x21BDA30")]
	private void OnGUI()
	{
	}

	[Token(Token = "0x60000E4")]
	[Address(RVA = "0x21BDB80", Offset = "0x21B9B80", VA = "0x21BDB80")]
	private void endlessCallback()
	{
	}

	[Token(Token = "0x60000E5")]
	[Address(RVA = "0x21BDC10", Offset = "0x21B9C10", VA = "0x21BDC10")]
	private void cycleThroughExamples()
	{
	}

	[Token(Token = "0x60000E6")]
	[Address(RVA = "0x21BDFE4", Offset = "0x21B9FE4", VA = "0x21BDFE4")]
	public void updateValue3Example()
	{
	}

	[Token(Token = "0x60000E7")]
	[Address(RVA = "0x21BE258", Offset = "0x21BA258", VA = "0x21BE258")]
	public void updateValue3ExampleUpdate(Vector3 val)
	{
	}

	[Token(Token = "0x60000E8")]
	[Address(RVA = "0x21BE260", Offset = "0x21BA260", VA = "0x21BE260")]
	public void updateValue3ExampleCallback(Vector3 val)
	{
	}

	[Token(Token = "0x60000E9")]
	[Address(RVA = "0x21BE2B8", Offset = "0x21BA2B8", VA = "0x21BE2B8")]
	public void loopTestClamp()
	{
	}

	[Token(Token = "0x60000EA")]
	[Address(RVA = "0x21BE474", Offset = "0x21BA474", VA = "0x21BE474")]
	public void loopTestPingPong()
	{
	}

	[Token(Token = "0x60000EB")]
	[Address(RVA = "0x21BE5FC", Offset = "0x21BA5FC", VA = "0x21BE5FC")]
	public void colorExample()
	{
	}

	[Token(Token = "0x60000EC")]
	[Address(RVA = "0x21BE708", Offset = "0x21BA708", VA = "0x21BE708")]
	public void moveOnACurveExample()
	{
	}

	[Token(Token = "0x60000ED")]
	[Address(RVA = "0x21BE968", Offset = "0x21BA968", VA = "0x21BE968")]
	public void customTweenExample()
	{
	}

	[Token(Token = "0x60000EE")]
	[Address(RVA = "0x21BEBD4", Offset = "0x21BABD4", VA = "0x21BEBD4")]
	public void moveExample()
	{
	}

	[Token(Token = "0x60000EF")]
	[Address(RVA = "0x21BECF4", Offset = "0x21BACF4", VA = "0x21BECF4")]
	public void rotateExample()
	{
	}

	[Token(Token = "0x60000F0")]
	[Address(RVA = "0x21BEF6C", Offset = "0x21BAF6C", VA = "0x21BEF6C")]
	public void rotateOnUpdate(float val)
	{
	}

	[Token(Token = "0x60000F1")]
	[Address(RVA = "0x21BEF74", Offset = "0x21BAF74", VA = "0x21BEF74")]
	public void rotateFinished(object hash)
	{
	}

	[Token(Token = "0x60000F2")]
	[Address(RVA = "0x21BF0A8", Offset = "0x21BB0A8", VA = "0x21BF0A8")]
	public void scaleExample()
	{
	}

	[Token(Token = "0x60000F3")]
	[Address(RVA = "0x21BF1DC", Offset = "0x21BB1DC", VA = "0x21BF1DC")]
	public void updateValueExample()
	{
	}

	[Token(Token = "0x60000F4")]
	[Address(RVA = "0x21BF3E0", Offset = "0x21BB3E0", VA = "0x21BF3E0")]
	public void updateValueExampleCallback(float val, object hash)
	{
	}

	[Token(Token = "0x60000F5")]
	[Address(RVA = "0x21BF458", Offset = "0x21BB458", VA = "0x21BF458")]
	public void delayedCallExample()
	{
	}

	[Token(Token = "0x60000F6")]
	[Address(RVA = "0x21BF584", Offset = "0x21BB584", VA = "0x21BF584")]
	public void delayedCallExampleCallback()
	{
	}

	[Token(Token = "0x60000F7")]
	[Address(RVA = "0x21BF6B8", Offset = "0x21BB6B8", VA = "0x21BF6B8")]
	public void alphaExample()
	{
	}

	[Token(Token = "0x60000F8")]
	[Address(RVA = "0x21BF7E0", Offset = "0x21BB7E0", VA = "0x21BF7E0")]
	public void moveLocalExample()
	{
	}

	[Token(Token = "0x60000F9")]
	[Address(RVA = "0x21BF948", Offset = "0x21BB948", VA = "0x21BF948")]
	public void rotateAroundExample()
	{
	}

	[Token(Token = "0x60000FA")]
	[Address(RVA = "0x21BFAA0", Offset = "0x21BBAA0", VA = "0x21BFAA0")]
	public void loopPause()
	{
	}

	[Token(Token = "0x60000FB")]
	[Address(RVA = "0x21BFB38", Offset = "0x21BBB38", VA = "0x21BFB38")]
	public void loopResume()
	{
	}

	[Token(Token = "0x60000FC")]
	[Address(RVA = "0x21BFBD0", Offset = "0x21BBBD0", VA = "0x21BFBD0")]
	public void punchTest()
	{
	}

	[Token(Token = "0x60000FD")]
	[Address(RVA = "0x21BFC58", Offset = "0x21BBC58", VA = "0x21BFC58")]
	public TestingZLegacy()
	{
	}
}
