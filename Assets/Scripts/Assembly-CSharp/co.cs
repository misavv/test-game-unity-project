using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

[RequireComponent(typeof(bm))]
public class co : bg<cp>
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const int Idle = default(int);

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const int Walk = default(int);

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const int Stare = default(int);

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const int Chase = default(int);

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const int Eat = default(int);

	[Tooltip("Animator of your model. empty = first Animator in children. Apply Root Motion turned off by script")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("model")]
	public Animator anim;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string idleState;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string walkState;

	[Tooltip("walk when chasing. empty = Walk")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string chaseState;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string eatState;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("seconds eating take (your eat animation length). then roam again")]
	public float eatTime;

	[Tooltip("head bone. stare = it turn to look in player eyes. empty = only body turn")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform head;

	[Tooltip("his eyes height from feet, meter. players see him = line to here or to middle of him")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float eyeHeight;

	[Header("roam (tutor path grid)")]
	[Tooltip("meter per second")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float speed;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("next point random this far, meter")]
	public float roamRange;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("stand still at each point, seconds (random min max)")]
	public Vector2 pause;

	[Tooltip("turn speed when walking, degrees per second. stare = snap, no turn")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float turnSpeed;

	[Header("stare")]
	[Tooltip("he is this close to center of player view = player looking at him, degrees")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float viewAngle;

	[Tooltip("player farther than this = not noticed, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float seeDistance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("player look at him closer than this = chase him, meter")]
	[Header("chase")]
	public float chaseRange;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("meter per second, slow")]
	public float chaseSpeed;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("player farther than this = give up, meter")]
	public float giveUpDistance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("player head this close to him = eaten, meter")]
	public float catchDistance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("eaten player go to random one of these. empty = random place on map far from him")]
	[Header("eaten player")]
	public Transform[] dropSpots;

	[Tooltip("no Drop Spots: place at least this far from him, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float dropFar;

	[Tooltip("where his mimic stand. empty = where he spawned in this map")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform mimicSpot;

	[Header("after eating")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("chance he teleport to other place on map when eating end (0-1)")]
	[Range(0f, 1f)]
	public float moveChance;

	[Tooltip("that place at least this far from every player, meter (if can)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float moveAway;

	[Range(0f, 1f)]
	[Header("lag (rare, like Hitbox)")]
	[Tooltip("chance each second a lag fit start. 0 = never. .02 = about once a minute")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float lagChance;

	[Tooltip("how long one fit, seconds (min max)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 lagLength;

	[Tooltip("in fit: seconds between updates, random (min max). bigger = choppier")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 lagTick;

	[Tooltip("in fit: chance each update to freeze, then jump to where he really is")]
	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float lagFreezeChance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("freeze seconds (min max)")]
	public Vector2 lagFreeze;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("in fit: chance each update to snap back where he was a moment ago")]
	public float lagRubber;

	[Header("sound")]
	[Tooltip("random one each step when walking. empty = silent")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip[] steps;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float stepVolume;

	[Tooltip("seconds between steps")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float stepEvery;

	[Tooltip("hear steps this far, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float stepHear;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("loud steps when chasing. empty = Steps")]
	public AudioClip[] chaseSteps;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float chaseStepVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float chaseStepEvery;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float chaseStepHear;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("loud eating, 3d from him for all. eaten one hear it in his ears")]
	public AudioClip eatSound;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float eatVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float eatHear;

	private static readonly CultureInfo dcd;

	private static readonly RaycastHit[] dce;

	private static Tutor dcf;

	private static bool dcg;

	private Svyaz.RealtimeAvatarManager dch;

	private AudioSource dci;

	private AudioSource dcj;

	private Vector3 dck;

	private Vector3 dcl;

	private Vector3 dcm;

	private Vector3 dcn;

	private float dco;

	private float dcp;

	private float dcq;

	private int dcr;

	private int dcs;

	private int dct;

	private int dcu;

	private string dcv;

	private string dcw;

	private string dcx;

	private string dcy;

	private bool dcz;

	private bool dda;

	private bool ddb;

	private float ddc;

	private float ddd;

	private float dde;

	private float ddf;

	private float ddg;

	private float ddh;

	private int ddi;

	private readonly List<Vector3> ddj;

	private readonly List<(int id, Transform head)> ddk;

	private readonly HashSet<string> ddl;

	private bool ddm;

	private Vector3 ddn;

	private float ddo;

	private float ddp;

	private float ddq;

	private float ddr;

	private int dds;

	private readonly Queue<(float t, Vector3 p, float y)> ddt;

	private bool ety => zh();

	private int etz => zi();

	private Vector3 eua => zj();

	private void zx(float a)
	{
	}

	private bool zu(Transform a, out float b)
	{
		b = default;
		return false;
	}

	private Transform iad(int a)
	{
		return null;
	}

	private static co eyk()
	{
		return null;
	}

	private void ggs(string a, bool b)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private static co bas()
	{
		return null;
	}

	private void baj(string a, bool b)
	{
	}

	private void euh()
	{
	}

	private float eue(Vector3 a)
	{
		return 0f;
	}

	private void bag(float a)
	{
	}

	private void lhl()
	{
	}

	private int zi()
	{
		return 0;
	}

	private bool ily(Transform a, out float b)
	{
		b = default;
		return false;
	}

	private float ng(Vector3 a)
	{
		return 0f;
	}

	private void zr()
	{
	}

	private bool bah()
	{
		return false;
	}

	private bool byu(out Vector3 a)
	{
		a = default;
		return false;
	}

	private bool oog(Vector3 a, Vector3 b)
	{
		return false;
	}

	[SpecialName]
	private bool cau()
	{
		return false;
	}

	private void zl()
	{
	}

	private void dql()
	{
	}

	private void hop(Vector3 d, float dt)
	{
	}

	[SpecialName]
	private int ipc()
	{
		return 0;
	}

	private float zz(Vector3 a)
	{
		return 0f;
	}

	private void pu()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
	}

	public static void bcx()
	{
	}

	private void zo()
	{
	}

	private void odq()
	{
	}

	private Transform bac(int a)
	{
		return null;
	}

	public static void bvo()
	{
	}

	private void bak()
	{
	}

	[SpecialName]
	private int fca()
	{
		return 0;
	}

	private static co imj()
	{
		return null;
	}

	public static void eyb()
	{
	}

	private bool bap()
	{
		return false;
	}

	private static bool baq(string a, out Vector3 b, out float c)
	{
		b = default;
		c = default;
		return false;
	}

	private float zt(Vector3 a)
	{
		return 0f;
	}

	private float gmz(Vector3 a)
	{
		return 0f;
	}

	public static void igq()
	{
	}

	private void bae()
	{
	}

	private Transform cjd(int a)
	{
		return null;
	}

	private void fis()
	{
	}

	private float iiu(Vector3 a)
	{
		return 0f;
	}

	private void fmd(float a)
	{
	}

	[SpecialName]
	private bool ivf()
	{
		return false;
	}

	private void bal(string a)
	{
	}

	private void bab()
	{
	}

	private Vector3 bao(gc a)
	{
		return default;
	}

	public static void hpj()
	{
	}

	private void ljn()
	{
	}

	public static void bau()
	{
	}

	private void bam()
	{
	}

	private bool zh()
	{
		return false;
	}

	private void ev()
	{
	}

	private new void hic()
	{
	}

	private bool zp(out Vector3 a)
	{
		a = default;
		return false;
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void Face(Vector3 d, float dt)
	{
	}

	private void zw(float a)
	{
	}

	private float orw(long a, int b)
	{
		return 0f;
	}

	private void tv()
	{
	}

	public static void lzl()
	{
	}

	private Transform cge(int a)
	{
		return null;
	}

	private void jfg(bool a)
	{
	}

	private void cbt(string a, bool b)
	{
	}

	[SpecialName]
	private int jql()
	{
		return 0;
	}

	private void fie()
	{
	}

	private static co kwe()
	{
		return null;
	}

	private void npo()
	{
	}

	private Transform zs(int a)
	{
		return null;
	}

	private void hlw()
	{
	}

	private void hlt()
	{
	}

	private void zq()
	{
	}

	private void ixz(float a)
	{
	}

	private void gmo()
	{
	}

	private bool ghs(float a, float b)
	{
		return false;
	}

	private void nmo(float a)
	{
	}

	private void ixa()
	{
	}

	private void mip(float a)
	{
	}

	private Transform isj(int a)
	{
		return null;
	}

	private void eby(float a)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	private void jgm()
	{
	}

	private bool ggv(float a, float b)
	{
		return false;
	}

	private void zm(bool a)
	{
	}

	private void lux(float a)
	{
	}

	private float nqf(Vector3 a)
	{
		return 0f;
	}

	private float lot(Vector3 a)
	{
		return 0f;
	}

	private AudioSource zk(float a)
	{
		return null;
	}

	private void baf(float a)
	{
	}

	[SpecialName]
	private int dgf()
	{
		return 0;
	}

	private void fy()
	{
	}

	private void icb(string a)
	{
	}

	private bool btn(float a, float b)
	{
		return false;
	}

	public static void bat()
	{
	}

	private void ug(float a)
	{
	}

	private float fjz(Vector3 a)
	{
		return 0f;
	}

	private Vector3 zj()
	{
		return default;
	}

	private void jgs(string a)
	{
	}

	private bool kvt(float a, float b)
	{
		return false;
	}

	private bool nxn(Vector3 a, Vector3 b)
	{
		return false;
	}

	public static void bav()
	{
	}

	private static int iyy()
	{
		return 0;
	}

	private static int bar()
	{
		return 0;
	}

	private void jae(float a)
	{
	}

	private void oke(string a, bool b)
	{
	}

	private bool zy(float a, float b)
	{
		return false;
	}

	private void kw()
	{
	}

	private void bvw()
	{
	}

	private void hos()
	{
	}

	private float bai(long a, int b)
	{
		return 0f;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
	}

	private void nvh(string a)
	{
	}

	private void tp(float a)
	{
	}

	private float kqd(long a, int b)
	{
		return 0f;
	}

	private void dpz()
	{
	}

	private AudioSource boh(float a)
	{
		return null;
	}

	private static int gkv()
	{
		return 0;
	}

	private float fi(long a, int b)
	{
		return 0f;
	}

	public static void mrs()
	{
	}

	private float iqj(Vector3 a)
	{
		return 0f;
	}

	[SpecialName]
	private Vector3 ire()
	{
		return default;
	}

	[SpecialName]
	private Vector3 jab()
	{
		return default;
	}

	public static void eev()
	{
	}

	private void baa(int a)
	{
	}

	private bool zv(Vector3 a, Vector3 b)
	{
		return false;
	}

	private void zn(bool a)
	{
	}

	private AudioSource g(float a)
	{
		return null;
	}

	private void ohv()
	{
	}

	private void etv(bool a)
	{
	}

	private bool duj(out Vector3 a)
	{
		a = default;
		return false;
	}
}
