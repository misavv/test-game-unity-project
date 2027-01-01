using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

[DefaultExecutionOrder(10)]
public class fn : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private class fm
	{
		public readonly bool eae;

		public readonly float eaf;

		public Transform eag;

		public Transform eah;

		public Transform eai;

		public Vector3 eaj;

		public Vector3 eak;

		public bool eal;

		public float eam;

		public AudioSource ean;

		public fm(bool a)
		{
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("Body")]
	[Tooltip("head over hands when he stand, meter")]
	public float standHeight;

	[Tooltip("hands to side from head, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float handWidth;

	[Tooltip("one push: hand go from front to back this far, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float stride;

	[Tooltip("pushes per second. x = walk, y = run")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 swings;

	[Tooltip("how high hand lift when it go forward, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float lift;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("big jump: hands push down this far, meter. more = higher")]
	public float jumpPush;

	[Tooltip("degree per second body can turn")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float turnSpeed;

	[Header("Brain")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("tagged: reach hand for tag when player this close to head, meter")]
	public float reach;

	[Tooltip("not tagged: run from tagger closer than this, meter")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float fleeDistance;

	[Tooltip("nobody chase him: stay this far from some player. min, max")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 follow;

	[Tooltip("chance of big jump each push when he run (0-1)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float jumpiness;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("Hidden help")]
	[Tooltip("steer in air, m/s per second. 0 = only hands")]
	public float airControl;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("max height he jump up on things, meter")]
	public float maxClimb;

	[Tooltip("not moving this long when he want to = big jump with help, seconds")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float stuckTime;

	private const float eao = default(float);

	private const int eap = default(int);

	private const int eaq = default(int);

	private const int ear = default(int);

	private const int eas = default(int);

	private fl eau;

	private GameObject eav;

	private gc eaw;

	private Rigidbody eax;

	private Transform eay;

	private SphereCollider eaz;

	private CapsuleCollider eba;

	private Collider ebb;

	private fb ebc;

	private readonly fm ebd;

	private readonly fm ebe;

	private fm[] ebf;

	private readonly float[] ebg;

	private LayerMask ebh;

	private int ebi;

	private int ebj;

	private fk ebk;

	private Vector3 ebl;

	private Vector3 ebm;

	private Vector3 ebn;

	private Vector3 ebo;

	private Vector3 ebp;

	private Vector3 ebq;

	private Vector3 ebr;

	private float ebs;

	private float ebt;

	private float ebu;

	private float ebv;

	private float ebw;

	private float ebx;

	private float eby;

	private float ebz;

	private float eca;

	private float ecb;

	private float m_ecc;

	private float ecd;

	private float ece;

	private float ecf;

	private float ecg;

	private float ech;

	private float eci;

	private float ecj;

	private float eck;

	private float ecl;

	private bool ecm;

	private bool ecn;

	private bool eco;

	private bool ecp;

	private bool ecq;

	private Vector3 ecr;

	private fm ecs;

	private float ect;

	public bool eyj => bxz();

	private void byp(fm a, float b, float c, Quaternion d, float e, float f)
	{
	}

	public void bya(fl a, Collider[] b)
	{
	}

	private bool mby(Vector3 a)
	{
		return false;
	}

	private void jmy(Vector3 a, Vector3 b, float c, ref Vector3 d, ref float e)
	{
	}

	private void ckp()
	{
	}

	private void byn(float a)
	{
	}

	private void fbw(fv a)
	{
	}

	private void jrk()
	{
	}

	private void byo()
	{
	}

	private Vector3 byi(Vector3 a, fk b)
	{
		return default;
	}

	private bool nho(Vector3 a, Vector3 b, float c, fk d, out RaycastHit e)
	{
		e = default;
		return false;
	}

	private void kmk(fk a, int b)
	{
	}

	private void gxg()
	{
	}

	private static Transform fis(string a, Transform b, Vector3 c)
	{
		return null;
	}

	private bool byk(Vector3 a)
	{
		return false;
	}

	private void byt(fm a)
	{
	}

	private void bym(float a)
	{
	}

	private static float byx(Vector3 a)
	{
		return 0f;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private static Vector3 gnk(Vector3 a)
	{
		return default;
	}

	private float byq(Vector3 a, Quaternion b)
	{
		return 0f;
	}

	private static float hzm(float a)
	{
		return 0f;
	}

	private void bys(float a)
	{
	}

	private bool byl(Vector3 a, Vector3 b, out float c)
	{
		c = default;
		return false;
	}

	private static float byy(float a)
	{
		return 0f;
	}

	private void dgr(float a)
	{
	}

	private static bool dlm(fk a)
	{
		return false;
	}

	private void iob(float a)
	{
	}

	private void byu()
	{
	}

	private void bpw(Quaternion a)
	{
	}

	[SpecialName]
	public bool gcx()
	{
		return false;
	}

	private bool lnn(Vector3 a, Vector3 b, out float c)
	{
		c = default;
		return false;
	}

	private void byc(float a)
	{
	}

	private static Transform cp(string a, Transform b, Vector3 c)
	{
		return null;
	}

	private void oqz()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
	}

	private void bsh(float a)
	{
	}

	private static bool byv(fk a)
	{
		return false;
	}

	private void iv()
	{
	}

	private bool npe(Vector3 a, Vector3 b, out float c)
	{
		c = default;
		return false;
	}

	private void dhm(fk a, int b)
	{
	}

	private bool ecc(Vector3 a)
	{
		return false;
	}

	private void cpc(fm a, float b, float c, Quaternion d, float e, float f)
	{
	}

	private bool krp(Vector3 a)
	{
		return false;
	}

	private void byf(fk a, int b)
	{
	}

	private Vector3 gpd(Vector3 a, fk b)
	{
		return default;
	}

	private bool hhq(Vector3 a)
	{
		return false;
	}

	private void mmu(fm a, float b, float c, Quaternion d, float e, float f)
	{
	}

	private void byr(Quaternion a)
	{
	}

	private void hal(float a)
	{
	}

	private static Transform byb(string a, Transform b, Vector3 c)
	{
		return null;
	}

	private void byg()
	{
	}

	private void lda(float a)
	{
	}

	public bool bxz()
	{
		return false;
	}

	private void byh(Vector3 a, Vector3 b, float c, ref Vector3 d, ref float e)
	{
	}

	private static Transform dmj(string a, Transform b, Vector3 c)
	{
		return null;
	}

	private void kjl()
	{
	}

	private void sl(float a)
	{
	}

	private static bool fch(fk a)
	{
		return false;
	}

	private void bye(fv a)
	{
	}

	private bool byj(Vector3 a, Vector3 b, float c, fk d, out RaycastHit e)
	{
		e = default;
		return false;
	}

	private float myb(Vector3 a, Quaternion b)
	{
		return 0f;
	}

	private void oel()
	{
	}

	private void imu()
	{
	}

	private void byd()
	{
	}

	private float fny(Vector3 a, Quaternion b)
	{
		return 0f;
	}

	private void kla(fm a, float b, float c, Quaternion d, float e, float f)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
	}

	private void cyw(float a)
	{
	}

	private void ngb(float a)
	{
	}

	private void idv(fk a, int b)
	{
	}

	private void dyn(float a)
	{
	}

	private void hwr(float a)
	{
	}

	private void lbb(fm a)
	{
	}

	private void czf()
	{
	}

	private void fcp(float a)
	{
	}

	private Vector3 mlz(Vector3 a, fk b)
	{
		return default;
	}

	private static bool nra(fk a)
	{
		return false;
	}

	private void cqt(fv a)
	{
	}

	private static Vector3 byw(Vector3 a)
	{
		return default;
	}
}
