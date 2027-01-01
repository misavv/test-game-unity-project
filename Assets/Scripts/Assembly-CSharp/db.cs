using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

public class db : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class da : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int din;

		private object dio;

		public db dip;

		private string diq;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return bfm();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return bfo();
			}
		}

		[DebuggerHidden]
		private void nvt()
		{
		}

		[DebuggerHidden]
		public da(int a)
		{
		}

		[DebuggerHidden]
		private object bfo()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object jad()
		{
			return null;
		}

		[DebuggerHidden]
		private void bfn()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bfn
			this.bfn();
		}

		[DebuggerHidden]
		private object bfm()
		{
			return null;
		}

		[DebuggerHidden]
		private void mru()
		{
		}

		[DebuggerHidden]
		private void jkf()
		{
		}

		private bool jya()
		{
			return false;
		}

		private bool fzx()
		{
			return false;
		}

		private bool egw()
		{
			return false;
		}

		private bool zo()
		{
			return false;
		}

		[DebuggerHidden]
		private void fmw()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object oep()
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

		[DebuggerHidden]
		private void bfl()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bfl
			this.bfl();
		}

		[SpecialName]
		[DebuggerHidden]
		private object lhz()
		{
			return null;
		}

		[DebuggerHidden]
		private void cdd()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object gqh()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object h()
		{
			return null;
		}
	}

	[Tooltip("objects to ring, need collider. touch with hand = rung. all rung = everybody go to Scene. max 31")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Collider[] bells;

	[Tooltip("scene name to load. must be in File > Build Settings")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string scene;

	[Tooltip("hand this close to bell (meter) = touch")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float reach;

	[Tooltip("2d, everybody in map hear it every ring")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip ringSound;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float ringVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("2d, everybody hear when last bell rung. empty = nothing")]
	public AudioClip doneSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float doneVolume;

	[Tooltip("seconds after last bell, then everybody load scene")]
	[Min(0f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float delay;

	private static db dir__BackingField;

	private Svyaz.Realtime dis;

	private RealtimeAvatarManager dit;

	private AudioSource diu;

	private dc div;

	private int diw;

	private int dix;

	private float diy;

	private bool diz;

	private bool dja;

	public static db dir
	{
		get
		{
			return bfp();
		}
		private set
		{
			bfq(value);
		}
	}

	private int euy => bfr();

	private void bfs(cz a, int b)
	{
	}

	private void izu()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	private bool cil()
	{
		return false;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void bga(db a)
	{
	}

	private void cta()
	{
	}

	[IteratorStateMachine(typeof(da))]
	private IEnumerator bfw()
	{
		return null;
	}

	[SpecialName]
	private int cay()
	{
		return 0;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private void bfv()
	{
	}

	private void mtg()
	{
	}

	private void bfx(AudioClip a, float b)
	{
	}

	private void cyr()
	{
	}

	private void sg(cz a, int b)
	{
	}

	public static void bbx()
	{
	}

	private void gwe()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void lmi(db a)
	{
	}

	private void hla()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
	}

	private void ibh()
	{
	}

	private int bfr()
	{
		return 0;
	}

	private static void bfq(db a)
	{
	}

	public static void kqo()
	{
	}

	private void mgj()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void oon(db a)
	{
	}

	[SpecialName]
	private int cjh()
	{
		return 0;
	}

	public static void oii()
	{
	}

	[IteratorStateMachine(typeof(da))]
	private IEnumerator mlm()
	{
		return null;
	}

	private void jck(cz a, int b)
	{
	}

	[SpecialName]
	private int jxn()
	{
		return 0;
	}

	private bool bfu()
	{
		return false;
	}

	public static void bfy()
	{
	}

	private void kua()
	{
	}

	private bool ceh()
	{
		return false;
	}

	private bool opq()
	{
		return false;
	}

	private void iog()
	{
	}

	private void jjg(cz a, int b)
	{
	}

	private bool fwq(Collider a, Transform b)
	{
		return false;
	}

	private void mmk()
	{
	}

	private void nbz()
	{
	}

	public static db bfp()
	{
		return null;
	}

	private bool bft(Collider a, Transform b)
	{
		return false;
	}
}
