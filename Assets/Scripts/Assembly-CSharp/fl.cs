using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

[RequireComponent(typeof(bm))]
public class fl : bg<fo>
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const int Id = default(int);

	private static fl dzr__BackingField;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("empty = child named Head")]
	public Transform head;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("empty = child named Left Hand")]
	public Transform leftHand;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("empty = child named Right Hand")]
	public Transform rightHand;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("face renderer. dead player mimic (DeathZone) get Replaced Face from Tag Game on it")]
	public Renderer face;

	[Header("head spin")]
	[Tooltip("head bone that spin. empty = Bone.001 under Head")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform neck;

	[Tooltip("every this many seconds he turn head full 360, random (min, max). y = 0 = never")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 spinEvery;

	[Tooltip("how long one 360 take, seconds")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spinTime;

	[Tooltip("3d from his head (neck crack?). empty = silent")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip spinSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spinVolume;

	private fc dzs__BackingField;

	private fn dzt__BackingField;

	private bool dzu__BackingField;

	private float dzv;

	private bool dzw;

	private bool dzx;

	private bool dzy;

	private float dzz;

	private float eaa;

	private float eab;

	private int eac;

	private Quaternion ead;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const string Prefab = null;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const float DeadLife = default(float);

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static readonly Vector2 Life;

	public static fl dzr
	{
		get
		{
			return bxg();
		}
		private set
		{
			bxh(value);
		}
	}

	public fc dzs
	{
		get
		{
			return bxi();
		}
		private set
		{
			bxj(value);
		}
	}

	public fn dzt
	{
		get
		{
			return bxk();
		}
		private set
		{
			bxl(value);
		}
	}

	public fo eyi => bxm();

	public bool dzu
	{
		get
		{
			return bxn();
		}
		private set
		{
			bxo(value);
		}
	}

	public static fl bxg()
	{
		return null;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void hbp(fl a)
	{
	}

	public fc bxi()
	{
		return null;
	}

	public static fl bxp(fv a, RealtimeAvatar b, int c, int d)
	{
		return null;
	}

	[SpecialName]
	[CompilerGenerated]
	private void gel(fc a)
	{
	}

	public static void gnk()
	{
	}

	public fo bxm()
	{
		return null;
	}

	[SpecialName]
	[CompilerGenerated]
	public fc mjw()
	{
		return null;
	}

	private static fl fjp(fv a, Vector3 b, Quaternion c, Vector3 d, Vector3 e, int f, int g, int h, bool i, float j, bool k, Collider[] l)
	{
		return null;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool ewr()
	{
		return false;
	}

	private void lnf()
	{
	}

	private void fnc()
	{
	}

	public static void ckl()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void nuu(fl a)
	{
	}

	private void bq()
	{
	}

	public static fl job(fv a, RealtimeAvatar b, int c, int d)
	{
		return null;
	}

	public fn bxk()
	{
		return null;
	}

	private void bxl(fn a)
	{
	}

	private void bxu(Vector3 a, Quaternion b, Vector3 c, Vector3 d, int e, int f, int g, bool h, float i, bool j, Collider[] k)
	{
	}

	public bool bxn()
	{
		return false;
	}

	private static fl bxt(fv a, Vector3 b, Quaternion c, Vector3 d, Vector3 e, int f, int g, int h, bool i, float j, bool k, Collider[] l)
	{
		return null;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
	}

	public static void bxw()
	{
	}

	private void ete()
	{
	}

	public static void bxy()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public bool crd()
	{
		return false;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private void jgo(fc a)
	{
	}

	public static fl ens(fv a, Vector3 b, Quaternion c, int d)
	{
		return null;
	}

	public void bxx(bool a = true)
	{
	}

	private void dvx()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private void hui(fc a)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private void opn(fc a)
	{
	}

	public void bbf(bool a = true)
	{
	}

	private void hwb()
	{
	}

	public static fl jye(fv a, RealtimeAvatar b, int c, int d)
	{
		return null;
	}

	private void grd()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private void ftx(bool a)
	{
	}

	public void bxr(float a)
	{
	}

	public static fl exp(fv a, Vector3 b, float c, int d, bool e, int f, float g)
	{
		return null;
	}

	public void lur(float a)
	{
	}

	public static fl bxq(fv a, Vector3 b, Quaternion c, int d)
	{
		return null;
	}

	private void bxj(fc a)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnEnable()
	{
	}

	private void bxo(bool a)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private void bxv()
	{
	}

	public void nsm(bool a = true)
	{
	}

	private static fl byz(fv a, Vector3 b, Quaternion c, Vector3 d, Vector3 e, int f, int g, int h, bool i, float j, bool k, Collider[] l)
	{
		return null;
	}

	private void oqj()
	{
	}

	public static void evz()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void jrd(fl a)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public bool fbe()
	{
		return false;
	}

	public void fgs(bool a = true)
	{
	}

	private void juf()
	{
	}

	private void byh()
	{
	}

	public static fl bxs(fv a, Vector3 b, float c, int d, bool e, int f, float g)
	{
		return null;
	}

	private static fl ddx(fv a, Vector3 b, Quaternion c, Vector3 d, Vector3 e, int f, int g, int h, bool i, float j, bool k, Collider[] l)
	{
		return null;
	}

	private static void bxh(fl a)
	{
	}

	public void eec(float a)
	{
	}
}
