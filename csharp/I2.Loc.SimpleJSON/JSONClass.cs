using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace I2.Loc.SimpleJSON;

[Token(Token = "0x20001F9")]
public class JSONClass : JSONNode, IEnumerable
{
	[Token(Token = "0x20001FB")]
	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000A7F")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000A80")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000A81")]
		[FieldOffset(Offset = "0x20")]
		public JSONClass _003C_003E4__this;

		[Token(Token = "0x4000A82")]
		[FieldOffset(Offset = "0x28")]
		private Dictionary<string, JSONNode>.Enumerator _003C_003E7__wrap1;

		[Token(Token = "0x17000150")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000D40")]
			[Address(RVA = "0x21E72C4", Offset = "0x21E32C4", VA = "0x21E72C4", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000151")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000D42")]
			[Address(RVA = "0x21E730C", Offset = "0x21E330C", VA = "0x21E730C", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000D3C")]
		[Address(RVA = "0x21E6708", Offset = "0x21E2708", VA = "0x21E6708")]
		[DebuggerHidden]
		public _003CGetEnumerator_003Ed__15(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000D3D")]
		[Address(RVA = "0x21E7080", Offset = "0x21E3080", VA = "0x21E7080", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000D3E")]
		[Address(RVA = "0x21E70A0", Offset = "0x21E30A0", VA = "0x21E70A0", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000D3F")]
		[Address(RVA = "0x21E726C", Offset = "0x21E326C", VA = "0x21E726C")]
		private void _003C_003Em__Finally1()
		{
		}

		[Token(Token = "0x6000D41")]
		[Address(RVA = "0x21E72D0", Offset = "0x21E32D0", VA = "0x21E72D0", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x20001FC")]
	[CompilerGenerated]
	private sealed class _003Cget_Childs_003Ed__14 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000A83")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000A84")]
		[FieldOffset(Offset = "0x18")]
		private JSONNode _003C_003E2__current;

		[Token(Token = "0x4000A85")]
		[FieldOffset(Offset = "0x20")]
		private int _003C_003El__initialThreadId;

		[Token(Token = "0x4000A86")]
		[FieldOffset(Offset = "0x28")]
		public JSONClass _003C_003E4__this;

		[Token(Token = "0x4000A87")]
		[FieldOffset(Offset = "0x30")]
		private Dictionary<string, JSONNode>.Enumerator _003C_003E7__wrap1;

		[Token(Token = "0x17000152")]
		private JSONNode System_002ECollections_002EGeneric_002EIEnumerator_003CI2_002ELoc_002ESimpleJSON_002EJSONNode_003E_002ECurrent
		{
			[Token(Token = "0x6000D47")]
			[Address(RVA = "0x21E7530", Offset = "0x21E3530", VA = "0x21E7530", Slot = "6")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000153")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000D49")]
			[Address(RVA = "0x21E7578", Offset = "0x21E3578", VA = "0x21E7578", Slot = "9")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000D43")]
		[Address(RVA = "0x21E6664", Offset = "0x21E2664", VA = "0x21E6664")]
		[DebuggerHidden]
		public _003Cget_Childs_003Ed__14(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000D44")]
		[Address(RVA = "0x21E7318", Offset = "0x21E3318", VA = "0x21E7318", Slot = "7")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000D45")]
		[Address(RVA = "0x21E7338", Offset = "0x21E3338", VA = "0x21E7338", Slot = "8")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000D46")]
		[Address(RVA = "0x21E74D8", Offset = "0x21E34D8", VA = "0x21E74D8")]
		private void _003C_003Em__Finally1()
		{
		}

		[Token(Token = "0x6000D48")]
		[Address(RVA = "0x21E753C", Offset = "0x21E353C", VA = "0x21E753C", Slot = "10")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}

		[Token(Token = "0x6000D4A")]
		[Address(RVA = "0x21E7584", Offset = "0x21E3584", VA = "0x21E7584", Slot = "4")]
		[DebuggerHidden]
		private IEnumerator<JSONNode> System_002ECollections_002EGeneric_002EIEnumerable_003CI2_002ELoc_002ESimpleJSON_002EJSONNode_003E_002EGetEnumerator()
		{
			return null;
		}

		[Token(Token = "0x6000D4B")]
		[Address(RVA = "0x21E7628", Offset = "0x21E3628", VA = "0x21E7628", Slot = "5")]
		[DebuggerHidden]
		private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
		{
			return null;
		}
	}

	[Token(Token = "0x4000A7D")]
	[FieldOffset(Offset = "0x10")]
	private Dictionary<string, JSONNode> m_Dict;

	[Token(Token = "0x1700014C")]
	public override JSONNode this[string aKey]
	{
		[Token(Token = "0x6000D2B")]
		[Address(RVA = "0x21E5D64", Offset = "0x21E1D64", VA = "0x21E5D64", Slot = "7")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000D2C")]
		[Address(RVA = "0x21E5E64", Offset = "0x21E1E64", VA = "0x21E5E64", Slot = "8")]
		set
		{
		}
	}

	[Token(Token = "0x1700014D")]
	public override JSONNode this[int aIndex]
	{
		[Token(Token = "0x6000D2D")]
		[Address(RVA = "0x21E5F3C", Offset = "0x21E1F3C", VA = "0x21E5F3C", Slot = "5")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000D2E")]
		[Address(RVA = "0x21E5FE4", Offset = "0x21E1FE4", VA = "0x21E5FE4", Slot = "6")]
		set
		{
		}
	}

	[Token(Token = "0x1700014E")]
	public override int Count
	{
		[Token(Token = "0x6000D2F")]
		[Address(RVA = "0x21E60CC", Offset = "0x21E20CC", VA = "0x21E60CC", Slot = "11")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x1700014F")]
	public override IEnumerable<JSONNode> Childs
	{
		[Token(Token = "0x6000D34")]
		[Address(RVA = "0x21E65E8", Offset = "0x21E25E8", VA = "0x21E65E8", Slot = "16")]
		[IteratorStateMachine(typeof(_003Cget_Childs_003Ed__14))]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000D30")]
	[Address(RVA = "0x21E6124", Offset = "0x21E2124", VA = "0x21E6124", Slot = "4")]
	public override void Add(string aKey, JSONNode aItem)
	{
	}

	[Token(Token = "0x6000D31")]
	[Address(RVA = "0x21E6270", Offset = "0x21E2270", VA = "0x21E6270", Slot = "13")]
	public override JSONNode Remove(string aKey)
	{
		return null;
	}

	[Token(Token = "0x6000D32")]
	[Address(RVA = "0x21E633C", Offset = "0x21E233C", VA = "0x21E633C", Slot = "14")]
	public override JSONNode Remove(int aIndex)
	{
		return null;
	}

	[Token(Token = "0x6000D33")]
	[Address(RVA = "0x21E6420", Offset = "0x21E2420", VA = "0x21E6420", Slot = "15")]
	public override JSONNode Remove(JSONNode aNode)
	{
		return null;
	}

	[Token(Token = "0x6000D35")]
	[Address(RVA = "0x21E66A0", Offset = "0x21E26A0", VA = "0x21E66A0", Slot = "29")]
	[IteratorStateMachine(typeof(_003CGetEnumerator_003Ed__15))]
	public IEnumerator GetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x6000D36")]
	[Address(RVA = "0x21E6738", Offset = "0x21E2738", VA = "0x21E6738", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6000D37")]
	[Address(RVA = "0x21E6A54", Offset = "0x21E2A54", VA = "0x21E6A54", Slot = "17")]
	public override string ToString(string aPrefix)
	{
		return null;
	}

	[Token(Token = "0x6000D38")]
	[Address(RVA = "0x21E6E18", Offset = "0x21E2E18", VA = "0x21E6E18", Slot = "28")]
	public override void Serialize(BinaryWriter aWriter)
	{
	}

	[Token(Token = "0x6000D39")]
	[Address(RVA = "0x21E336C", Offset = "0x21DF36C", VA = "0x21E336C")]
	public JSONClass()
	{
	}
}
