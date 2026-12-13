using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace I2.Loc.SimpleJSON;

[Token(Token = "0x20001F3")]
public class JSONNode
{
	[Token(Token = "0x20001F4")]
	[CompilerGenerated]
	private sealed class _003Cget_Childs_003Ed__17 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000A6A")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000A6B")]
		[FieldOffset(Offset = "0x18")]
		private JSONNode _003C_003E2__current;

		[Token(Token = "0x4000A6C")]
		[FieldOffset(Offset = "0x20")]
		private int _003C_003El__initialThreadId;

		[Token(Token = "0x17000140")]
		private JSONNode System_002ECollections_002EGeneric_002EIEnumerator_003CI2_002ELoc_002ESimpleJSON_002EJSONNode_003E_002ECurrent
		{
			[Token(Token = "0x6000CFE")]
			[Address(RVA = "0x21E4338", Offset = "0x21E0338", VA = "0x21E4338", Slot = "6")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000141")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000D00")]
			[Address(RVA = "0x21E4380", Offset = "0x21E0380", VA = "0x21E4380", Slot = "9")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000CFB")]
		[Address(RVA = "0x21E21B8", Offset = "0x21DE1B8", VA = "0x21E21B8")]
		[DebuggerHidden]
		public _003Cget_Childs_003Ed__17(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000CFC")]
		[Address(RVA = "0x21E4314", Offset = "0x21E0314", VA = "0x21E4314", Slot = "7")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000CFD")]
		[Address(RVA = "0x21E431C", Offset = "0x21E031C", VA = "0x21E431C", Slot = "8")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000CFF")]
		[Address(RVA = "0x21E4344", Offset = "0x21E0344", VA = "0x21E4344", Slot = "10")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}

		[Token(Token = "0x6000D01")]
		[Address(RVA = "0x21E438C", Offset = "0x21E038C", VA = "0x21E438C", Slot = "4")]
		[DebuggerHidden]
		private IEnumerator<JSONNode> System_002ECollections_002EGeneric_002EIEnumerable_003CI2_002ELoc_002ESimpleJSON_002EJSONNode_003E_002EGetEnumerator()
		{
			return null;
		}

		[Token(Token = "0x6000D02")]
		[Address(RVA = "0x21E4424", Offset = "0x21E0424", VA = "0x21E4424", Slot = "5")]
		[DebuggerHidden]
		private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
		{
			return null;
		}
	}

	[Token(Token = "0x20001F5")]
	[CompilerGenerated]
	private sealed class _003Cget_DeepChilds_003Ed__19 : IEnumerable<JSONNode>, IEnumerable, IEnumerator<JSONNode>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000A6D")]
		[FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000A6E")]
		[FieldOffset(Offset = "0x18")]
		private JSONNode _003C_003E2__current;

		[Token(Token = "0x4000A6F")]
		[FieldOffset(Offset = "0x20")]
		private int _003C_003El__initialThreadId;

		[Token(Token = "0x4000A70")]
		[FieldOffset(Offset = "0x28")]
		public JSONNode _003C_003E4__this;

		[Token(Token = "0x4000A71")]
		[FieldOffset(Offset = "0x30")]
		private IEnumerator<JSONNode> _003C_003E7__wrap1;

		[Token(Token = "0x4000A72")]
		[FieldOffset(Offset = "0x38")]
		private IEnumerator<JSONNode> _003C_003E7__wrap2;

		[Token(Token = "0x17000142")]
		private JSONNode System_002ECollections_002EGeneric_002EIEnumerator_003CI2_002ELoc_002ESimpleJSON_002EJSONNode_003E_002ECurrent
		{
			[Token(Token = "0x6000D08")]
			[Address(RVA = "0x21E4A8C", Offset = "0x21E0A8C", VA = "0x21E4A8C", Slot = "6")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000143")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000D0A")]
			[Address(RVA = "0x21E4AD4", Offset = "0x21E0AD4", VA = "0x21E4AD4", Slot = "9")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000D03")]
		[Address(RVA = "0x21E2270", Offset = "0x21DE270", VA = "0x21E2270")]
		[DebuggerHidden]
		public _003Cget_DeepChilds_003Ed__19(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000D04")]
		[Address(RVA = "0x21E442C", Offset = "0x21E042C", VA = "0x21E442C", Slot = "7")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000D05")]
		[Address(RVA = "0x21E44E0", Offset = "0x21E04E0", VA = "0x21E44E0", Slot = "8")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000D06")]
		[Address(RVA = "0x21E49D0", Offset = "0x21E09D0", VA = "0x21E49D0")]
		private void _003C_003Em__Finally1()
		{
		}

		[Token(Token = "0x6000D07")]
		[Address(RVA = "0x21E4914", Offset = "0x21E0914", VA = "0x21E4914")]
		private void _003C_003Em__Finally2()
		{
		}

		[Token(Token = "0x6000D09")]
		[Address(RVA = "0x21E4A98", Offset = "0x21E0A98", VA = "0x21E4A98", Slot = "10")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}

		[Token(Token = "0x6000D0B")]
		[Address(RVA = "0x21E4AE0", Offset = "0x21E0AE0", VA = "0x21E4AE0", Slot = "4")]
		[DebuggerHidden]
		private IEnumerator<JSONNode> System_002ECollections_002EGeneric_002EIEnumerable_003CI2_002ELoc_002ESimpleJSON_002EJSONNode_003E_002EGetEnumerator()
		{
			return null;
		}

		[Token(Token = "0x6000D0C")]
		[Address(RVA = "0x21E4B84", Offset = "0x21E0B84", VA = "0x21E4B84", Slot = "5")]
		[DebuggerHidden]
		private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
		{
			return null;
		}
	}

	[Token(Token = "0x17000134")]
	public virtual JSONNode this[int aIndex]
	{
		[Token(Token = "0x6000CCB")]
		[Address(RVA = "0x21E200C", Offset = "0x21DE00C", VA = "0x21E200C", Slot = "5")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000CCC")]
		[Address(RVA = "0x21E2018", Offset = "0x21DE018", VA = "0x21E2018", Slot = "6")]
		set
		{
		}
	}

	[Token(Token = "0x17000135")]
	public virtual JSONNode this[string aKey]
	{
		[Token(Token = "0x6000CCD")]
		[Address(RVA = "0x21E2020", Offset = "0x21DE020", VA = "0x21E2020", Slot = "7")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000CCE")]
		[Address(RVA = "0x21E202C", Offset = "0x21DE02C", VA = "0x21E202C", Slot = "8")]
		set
		{
		}
	}

	[Token(Token = "0x17000136")]
	public virtual string Value
	{
		[Token(Token = "0x6000CCF")]
		[Address(RVA = "0x21E2034", Offset = "0x21DE034", VA = "0x21E2034", Slot = "9")]
		get
		{
			return null;
		}
		[Token(Token = "0x6000CD0")]
		[Address(RVA = "0x21E208C", Offset = "0x21DE08C", VA = "0x21E208C", Slot = "10")]
		set
		{
		}
	}

	[Token(Token = "0x17000137")]
	public virtual int Count
	{
		[Token(Token = "0x6000CD1")]
		[Address(RVA = "0x21E2094", Offset = "0x21DE094", VA = "0x21E2094", Slot = "11")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000138")]
	public virtual IEnumerable<JSONNode> Childs
	{
		[Token(Token = "0x6000CD6")]
		[Address(RVA = "0x21E2144", Offset = "0x21DE144", VA = "0x21E2144", Slot = "16")]
		[IteratorStateMachine(typeof(_003Cget_Childs_003Ed__17))]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000139")]
	public IEnumerable<JSONNode> DeepChilds
	{
		[Token(Token = "0x6000CD7")]
		[Address(RVA = "0x21E21F4", Offset = "0x21DE1F4", VA = "0x21E21F4")]
		[IteratorStateMachine(typeof(_003Cget_DeepChilds_003Ed__19))]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700013A")]
	public virtual int AsInt
	{
		[Token(Token = "0x6000CDA")]
		[Address(RVA = "0x21E235C", Offset = "0x21DE35C", VA = "0x21E235C", Slot = "18")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000CDB")]
		[Address(RVA = "0x21E2398", Offset = "0x21DE398", VA = "0x21E2398", Slot = "19")]
		set
		{
		}
	}

	[Token(Token = "0x1700013B")]
	public virtual float AsFloat
	{
		[Token(Token = "0x6000CDC")]
		[Address(RVA = "0x21E23DC", Offset = "0x21DE3DC", VA = "0x21E23DC", Slot = "20")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000CDD")]
		[Address(RVA = "0x21E241C", Offset = "0x21DE41C", VA = "0x21E241C", Slot = "21")]
		set
		{
		}
	}

	[Token(Token = "0x1700013C")]
	public virtual double AsDouble
	{
		[Token(Token = "0x6000CDE")]
		[Address(RVA = "0x21E2460", Offset = "0x21DE460", VA = "0x21E2460", Slot = "22")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000CDF")]
		[Address(RVA = "0x21E249C", Offset = "0x21DE49C", VA = "0x21E249C", Slot = "23")]
		set
		{
		}
	}

	[Token(Token = "0x1700013D")]
	public virtual bool AsBool
	{
		[Token(Token = "0x6000CE0")]
		[Address(RVA = "0x21E24E0", Offset = "0x21DE4E0", VA = "0x21E24E0", Slot = "24")]
		get
		{
			return default;
		}
		[Token(Token = "0x6000CE1")]
		[Address(RVA = "0x21E2574", Offset = "0x21DE574", VA = "0x21E2574", Slot = "25")]
		set
		{
		}
	}

	[Token(Token = "0x1700013E")]
	public virtual JSONArray AsArray
	{
		[Token(Token = "0x6000CE2")]
		[Address(RVA = "0x21E2610", Offset = "0x21DE610", VA = "0x21E2610", Slot = "26")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x1700013F")]
	public virtual JSONClass AsObject
	{
		[Token(Token = "0x6000CE3")]
		[Address(RVA = "0x21E2690", Offset = "0x21DE690", VA = "0x21E2690", Slot = "27")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x6000CCA")]
	[Address(RVA = "0x21E2004", Offset = "0x21DE004", VA = "0x21E2004", Slot = "4")]
	public virtual void Add(string aKey, JSONNode aItem)
	{
	}

	[Token(Token = "0x6000CD2")]
	[Address(RVA = "0x21E20A0", Offset = "0x21DE0A0", VA = "0x21E20A0", Slot = "12")]
	public virtual void Add(JSONNode aItem)
	{
	}

	[Token(Token = "0x6000CD3")]
	[Address(RVA = "0x21E2120", Offset = "0x21DE120", VA = "0x21E2120", Slot = "13")]
	public virtual JSONNode Remove(string aKey)
	{
		return null;
	}

	[Token(Token = "0x6000CD4")]
	[Address(RVA = "0x21E212C", Offset = "0x21DE12C", VA = "0x21E212C", Slot = "14")]
	public virtual JSONNode Remove(int aIndex)
	{
		return null;
	}

	[Token(Token = "0x6000CD5")]
	[Address(RVA = "0x21E2138", Offset = "0x21DE138", VA = "0x21E2138", Slot = "15")]
	public virtual JSONNode Remove(JSONNode aNode)
	{
		return null;
	}

	[Token(Token = "0x6000CD8")]
	[Address(RVA = "0x21E22AC", Offset = "0x21DE2AC", VA = "0x21E22AC", Slot = "3")]
	public override string ToString()
	{
		return null;
	}

	[Token(Token = "0x6000CD9")]
	[Address(RVA = "0x21E2304", Offset = "0x21DE304", VA = "0x21E2304", Slot = "17")]
	public virtual string ToString(string aPrefix)
	{
		return null;
	}

	[Token(Token = "0x6000CE4")]
	[Address(RVA = "0x21E2710", Offset = "0x21DE710", VA = "0x21E2710")]
	public static implicit operator JSONNode(string s)
	{
		return null;
	}

	[Token(Token = "0x6000CE5")]
	[Address(RVA = "0x21E27A4", Offset = "0x21DE7A4", VA = "0x21E27A4")]
	public static implicit operator string(JSONNode d)
	{
		return null;
	}

	[Token(Token = "0x6000CE6")]
	[Address(RVA = "0x21E27EC", Offset = "0x21DE7EC", VA = "0x21E27EC")]
	public static bool operator ==(JSONNode a, object b)
	{
		return default;
	}

	[Token(Token = "0x6000CE7")]
	[Address(RVA = "0x21E287C", Offset = "0x21DE87C", VA = "0x21E287C")]
	public static bool operator !=(JSONNode a, object b)
	{
		return default;
	}

	[Token(Token = "0x6000CE8")]
	[Address(RVA = "0x21E289C", Offset = "0x21DE89C", VA = "0x21E289C", Slot = "0")]
	public override bool Equals(object obj)
	{
		return default;
	}

	[Token(Token = "0x6000CE9")]
	[Address(RVA = "0x21E28AC", Offset = "0x21DE8AC", VA = "0x21E28AC", Slot = "2")]
	public override int GetHashCode()
	{
		return default;
	}

	[Token(Token = "0x6000CEA")]
	[Address(RVA = "0x21E28B8", Offset = "0x21DE8B8", VA = "0x21E28B8")]
	internal static string Escape(string aText)
	{
		return null;
	}

	[Token(Token = "0x6000CEB")]
	[Address(RVA = "0x21E2AB8", Offset = "0x21DEAB8", VA = "0x21E2AB8")]
	public static JSONNode Parse(string aJSON)
	{
		return null;
	}

	[Token(Token = "0x6000CEC")]
	[Address(RVA = "0x21E34D8", Offset = "0x21DF4D8", VA = "0x21E34D8", Slot = "28")]
	public virtual void Serialize(BinaryWriter aWriter)
	{
	}

	[Token(Token = "0x6000CED")]
	[Address(RVA = "0x21E34E0", Offset = "0x21DF4E0", VA = "0x21E34E0")]
	public void SaveToStream(Stream aData)
	{
	}

	[Token(Token = "0x6000CEE")]
	[Address(RVA = "0x21E3560", Offset = "0x21DF560", VA = "0x21E3560")]
	public void SaveToCompressedStream(Stream aData)
	{
	}

	[Token(Token = "0x6000CEF")]
	[Address(RVA = "0x21E35C0", Offset = "0x21DF5C0", VA = "0x21E35C0")]
	public void SaveToCompressedFile(string aFileName)
	{
	}

	[Token(Token = "0x6000CF0")]
	[Address(RVA = "0x21E3620", Offset = "0x21DF620", VA = "0x21E3620")]
	public string SaveToCompressedBase64()
	{
		return null;
	}

	[Token(Token = "0x6000CF1")]
	[Address(RVA = "0x21E3680", Offset = "0x21DF680", VA = "0x21E3680")]
	public void SaveToFile(string aFileName)
	{
	}

	[Token(Token = "0x6000CF2")]
	[Address(RVA = "0x21E380C", Offset = "0x21DF80C", VA = "0x21E380C")]
	public string SaveToBase64()
	{
		return null;
	}

	[Token(Token = "0x6000CF3")]
	[Address(RVA = "0x21E39E0", Offset = "0x21DF9E0", VA = "0x21E39E0")]
	public static JSONNode Deserialize(BinaryReader aReader)
	{
		return null;
	}

	[Token(Token = "0x6000CF4")]
	[Address(RVA = "0x21E3EB0", Offset = "0x21DFEB0", VA = "0x21E3EB0")]
	public static JSONNode LoadFromCompressedFile(string aFileName)
	{
		return null;
	}

	[Token(Token = "0x6000CF5")]
	[Address(RVA = "0x21E3F10", Offset = "0x21DFF10", VA = "0x21E3F10")]
	public static JSONNode LoadFromCompressedStream(Stream aData)
	{
		return null;
	}

	[Token(Token = "0x6000CF6")]
	[Address(RVA = "0x21E3F70", Offset = "0x21DFF70", VA = "0x21E3F70")]
	public static JSONNode LoadFromCompressedBase64(string aBase64)
	{
		return null;
	}

	[Token(Token = "0x6000CF7")]
	[Address(RVA = "0x21E3FD0", Offset = "0x21DFFD0", VA = "0x21E3FD0")]
	public static JSONNode LoadFromStream(Stream aData)
	{
		return null;
	}

	[Token(Token = "0x6000CF8")]
	[Address(RVA = "0x21E4120", Offset = "0x21E0120", VA = "0x21E4120")]
	public static JSONNode LoadFromFile(string aFileName)
	{
		return null;
	}

	[Token(Token = "0x6000CF9")]
	[Address(RVA = "0x21E424C", Offset = "0x21E024C", VA = "0x21E424C")]
	public static JSONNode LoadFromBase64(string aBase64)
	{
		return null;
	}

	[Token(Token = "0x6000CFA")]
	[Address(RVA = "0x21E4308", Offset = "0x21E0308", VA = "0x21E4308")]
	public JSONNode()
	{
	}
}
