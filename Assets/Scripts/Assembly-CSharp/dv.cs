using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(bm))]
public class dv : bg<dw>
{
	[Tooltip("where toys lie in box. empty = box + 10cm up")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform inside;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("toy this close to Inside (meter, flat) = in box")]
	public float radius;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("toys lie random this far from Inside, meter")]
	public float spread;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(1f)]
	[Tooltip("this many toys in box = toymaker come")]
	public int toysNeeded;

	[Tooltip("legacy Text (not TextMeshPro) that show toys in box. empty = nothing")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Text text;

	[Tooltip("{0} = in box, {1} = need")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string format;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("3d, toy go in box. empty = nothing")]
	public AudioClip putSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float putVolume;

	[Header("toymaker")]
	[Tooltip("where toymaker appear. empty = 1.5m in front of box (blue arrow)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform toymakerSpot;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("seconds after last toy, then toymaker appear")]
	[Min(0f)]
	public float delay;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("2d, everybody hear when box full. empty = nothing")]
	public AudioClip fullSound;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float fullVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("new level. toymaker send everybody here, all in one room. must be in File > Build Settings")]
	public string scene;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("every room: toys swap places random. same for all players in room")]
	[Header("toy shuffle")]
	public bool shuffle;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("more places where toys can be (empty objects). toys own places in scene count too. two toys never on same place. add: Tools > Gorilla Setup > Kids party - add toy spot")]
	public Transform[] toySpots;

	[Tooltip("places closer than this (meter) = same place, only one toy there")]
	[Min(0.05f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float apart;

	private static dv dpe__BackingField;

	private int dpf__BackingField;

	private RealtimeAvatarManager dpg;

	private AudioSource dph;

	private float dpi;

	private float dpj;

	private int dpk;

	private int dpl;

	private bool dpm;

	private string dpn;

	public static dv dpe
	{
		get
		{
			return blq();
		}
		private set
		{
			blr(value);
		}
	}

	public int dpf
	{
		get
		{
			return bls();
		}
		private set
		{
			blt(value);
		}
	}

	public int evt => blu();

	public Vector3 evu => blv();

	private bool evv => bmj();

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private void mxy(int a)
	{
	}

	private static Vector3 kno(du a, Vector3 b)
	{
		return default;
	}

	public Vector3 bmg(int a)
	{
		return default;
	}

	private void lmg(List<Vector3> a, Vector3 b)
	{
	}

	[SpecialName]
	public int biu()
	{
		return 0;
	}

	private static Vector3 bmm(Vector3 a)
	{
		return default;
	}

	private List<Vector3> ojl()
	{
		return null;
	}

	private List<Vector3> bma()
	{
		return null;
	}

	private static Vector3 kly(du a, Vector3 b)
	{
		return default;
	}

	private void bly(int a)
	{
	}

	private void hkb(List<Vector3> a, Vector3 b)
	{
	}

	private static Vector3 blz(du a, Vector3 b)
	{
		return default;
	}

	private void ldr()
	{
	}

	public bool bmc(Vector3 a)
	{
		return false;
	}

	private static Vector3 cua(du a, Vector3 b)
	{
		return default;
	}

	public Vector3 mhr(int a)
	{
		return default;
	}

	private static bool bmf(Vector3 a, int b, out float c)
	{
		c = default;
		return false;
	}

	private void ojx()
	{
	}

	private void yk()
	{
	}

	private void fux()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void mtd(dv a)
	{
	}

	private bool bmj()
	{
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void hhd(dv a)
	{
	}

	public static void dnt()
	{
	}

	public static void jvh()
	{
	}

	private void bmn(AudioClip a, float b)
	{
	}

	public void ogz(bool a = false)
	{
	}

	public bool nuo(Vector3 a)
	{
		return false;
	}

	public int bls()
	{
		return 0;
	}

	private void blx()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private void gre(int a)
	{
	}

	private static Vector3 gzy(Vector3 a)
	{
		return default;
	}

	private void blt(int a)
	{
	}

	private static void blr(dv a)
	{
	}

	private void o()
	{
	}

	private void lws(List<Vector3> a, Vector3 b)
	{
	}

	private void kaw()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public static dv fjs()
	{
		return null;
	}

	[SpecialName]
	public Vector3 dzm()
	{
		return default;
	}

	private void hpz()
	{
	}

	private static Vector3 ljf(du a, Vector3 b)
	{
		return default;
	}

	private static Vector3 gft(Vector3 a)
	{
		return default;
	}

	public static void eow()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	[SpecialName]
	private bool mla()
	{
		return false;
	}

	private void cdt()
	{
	}

	private void mkd()
	{
	}

	public bool blw(Vector3 a)
	{
		return false;
	}

	private void bme(List<Vector3> a, Vector3 b)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private bool ita()
	{
		return false;
	}

	public void uy(bool a = false)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void hjy(dv a)
	{
	}

	public Vector3 bmd(du a)
	{
		return default;
	}

	private void bmi()
	{
	}

	public Vector3 blv()
	{
		return default;
	}

	private void irt(int a)
	{
	}

	private void kys(int a)
	{
	}

	public static void iqc()
	{
	}

	private static float ioh(Vector3 a, Vector3 b)
	{
		return 0f;
	}

	public void im(bool a = false)
	{
	}

	public void jlm(bool a = false)
	{
	}

	private void hmy()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public int fyx()
	{
		return 0;
	}

	public static void bmp()
	{
	}

	private List<Vector3> ewj()
	{
		return null;
	}

	private static float orx(Vector3 a, Vector3 b)
	{
		return 0f;
	}

	private bool bmh()
	{
		return false;
	}

	public int blu()
	{
		return 0;
	}

	public static void bmo()
	{
	}

	private void lno()
	{
	}

	public static void mgo()
	{
	}

	private List<Vector3> gqy()
	{
		return null;
	}

	[SpecialName]
	private bool eqn()
	{
		return false;
	}

	[SpecialName]
	private bool ggp()
	{
		return false;
	}

	[SpecialName]
	private bool ius()
	{
		return false;
	}

	public static dv blq()
	{
		return null;
	}

	public bool hpe(Vector3 a)
	{
		return false;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
	}

	private static float lbn(Vector3 a, Vector3 b)
	{
		return 0f;
	}

	[SpecialName]
	[CompilerGenerated]
	public int gut()
	{
		return 0;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void gcc(dv a)
	{
	}

	private Vector3 npk()
	{
		return default;
	}

	private void mbv()
	{
	}

	private static Vector3 ceh(Vector3 a)
	{
		return default;
	}

	public void bmk(bool a = false)
	{
	}

	private void ecz(AudioClip a, float b)
	{
	}

	private void kqr(AudioClip a, float b)
	{
	}

	private void nsl(int a)
	{
	}

	private Vector3 bml()
	{
		return default;
	}

	private Vector3 guq()
	{
		return default;
	}

	private static float bmb(Vector3 a, Vector3 b)
	{
		return 0f;
	}

	private void npi()
	{
	}

	public static void bfl()
	{
	}
}
