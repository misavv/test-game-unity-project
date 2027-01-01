using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

[RequireComponent(typeof(en))]
public class fu : MonoBehaviour
{
	private enum ft
	{
		None,
		Cued,
		Faces,
		Stare,
		Charge
	}

	[Header("who and when")]
	[Min(2f)]
	[Tooltip("need this many real players in lobby")]
	public int minPlayers;

	[Tooltip("seconds between attacks in lobby, random (min, max)")]
	public Vector2 every;

	[Tooltip("chosen player must be this close to some player (meter) and see him, then it start")]
	public float closeDistance;

	[Tooltip("chosen but never close to somebody this long = cancel, seconds. 0 = wait forever")]
	public float cueTimeout;

	[Tooltip("face everybody get. empty = Replaced Face from Tag Game")]
	[Header("stage 1 - faces")]
	public Texture face;

	[Tooltip("body texture everybody get, color go white. empty = only white")]
	public Texture body;

	[Tooltip("loop sound, 2d, only him hear")]
	public AudioClip faceLoop;

	[Range(0f, 1f)]
	public float faceVolume;

	[Tooltip("every this many seconds roll: again or go stage 2")]
	public float rollTime;

	[Tooltip("chance (0-1) roll say again")]
	[Range(0f, 1f)]
	public float againChance;

	[Tooltip("seconds they stare, random (min, max)")]
	[Header("stage 2 - mimics stare")]
	public Vector2 stareTime;

	[Tooltip("loop sound, 2d, only him hear")]
	public AudioClip stareLoop;

	[Range(0f, 1f)]
	public float stareVolume;

	[Tooltip("how fast they turn to you. 0 = instant")]
	public float turnSpeed;

	[Tooltip("game color while they stare. 0 = black and white")]
	[Range(0f, 1f)]
	public float stareSaturation;

	[Tooltip("you never get closer to them than this (meter). you come - they back out. 0 = off")]
	[Min(0f)]
	public float keepAway;

	[Tooltip("how fast they back out (m/s). you run faster - they still never let you closer than Keep Away")]
	[Min(0f)]
	public float backSpeed;

	[Tooltip("meter per second")]
	[Header("stage 3 - mimics charge")]
	public float chargeSpeed;

	[Tooltip("mimic this close to your head = touched, all back to normal")]
	public float touchDistance;

	[Tooltip("nobody touch you this long = end anyway, seconds")]
	public float maxChargeTime;

	[Tooltip("loop sound, 2d, only him hear")]
	public AudioClip chargeLoop;

	[Range(0f, 1f)]
	public float chargeVolume;

	[Tooltip("screen tint while they run at you")]
	[ColorUsage(false)]
	public Color chargeTint;

	[Range(0f, 2f)]
	[Tooltip("more = more vibrant")]
	public float chargeSaturation;

	[Tooltip("screen brighter by this many %")]
	public float chargeBrighter;

	private static fu ejj__BackingField;

	private en ejk;

	private RealtimeAvatarManager ejl;

	private AudioSource ejm;

	private ft ejn;

	private float ejo;

	private float ejp;

	private float ejq;

	private float ejr;

	private ColorGrade.j ejs;

	private ColorGrade.j ejt;

	private readonly List<GameObject> eju;

	private readonly List<int> ejv;

	private readonly HashSet<GameObject> ejw;

	private readonly List<Renderer> ejx;

	private readonly List<Transform> ejy;

	public static fu ejj
	{
		get
		{
			return cdr();
		}
		private set
		{
			cds(value);
		}
	}

	public bool ezc => cdt();

	private void ctq()
	{
	}

	private static Renderer cej(GameObject a)
	{
		return null;
	}

	private List<GameObject> dio()
	{
		return null;
	}

	private void nll()
	{
	}

	private void OnDestroy()
	{
	}

	private void dhk()
	{
	}

	private List<GameObject> kje()
	{
		return null;
	}

	private void jqn()
	{
	}

	private void mdp()
	{
	}

	private void Update()
	{
	}

	private void cdz()
	{
	}

	private void cea(GameObject a, bool b)
	{
	}

	private void ceb()
	{
	}

	private void ltt()
	{
	}

	public static void cek()
	{
	}

	private void Back()
	{
	}

	private bool Charge()
	{
		return false;
	}

	private static Transform obs(GameObject a)
	{
		return null;
	}

	private void enb()
	{
	}

	private Vector3 ceg()
	{
		return default;
	}

	public void fhe()
	{
	}

	private void cdw()
	{
	}

	private void cxu()
	{
	}

	public static void hug()
	{
	}

	private bool gge()
	{
		return false;
	}

	private void cwl()
	{
	}

	private void gjg()
	{
	}

	private void Awake()
	{
	}

	private void dmn()
	{
	}

	private void law()
	{
	}

	private bool cdy()
	{
		return false;
	}

	private void cef(AudioClip a, float b)
	{
	}

	public void cdu()
	{
	}

	private void iyl()
	{
	}

	private void cdv()
	{
	}

	public static fu cdr()
	{
		return null;
	}

	[SpecialName]
	[CompilerGenerated]
	public static fu brl()
	{
		return null;
	}

	private void mnt()
	{
	}

	private void ibm()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public static fu mzk()
	{
		return null;
	}

	private static Transform cei(GameObject a)
	{
		return null;
	}

	public static void mlp()
	{
	}

	private static Renderer fs(GameObject a)
	{
		return null;
	}

	private List<GameObject> ceh()
	{
		return null;
	}

	public bool cdt()
	{
		return false;
	}

	private void cdx()
	{
	}

	private void cec()
	{
	}

	private void ced()
	{
	}

	private void ezi()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void mbj(fu a)
	{
	}

	private void bbx()
	{
	}

	private void npw()
	{
	}

	private void vr(AudioClip a, float b)
	{
	}

	private void oog()
	{
	}

	private static Renderer dpp(GameObject a)
	{
		return null;
	}

	private bool igp()
	{
		return false;
	}

	private void ogr(GameObject a, bool b)
	{
	}

	private void fkh(AudioClip a, float b)
	{
	}

	private bool kqk()
	{
		return false;
	}

	private void dhy()
	{
	}

	public void fie()
	{
	}

	public static void lzf()
	{
	}

	private void efe()
	{
	}

	private void cee()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public static fu gya()
	{
		return null;
	}

	[SpecialName]
	public bool nzm()
	{
		return false;
	}

	private bool lyr()
	{
		return false;
	}

	private List<GameObject> ig()
	{
		return null;
	}

	private void jbc(AudioClip a, float b)
	{
	}

	private List<GameObject> mai()
	{
		return null;
	}

	private static Renderer epz(GameObject a)
	{
		return null;
	}

	private static void cds(fu a)
	{
	}

	private void hjc()
	{
	}

	private void lvn()
	{
	}

	private void bps()
	{
	}
}
