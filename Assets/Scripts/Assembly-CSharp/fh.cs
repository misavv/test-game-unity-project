using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(RealtimeAvatar))]
public class fh : bg<fi>
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ff : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int dya;

		private object dyb;

		public fh dyc;

		private gc dyd;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return bur();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return but();
			}
		}

		[DebuggerHidden]
		private object bur()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object btg()
		{
			return null;
		}

		[DebuggerHidden]
		private void jng()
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

		[SpecialName]
		[DebuggerHidden]
		private object hk()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object iyj()
		{
			return null;
		}

		[DebuggerHidden]
		private void cgq()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object fwz()
		{
			return null;
		}

		[DebuggerHidden]
		private void jfb()
		{
		}

		[DebuggerHidden]
		private void ohe()
		{
		}

		private bool hit()
		{
			return false;
		}

		private bool clk()
		{
			return false;
		}

		[DebuggerHidden]
		private void buq()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in buq
			this.buq();
		}

		[DebuggerHidden]
		private void efl()
		{
		}

		[DebuggerHidden]
		private void ldl()
		{
		}

		[DebuggerHidden]
		public ff(int a)
		{
		}

		[DebuggerHidden]
		private object but()
		{
			return null;
		}

		[DebuggerHidden]
		private void bus()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bus
			this.bus();
		}

		private bool evh()
		{
			return false;
		}

		[SpecialName]
		[DebuggerHidden]
		private object hdf()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object osg()
		{
			return null;
		}

		private bool hrs()
		{
			return false;
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class fg : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int dye;

		private object dyf;

		public Transform dyg;

		public RealtimeAvatar dyh;

		public fh dyi;

		public double dyj;

		public Svyaz.Realtime dyk;

		private GameObject dyl;

		private GameObject dym;

		private AudioSource dyn;

		private float dyo;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return buv();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return bux();
			}
		}

		[DebuggerHidden]
		private void dpy()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object bzd()
		{
			return null;
		}

		private bool jad()
		{
			return false;
		}

		[DebuggerHidden]
		private void buw()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in buw
			this.buw();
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
		private object bux()
		{
			return null;
		}

		[DebuggerHidden]
		private void fud()
		{
		}

		[DebuggerHidden]
		private void mju()
		{
		}

		private bool ggg()
		{
			return false;
		}

		[DebuggerHidden]
		private void lw()
		{
		}

		[DebuggerHidden]
		private void buu()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in buu
			this.buu();
		}

		[SpecialName]
		[DebuggerHidden]
		private object lln()
		{
			return null;
		}

		[DebuggerHidden]
		private void gy()
		{
		}

		[DebuggerHidden]
		private void ctk()
		{
		}

		private bool fxq()
		{
			return false;
		}

		[DebuggerHidden]
		private void nud()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object epg()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object grd()
		{
			return null;
		}

		[DebuggerHidden]
		private object buv()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object cwy()
		{
			return null;
		}

		[DebuggerHidden]
		public fg(int a)
		{
		}

		private bool dti()
		{
			return false;
		}

		[SpecialName]
		[DebuggerHidden]
		private object ij()
		{
			return null;
		}
	}

	private const string dyp = null;

	private static readonly CultureInfo m_dyq;

	[Header("gun")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("gun strapped on head. child of Head, OFF in prefab - turn on when he get shocked. empty = placeholder gun")]
	public GameObject gun;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("press = ray from your head. 1 = also numpad 1")]
	[Header("ray (only developer)")]
	public Key key;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("ray length, meter")]
	public float range;

	[Tooltip("ray this close to player (head or body) = hit, meter. bigger = easier aim with head")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float aimRadius;

	[Header("ban ray (only developer)")]
	[Tooltip("press = same ray, he is banned 7 days. 2 = also numpad 2")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Key banKey;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("his body after ban: freak out + vomit, then gone. Tools > Gorilla Setup > Ban Death - make prefab")]
	public ed banDeath;

	[Header("moderator ray (only developer)")]
	[Tooltip("press = same ray, he is moderator (white tag + name). forever on his headset. 3 = also numpad 3")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Key modKey;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("name under his MODERATOR tag. A-Z a-z 0-9 _ . - up to 16. EMPTY = take moderator away")]
	public string modName;

	[Tooltip("seconds from strap to bang")]
	[Min(0.5f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("fuse")]
	public float fuse;

	[Tooltip("ONE tick, played again and again. empty = generated click")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip tick;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float tickVolume;

	[Tooltip("ticks per second: at start, at end. faster and faster")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 tickRate;

	[Tooltip("hear ticking this far, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float tickHear;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("3d, loud. empty = generated bang")]
	[Header("bang")]
	public AudioClip bang;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float bangVolume;

	[Tooltip("hear bang this far, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float bangHear;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Color flashColor;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("light brightness. 8 = max normal, more = burn")]
	public float flashIntensity;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("light reach, meter")]
	public float flashRange;

	[Tooltip("light on this long, seconds. split second = 0.05-0.1")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float flashTime;

	[Header("dead")]
	[Tooltip("glitched t-pose where he died stay this long, seconds")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float deadLife;

	[Tooltip("t-pose shaking, meter. 0 = still")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float deadShake;

	[Tooltip("dead player frozen this long, then he is at spawn of this map, seconds")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float respawnDelay;

	private static AudioClip dyr;

	private static AudioClip dys;

	private static readonly HashSet<string> dyt;

	private static readonly HashSet<Transform> dyu;

	private RealtimeAvatar dyv;

	private RealtimeAvatarManager dyw;

	private string dyx;

	private string dyy;

	private string dyz;

	private int dza;

	private const int dzb = default(int);

	private const int dzc = default(int);

	private const int dzd = default(int);

	public float exz => bva();

	public void bvd(Vector3 a, Vector3 b)
	{
	}

	private void olb(GameObject a)
	{
	}

	private bool jon(Vector3 a, Vector3 b, Vector3 c, out int d, out Transform e)
	{
		d = default;
		e = null;
		return false;
	}

	private static bool buy(Key a)
	{
		return false;
	}

	public void ehz(string a, int b)
	{
	}

	public float bva()
	{
		return 0f;
	}

	[IteratorStateMachine(typeof(ff))]
	private IEnumerator bnm()
	{
		return null;
	}

	private bool bvc(Vector3 a, Vector3 b, Vector3 c, out int d, out Transform e)
	{
		d = default;
		e = null;
		return false;
	}

	private void fzf(RealtimeAvatar a)
	{
	}

	private void nmp(string a)
	{
	}

	private void ott(int a)
	{
	}

	private static string bvg(string a, int b, int c, string d)
	{
		return null;
	}

	[IteratorStateMachine(typeof(fg))]
	private IEnumerator bvq(Transform a, RealtimeAvatar b, double c, Svyaz.Realtime d)
	{
		return null;
	}

	private void hkw()
	{
	}

	public void gup(Transform a)
	{
	}

	private void onm(Vector3 a)
	{
	}

	private void edb(int a, Vector3 b, Vector3 c, Vector3 d)
	{
	}

	private static AudioClip cap()
	{
		return null;
	}

	public void iwb(Vector3 a, Vector3 b)
	{
	}

	private void hxo(int a)
	{
	}

	private void bvn(string a)
	{
	}

	private static AudioSource hxx(GameObject a, float b)
	{
		return null;
	}

	private void fyo()
	{
	}

	private void bvs(RealtimeAvatar a)
	{
	}

	private void bvw(GameObject a)
	{
	}

	public void fqn(Vector3 a, Vector3 b)
	{
	}

	private static bool irh(Key a)
	{
		return false;
	}

	private static AudioClip bwf()
	{
		return null;
	}

	protected virtual void gkp(fi a, fi b)
	{
	}

	private GameObject bvy()
	{
		return null;
	}

	public void bvk(Transform a)
	{
	}

	private void fhx(GameObject a)
	{
	}

	private bool bvf(Vector3 a, Vector3 b, Vector3 c, ref float d)
	{
		return false;
	}

	private static AudioSource bwd(GameObject a, float b)
	{
		return null;
	}

	private static void bwe(Vector3 a, Vector3 b, Color c)
	{
	}

	private static bool loo(Key a)
	{
		return false;
	}

	private void cwo(GameObject a)
	{
	}

	private static string bvh(string a, int b, int c, string d)
	{
		return null;
	}

	private static GameObject npj(Transform a, string b)
	{
		return null;
	}

	public void iyg(string a, int b)
	{
	}

	public void bvb(Vector3 a, Vector3 b)
	{
	}

	private static string bvi(string a, int b, int c, string d, string e)
	{
		return null;
	}

	private void omz(RealtimeAvatar a)
	{
	}

	private static double kcv(Svyaz.Realtime a)
	{
		return 0.0;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	private void nrc()
	{
	}

	private static GameObject bwa(Transform a, string b)
	{
		return null;
	}

	protected override void os(fi a, fi b)
	{
	}

	private void bvu(Transform a)
	{
	}

	[IteratorStateMachine(typeof(ff))]
	private IEnumerator jvu()
	{
		return null;
	}

	private void oje(int a)
	{
	}

	private void bvx(Vector3 a)
	{
	}

	[IteratorStateMachine(typeof(ff))]
	private IEnumerator gtm()
	{
		return null;
	}

	private void bve(int a, Vector3 b, Vector3 c, Vector3 d)
	{
	}

	public void ewg(Vector3 a, Vector3 b)
	{
	}

	private void bvp(string a)
	{
	}

	private void jel()
	{
	}

	[IteratorStateMachine(typeof(ff))]
	private IEnumerator bvt()
	{
		return null;
	}

	public void mcb(int a, bool b)
	{
	}

	public void evi(int a, bool b)
	{
	}

	private static GameObject bvv(Transform a)
	{
		return null;
	}

	private static GameObject grf(Transform a, string b)
	{
		return null;
	}

	private static double flt(Svyaz.Realtime a)
	{
		return 0.0;
	}

	private static string ofj(string a, int b, int c, string d)
	{
		return null;
	}

	private static AudioClip eve()
	{
		return null;
	}

	[IteratorStateMachine(typeof(fg))]
	private IEnumerator fuu(Transform a, RealtimeAvatar b, double c, Svyaz.Realtime d)
	{
		return null;
	}

	private GameObject fbw(Transform a)
	{
		return null;
	}

	public void hcf(Transform a)
	{
	}

	public void bvl(int a, bool b)
	{
	}

	private void cuo(RealtimeAvatar a)
	{
	}

	[SpecialName]
	public float kes()
	{
		return 0f;
	}

	public void kpp(Vector3 a, Vector3 b)
	{
	}

	private static GameObject kcy(Transform a)
	{
		return null;
	}

	private void lzs(string a)
	{
	}

	private GameObject cgb(Transform a)
	{
		return null;
	}

	private void lcc()
	{
	}

	private static void bwc(Transform a, string b, Vector3 c, Vector3 d, float e)
	{
	}

	public void izr(string a, int b)
	{
	}

	private static AudioClip ojx()
	{
		return null;
	}

	private void yu(int a, Vector3 b, Vector3 c, Vector3 d)
	{
	}

	private static double muk(Svyaz.Realtime a)
	{
		return 0.0;
	}

	private static string nyc(string a, int b, int c, string d)
	{
		return null;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private void ibx(Vector3 a)
	{
	}

	protected virtual void nao(fi a, fi b)
	{
	}

	private void bvo(Transform a, Transform b)
	{
	}

	private static double bvr(Svyaz.Realtime a)
	{
		return 0.0;
	}

	[IteratorStateMachine(typeof(ff))]
	private IEnumerator cbp()
	{
		return null;
	}

	private static string hzc(string a, int b, int c, string d, string e)
	{
		return null;
	}

	public void mkt(int a, bool b)
	{
	}

	private void fpj(RealtimeAvatar a)
	{
	}

	private static GameObject qx(Transform a)
	{
		return null;
	}

	private static GameObject liq(Transform a)
	{
		return null;
	}

	public void bqc(Transform a)
	{
	}

	private static GameObject cth(Transform a)
	{
		return null;
	}

	private GameObject bvz(Transform a)
	{
		return null;
	}

	private static GameObject bwb(Transform a)
	{
		return null;
	}

	protected virtual void key(fi a, fi b)
	{
	}

	[IteratorStateMachine(typeof(fg))]
	private IEnumerator ngz(Transform a, RealtimeAvatar b, double c, Svyaz.Realtime d)
	{
		return null;
	}

	private void bnb(Vector3 a)
	{
	}

	private static void dke(Vector3 a, Vector3 b, Color c)
	{
	}

	[SpecialName]
	public float gjr()
	{
		return 0f;
	}

	private GameObject ijg()
	{
		return null;
	}

	private GameObject cqj()
	{
		return null;
	}

	private static void kzj(Transform a, string b, Vector3 c, Vector3 d, float e)
	{
	}

	public void bvm(string a, int b)
	{
	}

	private GameObject lrt(Transform a)
	{
		return null;
	}

	private void bvj(string a)
	{
	}

	private static AudioClip bwg()
	{
		return null;
	}

	public void mzs(Vector3 a, Vector3 b)
	{
	}

	private void ngm(string a)
	{
	}

	private void nhz(GameObject a)
	{
	}

	private static void ds(Vector3 a, Vector3 b, Color c)
	{
	}

	private void dyq()
	{
	}

	public void jig(Transform a)
	{
	}

	private void buz(int a)
	{
	}
}
