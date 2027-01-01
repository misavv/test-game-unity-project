using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

[RequireComponent(typeof(bm), typeof(bl))]
public class du : bg<dy>
{
	[Tooltip("hand this close (meter) + grip = grab")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float grabDistance;

	[Tooltip("fall, meter per second per second")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float gravity;

	[Tooltip("throw = hand speed x this")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float throwPower;

	[Tooltip("max throw speed, meter per second")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxSpeed;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("size when it hit floor and walls, meter")]
	public float radius;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("fall below this height (world y) = back where it was before somebody grabbed it")]
	public float resetY;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("colliders on toy off in game. fake physics dont need them, and your hand dont climb on toy you hold")]
	public bool offColliders;

	[Tooltip("seconds in box, then toy gone (hidden, box still count it). -1 = stay in box")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float vanishAfter;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0f)]
	[Tooltip("moved off its spot and nobody grab it this many seconds = back to closest free toy spot. 0 = never")]
	public float respawnAfter;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static readonly List<du> all;

	private static readonly du[] doi;

	private int doj__BackingField;

	private Vector3 dok__BackingField;

	private bl dol;

	private RealtimeAvatarManager dom;

	private Quaternion don;

	private Vector3 doo;

	private Vector3 dop;

	private Vector3 doq;

	private int dor;

	private float dos;

	private float dot;

	private float dou;

	private bool dov;

	private bool dow;

	private bool dox;

	private bool doy;

	private readonly List<Renderer> doz;

	private readonly bool[] dpa;

	private readonly bool[] dpb;

	private readonly Vector3[] dpc;

	private readonly Vector3[] dpd;

	public bool evs => bkx();

	public int doj
	{
		get
		{
			return bky();
		}
		private set
		{
			bkz(value);
		}
	}

	public Vector3 dok
	{
		get
		{
			return bla();
		}
		private set
		{
			blb(value);
		}
	}

	private void dvf()
	{
	}

	private bool bld(int a)
	{
		return false;
	}

	private bool hzz()
	{
		return false;
	}

	private static Transform blo(gc a, int b)
	{
		return null;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
	}

	private void hkb()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private void ezz(Vector3 a)
	{
	}

	private void izw(int a)
	{
	}

	private void kho()
	{
	}

	private bool blc()
	{
		return false;
	}

	private static Transform ksq(gc a, int b)
	{
		return null;
	}

	private void ble()
	{
	}

	public void juq()
	{
	}

	private void kxs()
	{
	}

	private void blg(gc a)
	{
	}

	private bool blh(int a)
	{
		return false;
	}

	public void clt()
	{
	}

	public void bll(Vector3 a)
	{
	}

	private static Transform ghv(gc a, int b)
	{
		return null;
	}

	private void nzh()
	{
	}

	private void knv()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
	}

	public Vector3 bla()
	{
		return default;
	}

	private void ly()
	{
	}

	private void jak()
	{
	}

	private static bool lgk(int i)
	{
		return false;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnEnable()
	{
	}

	private void lpu()
	{
	}

	private void bli(int a)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public Vector3 eg()
	{
		return default;
	}

	private void blb(Vector3 a)
	{
	}

	private void nfb()
	{
	}

	private bool blk()
	{
		return false;
	}

	private void blj(float a)
	{
	}

	private void kdn(int a)
	{
	}

	private void otr(float a)
	{
	}

	public void iol()
	{
	}

	private bool ede()
	{
		return false;
	}

	public void bln()
	{
	}

	private static bool jul(int i)
	{
		return false;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	private void ju()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
	}

	public bool bkx()
	{
		return false;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private void hch()
	{
	}

	private bool mrr()
	{
		return false;
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private static bool Grip(int i)
	{
		return false;
	}

	private void dkg()
	{
	}

	public void blm()
	{
	}

	private void dvm()
	{
	}

	private void mdd()
	{
	}

	public void nqk()
	{
	}

	private void izc()
	{
	}

	public void hmj(Vector3 a)
	{
	}

	private void nlz(gc a)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private void jcz(Vector3 a)
	{
	}

	private void cjs(int a)
	{
	}

	private bool ibz()
	{
		return false;
	}

	private void nfj()
	{
	}

	public void mr(Vector3 a)
	{
	}

	private void kvq(gc a)
	{
	}

	private bool gsb(int a)
	{
		return false;
	}

	private bool iaw()
	{
		return false;
	}

	public int bky()
	{
		return 0;
	}

	private bool dlh()
	{
		return false;
	}

	public void kuu(Vector3 a)
	{
	}

	private static Transform ksi(gc a, int b)
	{
		return null;
	}

	public void cyw(Vector3 a)
	{
	}

	private void blf()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public Vector3 hoo()
	{
		return default;
	}

	private void lgy(gc a)
	{
	}

	private void nmu(gc a)
	{
	}

	private void dha()
	{
	}

	private void fto()
	{
	}

	public void etu()
	{
	}

	private static bool ggn(int i)
	{
		return false;
	}

	private bool fgf()
	{
		return false;
	}

	private void isw(float a)
	{
	}

	private bool kaa(int a)
	{
		return false;
	}

	private void bkz(int a)
	{
	}

	private void iwb()
	{
	}

	private static bool kvk(int i)
	{
		return false;
	}

	private void nxj(int a)
	{
	}
}
