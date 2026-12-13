using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

[Token(Token = "0x200004A")]
public class LTDescr
{
	[Token(Token = "0x200004B")]
	public delegate Vector3 EaseTypeDelegate();

	[Token(Token = "0x200004C")]
	public delegate void ActionMethodDelegate();

	[Token(Token = "0x400014F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
	public bool toggle;

	[Token(Token = "0x4000150")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x11")]
	public bool useEstimatedTime;

	[Token(Token = "0x4000151")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x12")]
	public bool useFrames;

	[Token(Token = "0x4000152")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x13")]
	public bool useManualTime;

	[Token(Token = "0x4000153")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x14")]
	public bool usesNormalDt;

	[Token(Token = "0x4000154")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x15")]
	public bool hasInitiliazed;

	[Token(Token = "0x4000155")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x16")]
	public bool hasExtraOnCompletes;

	[Token(Token = "0x4000156")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x17")]
	public bool hasPhysics;

	[Token(Token = "0x4000157")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
	public bool onCompleteOnRepeat;

	[Token(Token = "0x4000158")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x19")]
	public bool onCompleteOnStart;

	[Token(Token = "0x4000159")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1A")]
	public bool useRecursion;

	[Token(Token = "0x400015A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
	public float ratioPassed;

	[Token(Token = "0x400015B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
	public float passed;

	[Token(Token = "0x400015C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x24")]
	public float delay;

	[Token(Token = "0x400015D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
	public float time;

	[Token(Token = "0x400015E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
	public float speed;

	[Token(Token = "0x400015F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
	public float lastVal;

	[Token(Token = "0x4000160")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x34")]
	private uint _id;

	[Token(Token = "0x4000161")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
	public int loopCount;

	[Token(Token = "0x4000162")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
	public uint counter;

	[Token(Token = "0x4000163")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
	public float direction;

	[Token(Token = "0x4000164")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x44")]
	public float directionLast;

	[Token(Token = "0x4000165")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
	public float overshoot;

	[Token(Token = "0x4000166")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
	public float period;

	[Token(Token = "0x4000167")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
	public float scale;

	[Token(Token = "0x4000168")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x54")]
	public bool destroyOnComplete;

	[Token(Token = "0x4000169")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
	public Transform trans;

	[Token(Token = "0x400016A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
	internal Vector3 fromInternal;

	[Token(Token = "0x400016B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x6C")]
	internal Vector3 toInternal;

	[Token(Token = "0x400016C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
	internal Vector3 diff;

	[Token(Token = "0x400016D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x84")]
	internal Vector3 diffDiv2;

	[Token(Token = "0x400016E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x90")]
	public TweenAction type;

	[Token(Token = "0x400016F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x94")]
	private LeanTweenType easeType;

	[Token(Token = "0x4000170")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x98")]
	public LeanTweenType loopType;

	[Token(Token = "0x4000171")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x9C")]
	public bool hasUpdateCallback;

	[Token(Token = "0x4000172")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
	public EaseTypeDelegate easeMethod;

	[Token(Token = "0x4000175")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
	public SpriteRenderer spriteRen;

	[Token(Token = "0x4000176")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
	public RectTransform rectTransform;

	[Token(Token = "0x4000177")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
	public Text uiText;

	[Token(Token = "0x4000178")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
	public Image uiImage;

	[Token(Token = "0x4000179")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
	public RawImage rawImage;

	[Token(Token = "0x400017A")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
	public Sprite[] sprites;

	[Token(Token = "0x400017B")]
	[Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
	public LTDescrOptional _optional;

	[Token(Token = "0x400017C")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static float val;

	[Token(Token = "0x400017D")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x4")]
	public static float dt;

	[Token(Token = "0x400017E")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
	public static Vector3 newVect;

	[Token(Token = "0x17000003")]
	public Vector3 from
	{
		[Token(Token = "0x600012A")]
		[Address(RVA = "0x21C2138", Offset = "0x21BE138", VA = "0x21C2138")]
		get
		{
			return default;
		}
		[Token(Token = "0x600012B")]
		[Address(RVA = "0x21C2148", Offset = "0x21BE148", VA = "0x21C2148")]
		set
		{
		}
	}

	[Token(Token = "0x17000004")]
	public Vector3 to
	{
		[Token(Token = "0x600012C")]
		[Address(RVA = "0x21C2158", Offset = "0x21BE158", VA = "0x21C2158")]
		get
		{
			return default;
		}
		[Token(Token = "0x600012D")]
		[Address(RVA = "0x21C2168", Offset = "0x21BE168", VA = "0x21C2168")]
		set
		{
		}
	}

	[Token(Token = "0x17000005")]
	public ActionMethodDelegate easeInternal
	{
		[Token(Token = "0x600012E")]
		[Address(RVA = "0x21C2178", Offset = "0x21BE178", VA = "0x21C2178")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x600012F")]
		[Address(RVA = "0x21C2184", Offset = "0x21BE184", VA = "0x21C2184")]
		[CompilerGenerated]
		set
		{
		}
	}

	[Token(Token = "0x17000006")]
	public ActionMethodDelegate initInternal
	{
		[Token(Token = "0x6000130")]
		[Address(RVA = "0x21C2190", Offset = "0x21BE190", VA = "0x21C2190")]
		[CompilerGenerated]
		get
		{
			return null;
		}
		[Token(Token = "0x6000131")]
		[Address(RVA = "0x21C219C", Offset = "0x21BE19C", VA = "0x21C219C")]
		[CompilerGenerated]
		set
		{
		}
	}

	[Token(Token = "0x17000007")]
	public Transform toTrans
	{
		[Token(Token = "0x6000132")]
		[Address(RVA = "0x21C21A8", Offset = "0x21BE1A8", VA = "0x21C21A8")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000008")]
	public int uniqueId
	{
		[Token(Token = "0x6000136")]
		[Address(RVA = "0x21C27BC", Offset = "0x21BE7BC", VA = "0x21C27BC")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000009")]
	public int id
	{
		[Token(Token = "0x6000137")]
		[Address(RVA = "0x21BDFD0", Offset = "0x21B9FD0", VA = "0x21BDFD0")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700000A")]
	public LTDescrOptional optional
	{
		[Token(Token = "0x6000138")]
		[Address(RVA = "0x21C27D0", Offset = "0x21BE7D0", VA = "0x21C27D0")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000139")]
		[Address(RVA = "0x21C27DC", Offset = "0x21BE7DC", VA = "0x21C27DC")]
		set
		{
		}
	}

	[Token(Token = "0x6000133")]
	[Address(RVA = "0x21C21C8", Offset = "0x21BE1C8", VA = "0x21C21C8", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6000134")]
	[Address(RVA = "0x21C267C", Offset = "0x21BE67C", VA = "0x21C267C")]
	public LTDescr()
	{
	}

	[Token(Token = "0x6000135")]
	[Address(RVA = "0x21C26EC", Offset = "0x21BE6EC", VA = "0x21C26EC")]
	[Obsolete("Use 'LeanTween.cancel( id )' instead")]
	public LTDescr cancel(GameObject gameObject)
	{
		return null;
	}

	[Token(Token = "0x600013A")]
	[Address(RVA = "0x21C27E8", Offset = "0x21BE7E8", VA = "0x21C27E8")]
	public void reset()
	{
	}

	[Token(Token = "0x600013B")]
	[Address(RVA = "0x21C2924", Offset = "0x21BE924", VA = "0x21C2924")]
	public LTDescr setFollow()
	{
		return null;
	}

	[Token(Token = "0x600013C")]
	[Address(RVA = "0x21C2934", Offset = "0x21BE934", VA = "0x21C2934")]
	public LTDescr setMoveX()
	{
		return null;
	}

	[Token(Token = "0x600013D")]
	[Address(RVA = "0x21C29F4", Offset = "0x21BE9F4", VA = "0x21C29F4")]
	public LTDescr setMoveY()
	{
		return null;
	}

	[Token(Token = "0x600013E")]
	[Address(RVA = "0x21C2AB8", Offset = "0x21BEAB8", VA = "0x21C2AB8")]
	public LTDescr setMoveZ()
	{
		return null;
	}

	[Token(Token = "0x600013F")]
	[Address(RVA = "0x21C2B7C", Offset = "0x21BEB7C", VA = "0x21C2B7C")]
	public LTDescr setMoveLocalX()
	{
		return null;
	}

	[Token(Token = "0x6000140")]
	[Address(RVA = "0x21C2C40", Offset = "0x21BEC40", VA = "0x21C2C40")]
	public LTDescr setMoveLocalY()
	{
		return null;
	}

	[Token(Token = "0x6000141")]
	[Address(RVA = "0x21C2D04", Offset = "0x21BED04", VA = "0x21C2D04")]
	public LTDescr setMoveLocalZ()
	{
		return null;
	}

	[Token(Token = "0x6000142")]
	[Address(RVA = "0x21C2DC8", Offset = "0x21BEDC8", VA = "0x21C2DC8")]
	private void initFromInternal()
	{
	}

	[Token(Token = "0x6000143")]
	[Address(RVA = "0x21C2DD4", Offset = "0x21BEDD4", VA = "0x21C2DD4")]
	public LTDescr setOffset(Vector3 offset)
	{
		return null;
	}

	[Token(Token = "0x6000144")]
	[Address(RVA = "0x21C2DE4", Offset = "0x21BEDE4", VA = "0x21C2DE4")]
	public LTDescr setMoveCurved()
	{
		return null;
	}

	[Token(Token = "0x6000145")]
	[Address(RVA = "0x21C2EA8", Offset = "0x21BEEA8", VA = "0x21C2EA8")]
	public LTDescr setMoveCurvedLocal()
	{
		return null;
	}

	[Token(Token = "0x6000146")]
	[Address(RVA = "0x21C2F6C", Offset = "0x21BEF6C", VA = "0x21C2F6C")]
	public LTDescr setMoveSpline()
	{
		return null;
	}

	[Token(Token = "0x6000147")]
	[Address(RVA = "0x21C3030", Offset = "0x21BF030", VA = "0x21C3030")]
	public LTDescr setMoveSplineLocal()
	{
		return null;
	}

	[Token(Token = "0x6000148")]
	[Address(RVA = "0x21C30F4", Offset = "0x21BF0F4", VA = "0x21C30F4")]
	public LTDescr setScaleX()
	{
		return null;
	}

	[Token(Token = "0x6000149")]
	[Address(RVA = "0x21C31B8", Offset = "0x21BF1B8", VA = "0x21C31B8")]
	public LTDescr setScaleY()
	{
		return null;
	}

	[Token(Token = "0x600014A")]
	[Address(RVA = "0x21C327C", Offset = "0x21BF27C", VA = "0x21C327C")]
	public LTDescr setScaleZ()
	{
		return null;
	}

	[Token(Token = "0x600014B")]
	[Address(RVA = "0x21C3340", Offset = "0x21BF340", VA = "0x21C3340")]
	public LTDescr setRotateX()
	{
		return null;
	}

	[Token(Token = "0x600014C")]
	[Address(RVA = "0x21C3404", Offset = "0x21BF404", VA = "0x21C3404")]
	public LTDescr setRotateY()
	{
		return null;
	}

	[Token(Token = "0x600014D")]
	[Address(RVA = "0x21C34C8", Offset = "0x21BF4C8", VA = "0x21C34C8")]
	public LTDescr setRotateZ()
	{
		return null;
	}

	[Token(Token = "0x600014E")]
	[Address(RVA = "0x21C358C", Offset = "0x21BF58C", VA = "0x21C358C")]
	public LTDescr setRotateAround()
	{
		return null;
	}

	[Token(Token = "0x600014F")]
	[Address(RVA = "0x21C3650", Offset = "0x21BF650", VA = "0x21C3650")]
	public LTDescr setRotateAroundLocal()
	{
		return null;
	}

	[Token(Token = "0x6000150")]
	[Address(RVA = "0x21C3714", Offset = "0x21BF714", VA = "0x21C3714")]
	public LTDescr setAlpha()
	{
		return null;
	}

	[Token(Token = "0x6000151")]
	[Address(RVA = "0x21C37D8", Offset = "0x21BF7D8", VA = "0x21C37D8")]
	public LTDescr setTextAlpha()
	{
		return null;
	}

	[Token(Token = "0x6000152")]
	[Address(RVA = "0x21C389C", Offset = "0x21BF89C", VA = "0x21C389C")]
	public LTDescr setAlphaVertex()
	{
		return null;
	}

	[Token(Token = "0x6000153")]
	[Address(RVA = "0x21C3960", Offset = "0x21BF960", VA = "0x21C3960")]
	public LTDescr setColor()
	{
		return null;
	}

	[Token(Token = "0x6000154")]
	[Address(RVA = "0x21C3A24", Offset = "0x21BFA24", VA = "0x21C3A24")]
	public LTDescr setCallbackColor()
	{
		return null;
	}

	[Token(Token = "0x6000155")]
	[Address(RVA = "0x21C3AE8", Offset = "0x21BFAE8", VA = "0x21C3AE8")]
	public LTDescr setTextColor()
	{
		return null;
	}

	[Token(Token = "0x6000156")]
	[Address(RVA = "0x21C3BAC", Offset = "0x21BFBAC", VA = "0x21C3BAC")]
	public LTDescr setCanvasAlpha()
	{
		return null;
	}

	[Token(Token = "0x6000157")]
	[Address(RVA = "0x21C3C70", Offset = "0x21BFC70", VA = "0x21C3C70")]
	public LTDescr setCanvasGroupAlpha()
	{
		return null;
	}

	[Token(Token = "0x6000158")]
	[Address(RVA = "0x21C3D34", Offset = "0x21BFD34", VA = "0x21C3D34")]
	public LTDescr setCanvasColor()
	{
		return null;
	}

	[Token(Token = "0x6000159")]
	[Address(RVA = "0x21C3DF8", Offset = "0x21BFDF8", VA = "0x21C3DF8")]
	public LTDescr setCanvasMoveX()
	{
		return null;
	}

	[Token(Token = "0x600015A")]
	[Address(RVA = "0x21C3EBC", Offset = "0x21BFEBC", VA = "0x21C3EBC")]
	public LTDescr setCanvasMoveY()
	{
		return null;
	}

	[Token(Token = "0x600015B")]
	[Address(RVA = "0x21C3F80", Offset = "0x21BFF80", VA = "0x21C3F80")]
	public LTDescr setCanvasMoveZ()
	{
		return null;
	}

	[Token(Token = "0x600015C")]
	[Address(RVA = "0x21C4044", Offset = "0x21C0044", VA = "0x21C4044")]
	private void initCanvasRotateAround()
	{
	}

	[Token(Token = "0x600015D")]
	[Address(RVA = "0x21C4088", Offset = "0x21C0088", VA = "0x21C4088")]
	public LTDescr setCanvasRotateAround()
	{
		return null;
	}

	[Token(Token = "0x600015E")]
	[Address(RVA = "0x21C414C", Offset = "0x21C014C", VA = "0x21C414C")]
	public LTDescr setCanvasRotateAroundLocal()
	{
		return null;
	}

	[Token(Token = "0x600015F")]
	[Address(RVA = "0x21C4210", Offset = "0x21C0210", VA = "0x21C4210")]
	public LTDescr setCanvasPlaySprite()
	{
		return null;
	}

	[Token(Token = "0x6000160")]
	[Address(RVA = "0x21C42D4", Offset = "0x21C02D4", VA = "0x21C42D4")]
	public LTDescr setCanvasMove()
	{
		return null;
	}

	[Token(Token = "0x6000161")]
	[Address(RVA = "0x21C4398", Offset = "0x21C0398", VA = "0x21C4398")]
	public LTDescr setCanvasScale()
	{
		return null;
	}

	[Token(Token = "0x6000162")]
	[Address(RVA = "0x21C445C", Offset = "0x21C045C", VA = "0x21C445C")]
	public LTDescr setCanvasSizeDelta()
	{
		return null;
	}

	[Token(Token = "0x6000163")]
	[Address(RVA = "0x21C4520", Offset = "0x21C0520", VA = "0x21C4520")]
	private void callback()
	{
	}

	[Token(Token = "0x6000164")]
	[Address(RVA = "0x21C45A0", Offset = "0x21C05A0", VA = "0x21C45A0")]
	public LTDescr setCallback()
	{
		return null;
	}

	[Token(Token = "0x6000165")]
	[Address(RVA = "0x21C46C4", Offset = "0x21C06C4", VA = "0x21C46C4")]
	public LTDescr setValue3()
	{
		return null;
	}

	[Token(Token = "0x6000166")]
	[Address(RVA = "0x21C47E8", Offset = "0x21C07E8", VA = "0x21C47E8")]
	public LTDescr setMove()
	{
		return null;
	}

	[Token(Token = "0x6000167")]
	[Address(RVA = "0x21C48AC", Offset = "0x21C08AC", VA = "0x21C48AC")]
	public LTDescr setMoveLocal()
	{
		return null;
	}

	[Token(Token = "0x6000168")]
	[Address(RVA = "0x21C4970", Offset = "0x21C0970", VA = "0x21C4970")]
	public LTDescr setMoveToTransform()
	{
		return null;
	}

	[Token(Token = "0x6000169")]
	[Address(RVA = "0x21C4A34", Offset = "0x21C0A34", VA = "0x21C4A34")]
	public LTDescr setRotate()
	{
		return null;
	}

	[Token(Token = "0x600016A")]
	[Address(RVA = "0x21C4AF8", Offset = "0x21C0AF8", VA = "0x21C4AF8")]
	public LTDescr setRotateLocal()
	{
		return null;
	}

	[Token(Token = "0x600016B")]
	[Address(RVA = "0x21C4BBC", Offset = "0x21C0BBC", VA = "0x21C4BBC")]
	public LTDescr setScale()
	{
		return null;
	}

	[Token(Token = "0x600016C")]
	[Address(RVA = "0x21C4C80", Offset = "0x21C0C80", VA = "0x21C4C80")]
	public LTDescr setGUIMove()
	{
		return null;
	}

	[Token(Token = "0x600016D")]
	[Address(RVA = "0x21C4D44", Offset = "0x21C0D44", VA = "0x21C4D44")]
	public LTDescr setGUIMoveMargin()
	{
		return null;
	}

	[Token(Token = "0x600016E")]
	[Address(RVA = "0x21C4E08", Offset = "0x21C0E08", VA = "0x21C4E08")]
	public LTDescr setGUIScale()
	{
		return null;
	}

	[Token(Token = "0x600016F")]
	[Address(RVA = "0x21C4ECC", Offset = "0x21C0ECC", VA = "0x21C4ECC")]
	public LTDescr setGUIAlpha()
	{
		return null;
	}

	[Token(Token = "0x6000170")]
	[Address(RVA = "0x21C4F90", Offset = "0x21C0F90", VA = "0x21C4F90")]
	public LTDescr setGUIRotate()
	{
		return null;
	}

	[Token(Token = "0x6000171")]
	[Address(RVA = "0x21C5054", Offset = "0x21C1054", VA = "0x21C5054")]
	public LTDescr setDelayedSound()
	{
		return null;
	}

	[Token(Token = "0x6000172")]
	[Address(RVA = "0x21C5118", Offset = "0x21C1118", VA = "0x21C5118")]
	public LTDescr setTarget(Transform trans)
	{
		return null;
	}

	[Token(Token = "0x6000173")]
	[Address(RVA = "0x21C5138", Offset = "0x21C1138", VA = "0x21C5138")]
	private void init()
	{
	}

	[Token(Token = "0x6000174")]
	[Address(RVA = "0x21C5394", Offset = "0x21C1394", VA = "0x21C5394")]
	private void initSpeed()
	{
	}

	[Token(Token = "0x6000175")]
	[Address(RVA = "0x21C5484", Offset = "0x21C1484", VA = "0x21C5484")]
	public LTDescr updateNow()
	{
		return null;
	}

	[Token(Token = "0x6000176")]
	[Address(RVA = "0x21C54A4", Offset = "0x21C14A4", VA = "0x21C54A4")]
	public bool updateInternal()
	{
		return default;
	}

	[Token(Token = "0x6000177")]
	[Address(RVA = "0x21C528C", Offset = "0x21C128C", VA = "0x21C528C")]
	public void callOnCompletes()
	{
	}

	[Token(Token = "0x6000178")]
	[Address(RVA = "0x21C5778", Offset = "0x21C1778", VA = "0x21C5778")]
	public LTDescr setFromColor(Color col)
	{
		return null;
	}

	[Token(Token = "0x6000179")]
	[Address(RVA = "0x21C57B8", Offset = "0x21C17B8", VA = "0x21C57B8")]
	private static void alphaRecursive(Transform transform, float val, bool useRecursion = true)
	{
	}

	[Token(Token = "0x600017A")]
	[Address(RVA = "0x21C5C5C", Offset = "0x21C1C5C", VA = "0x21C5C5C")]
	private static void colorRecursive(Transform transform, Color toColor, bool useRecursion = true)
	{
	}

	[Token(Token = "0x600017B")]
	[Address(RVA = "0x21C6014", Offset = "0x21C2014", VA = "0x21C6014")]
	private static void alphaRecursive(RectTransform rectTransform, float val, int recursiveLevel = 0)
	{
	}

	[Token(Token = "0x600017C")]
	[Address(RVA = "0x21C6420", Offset = "0x21C2420", VA = "0x21C6420")]
	private static void alphaRecursiveSprite(Transform transform, float val)
	{
	}

	[Token(Token = "0x600017D")]
	[Address(RVA = "0x21C67C4", Offset = "0x21C27C4", VA = "0x21C67C4")]
	private static void colorRecursiveSprite(Transform transform, Color toColor)
	{
	}

	[Token(Token = "0x600017E")]
	[Address(RVA = "0x21C6B98", Offset = "0x21C2B98", VA = "0x21C6B98")]
	private static void colorRecursive(RectTransform rectTransform, Color toColor)
	{
	}

	[Token(Token = "0x600017F")]
	[Address(RVA = "0x21C6FA4", Offset = "0x21C2FA4", VA = "0x21C6FA4")]
	private static void textAlphaChildrenRecursive(Transform trans, float val, bool useRecursion = true)
	{
	}

	[Token(Token = "0x6000180")]
	[Address(RVA = "0x21C7328", Offset = "0x21C3328", VA = "0x21C7328")]
	private static void textAlphaRecursive(Transform trans, float val, bool useRecursion = true)
	{
	}

	[Token(Token = "0x6000181")]
	[Address(RVA = "0x21C767C", Offset = "0x21C367C", VA = "0x21C767C")]
	private static void textColorRecursive(Transform trans, Color toColor)
	{
	}

	[Token(Token = "0x6000182")]
	[Address(RVA = "0x21C7A08", Offset = "0x21C3A08", VA = "0x21C7A08")]
	private static Color tweenColor(LTDescr tween, float val)
	{
		return default;
	}

	[Token(Token = "0x6000183")]
	[Address(RVA = "0x21C7A70", Offset = "0x21C3A70", VA = "0x21C7A70")]
	public LTDescr pause()
	{
		return null;
	}

	[Token(Token = "0x6000184")]
	[Address(RVA = "0x21C7A90", Offset = "0x21C3A90", VA = "0x21C7A90")]
	public LTDescr resume()
	{
		return null;
	}

	[Token(Token = "0x6000185")]
	[Address(RVA = "0x21C7AA0", Offset = "0x21C3AA0", VA = "0x21C7AA0")]
	public LTDescr setAxis(Vector3 axis)
	{
		return null;
	}

	[Token(Token = "0x6000186")]
	[Address(RVA = "0x21BEBC8", Offset = "0x21BABC8", VA = "0x21BEBC8")]
	public LTDescr setDelay(float delay)
	{
		return null;
	}

	[Token(Token = "0x6000187")]
	[Address(RVA = "0x21BC868", Offset = "0x21B8868", VA = "0x21BC868")]
	public LTDescr setEase(LeanTweenType easeType)
	{
		return null;
	}

	[Token(Token = "0x6000188")]
	[Address(RVA = "0x21C7AC4", Offset = "0x21C3AC4", VA = "0x21C7AC4")]
	public LTDescr setEaseLinear()
	{
		return null;
	}

	[Token(Token = "0x6000189")]
	[Address(RVA = "0x21C8DD4", Offset = "0x21C4DD4", VA = "0x21C8DD4")]
	public LTDescr setEaseSpring()
	{
		return null;
	}

	[Token(Token = "0x600018A")]
	[Address(RVA = "0x21C7BE4", Offset = "0x21C3BE4", VA = "0x21C7BE4")]
	public LTDescr setEaseInQuad()
	{
		return null;
	}

	[Token(Token = "0x600018B")]
	[Address(RVA = "0x21C7B54", Offset = "0x21C3B54", VA = "0x21C7B54")]
	public LTDescr setEaseOutQuad()
	{
		return null;
	}

	[Token(Token = "0x600018C")]
	[Address(RVA = "0x21C7C74", Offset = "0x21C3C74", VA = "0x21C7C74")]
	public LTDescr setEaseInOutQuad()
	{
		return null;
	}

	[Token(Token = "0x600018D")]
	[Address(RVA = "0x21C7D04", Offset = "0x21C3D04", VA = "0x21C7D04")]
	public LTDescr setEaseInCubic()
	{
		return null;
	}

	[Token(Token = "0x600018E")]
	[Address(RVA = "0x21C7D94", Offset = "0x21C3D94", VA = "0x21C7D94")]
	public LTDescr setEaseOutCubic()
	{
		return null;
	}

	[Token(Token = "0x600018F")]
	[Address(RVA = "0x21C7E24", Offset = "0x21C3E24", VA = "0x21C7E24")]
	public LTDescr setEaseInOutCubic()
	{
		return null;
	}

	[Token(Token = "0x6000190")]
	[Address(RVA = "0x21C7EB4", Offset = "0x21C3EB4", VA = "0x21C7EB4")]
	public LTDescr setEaseInQuart()
	{
		return null;
	}

	[Token(Token = "0x6000191")]
	[Address(RVA = "0x21C7F44", Offset = "0x21C3F44", VA = "0x21C7F44")]
	public LTDescr setEaseOutQuart()
	{
		return null;
	}

	[Token(Token = "0x6000192")]
	[Address(RVA = "0x21C7FD4", Offset = "0x21C3FD4", VA = "0x21C7FD4")]
	public LTDescr setEaseInOutQuart()
	{
		return null;
	}

	[Token(Token = "0x6000193")]
	[Address(RVA = "0x21C8064", Offset = "0x21C4064", VA = "0x21C8064")]
	public LTDescr setEaseInQuint()
	{
		return null;
	}

	[Token(Token = "0x6000194")]
	[Address(RVA = "0x21C80F4", Offset = "0x21C40F4", VA = "0x21C80F4")]
	public LTDescr setEaseOutQuint()
	{
		return null;
	}

	[Token(Token = "0x6000195")]
	[Address(RVA = "0x21C8184", Offset = "0x21C4184", VA = "0x21C8184")]
	public LTDescr setEaseInOutQuint()
	{
		return null;
	}

	[Token(Token = "0x6000196")]
	[Address(RVA = "0x21C8214", Offset = "0x21C4214", VA = "0x21C8214")]
	public LTDescr setEaseInSine()
	{
		return null;
	}

	[Token(Token = "0x6000197")]
	[Address(RVA = "0x21C82A4", Offset = "0x21C42A4", VA = "0x21C82A4")]
	public LTDescr setEaseOutSine()
	{
		return null;
	}

	[Token(Token = "0x6000198")]
	[Address(RVA = "0x21C8334", Offset = "0x21C4334", VA = "0x21C8334")]
	public LTDescr setEaseInOutSine()
	{
		return null;
	}

	[Token(Token = "0x6000199")]
	[Address(RVA = "0x21C83C4", Offset = "0x21C43C4", VA = "0x21C83C4")]
	public LTDescr setEaseInExpo()
	{
		return null;
	}

	[Token(Token = "0x600019A")]
	[Address(RVA = "0x21C8454", Offset = "0x21C4454", VA = "0x21C8454")]
	public LTDescr setEaseOutExpo()
	{
		return null;
	}

	[Token(Token = "0x600019B")]
	[Address(RVA = "0x21C84E4", Offset = "0x21C44E4", VA = "0x21C84E4")]
	public LTDescr setEaseInOutExpo()
	{
		return null;
	}

	[Token(Token = "0x600019C")]
	[Address(RVA = "0x21C8574", Offset = "0x21C4574", VA = "0x21C8574")]
	public LTDescr setEaseInCirc()
	{
		return null;
	}

	[Token(Token = "0x600019D")]
	[Address(RVA = "0x21C8604", Offset = "0x21C4604", VA = "0x21C8604")]
	public LTDescr setEaseOutCirc()
	{
		return null;
	}

	[Token(Token = "0x600019E")]
	[Address(RVA = "0x21C8694", Offset = "0x21C4694", VA = "0x21C8694")]
	public LTDescr setEaseInOutCirc()
	{
		return null;
	}

	[Token(Token = "0x600019F")]
	[Address(RVA = "0x21C8724", Offset = "0x21C4724", VA = "0x21C8724")]
	public LTDescr setEaseInBounce()
	{
		return null;
	}

	[Token(Token = "0x60001A0")]
	[Address(RVA = "0x21C87B4", Offset = "0x21C47B4", VA = "0x21C87B4")]
	public LTDescr setEaseOutBounce()
	{
		return null;
	}

	[Token(Token = "0x60001A1")]
	[Address(RVA = "0x21C8844", Offset = "0x21C4844", VA = "0x21C8844")]
	public LTDescr setEaseInOutBounce()
	{
		return null;
	}

	[Token(Token = "0x60001A2")]
	[Address(RVA = "0x21C88D4", Offset = "0x21C48D4", VA = "0x21C88D4")]
	public LTDescr setEaseInBack()
	{
		return null;
	}

	[Token(Token = "0x60001A3")]
	[Address(RVA = "0x21C8964", Offset = "0x21C4964", VA = "0x21C8964")]
	public LTDescr setEaseOutBack()
	{
		return null;
	}

	[Token(Token = "0x60001A4")]
	[Address(RVA = "0x21C89F4", Offset = "0x21C49F4", VA = "0x21C89F4")]
	public LTDescr setEaseInOutBack()
	{
		return null;
	}

	[Token(Token = "0x60001A5")]
	[Address(RVA = "0x21C8A84", Offset = "0x21C4A84", VA = "0x21C8A84")]
	public LTDescr setEaseInElastic()
	{
		return null;
	}

	[Token(Token = "0x60001A6")]
	[Address(RVA = "0x21C8B14", Offset = "0x21C4B14", VA = "0x21C8B14")]
	public LTDescr setEaseOutElastic()
	{
		return null;
	}

	[Token(Token = "0x60001A7")]
	[Address(RVA = "0x21C8BA4", Offset = "0x21C4BA4", VA = "0x21C8BA4")]
	public LTDescr setEaseInOutElastic()
	{
		return null;
	}

	[Token(Token = "0x60001A8")]
	[Address(RVA = "0x21C8C34", Offset = "0x21C4C34", VA = "0x21C8C34")]
	public LTDescr setEasePunch()
	{
		return null;
	}

	[Token(Token = "0x60001A9")]
	[Address(RVA = "0x21C8D04", Offset = "0x21C4D04", VA = "0x21C8D04")]
	public LTDescr setEaseShake()
	{
		return null;
	}

	[Token(Token = "0x60001AA")]
	[Address(RVA = "0x21C8E64", Offset = "0x21C4E64", VA = "0x21C8E64")]
	private Vector3 tweenOnCurve()
	{
		return default;
	}

	[Token(Token = "0x60001AB")]
	[Address(RVA = "0x21C8F2C", Offset = "0x21C4F2C", VA = "0x21C8F2C")]
	private Vector3 easeInOutQuad()
	{
		return default;
	}

	[Token(Token = "0x60001AC")]
	[Address(RVA = "0x21C8FD4", Offset = "0x21C4FD4", VA = "0x21C8FD4")]
	private Vector3 easeInQuad()
	{
		return default;
	}

	[Token(Token = "0x60001AD")]
	[Address(RVA = "0x21C9054", Offset = "0x21C5054", VA = "0x21C9054")]
	private Vector3 easeOutQuad()
	{
		return default;
	}

	[Token(Token = "0x60001AE")]
	[Address(RVA = "0x21C90DC", Offset = "0x21C50DC", VA = "0x21C90DC")]
	private Vector3 easeLinear()
	{
		return default;
	}

	[Token(Token = "0x60001AF")]
	[Address(RVA = "0x21C915C", Offset = "0x21C515C", VA = "0x21C915C")]
	private Vector3 easeSpring()
	{
		return default;
	}

	[Token(Token = "0x60001B0")]
	[Address(RVA = "0x21C9264", Offset = "0x21C5264", VA = "0x21C9264")]
	private Vector3 easeInCubic()
	{
		return default;
	}

	[Token(Token = "0x60001B1")]
	[Address(RVA = "0x21C92E8", Offset = "0x21C52E8", VA = "0x21C92E8")]
	private Vector3 easeOutCubic()
	{
		return default;
	}

	[Token(Token = "0x60001B2")]
	[Address(RVA = "0x21C937C", Offset = "0x21C537C", VA = "0x21C937C")]
	private Vector3 easeInOutCubic()
	{
		return default;
	}

	[Token(Token = "0x60001B3")]
	[Address(RVA = "0x21C942C", Offset = "0x21C542C", VA = "0x21C942C")]
	private Vector3 easeInQuart()
	{
		return default;
	}

	[Token(Token = "0x60001B4")]
	[Address(RVA = "0x21C94B4", Offset = "0x21C54B4", VA = "0x21C94B4")]
	private Vector3 easeOutQuart()
	{
		return default;
	}

	[Token(Token = "0x60001B5")]
	[Address(RVA = "0x21C954C", Offset = "0x21C554C", VA = "0x21C954C")]
	private Vector3 easeInOutQuart()
	{
		return default;
	}

	[Token(Token = "0x60001B6")]
	[Address(RVA = "0x21C9628", Offset = "0x21C5628", VA = "0x21C9628")]
	private Vector3 easeInQuint()
	{
		return default;
	}

	[Token(Token = "0x60001B7")]
	[Address(RVA = "0x21C96B4", Offset = "0x21C56B4", VA = "0x21C96B4")]
	private Vector3 easeOutQuint()
	{
		return default;
	}

	[Token(Token = "0x60001B8")]
	[Address(RVA = "0x21C9750", Offset = "0x21C5750", VA = "0x21C9750")]
	private Vector3 easeInOutQuint()
	{
		return default;
	}

	[Token(Token = "0x60001B9")]
	[Address(RVA = "0x21C9810", Offset = "0x21C5810", VA = "0x21C9810")]
	private Vector3 easeInSine()
	{
		return default;
	}

	[Token(Token = "0x60001BA")]
	[Address(RVA = "0x21C98D8", Offset = "0x21C58D8", VA = "0x21C98D8")]
	private Vector3 easeOutSine()
	{
		return default;
	}

	[Token(Token = "0x60001BB")]
	[Address(RVA = "0x21C9998", Offset = "0x21C5998", VA = "0x21C9998")]
	private Vector3 easeInOutSine()
	{
		return default;
	}

	[Token(Token = "0x60001BC")]
	[Address(RVA = "0x21C9A30", Offset = "0x21C5A30", VA = "0x21C9A30")]
	private Vector3 easeInExpo()
	{
		return default;
	}

	[Token(Token = "0x60001BD")]
	[Address(RVA = "0x21C9AC4", Offset = "0x21C5AC4", VA = "0x21C9AC4")]
	private Vector3 easeOutExpo()
	{
		return default;
	}

	[Token(Token = "0x60001BE")]
	[Address(RVA = "0x21C9B54", Offset = "0x21C5B54", VA = "0x21C9B54")]
	private Vector3 easeInOutExpo()
	{
		return default;
	}

	[Token(Token = "0x60001BF")]
	[Address(RVA = "0x21C9C24", Offset = "0x21C5C24", VA = "0x21C9C24")]
	private Vector3 easeInCirc()
	{
		return default;
	}

	[Token(Token = "0x60001C0")]
	[Address(RVA = "0x21C9CBC", Offset = "0x21C5CBC", VA = "0x21C9CBC")]
	private Vector3 easeOutCirc()
	{
		return default;
	}

	[Token(Token = "0x60001C1")]
	[Address(RVA = "0x21C9D50", Offset = "0x21C5D50", VA = "0x21C9D50")]
	private Vector3 easeInOutCirc()
	{
		return default;
	}

	[Token(Token = "0x60001C2")]
	[Address(RVA = "0x21C9E38", Offset = "0x21C5E38", VA = "0x21C9E38")]
	private Vector3 easeInBounce()
	{
		return default;
	}

	[Token(Token = "0x60001C3")]
	[Address(RVA = "0x21C9F68", Offset = "0x21C5F68", VA = "0x21C9F68")]
	private Vector3 easeOutBounce()
	{
		return default;
	}

	[Token(Token = "0x60001C4")]
	[Address(RVA = "0x21CA100", Offset = "0x21C6100", VA = "0x21CA100")]
	private Vector3 easeInOutBounce()
	{
		return default;
	}

	[Token(Token = "0x60001C5")]
	[Address(RVA = "0x21CA2D8", Offset = "0x21C62D8", VA = "0x21CA2D8")]
	private Vector3 easeInBack()
	{
		return default;
	}

	[Token(Token = "0x60001C6")]
	[Address(RVA = "0x21CA390", Offset = "0x21C6390", VA = "0x21CA390")]
	private Vector3 easeOutBack()
	{
		return default;
	}

	[Token(Token = "0x60001C7")]
	[Address(RVA = "0x21CA440", Offset = "0x21C6440", VA = "0x21CA440")]
	private Vector3 easeInOutBack()
	{
		return default;
	}

	[Token(Token = "0x60001C8")]
	[Address(RVA = "0x21CA53C", Offset = "0x21C653C", VA = "0x21CA53C")]
	private Vector3 easeInElastic()
	{
		return default;
	}

	[Token(Token = "0x60001C9")]
	[Address(RVA = "0x21CA624", Offset = "0x21C6624", VA = "0x21CA624")]
	private Vector3 easeOutElastic()
	{
		return default;
	}

	[Token(Token = "0x60001CA")]
	[Address(RVA = "0x21CA70C", Offset = "0x21C670C", VA = "0x21CA70C")]
	private Vector3 easeInOutElastic()
	{
		return default;
	}

	[Token(Token = "0x60001CB")]
	[Address(RVA = "0x21CA7F4", Offset = "0x21C67F4", VA = "0x21CA7F4")]
	public LTDescr setOvershoot(float overshoot)
	{
		return null;
	}

	[Token(Token = "0x60001CC")]
	[Address(RVA = "0x21CA800", Offset = "0x21C6800", VA = "0x21CA800")]
	public LTDescr setPeriod(float period)
	{
		return null;
	}

	[Token(Token = "0x60001CD")]
	[Address(RVA = "0x21CA80C", Offset = "0x21C680C", VA = "0x21CA80C")]
	public LTDescr setScale(float scale)
	{
		return null;
	}

	[Token(Token = "0x60001CE")]
	[Address(RVA = "0x21BEB2C", Offset = "0x21BAB2C", VA = "0x21BEB2C")]
	public LTDescr setEase(AnimationCurve easeCurve)
	{
		return null;
	}

	[Token(Token = "0x60001CF")]
	[Address(RVA = "0x21CA818", Offset = "0x21C6818", VA = "0x21CA818")]
	public LTDescr setTo(Vector3 to)
	{
		return null;
	}

	[Token(Token = "0x60001D0")]
	[Address(RVA = "0x21CA850", Offset = "0x21C6850", VA = "0x21CA850")]
	public LTDescr setTo(Transform to)
	{
		return null;
	}

	[Token(Token = "0x60001D1")]
	[Address(RVA = "0x21CA870", Offset = "0x21C6870", VA = "0x21CA870")]
	public LTDescr setFrom(Vector3 from)
	{
		return null;
	}

	[Token(Token = "0x60001D2")]
	[Address(RVA = "0x21CA940", Offset = "0x21C6940", VA = "0x21CA940")]
	public LTDescr setFrom(float from)
	{
		return null;
	}

	[Token(Token = "0x60001D3")]
	[Address(RVA = "0x21CA950", Offset = "0x21C6950", VA = "0x21CA950")]
	public LTDescr setDiff(Vector3 diff)
	{
		return null;
	}

	[Token(Token = "0x60001D4")]
	[Address(RVA = "0x21CA960", Offset = "0x21C6960", VA = "0x21CA960")]
	public LTDescr setHasInitialized(bool has)
	{
		return null;
	}

	[Token(Token = "0x60001D5")]
	[Address(RVA = "0x21CA96C", Offset = "0x21C696C", VA = "0x21CA96C")]
	public LTDescr setId(uint id, uint global_counter)
	{
		return null;
	}

	[Token(Token = "0x60001D6")]
	[Address(RVA = "0x21CA97C", Offset = "0x21C697C", VA = "0x21CA97C")]
	public LTDescr setPassed(float passed)
	{
		return null;
	}

	[Token(Token = "0x60001D7")]
	[Address(RVA = "0x21CA988", Offset = "0x21C6988", VA = "0x21CA988")]
	public LTDescr setTime(float time)
	{
		return null;
	}

	[Token(Token = "0x60001D8")]
	[Address(RVA = "0x21CA9A8", Offset = "0x21C69A8", VA = "0x21CA9A8")]
	public LTDescr setSpeed(float speed)
	{
		return null;
	}

	[Token(Token = "0x60001D9")]
	[Address(RVA = "0x21BC2E8", Offset = "0x21B82E8", VA = "0x21BC2E8")]
	public LTDescr setRepeat(int repeat)
	{
		return null;
	}

	[Token(Token = "0x60001DA")]
	[Address(RVA = "0x21CA9E4", Offset = "0x21C69E4", VA = "0x21CA9E4")]
	public LTDescr setLoopType(LeanTweenType loopType)
	{
		return null;
	}

	[Token(Token = "0x60001DB")]
	[Address(RVA = "0x21BDFC0", Offset = "0x21B9FC0", VA = "0x21BDFC0")]
	public LTDescr setUseEstimatedTime(bool useEstimatedTime)
	{
		return null;
	}

	[Token(Token = "0x60001DC")]
	[Address(RVA = "0x21CA9F0", Offset = "0x21C69F0", VA = "0x21CA9F0")]
	public LTDescr setIgnoreTimeScale(bool useUnScaledTime)
	{
		return null;
	}

	[Token(Token = "0x60001DD")]
	[Address(RVA = "0x21CAA00", Offset = "0x21C6A00", VA = "0x21CAA00")]
	public LTDescr setUseFrames(bool useFrames)
	{
		return null;
	}

	[Token(Token = "0x60001DE")]
	[Address(RVA = "0x21CAA10", Offset = "0x21C6A10", VA = "0x21CAA10")]
	public LTDescr setUseManualTime(bool useManualTime)
	{
		return null;
	}

	[Token(Token = "0x60001DF")]
	[Address(RVA = "0x21CAA20", Offset = "0x21C6A20", VA = "0x21CAA20")]
	public LTDescr setLoopCount(int loopCount)
	{
		return null;
	}

	[Token(Token = "0x60001E0")]
	[Address(RVA = "0x21CAA34", Offset = "0x21C6A34", VA = "0x21CAA34")]
	public LTDescr setLoopOnce()
	{
		return null;
	}

	[Token(Token = "0x60001E1")]
	[Address(RVA = "0x21BE450", Offset = "0x21BA450", VA = "0x21BE450")]
	public LTDescr setLoopClamp()
	{
		return null;
	}

	[Token(Token = "0x60001E2")]
	[Address(RVA = "0x21CAA44", Offset = "0x21C6A44", VA = "0x21CAA44")]
	public LTDescr setLoopClamp(int loops)
	{
		return null;
	}

	[Token(Token = "0x60001E3")]
	[Address(RVA = "0x21BE20C", Offset = "0x21BA20C", VA = "0x21BE20C")]
	public LTDescr setLoopPingPong()
	{
		return null;
	}

	[Token(Token = "0x60001E4")]
	[Address(RVA = "0x21BE5DC", Offset = "0x21BA5DC", VA = "0x21BE5DC")]
	public LTDescr setLoopPingPong(int loops)
	{
		return null;
	}

	[Token(Token = "0x60001E5")]
	[Address(RVA = "0x21BD5E8", Offset = "0x21B95E8", VA = "0x21BD5E8")]
	public LTDescr setOnComplete(Action onComplete)
	{
		return null;
	}

	[Token(Token = "0x60001E6")]
	[Address(RVA = "0x21BEF1C", Offset = "0x21BAF1C", VA = "0x21BEF1C")]
	public LTDescr setOnComplete(Action<object> onComplete)
	{
		return null;
	}

	[Token(Token = "0x60001E7")]
	[Address(RVA = "0x21CAA50", Offset = "0x21C6A50", VA = "0x21CAA50")]
	public LTDescr setOnComplete(Action<object> onComplete, object onCompleteParam)
	{
		return null;
	}

	[Token(Token = "0x60001E8")]
	[Address(RVA = "0x21BEF44", Offset = "0x21BAF44", VA = "0x21BEF44")]
	public LTDescr setOnCompleteParam(object onCompleteParam)
	{
		return null;
	}

	[Token(Token = "0x60001E9")]
	[Address(RVA = "0x21BDF98", Offset = "0x21B9F98", VA = "0x21BDF98")]
	public LTDescr setOnUpdate(Action<float> onUpdate)
	{
		return null;
	}

	[Token(Token = "0x60001EA")]
	[Address(RVA = "0x21CAA80", Offset = "0x21C6A80", VA = "0x21CAA80")]
	public LTDescr setOnUpdateRatio(Action<float, float> onUpdate)
	{
		return null;
	}

	[Token(Token = "0x60001EB")]
	[Address(RVA = "0x21CAAA8", Offset = "0x21C6AA8", VA = "0x21CAAA8")]
	public LTDescr setOnUpdateObject(Action<float, object> onUpdate)
	{
		return null;
	}

	[Token(Token = "0x60001EC")]
	[Address(RVA = "0x21CAAD0", Offset = "0x21C6AD0", VA = "0x21CAAD0")]
	public LTDescr setOnUpdateVector2(Action<Vector2> onUpdate)
	{
		return null;
	}

	[Token(Token = "0x60001ED")]
	[Address(RVA = "0x21BE230", Offset = "0x21BA230", VA = "0x21BE230")]
	public LTDescr setOnUpdateVector3(Action<Vector3> onUpdate)
	{
		return null;
	}

	[Token(Token = "0x60001EE")]
	[Address(RVA = "0x21CAAF8", Offset = "0x21C6AF8", VA = "0x21CAAF8")]
	public LTDescr setOnUpdateColor(Action<Color> onUpdate)
	{
		return null;
	}

	[Token(Token = "0x60001EF")]
	[Address(RVA = "0x21CAB20", Offset = "0x21C6B20", VA = "0x21CAB20")]
	public LTDescr setOnUpdateColor(Action<Color, object> onUpdate)
	{
		return null;
	}

	[Token(Token = "0x60001F0")]
	[Address(RVA = "0x21CAB48", Offset = "0x21C6B48", VA = "0x21CAB48")]
	public LTDescr setOnUpdate(Action<Color> onUpdate)
	{
		return null;
	}

	[Token(Token = "0x60001F1")]
	[Address(RVA = "0x21CAB70", Offset = "0x21C6B70", VA = "0x21CAB70")]
	public LTDescr setOnUpdate(Action<Color, object> onUpdate)
	{
		return null;
	}

	[Token(Token = "0x60001F2")]
	[Address(RVA = "0x21CAB98", Offset = "0x21C6B98", VA = "0x21CAB98")]
	public LTDescr setOnUpdate(Action<float, object> onUpdate, [Optional] object onUpdateParam)
	{
		return null;
	}

	[Token(Token = "0x60001F3")]
	[Address(RVA = "0x21CABC8", Offset = "0x21C6BC8", VA = "0x21CABC8")]
	public LTDescr setOnUpdate(Action<Vector3, object> onUpdate, [Optional] object onUpdateParam)
	{
		return null;
	}

	[Token(Token = "0x60001F4")]
	[Address(RVA = "0x21CABF8", Offset = "0x21C6BF8", VA = "0x21CABF8")]
	public LTDescr setOnUpdate(Action<Vector2> onUpdate, [Optional] object onUpdateParam)
	{
		return null;
	}

	[Token(Token = "0x60001F5")]
	[Address(RVA = "0x21CAC28", Offset = "0x21C6C28", VA = "0x21CAC28")]
	public LTDescr setOnUpdate(Action<Vector3> onUpdate, [Optional] object onUpdateParam)
	{
		return null;
	}

	[Token(Token = "0x60001F6")]
	[Address(RVA = "0x21BF3C0", Offset = "0x21BB3C0", VA = "0x21BF3C0")]
	public LTDescr setOnUpdateParam(object onUpdateParam)
	{
		return null;
	}

	[Token(Token = "0x60001F7")]
	[Address(RVA = "0x21BC224", Offset = "0x21B8224", VA = "0x21BC224")]
	public LTDescr setOrientToPath(bool doesOrient)
	{
		return null;
	}

	[Token(Token = "0x60001F8")]
	[Address(RVA = "0x21CAC58", Offset = "0x21C6C58", VA = "0x21CAC58")]
	public LTDescr setOrientToPath2d(bool doesOrient2d)
	{
		return null;
	}

	[Token(Token = "0x60001F9")]
	[Address(RVA = "0x21CACB8", Offset = "0x21C6CB8", VA = "0x21CACB8")]
	public LTDescr setRect(LTRect rect)
	{
		return null;
	}

	[Token(Token = "0x60001FA")]
	[Address(RVA = "0x21CACD8", Offset = "0x21C6CD8", VA = "0x21CACD8")]
	public LTDescr setRect(Rect rect)
	{
		return null;
	}

	[Token(Token = "0x60001FB")]
	[Address(RVA = "0x21CAD78", Offset = "0x21C6D78", VA = "0x21CAD78")]
	public LTDescr setPath(LTBezierPath path)
	{
		return null;
	}

	[Token(Token = "0x60001FC")]
	[Address(RVA = "0x21CAD98", Offset = "0x21C6D98", VA = "0x21CAD98")]
	public LTDescr setPoint(Vector3 point)
	{
		return null;
	}

	[Token(Token = "0x60001FD")]
	[Address(RVA = "0x21CADBC", Offset = "0x21C6DBC", VA = "0x21CADBC")]
	public LTDescr setDestroyOnComplete(bool doesDestroy)
	{
		return null;
	}

	[Token(Token = "0x60001FE")]
	[Address(RVA = "0x21CADC8", Offset = "0x21C6DC8", VA = "0x21CADC8")]
	public LTDescr setAudio(object audio)
	{
		return null;
	}

	[Token(Token = "0x60001FF")]
	[Address(RVA = "0x21CA9D8", Offset = "0x21C69D8", VA = "0x21CA9D8")]
	public LTDescr setOnCompleteOnRepeat(bool isOn)
	{
		return null;
	}

	[Token(Token = "0x6000200")]
	[Address(RVA = "0x21CADE8", Offset = "0x21C6DE8", VA = "0x21CADE8")]
	public LTDescr setOnCompleteOnStart(bool isOn)
	{
		return null;
	}

	[Token(Token = "0x6000201")]
	[Address(RVA = "0x21CADF4", Offset = "0x21C6DF4", VA = "0x21CADF4")]
	public LTDescr setRect(RectTransform rect)
	{
		return null;
	}

	[Token(Token = "0x6000202")]
	[Address(RVA = "0x21CAE00", Offset = "0x21C6E00", VA = "0x21CAE00")]
	public LTDescr setSprites(Sprite[] sprites)
	{
		return null;
	}

	[Token(Token = "0x6000203")]
	[Address(RVA = "0x21CAE0C", Offset = "0x21C6E0C", VA = "0x21CAE0C")]
	public LTDescr setFrameRate(float frameRate)
	{
		return null;
	}

	[Token(Token = "0x6000204")]
	[Address(RVA = "0x21CAE38", Offset = "0x21C6E38", VA = "0x21CAE38")]
	public LTDescr setOnStart(Action onStart)
	{
		return null;
	}

	[Token(Token = "0x6000205")]
	[Address(RVA = "0x21CAE58", Offset = "0x21C6E58", VA = "0x21CAE58")]
	public LTDescr setDirection(float direction)
	{
		return null;
	}

	[Token(Token = "0x6000206")]
	[Address(RVA = "0x21CB020", Offset = "0x21C7020", VA = "0x21CB020")]
	public LTDescr setRecursive(bool useRecursion)
	{
		return null;
	}
}
