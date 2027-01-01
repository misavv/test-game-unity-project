using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.XR;

public class gb : MonoBehaviour
{
	public enum fz
	{
		Off,
		Smooth,
		Snap
	}

	private sealed class ga : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int elu;

		private object elv;

		public fz elw;

		public InputDevice elx;

		private int ely;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return chf();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return chh();
			}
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
		private void che()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in che
			this.che();
		}

		[DebuggerHidden]
		private void hop()
		{
		}

		[DebuggerHidden]
		private object chf()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object gtg()
		{
			return null;
		}

		[DebuggerHidden]
		private object chh()
		{
			return null;
		}

		[DebuggerHidden]
		private void lnt()
		{
		}

		[DebuggerHidden]
		public ga(int a)
		{
		}

		[DebuggerHidden]
		private void eod()
		{
		}

		private bool ohv()
		{
			return false;
		}

		[SpecialName]
		[DebuggerHidden]
		private object cjz()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object gzg()
		{
			return null;
		}

		[DebuggerHidden]
		private void ep()
		{
		}

		[DebuggerHidden]
		private void bcs()
		{
		}

		[DebuggerHidden]
		private void chg()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in chg
			this.chg();
		}

		private bool iyp()
		{
			return false;
		}
	}

	[Tooltip("smooth: degree per second, stick all the way")]
	public float speed;

	[Tooltip("snap: degree per flick")]
	public float snapAngle;

	[Range(0f, 1f)]
	public float deadZone;

	private static fz elz__BackingField;

	private const string ema = null;

	private gc emb;

	private bool emc;

	private bool emd;

	public static fz elz
	{
		get
		{
			return chi();
		}
		private set
		{
			chj(value);
		}
	}

	public static fz chi()
	{
		return (fz)0;
	}

	private void jfl(InputDevice a)
	{
	}

	[IteratorStateMachine(typeof(ga))]
	private static IEnumerator fsz(InputDevice a, fz b)
	{
		return null;
	}

	private void Update()
	{
	}

	private void chk(InputDevice a)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public static fz uc()
	{
		return (fz)0;
	}

	private void dap(InputDevice a)
	{
	}

	private void frg()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public static fz eoo()
	{
		return (fz)0;
	}

	private static void chj(fz a)
	{
	}

	private void oiy()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void hja(fz a)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public static fz hjy()
	{
		return (fz)0;
	}

	[SpecialName]
	[CompilerGenerated]
	public static fz cef()
	{
		return (fz)0;
	}

	private void Awake()
	{
	}

	private void khd()
	{
	}

	private void jql()
	{
	}

	[IteratorStateMachine(typeof(ga))]
	private static IEnumerator chl(InputDevice a, fz b)
	{
		return null;
	}

	private void dxl()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void fys(fz a)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void crf(fz a)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void ogp(fz a)
	{
	}
}
