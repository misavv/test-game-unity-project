using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Concentus.Structs;
using LiteNetLib.Utils;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

[AddComponentMenu("Svyaz/Realtime Avatar Voice")]
public class be : bg<bc>
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class bd : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int cov;

		private object cow;

		public be cox;

		private float coy;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return nc();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return ne();
			}
		}

		[DebuggerHidden]
		private object ne()
		{
			return null;
		}

		[DebuggerHidden]
		private void nb()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in nb
			this.nb();
		}

		[DebuggerHidden]
		private void cap()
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
		public bd(int a)
		{
		}

		[DebuggerHidden]
		private void eqx()
		{
		}

		[DebuggerHidden]
		private void ggm()
		{
		}

		[DebuggerHidden]
		private void fgb()
		{
		}

		[DebuggerHidden]
		private void dzj()
		{
		}

		[DebuggerHidden]
		private void npn()
		{
		}

		[DebuggerHidden]
		private void nd()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in nd
			this.nd();
		}

		[DebuggerHidden]
		private object nc()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object lze()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object lcs()
		{
			return null;
		}

		private bool iwc()
		{
			return false;
		}

		private bool kbd()
		{
			return false;
		}

		[SpecialName]
		[DebuggerHidden]
		private object lh()
		{
			return null;
		}

		[DebuggerHidden]
		private void bkx()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object kzp()
		{
			return null;
		}

		[DebuggerHidden]
		private void las()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object giq()
		{
			return null;
		}
	}

	private const int coz = default(int);

	private const int cpa = default(int);

	private const int cpb = default(int);

	private const int cpc = default(int);

	[Tooltip("wait this much voice before playing (s). less = faster, more = no crackle on bad wifi")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float jitter;

	[Tooltip("mic quieter than this (dB) = not sent")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float gateDb;

	[Tooltip("voice quality. 16000 ok for talk (less internet for relay), 24000 better")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int bitrate;

	[Range(1f, 6f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("how loud other players sound. 1 = normal (mic level), 2 = twice louder. too high = хрипит when they yell")]
	public float volume;

	[Tooltip("nobody louder than this (dB, after Volume). yelling, earrape, mod mic boost = turned down to this. done on YOUR headset, mods cant skip it. 0 = no limit")]
	[Range(-40f, 0f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxDb;

	private float cpd__BackingField;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static bool Deaf;

	[NonSerialized]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool blocked;

	private bool cpe;

	private Svyaz.Realtime cpf;

	private bool cpg;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const string MicPref = null;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static string Picked;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static be Mine;

	private string cph;

	private string cpi;

	private bool cpj;

	private AudioClip cpk;

	private int cpl;

	private int cpm;

	private int cpn;

	private int cpo;

	private int cpp;

	private float[] cpq;

	private readonly float[] cpr;

	private int cps;

	private float cpt;

	private float cpu;

	private float cpv;

	private OpusEncoder cpw;

	private readonly byte[] cpx;

	private readonly NetDataWriter cpy;

	private ushort cpz;

	private AudioSource cqa;

	private AudioClip cqb;

	private OpusDecoder cqc;

	private readonly float[] cqd;

	private readonly float[] cqe;

	private readonly byte[] cqf;

	private readonly float[] cqg;

	private long cqh;

	private long cqi;

	private long cqj;

	private int cqk;

	private int cql;

	private new const float cqm = default(float);

	private float cqn;

	public float cpd
	{
		get
		{
			return nf();
		}
		private set
		{
			ng(value);
		}
	}

	public bool erb
	{
		get
		{
			return nh();
		}
		set
		{
			ni(value);
		}
	}

	public string erc => nj();

	public bool erd => nk();

	public AudioSource ere => nl();

	[SpecialName]
	public bool mdt()
	{
		return false;
	}

	[IteratorStateMachine(typeof(bd))]
	private IEnumerator fjc()
	{
		return null;
	}

	[SpecialName]
	public bool dmb()
	{
		return false;
	}

	public void ni(bool a)
	{
	}

	private void nu()
	{
	}

	private void dpo()
	{
	}

	private void ngl(float[] a, int b, long c)
	{
	}

	private static float nm(float a)
	{
		return 0f;
	}

	[SpecialName]
	public bool otr()
	{
		return false;
	}

	private void nx(int a)
	{
	}

	private void ddj()
	{
	}

	[SpecialName]
	public bool nxt()
	{
		return false;
	}

	private static float ieo(float[] a, int b)
	{
		return 0f;
	}

	private void njs()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private void efx()
	{
	}

	private void ns()
	{
	}

	private void nt()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public float jrf()
	{
		return 0f;
	}

	private static float ngb(float[] a, int b)
	{
		return 0f;
	}

	private void crj(int a)
	{
	}

	private void iuz(float a)
	{
	}

	[SpecialName]
	public AudioSource czr()
	{
		return null;
	}

	public string nj()
	{
		return null;
	}

	[IteratorStateMachine(typeof(bd))]
	private IEnumerator np()
	{
		return null;
	}

	private static float mrw(float a)
	{
		return 0f;
	}

	[SpecialName]
	public AudioSource nyr()
	{
		return null;
	}

	private static float hei(float[] a, int b)
	{
		return 0f;
	}

	[IteratorStateMachine(typeof(bd))]
	private IEnumerator fca()
	{
		return null;
	}

	private void hvt()
	{
	}

	private void erw()
	{
	}

	private static string lvx()
	{
		return null;
	}

	private static float los(float[] a, int b)
	{
		return 0f;
	}

	private void nuk(float[] a, int b, long c)
	{
	}

	public bool nh()
	{
		return false;
	}

	private void bgq()
	{
	}

	private static string no()
	{
		return null;
	}

	[SpecialName]
	public AudioSource mpw()
	{
		return null;
	}

	private static string kxz()
	{
		return null;
	}

	private void dly()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private void nxj(float a)
	{
	}

	private void cdq(float a)
	{
	}

	private void nz()
	{
	}

	public bool nk()
	{
		return false;
	}

	[SpecialName]
	public AudioSource hut()
	{
		return null;
	}

	private void dkg(float[] a, int b, long c)
	{
	}

	private void buo()
	{
	}

	[SpecialName]
	public bool onj()
	{
		return false;
	}

	[IteratorStateMachine(typeof(bd))]
	private IEnumerator dao()
	{
		return null;
	}

	[SpecialName]
	public string kzr()
	{
		return null;
	}

	private void lqf()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	[SpecialName]
	public string ils()
	{
		return null;
	}

	private void lip()
	{
	}

	[IteratorStateMachine(typeof(bd))]
	private IEnumerator mhx()
	{
		return null;
	}

	[SpecialName]
	[CompilerGenerated]
	private void oet(float a)
	{
	}

	public AudioSource nl()
	{
		return null;
	}

	private void nr(float a)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
	}

	private static string fll()
	{
		return null;
	}

	private void kwn()
	{
	}

	private void ekq()
	{
	}

	public float nf()
	{
		return 0f;
	}

	private void ng(float a)
	{
	}

	private void nw(int a)
	{
	}

	private static float nn(float[] a, int b)
	{
		return 0f;
	}

	private void nv(int a, NetDataReader b)
	{
	}

	private void ny(float[] a, int b, long c)
	{
	}

	private void nq()
	{
	}
}
