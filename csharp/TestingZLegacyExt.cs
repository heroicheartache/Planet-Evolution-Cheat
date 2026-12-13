using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000046")]
public class TestingZLegacyExt : MonoBehaviour
{
	[Token(Token = "0x2000047")]
	public delegate void NextFunc();

	[Token(Token = "0x2000048")]
	public enum TimingType
	{
		[Token(Token = "0x4000148")]
		SteadyNormalTime,
		[Token(Token = "0x4000149")]
		IgnoreTimeScale,
		[Token(Token = "0x400014A")]
		HalfTimeScale,
		[Token(Token = "0x400014B")]
		VariableTimeScale,
		[Token(Token = "0x400014C")]
		Length
	}

	[Token(Token = "0x400013A")]
	[FieldOffset(Offset = "0x20")]
	public AnimationCurve customAnimationCurve;

	[Token(Token = "0x400013B")]
	[FieldOffset(Offset = "0x28")]
	public Transform pt1;

	[Token(Token = "0x400013C")]
	[FieldOffset(Offset = "0x30")]
	public Transform pt2;

	[Token(Token = "0x400013D")]
	[FieldOffset(Offset = "0x38")]
	public Transform pt3;

	[Token(Token = "0x400013E")]
	[FieldOffset(Offset = "0x40")]
	public Transform pt4;

	[Token(Token = "0x400013F")]
	[FieldOffset(Offset = "0x48")]
	public Transform pt5;

	[Token(Token = "0x4000140")]
	[FieldOffset(Offset = "0x50")]
	private int exampleIter;

	[Token(Token = "0x4000141")]
	[FieldOffset(Offset = "0x58")]
	private string[] exampleFunctions;

	[Token(Token = "0x4000142")]
	[FieldOffset(Offset = "0x60")]
	public bool useEstimatedTime;

	[Token(Token = "0x4000143")]
	[FieldOffset(Offset = "0x68")]
	private Transform ltLogo;

	[Token(Token = "0x4000144")]
	[FieldOffset(Offset = "0x70")]
	private TimingType timingType;

	[Token(Token = "0x4000145")]
	[FieldOffset(Offset = "0x74")]
	private int descrTimeScaleChangeId;

	[Token(Token = "0x4000146")]
	[FieldOffset(Offset = "0x78")]
	private Vector3 origin;

	[Token(Token = "0x6000105")]
	[Address(RVA = "0x21BFFA4", Offset = "0x21BBFA4", VA = "0x21BFFA4")]
	private void Awake()
	{
	}

	[Token(Token = "0x6000106")]
	[Address(RVA = "0x21BFFAC", Offset = "0x21BBFAC", VA = "0x21BFFAC")]
	private void Start()
	{
	}

	[Token(Token = "0x6000107")]
	[Address(RVA = "0x21C00C4", Offset = "0x21BC0C4", VA = "0x21C00C4")]
	private void pauseNow()
	{
	}

	[Token(Token = "0x6000108")]
	[Address(RVA = "0x21C0160", Offset = "0x21BC160", VA = "0x21C0160")]
	private void OnGUI()
	{
	}

	[Token(Token = "0x6000109")]
	[Address(RVA = "0x21C02B0", Offset = "0x21BC2B0", VA = "0x21C02B0")]
	private void endlessCallback()
	{
	}

	[Token(Token = "0x600010A")]
	[Address(RVA = "0x21C0340", Offset = "0x21BC340", VA = "0x21C0340")]
	private void cycleThroughExamples()
	{
	}

	[Token(Token = "0x600010B")]
	[Address(RVA = "0x21C0694", Offset = "0x21BC694", VA = "0x21C0694")]
	public void updateValue3Example()
	{
	}

	[Token(Token = "0x600010C")]
	[Address(RVA = "0x21C0898", Offset = "0x21BC898", VA = "0x21C0898")]
	public void updateValue3ExampleUpdate(Vector3 val)
	{
	}

	[Token(Token = "0x600010D")]
	[Address(RVA = "0x21C08A0", Offset = "0x21BC8A0", VA = "0x21C08A0")]
	public void updateValue3ExampleCallback(Vector3 val)
	{
	}

