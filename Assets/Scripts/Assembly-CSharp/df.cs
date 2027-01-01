using System.Globalization;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using TMPro;
using UnityEngine;
using UnityEngine.XR;

public class df : MonoBehaviour
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("on right hand. off = left. only when both controllers on (or none, pc). one controller on = always that hand")]
	[Header("on hand")]
	public bool rightHand;

	[Tooltip("from hand, meter, world")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 offset;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("coordinates always turn to your eyes. off = locked rotation of THIS object (look where blue arrow point). cube always locked")]
	public bool faceCamera;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("your model for the coordinates, with TextMeshPro inside. empty = just text. blue arrow of model = away from your eyes")]
	public GameObject display;

	[Tooltip("made text only: letter size")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float textSize;

	[Min(0f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("made text only: resolution, pixels wide. small = chunky pixels. 0 = sharp normal text")]
	public int pixels;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Color textColor;

	[Tooltip("counted from where you spawned (0 0 0). {0} {1} = your x z, {2} {3} = go to x z, {4} = reached, {5} = need, {6} {7} = your height, go to height. everything else = text as is. change in play = see it right away, but play mode changes dont save")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string format;

	[Tooltip("how many points to reach")]
	[Header("points")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(1f)]
	public int targets;

	[Tooltip("new point this far from you, meter (min, max)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 distance;

	[Tooltip("this close (meter, flat) = reached")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float reach;

	[Tooltip("new point not higher or lower than you more than this, meter (no roofs, no holes)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxHeight;

	[Tooltip("2d, point reached. empty = generated beep")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip beep;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float beepVolume;

	[Header("cube")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("your cube, OFF in scene. empty = made cube")]
	public GameObject cube;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("made cube only: size, meter")]
	public float cubeSize;

	[Tooltip("made cube only: material. unlit = glow. empty = default")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Material cubeMaterial;

	[Tooltip("gif: images in order, loop")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Texture2D[] frames;

	[Tooltip("seconds per image")]
	[Min(0.02f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float frameTime;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("loop from cube. empty = generated hum")]
	public AudioClip hum;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float startVolume;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxVolume;

	[Tooltip("look at cube this many seconds (random min, max) - then louder and louder, no stop")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 lookDelay;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("cube this close to middle of view (degree) = you look at it")]
	public float lookAngle;

	[Tooltip("seconds from start volume to max volume")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0.1f)]
	public float rampTime;

	[Header("end")]
	[Tooltip("max volume = you go here. must be in File > Build Settings")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string scene;

	private static df dkh__BackingField;

	private static AudioClip dki;

	private static AudioClip dkj;

	private static readonly CultureInfo dkk;

	private static readonly int dkl;

	private static readonly int dkm;

	private GameObject dkn;

	private TMP_Text dko;

	private Quaternion dkp;

	private Vector3 dkq;

	private Vector3 dkr;

	private int dks;

	private int dkt;

	private int dku;

	private string dkv;

	private float dkw;

	private float m_dkx;

	private float dky;

	private bool dkz;

	private bool dla;

	private bool dlb;

	private bool dlc;

	private bool dld;

	private float dle;

	private AudioSource dlf;

	private AudioSource dlg;

	private Renderer dlh;

	private MaterialPropertyBlock dli;

	private Camera dlj;

	private RenderTexture dlk;

	private Renderer dll;

	private static readonly Vector2 dlm;

	private static readonly Vector3 dln;

	private static TMP_FontAsset dlo;

	public static df dkh
	{
		get
		{
			return bhg();
		}
		private set
		{
			bhh(value);
		}
	}

	private void khg()
	{
	}

	public static void bhw()
	{
	}

	public static void olc()
	{
	}

	private void mlb()
	{
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private bool Right()
	{
		return false;
	}

	private void kmx()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
	}

	private void bhm()
	{
	}

	public static void nos()
	{
	}

	private void muu(Vector3 a)
	{
	}

	private static bool bhi(XRNode a)
	{
		return false;
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void Cube(Transform eye)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	private void bhn()
	{
	}

	private void oho()
	{
	}

	private TMP_FontAsset bhq(TMP_FontAsset a)
	{
		return null;
	}

	private GameObject bhr()
	{
		return null;
	}

	private void bhs(AudioClip a, float b)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void bfg(df a)
	{
	}

	private static bool isy(XRNode a)
	{
		return false;
	}

	private static AudioClip nck()
	{
		return null;
	}

	private void bhj(Vector3 a)
	{
	}

	private void gjs()
	{
	}

	private void nih()
	{
	}

	private GameObject cyi()
	{
		return null;
	}

	private void hqd()
	{
	}

	private void gln()
	{
	}

	private static AudioClip fvf()
	{
		return null;
	}

	public static void bhv()
	{
	}

	private void jol(AudioClip a, float b)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public static df jib()
	{
		return null;
	}

	public static void kjg()
	{
	}

	private void jlg()
	{
	}

	private void cj()
	{
	}

	private void oab()
	{
	}

	private static void bhh(df a)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void fhl(df a)
	{
	}

	private void hej()
	{
	}

	private GameObject sg()
	{
		return null;
	}

	private void bjm()
	{
	}

	private void civ(Vector3 a)
	{
	}

	private void lbo(Vector3 a)
	{
	}

	private void bho()
	{
	}

	private TMP_FontAsset gmu(TMP_FontAsset a)
	{
		return null;
	}

	private void wf()
	{
	}

	private void fym(Vector3 a)
	{
	}

	private static bool bhe(XRNode a)
	{
		return false;
	}

	private void dkx()
	{
	}

	public static void fqc()
	{
	}

	private void bhl(Vector3 a)
	{
	}

	private void gwn(AudioClip a, float b)
	{
	}

	private bool cku()
	{
		return false;
	}

	private void ifa()
	{
	}

	private static AudioClip bhu()
	{
		return null;
	}

	private void hxm()
	{
	}

	private void opz()
	{
	}

	private static AudioClip bht()
	{
		return null;
	}

	public static void mmo()
	{
	}

	private void mcw()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void jnc(df a)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public static df grr()
	{
		return null;
	}

	private GameObject bhp()
	{
		return null;
	}

	private void jil()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
	}

	private void emq()
	{
	}

	private bool cii()
	{
		return false;
	}

	private GameObject nma()
	{
		return null;
	}

	private void cft(Vector3 a)
	{
	}

	public static df bhg()
	{
		return null;
	}

	private void orq(Vector3 a)
	{
	}

	private TMP_FontAsset inx(TMP_FontAsset a)
	{
		return null;
	}

	private GameObject tf()
	{
		return null;
	}

	private void bhk()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmos()
	{
	}

	private void gnw()
	{
	}
}
