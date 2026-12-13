using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace I2.Loc.SimpleJSON;

[Token(Token = "0x20001F6")]
public class JSONArray : JSONNode, IEnumerable
{
	[Token(Token = "0x20001F7")]
	[CompilerGenerated]
	private sealed class _003CGetEnumerator_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000A74")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000A75")]
		[FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000A76")]
		[FieldOffset(Offset = "0x20")]
		public JSONArray _003C_003E4__this;

		[Token(Token = "0x4000A77")]
		[FieldOffset(Offset = "0x28")]
		private List<JSONNode>.Enumerator _003C_003E7__wrap1;

		[Token(Token = "0x17000148")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000D1F")]
			[Address(RVA = "0x21E5A0C", Offset = "0x21E1A0C", VA = "0x21E5A0C", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000149")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000D21")]
			[Address(RVA = "0x21E5A54", Offset = "0x21E1A54", VA = "0x21E5A54", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000D1B")]
		[Address(RVA = "0x21E51E4", Offset = "0x21E11E4", VA = "0x21E51E4")]
		[DebuggerHidden]
		public _003CGetEnumerator_003Ed__14(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000D1C")]
		[Address(RVA = "0x21E5808", Offset = "0x21E1808", VA = "0x21E5808", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000D1D")]
		[Address(RVA = "0x21E5828", Offset = "0x21E1828", VA = "0x21E5828", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000D1E")]
		[Address(RVA = "0x21E59B4", Offset = "0x21E19B4", VA = "0x21E59B4")]
		private void _003C_003Em__Finally1()
		{
		}

		[Token(Token = "0x6000D20")]
		[Address(RVA = "0x21E5A18", Offset = "0x21E1A18", VA = "0x21E5A18", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x20001F8")]
	[CompilerGenerated]
	private sealed class _003Cget_Childs_003Ed__13 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000A78")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000A79")]
		[FieldOffset(Offset = "0x18")]
		private JSONNode _003C_003E2__current;

		[Token(Token = "0x4000A7A")]
		[FieldOffset(Offset = "0x20")]
		private int _003C_003El__initialThreadId;

		[Token(Token = "0x4000A7B")]
		[FieldOffset(Offset = "0x28")]
		public JSONArray _003C_003E4__this;

		[Token(Token = "0x4000A7C")]
		[FieldOffset(Offset = "0x30")]
		private List<JSONNode>.Enumerator _003C_003E7__wrap1;

		[Token(Token = "0x1700014A")]
		private JSONNode System_002ECollections_002EGeneric_002EIEnumerator_003CI2_002ELoc_002ESimpleJSON_002EJSONNode_003E_002ECurrent
		{
			[Token(Token = "0x6000D26")]
			[Address(RVA = "0x21E5C64", Offset = "0x21E1C64", VA = "0x21E5C64", Slot = "6")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700014B")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000D28")]
			[Address(RVA = "0x21E5CAC", Offset = "0x21E1CAC", VA = "0x21E5CAC", Slot = "9")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000D22")]
		[Address(RVA = "0x21E5140", Offset = "0x21E1140", VA = "0x21E5140")]
		[DebuggerHidden]
		public _003Cget_Childs_003Ed__13(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000D23")]
		[Address(RVA = "0x21E5A60", Offset = "0x21E1A60", VA = "0x21E5A60", Slot = "7")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000D24")]
		[Address(RVA = "0x21E5A80", Offset = "0x21E1A80", VA = "0x21E5A80", Slot = "8")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000D25")]
		[Address(RVA = "0x21E5C0C", Offset = "0x21E1C0C", VA = "0x21E5C0C")]
		private void _003C_003Em__Finally1()
		{
		}

		[Token(Token = "0x6000D27")]
		[Address(RVA = "0x21E5C70", Offset = "0x21E1C70", VA = "0x21E5C70", Slot = "10")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}

		[Token(Token = "0x6000D29")]
		[Address(RVA = "0x21E5CB8", Offset = "0x21E1CB8", VA = "0x21E5CB8", Slot = "4")]
		[DebuggerHidden]
		private IEnumerator<JSONNode> System_002ECollections_002EGeneric_002EIEnumerable_003CI2_002ELoc_002ESimpleJSON_002EJSONNode_003E_002EGetEnumerator()
		{
			return null;
		}

		[Token(Token = "0x6000D2A")]
		[Address(RVA = "0x21E5D5C", Offset = "0x21E1D5C", VA = "0x21E5D5C", Slot = "5")]
		[DebuggerHidden]
		private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
		{
			return null;
		}
	}

	[Token(Token = "0x4000A73")]
	[FieldOffset(Offset = "0x10")]
	private List<JSONNode> m_List;

	[Token(Token = "0x17000144")]
	public override JSONNode this[int aIndex]
	{
		[Token(Token = "0x6000D0D")]
		[Address(RVA = "0x21E4B8C", Offset = "0x21E0B8C", VA = "0x21E4B8C", Slot = "5")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000D0E")]
		[Address(RVA = "0x21E4C78", Offset = "0x21E0C78", VA = "0x21E4C78", Slot = "6")]
		set
		{
		}
	}

	[Token(Token = "0x17000145")]
	public override JSONNode this[string aKey]
	{
		[Token(Token = "0x6000D0F")]
		[Address(RVA = "0x21E4D8C", Offset = "0x21E0D8C", VA = "0x21E4D8C", Slot = "7")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000D10")]
		[Address(RVA = "0x21E4DF0", Offset = "0x21E0DF0", VA = "0x21E4DF0", Slot = "8")]
		set
		{
		}
	}

	[Token(Token = "0x17000146")]
	public override int Count
	{
		[Token(Token = "0x6000D11")]
		[Address(RVA = "0x21E4EA0", Offset = "0x21E0EA0", VA = "0x21E4EA0", Slot = "11")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000147")]
	public override IEnumerable<JSONNode> Childs
	{
		[Token(Token = "0x6000D15")]
		[Address(RVA = "0x21E50C4", Offset = "0x21E10C4", VA = "0x21E50C4", Slot = "16")]
		[IteratorStateMachine(typeof(_003Cget_Childs_003Ed__13))]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000D12")]
	[Address(RVA = "0x21E4EF0", Offset = "0x21E0EF0", VA = "0x21E4EF0", Slot = "4")]
	public override void Add(string aKey, JSONNode aItem)
	{
	}

	[Token(Token = "0x6000D13")]
	[Address(RVA = "0x21E4FA0", Offset = "0x21E0FA0", VA = "0x21E4FA0", Slot = "14")]
	public override JSONNode Remove(int aIndex)
	{
		return null;
	}

	[Token(Token = "0x6000D14")]
	[Address(RVA = "0x21E505C", Offset = "0x21E105C", VA = "0x21E505C", Slot = "15")]
	public override JSONNode Remove(JSONNode aNode)
	{
		return null;
	}

	[Token(Token = "0x6000D16")]
	[Address(RVA = "0x21E517C", Offset = "0x21E117C", VA = "0x21E517C", Slot = "29")]
	[IteratorStateMachine(typeof(_003CGetEnumerator_003Ed__14))]
	public IEnumerator GetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x6000D17")]
	[Address(RVA = "0x21E5214", Offset = "0x21E1214", VA = "0x21E5214", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6000D18")]
	[Address(RVA = "0x21E5450", Offset = "0x21E1450", VA = "0x21E5450", Slot = "17")]
	public override string ToString(string aPrefix)
	{
		return null;
	}

	[Token(Token = "0x6000D19")]
	[Address(RVA = "0x21E5724", Offset = "0x21E1724", VA = "0x21E5724", Slot = "28")]
	public override void Serialize(BinaryWriter aWriter)
	{
	}

	[Token(Token = "0x6000D1A")]
	[Address(RVA = "0x21E3454", Offset = "0x21DF454", VA = "0x21E3454")]
	public JSONArray()
	{
	}
}
