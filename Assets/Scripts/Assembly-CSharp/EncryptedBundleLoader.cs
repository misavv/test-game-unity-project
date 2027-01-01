using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Networking;

[DoNotObfuscateClass]
public static class EncryptedBundleLoader
{
	[CompilerGenerated]
	private sealed class _003CLoadAndOpenScene_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string sceneName;

		private byte[] _003Ckey_003E5__2;

		private UnityWebRequest _003Creq_003E5__3;

		private AssetBundleCreateRequest _003CbundleReq_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[SpecialName]
		[DebuggerHidden]
		private object mht()
		{
			return null;
		}

		[DebuggerHidden]
		private void gim()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object ggg()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object mye()
		{
			return null;
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		[DebuggerHidden]
		private void obz()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object cb()
		{
			return null;
		}

		[DebuggerHidden]
		private void ksb()
		{
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}

		[DebuggerHidden]
		private void ehk()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object etp()
		{
			return null;
		}

		[DebuggerHidden]
		public _003CLoadAndOpenScene_003Ed__2(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		private void gyq()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object oty()
		{
			return null;
		}
	}

	private const string ENCRYPTED_BUNDLE = null;

	private static AssetBundle _loadedBundle;

	[IteratorStateMachine(typeof(_003CLoadAndOpenScene_003Ed__2))]
	public static IEnumerator LoadAndOpenScene(string sceneName = "Main_Scene")
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CLoadAndOpenScene_003Ed__2))]
	public static IEnumerator kvu(string sceneName = "Main_Scene")
	{
		return null;
	}
}
