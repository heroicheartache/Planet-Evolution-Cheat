using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Networking;

namespace BrainFailProductions.PolyFew;

[Token(Token = "0x20000DE")]
public static class SystemServices
{
	[Serializable]
	[Token(Token = "0x20000DF")]
	public struct RegexPatterns
	{
		[Token(Token = "0x4000550")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public string netError;

		[Token(Token = "0x4000551")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public string nullOrEmpty;

		[Token(Token = "0x4000552")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public string generalError;

		[Token(Token = "0x4000553")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public string apiMistmatch;

		[Token(Token = "0x4000554")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public string parametersMismatch;

		[Token(Token = "0x4000555")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string nothing;
	}

	[Token(Token = "0x20000E0")]
	public struct MessagePatternPair
	{
		[Token(Token = "0x1700004C")]
		public string patternAppended
		{
			[Token(Token = "0x6000751")]
			[Address(RVA = "0x2463270", Offset = "0x245F270", VA = "0x2463270")]
			[CompilerGenerated]
			readonly get
			{
				return null;
			}
			[Token(Token = "0x6000750")]
			[Address(RVA = "0x2463264", Offset = "0x245F264", VA = "0x2463264")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x1700004D")]
		public string parsedMessage
		{
			[Token(Token = "0x6000753")]
			[Address(RVA = "0x2463288", Offset = "0x245F288", VA = "0x2463288")]
			[CompilerGenerated]
			readonly get
			{
				return null;
			}
			[Token(Token = "0x6000752")]
			[Address(RVA = "0x246327C", Offset = "0x245F27C", VA = "0x246327C")]
			[CompilerGenerated]
			private set
			{
			}
		}

		[Token(Token = "0x6000754")]
		[Address(RVA = "0x2462D30", Offset = "0x245ED30", VA = "0x2462D30")]
		public MessagePatternPair(string patternAppended, string parsedMessage)
		{
		}
	}

	[Token(Token = "0x20000E1")]
	public class HTTPMethod
	{
		[Token(Token = "0x20000E2")]
		public enum HTTPMethods
		{
			[Token(Token = "0x400055A")]
			POST,
			[Token(Token = "0x400055B")]
			GET
		}

		[Token(Token = "0x4000558")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public readonly string methodName;

		[Token(Token = "0x6000755")]
		[Address(RVA = "0x24628C8", Offset = "0x245E8C8", VA = "0x24628C8")]
		public HTTPMethod(HTTPMethods method)
		{
		}
	}

	[Token(Token = "0x20000E3")]
	public enum ImageFormat
	{
		[Token(Token = "0x400055D")]
		PNG,
		[Token(Token = "0x400055E")]
		JPG,
		[Token(Token = "0x400055F")]
		EXR
	}

	[Token(Token = "0x20000E6")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		[Token(Token = "0x4000562")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public HttpWebRequest request;

		[Token(Token = "0x4000563")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public byte[] postData;

		[Token(Token = "0x4000564")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public HttpWebResponse httpResponse;

		[Token(Token = "0x600075A")]
		[Address(RVA = "0x2463398", Offset = "0x245F398", VA = "0x2463398")]
		public _003C_003Ec__DisplayClass7_0()
		{
		}

		[Token(Token = "0x600075B")]
		[Address(RVA = "0x24633A4", Offset = "0x245F3A4", VA = "0x24633A4")]
		internal void _003CSendHTTPRequestAsync_003Eb__0()
		{
		}

		[Token(Token = "0x600075C")]
		[Address(RVA = "0x24634FC", Offset = "0x245F4FC", VA = "0x24634FC")]
		internal void _003CSendHTTPRequestAsync_003Eb__1()
		{
		}
	}

	[Token(Token = "0x20000E7")]
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		[Token(Token = "0x4000565")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		public HttpWebResponse httpResponse;

		[Token(Token = "0x4000566")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		public HttpWebRequest request;

		[Token(Token = "0x600075D")]
		[Address(RVA = "0x24635C0", Offset = "0x245F5C0", VA = "0x24635C0")]
		public _003C_003Ec__DisplayClass9_0()
		{
		}

		[Token(Token = "0x600075E")]
		[Address(RVA = "0x24635CC", Offset = "0x245F5CC", VA = "0x24635CC")]
		internal void _003CAsyncResourceDownload_003Eb__0()
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x20000E8")]
	[CompilerGenerated]
	private struct _003CAsyncReachabilityCheck_003Ed__10 : IAsyncStateMachine
	{
		[Token(Token = "0x4000567")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000568")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000569")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public Action<bool> callback;

		[Token(Token = "0x400056A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string testUrl;

		[Token(Token = "0x400056B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x600075F")]
		[Address(RVA = "0x2463690", Offset = "0x245F690", VA = "0x2463690", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x6000760")]
		[Address(RVA = "0x2463984", Offset = "0x245F984", VA = "0x2463984", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x20000E9")]
	[CompilerGenerated]
	private struct _003CAsyncResourceDownload_003Ed__9 : IAsyncStateMachine
	{
		[Token(Token = "0x400056C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400056D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x400056E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		private _003C_003Ec__DisplayClass9_0 _003C_003E8__1;

		[Token(Token = "0x400056F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public string resourceUrl;

		[Token(Token = "0x4000570")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public Action<byte[], string, HttpStatusCode?> callback;

		[Token(Token = "0x4000571")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public int? timeout;

		[Token(Token = "0x4000572")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x6000761")]
		[Address(RVA = "0x24639F4", Offset = "0x245F9F4", VA = "0x24639F4", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x6000762")]
		[Address(RVA = "0x2464710", Offset = "0x2460710", VA = "0x2464710", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x20000EA")]
	[CompilerGenerated]
	private struct _003CRunDelayedCommand_003Ed__17 : IAsyncStateMachine
	{
		[Token(Token = "0x4000573")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000574")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000575")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public float secs;

		[Token(Token = "0x4000576")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public Action command;

		[Token(Token = "0x4000577")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x6000763")]
		[Address(RVA = "0x2464780", Offset = "0x2460780", VA = "0x2464780", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x6000764")]
		[Address(RVA = "0x24649DC", Offset = "0x24609DC", VA = "0x24649DC", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x20000EB")]
	[CompilerGenerated]
	private struct _003CSendHTTPRequestAsync_003Ed__7 : IAsyncStateMachine
	{
		[Token(Token = "0x4000578")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000579")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x400057A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public byte[] postData;

		[Token(Token = "0x400057B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		private _003C_003Ec__DisplayClass7_0 _003C_003E8__1;

		[Token(Token = "0x400057C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public string baseUrl;

		[Token(Token = "0x400057D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public Action<string, HttpStatusCode?> callback;

		[Token(Token = "0x400057E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public int? timeout;

		[Token(Token = "0x400057F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		public HTTPMethod requestMethod;

		[Token(Token = "0x4000580")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		public Dictionary<string, string> header;

		[Token(Token = "0x4000581")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		public Dictionary<string, string> requestParameters;

		[Token(Token = "0x4000582")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x60")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x4000583")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x68")]
		private byte[] _003CparamsData_003E5__2;

		[Token(Token = "0x4000584")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x70")]
		private TaskAwaiter<Stream> _003C_003Eu__2;

		[Token(Token = "0x4000585")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x78")]
		private TaskAwaiter<string> _003C_003Eu__3;

		[Token(Token = "0x6000765")]
		[Address(RVA = "0x2464A4C", Offset = "0x2460A4C", VA = "0x2464A4C", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x6000766")]
		[Address(RVA = "0x2465EFC", Offset = "0x2461EFC", VA = "0x2465EFC", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[Token(Token = "0x20000EC")]
	[CompilerGenerated]
	private sealed class _003CUnityAsyncGETRequest_003Ed__3 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x4000586")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x4000587")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x4000588")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public string encodedUrl;

		[Token(Token = "0x4000589")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public int? timeout;

		[Token(Token = "0x400058A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public Dictionary<string, string> headers;

		[Token(Token = "0x400058B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public Action<string, long> callback;

		[Token(Token = "0x400058C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		private UnityWebRequest _003CwebRequest_003E5__2;

		[Token(Token = "0x1700004E")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x600076A")]
			[Address(RVA = "0x2466354", Offset = "0x2462354", VA = "0x2466354", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x1700004F")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x600076C")]
			[Address(RVA = "0x246639C", Offset = "0x246239C", VA = "0x246639C", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x6000767")]
		[Address(RVA = "0x2460D5C", Offset = "0x245CD5C", VA = "0x2460D5C")]
		[DebuggerHidden]
		public _003CUnityAsyncGETRequest_003Ed__3(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x6000768")]
		[Address(RVA = "0x2465F6C", Offset = "0x2461F6C", VA = "0x2465F6C", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x6000769")]
		[Address(RVA = "0x2465F74", Offset = "0x2461F74", VA = "0x2465F74", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x600076B")]
		[Address(RVA = "0x2466360", Offset = "0x2462360", VA = "0x2466360", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[Token(Token = "0x20000ED")]
	[CompilerGenerated]
	private sealed class _003CUnityAsyncPOSTRequest_003Ed__6 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[Token(Token = "0x400058D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x10")]
		private int _003C_003E1__state;

		[Token(Token = "0x400058E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x18")]
		private object _003C_003E2__current;

		[Token(Token = "0x400058F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public string baseUrl;

		[Token(Token = "0x4000590")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public int? timeout;

		[Token(Token = "0x4000591")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public byte[] data;

		[Token(Token = "0x4000592")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public Dictionary<string, string> headers;

		[Token(Token = "0x4000593")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public Action<string, long> callback;

		[Token(Token = "0x4000594")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private UnityWebRequest _003CwebRequest_003E5__2;

		[Token(Token = "0x17000050")]
		private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
		{
			[Token(Token = "0x6000770")]
			[Address(RVA = "0x2466804", Offset = "0x2462804", VA = "0x2466804", Slot = "4")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x17000051")]
		private object System_002ECollections_002EIEnumerator_002ECurrent
		{
			[Token(Token = "0x6000772")]
			[Address(RVA = "0x246684C", Offset = "0x246284C", VA = "0x246684C", Slot = "7")]
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[Token(Token = "0x600076D")]
		[Address(RVA = "0x2461594", Offset = "0x245D594", VA = "0x2461594")]
		[DebuggerHidden]
		public _003CUnityAsyncPOSTRequest_003Ed__6(int _003C_003E1__state)
		{
		}

		[Token(Token = "0x600076E")]
		[Address(RVA = "0x24663A8", Offset = "0x24623A8", VA = "0x24663A8", Slot = "5")]
		[DebuggerHidden]
		private void System_002EIDisposable_002EDispose()
		{
		}

		[Token(Token = "0x600076F")]
		[Address(RVA = "0x24663B0", Offset = "0x24623B0", VA = "0x24663B0", Slot = "6")]
		private bool MoveNext()
		{
			return default;
		}

		[Token(Token = "0x6000771")]
		[Address(RVA = "0x2466810", Offset = "0x2462810", VA = "0x2466810", Slot = "8")]
		[DebuggerHidden]
		private void System_002ECollections_002EIEnumerator_002EReset()
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x20000EE")]
	[CompilerGenerated]
	private struct _003CWriteBytesAsync_003Ed__20 : IAsyncStateMachine
	{
		[Token(Token = "0x4000595")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x4000596")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x4000597")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public string fullPath;

		[Token(Token = "0x4000598")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public byte[] data;

		[Token(Token = "0x4000599")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public Action<string> callback;

		[Token(Token = "0x400059A")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		private FileStream _003CfileStream_003E5__2;

		[Token(Token = "0x400059B")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x6000773")]
		[Address(RVA = "0x2466858", Offset = "0x2462858", VA = "0x2466858", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x6000774")]
		[Address(RVA = "0x2466D9C", Offset = "0x2462D9C", VA = "0x2466D9C", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[Token(Token = "0x20000EF")]
	[CompilerGenerated]
	private struct _003CWriteTextureAsync_003Ed__19 : IAsyncStateMachine
	{
		[Token(Token = "0x400059C")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
		public int _003C_003E1__state;

		[Token(Token = "0x400059D")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x8")]
		public AsyncTaskMethodBuilder _003C_003Et__builder;

		[Token(Token = "0x400059E")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x20")]
		public ImageFormat format;

		[Token(Token = "0x400059F")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x28")]
		public Texture2D texture;

		[Token(Token = "0x40005A0")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x30")]
		public string fileName;

		[Token(Token = "0x40005A1")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x38")]
		public string path;

		[Token(Token = "0x40005A2")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x40")]
		public Action<string> callback;

		[Token(Token = "0x40005A3")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x48")]
		private byte[] _003Cdata_003E5__2;

		[Token(Token = "0x40005A4")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x50")]
		private FileStream _003CfileStream_003E5__3;

		[Token(Token = "0x40005A5")]
		[Il2CppDummyDll.FieldOffset(Offset = "0x58")]
		private TaskAwaiter _003C_003Eu__1;

		[Token(Token = "0x6000775")]
		[Address(RVA = "0x2466E0C", Offset = "0x2462E0C", VA = "0x2466E0C", Slot = "4")]
		private void MoveNext()
		{
		}

		[Token(Token = "0x6000776")]
		[Address(RVA = "0x24676E4", Offset = "0x24636E4", VA = "0x24676E4", Slot = "5")]
		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	[Token(Token = "0x400054F")]
	[Il2CppDummyDll.FieldOffset(Offset = "0x0")]
	public static RegexPatterns regexPatterns;

	[Token(Token = "0x600073F")]
	[Address(RVA = "0x2460BF4", Offset = "0x245CBF4", VA = "0x2460BF4")]
	private static void SetPatterns()
	{
	}

	[Token(Token = "0x6000740")]
	[Address(RVA = "0x2460CD4", Offset = "0x245CCD4", VA = "0x2460CD4")]
	[IteratorStateMachine(typeof(_003CUnityAsyncGETRequest_003Ed__3))]
	public static IEnumerator UnityAsyncGETRequest(string encodedUrl, Action<string, long> callback, [Optional] int? timeout, [Optional] Dictionary<string, string> headers)
	{
		return null;
	}

	[Token(Token = "0x6000741")]
	[Address(RVA = "0x2460D8C", Offset = "0x245CD8C", VA = "0x2460D8C")]
	public static void UnityBlockingGETRequest(string encodedUrl, Action<string, long> callback, [Optional] int? timeout, [Optional] Dictionary<string, string> headers)
	{
	}

	[Token(Token = "0x6000742")]
	[Address(RVA = "0x2461114", Offset = "0x245D114", VA = "0x2461114")]
	public static void UnityBlockingPOSTRequest(string baseUrl, Action<string, long> callback, byte[] data, [Optional] int? timeout, [Optional] Dictionary<string, string> headers)
	{
	}

	[Token(Token = "0x6000743")]
	[Address(RVA = "0x2461504", Offset = "0x245D504", VA = "0x2461504")]
	[IteratorStateMachine(typeof(_003CUnityAsyncPOSTRequest_003Ed__6))]
	public static IEnumerator UnityAsyncPOSTRequest(string baseUrl, Action<string, long> callback, byte[] data, [Optional] int? timeout, [Optional] Dictionary<string, string> headers)
	{
		return null;
	}

	[Token(Token = "0x6000744")]
	[Address(RVA = "0x24615C4", Offset = "0x245D5C4", VA = "0x24615C4")]
	[AsyncStateMachine(typeof(_003CSendHTTPRequestAsync_003Ed__7))]
	public static Task SendHTTPRequestAsync(string baseUrl, HTTPMethod requestMethod, Action<string, HttpStatusCode?> callback, Dictionary<string, string> requestParameters, byte[] postData, string contentType, [Optional] int? timeout, [Optional] Dictionary<string, string> header)
	{
		return null;
	}

	[Token(Token = "0x6000745")]
	[Address(RVA = "0x24616CC", Offset = "0x245D6CC", VA = "0x24616CC")]
	public static void SendHTTPRequestBlocking(string baseUrl, HTTPMethod requestMethod, Action<string, HttpStatusCode?> callback, Dictionary<string, string> requestParameters, byte[] postData, string contentType, [Optional] int? timeout, [Optional] Dictionary<string, string> header)
	{
	}

	[Token(Token = "0x6000746")]
	[Address(RVA = "0x24625C4", Offset = "0x245E5C4", VA = "0x24625C4")]
	[AsyncStateMachine(typeof(_003CAsyncResourceDownload_003Ed__9))]
	public static Task AsyncResourceDownload(string resourceUrl, Action<byte[], string, HttpStatusCode?> callback, [Optional] int? timeout)
	{
		return null;
	}

	[Token(Token = "0x6000747")]
	[Address(RVA = "0x24626A4", Offset = "0x245E6A4", VA = "0x24626A4")]
	[AsyncStateMachine(typeof(_003CAsyncReachabilityCheck_003Ed__10))]
	public static Task AsyncReachabilityCheck(string testUrl, Action<bool> callback)
	{
		return null;
	}

	[Token(Token = "0x6000748")]
	[Address(RVA = "0x246277C", Offset = "0x245E77C", VA = "0x246277C")]
	public static void BlockingReachabilityCheck(string url, Action<bool> callback)
	{
	}

	[Token(Token = "0x6000749")]
	[Address(RVA = "0x24629AC", Offset = "0x245E9AC", VA = "0x24629AC")]
	public static MessagePatternPair ParseResponseMessage(string message)
	{
		return default;
	}

	[Token(Token = "0x600074A")]
	[Address(RVA = "0x2462D3C", Offset = "0x245ED3C", VA = "0x2462D3C")]
	public static bool IsSuccessStatusCode(long statusCode)
	{
		return default;
	}

	[Token(Token = "0x600074B")]
	[Address(RVA = "0x2462300", Offset = "0x245E300", VA = "0x2462300")]
	public static string GetQueryStringFromKeyValues(Dictionary<string, string> parameters)
	{
		return null;
	}

	[Token(Token = "0x600074C")]
	[Address(RVA = "0x2462D50", Offset = "0x245ED50", VA = "0x2462D50")]
	[AsyncStateMachine(typeof(_003CRunDelayedCommand_003Ed__17))]
	public static Task RunDelayedCommand(float secs, Action command)
	{
		return null;
	}

	[Token(Token = "0x600074D")]
	[Address(RVA = "0x2462E2C", Offset = "0x245EE2C", VA = "0x2462E2C")]
	public static byte[] ReadAllBytes(Stream source)
	{
		return null;
	}

	[Token(Token = "0x600074E")]
	[Address(RVA = "0x2463094", Offset = "0x245F094", VA = "0x2463094")]
	[AsyncStateMachine(typeof(_003CWriteTextureAsync_003Ed__19))]
	public static Task WriteTextureAsync(Texture2D texture, ImageFormat format, string fileName, string path, Action<string> callback)
	{
		return null;
	}

	[Token(Token = "0x600074F")]
	[Address(RVA = "0x2463188", Offset = "0x245F188", VA = "0x2463188")]
	[AsyncStateMachine(typeof(_003CWriteBytesAsync_003Ed__20))]
	public static Task WriteBytesAsync(byte[] data, string fullPath, Action<string> callback)
	{
		return null;
	}
}
