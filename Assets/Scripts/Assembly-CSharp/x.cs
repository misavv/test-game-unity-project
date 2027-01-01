using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

[RequireComponent(typeof(Svyaz.Realtime))]
[AddComponentMenu("Svyaz/Auto Reconnect")]
public class x : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class u : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int clm;

		private object cln;

		public x clo;

		private int clp;

		private float clq;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return hx();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return hz();
			}
		}

		[DebuggerHidden]
		public u(int a)
		{
		}

		[DebuggerHidden]
		private void hw()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in hw
			this.hw();
		}

		[DebuggerHidden]
		private void hnc()
		{
		}

		[DebuggerHidden]
		private object hx()
		{
			return null;
		}

		[DebuggerHidden]
		private void chh()
		{
		}

		[DebuggerHidden]
		private object hz()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object ecv()
		{
			return null;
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

		[SpecialName]
		[DebuggerHidden]
		private object ook()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object cgm()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object rr()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object bee()
		{
			return null;
		}

		[DebuggerHidden]
		private void nob()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object kez()
		{
			return null;
		}

		[DebuggerHidden]
		private void hy()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in hy
			this.hy();
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class v : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int clr;

		private object cls;

		public string clt;

		public x clu;

		private string clv;

		private int clw;

		private bn.QuickmatchOptions clx;

		private float cly;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return ib();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return ie();
			}
		}

		[SpecialName]
		[DebuggerHidden]
		private object nfq()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object mpm()
		{
			return null;
		}

		[DebuggerHidden]
		private object ie()
		{
			return null;
		}

		[DebuggerHidden]
		private object ib()
		{
			return null;
		}

		[DebuggerHidden]
		private void ic()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ic
			this.ic();
		}

		[SpecialName]
		[DebuggerHidden]
		private object npa()
		{
			return null;
		}

		[DebuggerHidden]
		private void dwq()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object mgh()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object cqz()
		{
			return null;
		}

		[DebuggerHidden]
		private void ia()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ia
			this.ia();
		}

		[DebuggerHidden]
		private void lbs()
		{
		}

		[DebuggerHidden]
		private void gqe()
		{
		}

		[DebuggerHidden]
		public v(int a)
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
		private void hqf()
		{
		}

		[DebuggerHidden]
		private void bnh()
		{
		}

		private bool nzm()
		{
			return false;
		}

		[SpecialName]
		[DebuggerHidden]
		private object eaz()
		{
			return null;
		}

		private bool cou()
		{
			return false;
		}

		private bool ejc()
		{
			return false;
		}

		[DebuggerHidden]
		private void bd()
		{
		}
	}

	[Tooltip("wait before trying again (seconds)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float retry;

	private Svyaz.Realtime clz;

	private string cma;

	private string cmb;

	private string cmc;

	private bool cmd;

	private int cme;

	private void jus()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	private void iiv()
	{
	}

	[IteratorStateMachine(typeof(v))]
	private IEnumerator ih(string a)
	{
		return null;
	}

	private void lrr()
	{
	}

	private void hjt(Svyaz.Realtime a)
	{
	}

	private void mzg(Svyaz.Realtime a)
	{
	}

	private void muj(Svyaz.Realtime a)
	{
	}

	private void @if(Svyaz.Realtime a)
	{
	}

	[IteratorStateMachine(typeof(u))]
	private IEnumerator iwe()
	{
		return null;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	[IteratorStateMachine(typeof(u))]
	private IEnumerator Back()
	{
		return null;
	}

	private void ig(Svyaz.Realtime a)
	{
	}
}