	[Token(Token = "0x600010E")]
	[Address(RVA = "0x21C08F8", Offset = "0x21BC8F8", VA = "0x21C08F8")]
	public void loopTestClamp()
	{
	}

	[Token(Token = "0x600010F")]
	[Address(RVA = "0x21C0A6C", Offset = "0x21BCA6C", VA = "0x21C0A6C")]
	public void loopTestPingPong()
	{
	}

	[Token(Token = "0x6000110")]
	[Address(RVA = "0x21C0BB0", Offset = "0x21BCBB0", VA = "0x21C0BB0")]
	public void colorExample()
	{
	}

	[Token(Token = "0x6000111")]
	[Address(RVA = "0x21C0C8C", Offset = "0x21BCC8C", VA = "0x21C0C8C")]
	public void moveOnACurveExample()
	{
	}

	[Token(Token = "0x6000112")]
	[Address(RVA = "0x21C0EC4", Offset = "0x21BCEC4", VA = "0x21C0EC4")]
	public void customTweenExample()
	{
	}

	[Token(Token = "0x6000113")]
	[Address(RVA = "0x21C104C", Offset = "0x21BD04C", VA = "0x21C104C")]
	public void moveExample()
	{
	}

	[Token(Token = "0x6000114")]
	[Address(RVA = "0x21C1144", Offset = "0x21BD144", VA = "0x21C1144")]
	public void rotateExample()
	{
	}

	[Token(Token = "0x6000115")]
	[Address(RVA = "0x21C1344", Offset = "0x21BD344", VA = "0x21C1344")]
	public void rotateOnUpdate(float val)
	{
	}

	[Token(Token = "0x6000116")]
	[Address(RVA = "0x21C134C", Offset = "0x21BD34C", VA = "0x21C134C")]
	public void rotateFinished(object hash)
	{
	}

	[Token(Token = "0x6000117")]
	[Address(RVA = "0x21C1480", Offset = "0x21BD480", VA = "0x21C1480")]
	public void scaleExample()
	{
	}

	[Token(Token = "0x6000118")]
	[Address(RVA = "0x21C1564", Offset = "0x21BD564", VA = "0x21C1564")]
	public void updateValueExample()
	{
	}

	[Token(Token = "0x6000119")]
	[Address(RVA = "0x21C170C", Offset = "0x21BD70C", VA = "0x21C170C")]
	public void updateValueExampleCallback(float val, object hash)
	{
	}

	[Token(Token = "0x600011A")]
	[Address(RVA = "0x21C1778", Offset = "0x21BD778", VA = "0x21C1778")]
	public void delayedCallExample()
	{
	}

	[Token(Token = "0x600011B")]
	[Address(RVA = "0x21C18A4", Offset = "0x21BD8A4", VA = "0x21C18A4")]
	public void delayedCallExampleCallback()
	{
	}

	[Token(Token = "0x600011C")]
	[Address(RVA = "0x21C1988", Offset = "0x21BD988", VA = "0x21C1988")]
	public void alphaExample()
	{
	}

	[Token(Token = "0x600011D")]
	[Address(RVA = "0x21C1A84", Offset = "0x21BDA84", VA = "0x21C1A84")]
	public void moveLocalExample()
	{
	}

	[Token(Token = "0x600011E")]
	[Address(RVA = "0x21C1BC8", Offset = "0x21BDBC8", VA = "0x21C1BC8")]
	public void rotateAroundExample()
	{
	}

	[Token(Token = "0x600011F")]
	[Address(RVA = "0x21C1CD8", Offset = "0x21BDCD8", VA = "0x21C1CD8")]
	public void loopPause()
	{
	}

	[Token(Token = "0x6000120")]
	[Address(RVA = "0x21C1D40", Offset = "0x21BDD40", VA = "0x21C1D40")]
	public void loopResume()
	{
	}

	[Token(Token = "0x6000121")]
	[Address(RVA = "0x21C1DA8", Offset = "0x21BDDA8", VA = "0x21C1DA8")]
	public void punchTest()
	{
	}

	[Token(Token = "0x6000122")]
	[Address(RVA = "0x21C1DEC", Offset = "0x21BDDEC", VA = "0x21C1DEC")]
	public TestingZLegacyExt()
	{
	}
}
