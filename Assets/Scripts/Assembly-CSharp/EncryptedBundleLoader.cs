using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Networking;

[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
[NotObfuscatedCause("Class: Because of some type skipping settings.")]
[NotObfuscatedCause("Class: Because of compatibility component: Obfuscator - Compatibility : Has the DoNotObfuscateClassAttribute.")]
[NotObfuscatedCause("Namespace: Because of compatibility component: Obfuscator - Compatibility : Has the DoNotObfuscateClassAttribute.")]
[DoNotObfuscateClass]
public static class EncryptedBundleLoader
{
	[NotObfuscatedCause("Class: Because of some type skipping settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[CompilerGenerated]
	[NotObfuscatedCause("Namespace: Because of some type skipping settings.")]
	private sealed class _003CLoadAndOpenScene_003Ed__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		[NotObfuscatedCause("Because of some type skipping settings.")]
		private int _003C_003E1__state;

		[NotObfuscatedCause("Because of some type skipping settings.")]
		private object _003C_003E2__current;

		[NotObfuscatedCause("Because of some type skipping settings.")]
		public string sceneName;

		[NotObfuscatedCause("Because of some type skipping settings.")]
		private byte[] _003Ckey_003E5__2;

		[NotObfuscatedCause("Because of some type skipping settings.")]
		private UnityWebRequest _003Creq_003E5__3;

		[NotObfuscatedCause("Because of some type skipping settings.")]
		private AssetBundleCreateRequest _003CbundleReq_003E5__4;

		[NotObfuscatedCause("Because of some type skipping settings.")]
		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			[NotObfuscatedCause("Because of some type skipping settings.")]
			get
			{
				return null;
			}
		}

		[NotObfuscatedCause("Because of some type skipping settings.")]
		object IEnumerator.Current
		{
			[DebuggerHidden]
			[NotObfuscatedCause("Because of some type skipping settings.")]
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

		[NotObfuscatedCause("Because of some type skipping settings.")]
		[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[NotObfuscatedCause("Because of some type skipping settings.")]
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

		[NotObfuscatedCause("Because of some type skipping settings.")]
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

	[NotObfuscatedCause("Because of some type skipping settings.")]
	private const string ENCRYPTED_BUNDLE = null;

	[NotObfuscatedCause("Because of some type skipping settings.")]
	private static AssetBundle _loadedBundle;

	[IteratorStateMachine(typeof(_003CLoadAndOpenScene_003Ed__2))]
	[NotObfuscatedCause("Because of some type skipping settings.")]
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
