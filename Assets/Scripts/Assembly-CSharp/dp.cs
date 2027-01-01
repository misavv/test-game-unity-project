using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using OPS.Obfuscator.Attribute;
using UnityEngine;

[RequireComponent(typeof(bm))]
public class dp : bg<dq>
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class @do
	{
		public int dnl;

		internal string eyt(Match a)
		{
			return null;
		}

		internal string jg(Match a)
		{
			return null;
		}

		internal string bjt(Match a)
		{
			return null;
		}

		internal string bky(Match a)
		{
			return null;
		}

		internal string cih(Match a)
		{
			return null;
		}
	}

	[Header("code")]
	[Tooltip("code made only from these characters, random. like 0123456789 or АБВГДЕ. keypad need a button for each")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string characters;

	[Tooltip("places with one character of code each. code as long as how many places. blue arrow = where you look to read. your legacy text inside (3D Text or UI Text) = used, none = made text")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform[] spots;

	[Tooltip("text for 1st, 2nd, 3rd... character of code, shown with it. missing = just number")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string[] order;

	[Tooltip("{0} = character, {1} = its order text. rich text ok (legacy: <size=200%> = 2x, <b>, <color=red>)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string format;

	[Tooltip("on = random which place get 1st, 2nd... every room. off = list order (1st place = 1st character)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool shuffleSpots;

	[Tooltip("made text only: letter size")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float textSize;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("made text only")]
	public Color textColor;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("made text only. empty = unity default (has russian letters)")]
	public Font textFont;

	[Tooltip("object with legacy text on keypad (3D Text or UI Text), show what you typed. empty = nothing")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("keypad (buttons = SunKey anywhere on map)")]
	public GameObject screen;

	[Tooltip("{0} = typed, {1} = still missing (Blank for each)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string screenFormat;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string blank;

	[Tooltip("hand this close to button collider (meter) = press. inside = always")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float reach;

	[Tooltip("3d, from button, every press")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip press;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float pressVolume;

	[Tooltip("3d, from button, del")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip erase;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float eraseVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("3d, from button, whole code typed but wrong. start over")]
	public AudioClip wrong;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float wrongVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("2d, everybody on map hear it, code correct")]
	public AudioClip correct;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float correctVolume;

	[Header("god of sun")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("your god of sun, OFF in scene. code correct = ON for everybody")]
	public GameObject sun;

	[Tooltip("seconds after correct code before white start (you see him first)")]
	[Min(0f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float delay;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0.1f)]
	[Tooltip("seconds from normal to PITCH WHITE")]
	public float whiteTime;

	[Tooltip("brightness at the end, exposure stops (+1 = 2x brighter)")]
	[Range(0f, 10f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float exposure;

	[Tooltip("contrast at the end. 2 = max")]
	[Range(0f, 2f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float contrast;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("2d, loud. fade in with the white (silent to Noise Volume). keep going in new map and fade out there")]
	public AudioClip noise;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float noiseVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0f)]
	[Tooltip("in new map: seconds the white and noise fade away")]
	public float fadeAfter;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("full white = everybody go here, all in one room. must be in File > Build Settings")]
	public string scene;

	private static dp dnm__BackingField;

	private string dnn__BackingField;

	private readonly List<dr> dno;

	private readonly List<Transform> dnp;

	private readonly List<Component> dnq;

	private readonly Dictionary<Font, Material> dnr;

	private Component dnt;

	private AudioSource dnu;

	private string dnv;

	private string dnw;

	private int dnx;

	private float dny;

	private bool dnz;

	private bool doa;

	public static dp dnm
	{
		get
		{
			return bju();
		}
		private set
		{
			bjv(value);
		}
	}

	public string dnn
	{
		get
		{
			return bjw();
		}
		private set
		{
			bjx(value);
		}
	}

	public static dp bju()
	{
		return null;
	}

	private void hpi(dr a)
	{
	}

	private void ciw()
	{
	}

	private void bjx(string a)
	{
	}

	private void cec()
	{
	}

	private dr jhr(Transform a)
	{
		return null;
	}

	private void jph()
	{
	}

	public static void bko()
	{
	}

	private void ddd(Component a, string b)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
	}

	private void bka()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public string exl()
	{
		return null;
	}

	public string bjw()
	{
		return null;
	}

	private void bkd(dr a)
	{
	}

	private void bke()
	{
	}

	private Component ghz(Transform a)
	{
		return null;
	}

	private static void mjs(AudioClip a, float b, Vector3 c)
	{
	}

	private void cvb()
	{
	}

	private void @is()
	{
	}

	private void jbb()
	{
	}

	private void gii()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public static dp omq()
	{
		return null;
	}

	private dr bkb(Transform a)
	{
		return null;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
	}

	private void gae()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public string bmp()
	{
		return null;
	}

	[SpecialName]
	[CompilerGenerated]
	private void kgl(string a)
	{
	}

	private void mtf()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void fui(dp a)
	{
	}

	private static Component jbx(Transform a)
	{
		return null;
	}

	private static void bzo(AudioClip a, float b, Vector3 c)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void lhv(dp a)
	{
	}

	private void cue()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public string knm()
	{
		return null;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public string btq()
	{
		return null;
	}

	private void bkh(Component a, string b)
	{
	}

	public static void oba()
	{
	}

	public static void bzy()
	{
	}

	private void mfh()
	{
	}

	private void bjy()
	{
	}

	private void lcc()
	{
	}

	private void mjv()
	{
	}

	private void eci()
	{
	}

	private static float ndn(Collider a, Transform b)
	{
		return 0f;
	}

	[SpecialName]
	[CompilerGenerated]
	private void kaa(string a)
	{
	}

	private static float bkc(Collider a, Transform b)
	{
		return 0f;
	}

	private void mod()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	private void bkf()
	{
	}

	private static Component cda(Transform a)
	{
		return null;
	}

	private void ijp()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	private dr bgc(Transform a)
	{
		return null;
	}

	public static void bkn()
	{
	}

	private Component jtp(Transform a)
	{
		return null;
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void Open()
	{
	}

	private static string bki(string a, int b)
	{
		return null;
	}

	private void eha()
	{
	}

	private Component bkk(Transform a)
	{
		return null;
	}

	private static Component bkg(Transform a)
	{
		return null;
	}

	private void ora()
	{
	}

	private Component exx(Transform a)
	{
		return null;
	}

	private void jzl(dr a)
	{
	}

	private void lky()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private void ifc(string a)
	{
	}

	private static string ikd(string a, int b)
	{
		return null;
	}

	private static Component ejl(Transform a)
	{
		return null;
	}

	private void bkl(AudioClip a, float b)
	{
	}

	private static void bjv(dp a)
	{
	}

	private void hqz(AudioClip a, float b)
	{
	}

	private static Component kcf(Transform a)
	{
		return null;
	}

	private static string med(string a, int b)
	{
		return null;
	}

	private void emg()
	{
	}

	private void bjz(int a)
	{
	}

	private void ffk(Component a, string b)
	{
	}

	private Component ego(Transform a)
	{
		return null;
	}

	public static void dts()
	{
	}

	private static string kpg(string a, int b)
	{
		return null;
	}

	private static float hxr(Collider a, Transform b)
	{
		return 0f;
	}

	private static string fqb(string a, int b)
	{
		return null;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void noh(dp a)
	{
	}

	private static void km(AudioClip a, float b, Vector3 c)
	{
	}

	public static void oje()
	{
	}

	private dr eoq(Transform a)
	{
		return null;
	}

	private void ffd()
	{
	}

	public static void cy()
	{
	}

	private void bkj(TextMesh a)
	{
	}

	private void kar()
	{
	}

	private static void bkm(AudioClip a, float b, Vector3 c)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void ke(dp a)
	{
	}

	private void cbh(int a)
	{
	}

	private void chh()
	{
	}
}
