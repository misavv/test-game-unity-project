using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

public class cu : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private class cr
	{
		public string deo;

		public string dep;

		public string deq;

		public Vector3? der;
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class cs : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int des;

		private object det;

		public cu deu;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return bbw();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return bby();
			}
		}

		[DebuggerHidden]
		private void bbv()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bbv
			this.bbv();
		}

		private bool kbg()
		{
			return false;
		}

		[DebuggerHidden]
		private void lhr()
		{
		}

		[DebuggerHidden]
		private void fwg()
		{
		}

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

		[DebuggerHidden]
		private object bby()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object hah()
		{
			return null;
		}

		[DebuggerHidden]
		private void bbx()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bbx
			this.bbx();
		}

		[DebuggerHidden]
		private object bbw()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object gg()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object clp()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object ote()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object hyz()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object nfm()
		{
			return null;
		}

		[DebuggerHidden]
		public cs(int a)
		{
		}

		private bool cgu()
		{
			return false;
		}

		[SpecialName]
		[DebuggerHidden]
		private object lio()
		{
			return null;
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ct : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int dew;

		private object dex;

		public string dey;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return bca();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return bcc();
			}
		}

		[DebuggerHidden]
		private void nea()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object ifn()
		{
			return null;
		}

		[DebuggerHidden]
		public ct(int a)
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object gbt()
		{
			return null;
		}

		[DebuggerHidden]
		private void lkv()
		{
		}

		[DebuggerHidden]
		private object bcc()
		{
			return null;
		}

		[DebuggerHidden]
		private void bcb()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bcb
			this.bcb();
		}

		private bool exc()
		{
			return false;
		}

		private bool ilp()
		{
			return false;
		}

		[SpecialName]
		[DebuggerHidden]
		private object ghx()
		{
			return null;
		}

		private bool lry()
		{
			return false;
		}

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

		private bool fbt()
		{
			return false;
		}

		[DebuggerHidden]
		private void bbz()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bbz
			this.bbz();
		}

		[DebuggerHidden]
		private object bca()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object jed()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object lbv()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object ost()
		{
			return null;
		}
	}

	[Tooltip("your key in this scene. touch it = go back")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform key;

	[Tooltip("empty objects where key can be. key go to one random every time. empty list = key stay where it is")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform[] keySpots;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("hand this close to key = you got it, meter")]
	public float reach;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("2d, when you take key. empty = nothing")]
	public AudioClip keySound;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float keyVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("came here not from тихо (test) - key send you here")]
	public string fallbackScene;

	private static cr dez;

	private bool dfa;

	public static void hno()
	{
	}

	[IteratorStateMachine(typeof(cs))]
	private IEnumerator kt()
	{
		return null;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	private bool hqt(Transform a, float b)
	{
		return false;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
	}

	[IteratorStateMachine(typeof(ct))]
	private static IEnumerator pb(string a)
	{
		return null;
	}

	private void oee()
	{
	}

	public static void bch()
	{
	}

	private bool bcf(Transform a, float b)
	{
		return false;
	}

	[IteratorStateMachine(typeof(cs))]
	private IEnumerator ddm()
	{
		return null;
	}

	private void orr()
	{
	}

	[IteratorStateMachine(typeof(ct))]
	private static IEnumerator bce(string a)
	{
		return null;
	}

	[IteratorStateMachine(typeof(ct))]
	private static IEnumerator gut(string a)
	{
		return null;
	}

	[IteratorStateMachine(typeof(cs))]
	private IEnumerator dxu()
	{
		return null;
	}

	public static bool kma(string a)
	{
		return false;
	}

	public static void eh()
	{
	}

	private void lmh()
	{
	}

	public static bool bcd(string a)
	{
		return false;
	}

	private void eme()
	{
	}

	private void cfp()
	{
	}

	public static void ce()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	[IteratorStateMachine(typeof(ct))]
	private static IEnumerator fwj(string a)
	{
		return null;
	}

	private void giz()
	{
	}

	[IteratorStateMachine(typeof(ct))]
	private static IEnumerator mwq(string a)
	{
		return null;
	}

	[IteratorStateMachine(typeof(cs))]
	private IEnumerator bcg()
	{
		return null;
	}

	[IteratorStateMachine(typeof(cs))]
	private IEnumerator nzy()
	{
		return null;
	}

	public static bool nnf(string a)
	{
		return false;
	}

	private void osf()
	{
	}
}
