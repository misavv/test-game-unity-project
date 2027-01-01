using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.UI;

public class bw : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class bv : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int cuc;

		private object cud;

		public bw cue;

		private string cuf;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return so();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return sq();
			}
		}

		[DebuggerHidden]
		private object so()
		{
			return null;
		}

		[DebuggerHidden]
		private void mxk()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object nrx()
		{
			return null;
		}

		[DebuggerHidden]
		private object sq()
		{
			return null;
		}

		[DebuggerHidden]
		private void sp()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in sp
			this.sp();
		}

		private bool lim()
		{
			return false;
		}

		[DebuggerHidden]
		private void fzh()
		{
		}

		[DebuggerHidden]
		public bv(int a)
		{
		}

		private bool ofw()
		{
			return false;
		}

		[DebuggerHidden]
		private void sn()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in sn
			this.sn();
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

		private bool nae()
		{
			return false;
		}

		private bool orq()
		{
			return false;
		}
	}

	[Tooltip("where food sit. empty = plate + 5cm up")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform foodPoint;

	[Tooltip("food this close to plate (meter, flat) = on plate")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float radius;

	[Tooltip("where baby stand to eat. empty = 1m in front of plate (blue arrow)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform eatSpot;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("where baby come from. empty = far edge of map, auto")]
	public Transform[] babySpawns;

	[Tooltip("flesh appear only inside this trigger (box/sphere/capsule), random place on ground in it. many = random one. box must touch ground. empty = use Flesh Spots")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Collider[] fleshAreas;

	[Tooltip("where flesh can appear (exact points). used if no Flesh Areas. empty = random place on map")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform[] fleshSpots;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("settings of event, baby, end of world. empty = Resources/Jesus Baby")]
	public cm baby;

	[Header("goal")]
	[Tooltip("baby fed this many times = when he finish eat last time everybody go to Scene. 0 = never")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0f)]
	public int feedsToGo;

	[Tooltip("scene name to load. must be in File > Build Settings")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string scene;

	[Tooltip("legacy Text (not TextMeshPro) that show how many times baby ate. empty = nothing")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Text text;

	[Tooltip("{0} = fed, {1} = goal")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string format;

	[Tooltip("2d, everybody hear when baby finish eat last time. empty = nothing")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip doneSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float doneVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0f)]
	[Tooltip("seconds after he finish eat, then everybody load scene")]
	public float delay;

	private static bw cug__BackingField;

	private static readonly CultureInfo cuh;

	private Svyaz.Realtime cui;

	private Svyaz.RealtimeAvatarManager cuj;

	private Tutor cuk;

	private AudioSource cul;

	private AudioSource cum;

	private Flesh cun;

	private bool cuo;

	private bool cup;

	private int cuq;

	private int cus;

	private float cut;

	private string cuu;

	private float cuv;

	private readonly List<Vector3> cuw;

	public static bw cug
	{
		get
		{
			return sr();
		}
		private set
		{
			ss(value);
		}
	}

	public Vector3 est => st();

	public cm esu => su();

	private static Vector3 tj(Vector3 a)
	{
		return default;
	}

	public static void ljk()
	{
	}

	public cm su()
	{
		return null;
	}

	[IteratorStateMachine(typeof(bv))]
	private IEnumerator sy()
	{
		return null;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public static bw hbl()
	{
		return null;
	}

	public Vector3 sw()
	{
		return default;
	}

	private void hfh(AudioClip a, float b)
	{
	}

	private static Vector3 tk(Vector3 a)
	{
		return default;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private Vector3 ctw()
	{
		return default;
	}

	private Vector3 lvn()
	{
		return default;
	}

	private Vector3 te()
	{
		return default;
	}

	private void jrp()
	{
	}

	public static void bcb()
	{
	}

	public static List<Vector3> kqw(string a)
	{
		return null;
	}

	public static void dmc()
	{
	}

	private void sx(Flesh a)
	{
	}

	private static Vector3 ipu(Vector3 a)
	{
		return default;
	}

	public void klv()
	{
	}

	private static void czq(List<Vector3> a)
	{
	}

	private bool cvf(out Vector3 a)
	{
		a = default;
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void fhv(bw a)
	{
	}

	private void iyn(AudioClip a, float b)
	{
	}

	public bool jbg(Vector3 a)
	{
		return false;
	}

	private bool ta()
	{
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void htr(bw a)
	{
	}

	public void tb()
	{
	}

	private void tm(AudioClip a, float b)
	{
	}

	public static void mcx()
	{
	}

	private float hyv(string a)
	{
		return 0f;
	}

	public void gqm()
	{
	}

	public static void jaz()
	{
	}

	private float lbq(string a)
	{
		return 0f;
	}

	private float dwj(string a)
	{
		return 0f;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	private float th(string a)
	{
		return 0f;
	}

	public static void ixg()
	{
	}

	private static void ss(bw a)
	{
	}

	public static bw sr()
	{
		return null;
	}

	[IteratorStateMachine(typeof(bv))]
	private IEnumerator iqq()
	{
		return null;
	}

	private void cmc()
	{
	}

	public static void dll()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public static bw ks()
	{
		return null;
	}

	private void ora()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void enh(bw a)
	{
	}

	public static void tq()
	{
	}

	private bool tg(out Vector3 a)
	{
		a = default;
		return false;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
	}

	private void gox()
	{
	}

	public static List<Vector3> fra(string a)
	{
		return null;
	}

	public Vector3 st()
	{
		return default;
	}

	public static void tn()
	{
	}

	private void bll()
	{
	}

	public static List<Vector3> oit(string a)
	{
		return null;
	}

	private bool myq()
	{
		return false;
	}

	private void dwm()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public static bw jyz()
	{
		return null;
	}

	private static void fxc(List<Vector3> a)
	{
	}

	private static void td(List<Vector3> a)
	{
	}

	public static void jpi()
	{
	}

	private Vector3 ikv()
	{
		return default;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void eks(bw a)
	{
	}

	private Vector3 kqb()
	{
		return default;
	}

	private void fxq(AudioClip a, float b)
	{
	}

	private void kms()
	{
	}

	private void tc(bu a, int b)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public static bw hjm()
	{
		return null;
	}

	public bool klq(Vector3 a)
	{
		return false;
	}

	private void cky()
	{
	}

	private float fnm(string a)
	{
		return 0f;
	}

	public bool sv(Vector3 a)
	{
		return false;
	}

	private void yk(AudioClip a, float b)
	{
	}

	private static Vector3 jtx(Vector3 a)
	{
		return default;
	}

	private void sz(Flesh a)
	{
	}

	public static List<Vector3> ti(string a)
	{
		return null;
	}

	private static Vector3 lma(Vector3 a)
	{
		return default;
	}

	private Vector3 tf()
	{
		return default;
	}

	private void mfg()
	{
	}

	public bool eqg(Vector3 a)
	{
		return false;
	}

	private void tl(AudioClip a, float b)
	{
	}

	private static Vector3 dl(Vector3 a)
	{
		return default;
	}

	public static void tp()
	{
	}

	public static void lxt()
	{
	}

	public static void igl()
	{
	}

	private void gop()
	{
	}

	private Vector3 oni()
	{
		return default;
	}

	private Vector3 muv()
	{
		return default;
	}

	private void dta()
	{
	}

	private void mxh(Flesh a)
	{
	}

	private void ftl()
	{
	}
}
