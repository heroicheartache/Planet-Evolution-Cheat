using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Il2CppDummyDll;
using UnityEngine;

namespace BrainFailProductions.PolyFew;

[Serializable]
[Token(Token = "0x20000D9")]
[DebuggerDisplay("Count = {Count}")]
public class SerializableDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
{
	[Token(Token = "0x20000DA")]
	private static class PrimeHelper
	{
		[Token(Token = "0x4000540")]
		[FieldOffset(Offset = "0x0")]
		public static readonly int[] Primes;

		[Token(Token = "0x600072D")]
		public static bool IsPrime(int candidate)
		{
			return default;
		}

		[Token(Token = "0x600072E")]
		public static int GetPrime(int min)
		{
			return default;
		}

		[Token(Token = "0x600072F")]
		public static int ExpandPrime(int oldSize)
		{
			return default;
		}
	}

	[Token(Token = "0x20000DB")]
	public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000541")]
		[FieldOffset(Offset = "0x0")]
		private readonly SerializableDictionary<TKey, TValue> _Dictionary;

		[Token(Token = "0x4000542")]
		[FieldOffset(Offset = "0x0")]
		private int _Version;

		[Token(Token = "0x4000543")]
		[FieldOffset(Offset = "0x0")]
		private int _Index;

		[Token(Token = "0x4000544")]
		[FieldOffset(Offset = "0x0")]
		private KeyValuePair<TKey, TValue> _Current;

		[Token(Token = "0x1700004A")]
		public KeyValuePair<TKey, TValue> Current
		{
			[Token(Token = "0x6000731")]
			get
			{
				return default;
			}
		}

		[Token(Token = "0x1700004B")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000735")]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000732")]
		internal Enumerator(SerializableDictionary<TKey, TValue> dictionary)
		{
		}

		[Token(Token = "0x6000733")]
		public bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000734")]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}

		[Token(Token = "0x6000736")]
		public void Dispose()
		{
		}
	}

	[Token(Token = "0x4000536")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[HideInInspector]
	private int[] _Buckets;

	[Token(Token = "0x4000537")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[HideInInspector]
	private int[] _HashCodes;

	[Token(Token = "0x4000538")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[HideInInspector]
	private int[] _Next;

	[Token(Token = "0x4000539")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[HideInInspector]
	private int _Count;

	[Token(Token = "0x400053A")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[HideInInspector]
	private int _Version;

	[Token(Token = "0x400053B")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[HideInInspector]
	private int _FreeList;

	[Token(Token = "0x400053C")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[HideInInspector]
	private int _FreeCount;

	[Token(Token = "0x400053D")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[HideInInspector]
	private TKey[] _Keys;

	[Token(Token = "0x400053E")]
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[HideInInspector]
	private TValue[] _Values;

	[Token(Token = "0x400053F")]
	[FieldOffset(Offset = "0x0")]
	private IEqualityComparer<TKey> _Comparer;

	[Token(Token = "0x17000043")]
	public Dictionary<TKey, TValue> AsDictionary
	{
		[Token(Token = "0x600070D")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000044")]
	public int Count
	{
		[Token(Token = "0x600070E")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x17000045")]
	public TValue this[TKey key, TValue defaultValue]
	{
		[Token(Token = "0x600070F")]
		get
		{
			//IL_0002: Expected VT, but got Obj
			return (TValue)null;
		}
	}

	[Token(Token = "0x17000046")]
	public TValue this[TKey key]
	{
		[Token(Token = "0x6000710")]
		get
		{
			//IL_0002: Expected VT, but got Obj
			return (TValue)null;
		}
		[Token(Token = "0x6000711")]
		set
		{
		}
	}

	[Token(Token = "0x17000047")]
	public ICollection<TKey> Keys
	{
		[Token(Token = "0x6000723")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000048")]
	public ICollection<TValue> Values
	{
		[Token(Token = "0x6000724")]
		get
		{
			return null;
		}
	}

	[Token(Token = "0x17000049")]
	public bool IsReadOnly
	{
		[Token(Token = "0x6000728")]
		get
		{
			return default;
		}
	}

	[Token(Token = "0x6000712")]
	public SerializableDictionary()
	{
	}

	[Token(Token = "0x6000713")]
	public SerializableDictionary(int capacity)
	{
	}

	[Token(Token = "0x6000714")]
	public SerializableDictionary(IEqualityComparer<TKey> comparer)
	{
	}

	[Token(Token = "0x6000715")]
	public SerializableDictionary(int capacity, IEqualityComparer<TKey> comparer)
	{
	}

	[Token(Token = "0x6000716")]
	public SerializableDictionary(IDictionary<TKey, TValue> dictionary)
	{
	}

	[Token(Token = "0x6000717")]
	public SerializableDictionary(IDictionary<TKey, TValue> dictionary, IEqualityComparer<TKey> comparer)
	{
	}

	[Token(Token = "0x6000718")]
	public bool ContainsValue(TValue value)
	{
		return default;
	}

	[Token(Token = "0x6000719")]
	public bool ContainsKey(TKey key)
	{
		return default;
	}

	[Token(Token = "0x600071A")]
	public void Clear()
	{
	}

	[Token(Token = "0x600071B")]
	public void Add(TKey key, TValue value)
	{
	}

	[Token(Token = "0x600071C")]
	private void Resize(int newSize, bool forceNewHashCodes)
	{
	}

	[Token(Token = "0x600071D")]
	private void Resize()
	{
	}

	[Token(Token = "0x600071E")]
	public bool Remove(TKey key)
	{
		return default;
	}

	[Token(Token = "0x600071F")]
	private void Insert(TKey key, TValue value, bool add)
	{
	}

	[Token(Token = "0x6000720")]
	private void Initialize(int capacity)
	{
	}

	[Token(Token = "0x6000721")]
	private int FindIndex(TKey key)
	{
		return default;
	}

	[Token(Token = "0x6000722")]
	public bool TryGetValue(TKey key, out TValue value)
	{
		return default;
	}

	[Token(Token = "0x6000725")]
	public void Add(KeyValuePair<TKey, TValue> item)
	{
	}

	[Token(Token = "0x6000726")]
	public bool Contains(KeyValuePair<TKey, TValue> item)
	{
		return default;
	}

	[Token(Token = "0x6000727")]
	public void CopyTo(KeyValuePair<TKey, TValue>[] array, int index)
	{
	}

	[Token(Token = "0x6000729")]
	public bool Remove(KeyValuePair<TKey, TValue> item)
	{
		return default;
	}

	[Token(Token = "0x600072A")]
	public Enumerator GetEnumerator()
	{
		return default;
	}

	[Token(Token = "0x600072B")]
	private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
	{
		return null;
	}

	[Token(Token = "0x600072C")]
	private IEnumerator<KeyValuePair<TKey, TValue>> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002ECollections_002EGeneric_002EKeyValuePair_003CTKey_002CTValue_003E_003E_002EGetEnumerator()
	{
		return null;
	}
}
