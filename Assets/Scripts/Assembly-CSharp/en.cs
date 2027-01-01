using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

[RequireComponent(typeof(RealtimeAvatar))]
public class en : bg<eo>
{
	[Tooltip("seconds between glitches, random (min, max). for whole lobby - more players = each one less often")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("when")]
	public Vector2 every;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("only 1 player in lobby = glitches this many times more often")]
	public float aloneRate;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("how often this one compare to others. 0 = never")]
	[Header("ghost sprite")]
	public float spriteWeight;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("random one of this. billboard, always look at you")]
	public Texture2D[] sprites;

	[Tooltip("spawn where player camera was this many seconds ago")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spriteAgo;

	[Tooltip("height, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spriteSize;

	[Tooltip("how long it stay, seconds")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spriteLife;

	[Tooltip("other textures for glitchy sprite")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Texture2D[] altSprites;

	[Tooltip("chance (0-1) sprite spawn with random texture from Alt Sprites")]
	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float altStartChance;

	[Tooltip("chance (0-1) every second it turn into random Alt Sprites texture. only once")]
	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float altSwapChance;

	[Header("t pose")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("how often this one compare to others. 0 = never")]
	public float tposeWeight;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("body mesh name in model")]
	public string bodyMesh;

	[Tooltip("face mesh name in model")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string faceMesh;

	[Tooltip("chance spawn without body. without body and without face never same time")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 0.5f)]
	public float noBodyChance;

	[Tooltip("chance spawn without face")]
	[Range(0f, 0.5f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float noFaceChance;

	[Tooltip("how long it stay, seconds")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float tposeLife;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("up from player, meter. 0 = right inside him")]
	public float tposeLift;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("degree per second. 360 = 1 turn per second. insane = 2000+")]
	[Header("taken by tiho (spin)")]
	public float spinSpeed;

	[Tooltip("shaking while spin, meter. 0 = no shake")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spinShake;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("loop sound from it, 3d. empty = generated glitch noise")]
	public AudioClip spinSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spinVolume;

	[Tooltip("hear it this far, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spinHear;

	[Tooltip("max seconds it stay. he come back from lair = gone right away. he quit game in lair = gone after this")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spinLife;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static readonly List<en> all;

	private static readonly Dictionary<int, GameObject> dvg;

	private static int dvh;

	private static AudioClip dvi;

	private static readonly Dictionary<Texture2D, Sprite> dvj;

	private static readonly CultureInfo dvk;

	private static readonly int dvl;

	private static readonly int dvm;

	private RealtimeAvatar dvn;

	private Transform dvo;

	private readonly List<Vector4> dvp;

	private float dvq;

	private float dvr;

	private string dvs;

	private string dvt;

	private string dvu;

	private int dvv;

	private int dvw;

	private float dvx;

	private bool dvy;

	public Transform ews => bra();

	public Transform ewt => brb();

	public static en ewu => brc();

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	private static void ewo(int a)
	{
	}

	public static int bqm()
	{
		return 0;
	}

	private void mjj()
	{
	}

	public Transform bra()
	{
		return null;
	}

	public static en brc()
	{
		return null;
	}

	private void bqj()
	{
	}

	public void bqk(int a)
	{
	}

	public Transform brb()
	{
		return null;
	}

	private void icj(int a, Vector3 b, int c, int d = -1, int e = -1, int f = -1)
	{
	}

	public static void ole(GameObject a)
	{
	}

	public static void lyo()
	{
	}

	public static GameObject ock(Transform a, Texture b = null)
	{
		return null;
	}

	private Transform bre()
	{
		return null;
	}

	public void mr(Vector3 a)
	{
	}

	public void bqo()
	{
	}

	private static AudioClip ofi()
	{
		return null;
	}

	public GameObject moc(Vector3 a, int b, float c)
	{
		return null;
	}

	public GameObject bqw(Vector3 a, int b, Texture c = null, float d = -1f)
	{
		return null;
	}

	public static GameObject bqx(Transform a, Texture b = null)
	{
		return null;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	public Vector3 bqz()
	{
		return default;
	}

	private Texture2D djf(int a)
	{
		return null;
	}

	public GameObject gz(Vector3 a, int b, float c)
	{
		return null;
	}

	[SpecialName]
	public static en flt()
	{
		return null;
	}

	private void jah()
	{
	}

	private Transform lvz()
	{
		return null;
	}

	private static AudioClip cpf()
	{
		return null;
	}

	public static GameObject jht(Transform a, Texture b = null)
	{
		return null;
	}

	public static void brh(int a)
	{
	}

	[SpecialName]
	public Transform ivu()
	{
		return null;
	}

	[SpecialName]
	public Transform ihl()
	{
		return null;
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void Ghost(Vector3 pos, int v, int start, int at, int to)
	{
	}

	private void bqq(string a)
	{
	}

	private void dmu()
	{
	}

	public static int hav()
	{
		return 0;
	}

	private float ncx()
	{
		return 0f;
	}

	protected virtual void nne(eo a, eo b)
	{
	}

	public static GameObject djl(Transform a, Texture b = null)
	{
		return null;
	}

	private void kjv()
	{
	}

	private void ojt()
	{
	}

	private void joi(int a, Vector3 b, int c, int d = -1, int e = -1, int f = -1)
	{
	}

	[SpecialName]
	public Transform iwd()
	{
		return null;
	}

	private void jqh(Vector3 pos, int v, int start, int at, int to)
	{
	}

	public void fqy(int a)
	{
	}

	private void fof(Vector3 pos, int v, int start, int at, int to)
	{
	}

	protected override void os(eo a, eo b)
	{
	}

	public void brd(Vector3 a)
	{
	}

	public void gni(Vector3 a)
	{
	}

	private void cea()
	{
	}

	public static int c()
	{
		return 0;
	}

	public static int czs()
	{
		return 0;
	}

	[SpecialName]
	public static en hm()
	{
		return null;
	}

	public static bool ffk(Vector3 a, float b, int c)
	{
		return false;
	}

	private static Sprite bqv(Texture2D a)
	{
		return null;
	}

	private Texture2D ngu(int a)
	{
		return null;
	}

	[SpecialName]
	public static en fwg()
	{
		return null;
	}

	private void fko(string a)
	{
	}

	private void jex(string a)
	{
	}

	public static void bri()
	{
	}

	public void mjk(int a)
	{
	}

	private void dgv(int a, Vector3 b, int c, int d = -1, int e = -1, int f = -1)
	{
	}

	public void ncp(int a)
	{
	}

	private static void mqt(int a)
	{
	}

	private static AudioClip gqh()
	{
		return null;
	}

	public GameObject nll(Vector3 a, int b, Texture c = null, float d = -1f)
	{
		return null;
	}

	public GameObject gjm(Vector3 a, int b, float c)
	{
		return null;
	}

	private Texture2D bqu(int a)
	{
		return null;
	}

	private static int mtz(Transform a)
	{
		return 0;
	}

	public void bqp(int a)
	{
	}

	private void gmb(Vector3 pos, int v, int start, int at, int to)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
	}

	[SpecialName]
	public Transform kmd()
	{
		return null;
	}

	public static string bqy(Component a)
	{
		return null;
	}

	private void jgb(Vector3 pos, int v, int start, int at, int to)
	{
	}

	private Texture2D kcj(int a)
	{
		return null;
	}

	private static int fhf(Transform a)
	{
		return 0;
	}

	public static int ghh()
	{
		return 0;
	}

	private static void gbl(int a)
	{
	}

	public GameObject bqr(Vector3 a, int b, float c)
	{
		return null;
	}

	[SpecialName]
	public Transform kvd()
	{
		return null;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnEnable()
	{
	}

	private void bor()
	{
	}

	private void bql(int a, Vector3 b, int c, int d = -1, int e = -1, int f = -1)
	{
	}

	public GameObject ku(Vector3 a, int b, Texture c = null, float d = -1f)
	{
		return null;
	}

	private static int brg(Transform a)
	{
		return 0;
	}

	[SpecialName]
	public Transform ipu()
	{
		return null;
	}

	private static Sprite nr(Texture2D a)
	{
		return null;
	}

	public void lis()
	{
	}

	private static void hzq(int a)
	{
	}

	public GameObject obu(Vector3 a, int b, float c)
	{
		return null;
	}

	private void mqp()
	{
	}

	[SpecialName]
	public static en ltg()
	{
		return null;
	}

	private void fzx()
	{
	}

	private float bqi()
	{
		return 0f;
	}

	[SpecialName]
	public Transform lls()
	{
		return null;
	}

	private static void bqs(int a)
	{
	}

	private static AudioClip bqt()
	{
		return null;
	}

	public void ime(Vector3 a)
	{
	}

	public static void gku(GameObject a)
	{
	}

	public static bool bqn(Vector3 a, float b, int c)
	{
		return false;
	}

	public static bool mjv(Vector3 a, float b, int c)
	{
		return false;
	}

	private static int ckb(Transform a)
	{
		return 0;
	}

	public static void brf(GameObject a)
	{
	}
}
