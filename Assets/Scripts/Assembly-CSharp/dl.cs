using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class dl : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class dk : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int dmn;

		private object dmo;

		public dl dmp;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return bix();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return biz();
			}
		}

		[SpecialName]
		[DebuggerHidden]
		private object nvz()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object knx()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object lsj()
		{
			return null;
		}

		private bool okv()
		{
			return false;
		}

		[DebuggerHidden]
		private void biy()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in biy
			this.biy();
		}

		[DebuggerHidden]
		private void biw()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in biw
			this.biw();
		}

		[SpecialName]
		[DebuggerHidden]
		private object bmc()
		{
			return null;
		}

		[DebuggerHidden]
		private object biz()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object ja()
		{
			return null;
		}

		private bool inh()
		{
			return false;
		}

		[DebuggerHidden]
		private void oau()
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
		private object bix()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object gah()
		{
			return null;
		}

		[DebuggerHidden]
		private void jtu()
		{
		}

		[DebuggerHidden]
		private void lin()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object lna()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object kfy()
		{
			return null;
		}

		[DebuggerHidden]
		private void mmn()
		{
		}

		[DebuggerHidden]
		public dk(int a)
		{
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("open only if player has this save. same as KeySpawn 'Give'")]
	public string need;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("map it send you to. must be in File > Build Settings")]
	public string scene;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("your hands touching it also count. off = only body")]
	public bool hands;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip sound;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float volume;

	[Tooltip("seconds from enter to new map. 0 = right away (sound get cut)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float delay;

	private Collider dmq;

	private Renderer[] dmr;

	private bool dms;

	private bool dmt;

	private bool dmu;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	private void bjb()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	[IteratorStateMachine(typeof(dk))]
	private IEnumerator bjc()
	{
		return null;
	}

	private void lbv()
	{
	}

	private void iaz()
	{
	}

	private void mam()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnTriggerEnter(Collider other)
	{
	}

	private void cgo()
	{
	}

	private void rj()
	{
	}

	private void bja(bool a)
	{
	}

	private void ihs()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Reset()
	{
	}

	private void bup(Collider other)
	{
	}

	private void kip()
	{
	}

	private void heh()
	{
	}
}
