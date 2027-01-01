using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

[RequireComponent(typeof(bm))]
public class ck : bg<cl>
{
	[Header("look")]
	[Tooltip("box size, meter. never rotates")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 size;

	[Tooltip("lines color. default = unity gizmo green")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Color color;

	[Tooltip("seen through walls (box and text)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool throughWalls;

	[Tooltip("{0} = meters from you. rich text ok. empty = no text")]
	[Header("text above")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string text;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Color textColor;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("how big on your screen: tall like this many meters seen from 1m away. same at any distance")]
	public float textSize;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("spawn")]
	[Tooltip("seconds until he come, random (min max). counts from when lobby start, and again after he leave. 0 0 = right away")]
	public Vector2 every;

	[Tooltip("seconds he roam, then vanish, random (min max). 0 0 = never leave")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 stay;

	[Tooltip("on = random spot on the map where the box fits (new spot every time). off = where this object stands")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool randomSpawn;

	[Tooltip("random spawn: try to be at least this far from every player, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float awayFromPlayers;

	[Header("sound")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("3d, loops from him the whole time he is there. empty = silent")]
	public AudioClip sound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float soundVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("full volume closer than min, silent farther than max (meter)")]
	public Vector2 soundDistance;

	[Tooltip("meter per second, the real walk under the lag")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("roam (tutor path grid)")]
	public float speed;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("next point random this far, meter")]
	public float roamRange;

	[Tooltip("stand still at each point, seconds (random min max)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 pause;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("seconds between position updates, random (min max). bigger = choppier")]
	[Header("lag")]
	public Vector2 tick;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("chance every update: freeze, then jump to where it really is")]
	public float freezeChance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("freeze seconds, random (min max)")]
	public Vector2 freeze;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	[Tooltip("chance every update: snap back to where it was a moment ago (rubber band)")]
	public float rubberChance;

	[Tooltip("tiny random offset every update, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float wobble;

	private static readonly CultureInfo czz;

	private static Mesh daa;

	private static Tutor dab;

	private static bool dac;

	private Transform dad;

	private Renderer dae;

	private Renderer daf;

	private Material dag;

	private Material dah;

	private TextMesh dai;

	private AudioSource daj;

	private Svyaz.RealtimeAvatarManager dak;

	private Vector3 dal;

	private Vector3 dam;

	private Vector3 dan;

	private bool dao;

	private bool dap;

	private bool daq;

	private string dar;

	private string das;

	private string dat;

	private int dau;

	private int dav;

	private float daw;

	private float dax;

	private float day;

	private float daz;

	private readonly List<Vector3> dba;

	private readonly Queue<(float t, Vector3 p)> dbb;

	private float etv => ye();

	private void yl()
	{
	}

	private void fii()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
	}

	private new static bool erj(string a, out Vector3 b)
	{
		b = default;
		return false;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmos()
	{
	}

	private bool fqd()
	{
		return false;
	}

	private bool dff()
	{
		return false;
	}

	private void yi()
	{
	}

	public static void cmq()
	{
	}

	public static void yp()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	private void bbw()
	{
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void Walk(float dt)
	{
	}

	private void nys()
	{
	}

	[SpecialName]
	private float oln()
	{
		return 0f;
	}

	public static void mxt()
	{
	}

	private void llk()
	{
	}

	private void ohs()
	{
	}

	private Vector3 lch(float ago)
	{
		return default;
	}

	private float oeu()
	{
		return 0f;
	}

	public static void jeq()
	{
	}

	private void bqh()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private void vm(Vector3 a)
	{
	}

	private void nzq()
	{
	}

	private static bool yn(string a, out Vector3 b)
	{
		b = default;
		return false;
	}

	private void cob()
	{
	}

	private void cmi()
	{
	}

	private static bool cfo(string a, out Vector3 b)
	{
		b = default;
		return false;
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private Vector3 Back(float ago)
	{
		return default;
	}

	private static bool nkf(string a, out Vector3 b)
	{
		b = default;
		return false;
	}

	private float ye()
	{
		return 0f;
	}

	private void dwv()
	{
	}

	private void cxn()
	{
	}

	private static int yo()
	{
		return 0;
	}

	private void yg()
	{
	}

	public static void mft()
	{
	}

	private Vector3 gta(float ago)
	{
		return default;
	}

	private void yk()
	{
	}

	private void lnm(Vector3 a)
	{
	}

	private Vector3 lti(float ago)
	{
		return default;
	}

	private void hvm()
	{
	}

	private void elu()
	{
	}

	private void npm()
	{
	}

	private bool ndl()
	{
		return false;
	}

	private float yh()
	{
		return 0f;
	}

	private static Mesh niy()
	{
		return null;
	}

	private static bool irp(string a, out Vector3 b)
	{
		b = default;
		return false;
	}

	private void lla()
	{
	}

	private void bfx()
	{
	}

	private void lbr()
	{
	}

	private void yj(Vector3 a)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
	}

	private void khn()
	{
	}

	private bool ym()
	{
		return false;
	}

	private static Mesh yf()
	{
		return null;
	}

	private float lpp()
	{
		return 0f;
	}

	private void ddk(Vector3 a)
	{
	}

	private static Mesh edb()
	{
		return null;
	}

	private void idk()
	{
	}

	private void khx()
	{
	}

	private float nsd()
	{
		return 0f;
	}
}
