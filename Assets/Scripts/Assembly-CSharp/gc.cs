using System;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.XR;

public class gc : MonoBehaviour
{
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private struct Hold
	{
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public bool bad;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public bool has;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int good;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Vector3 at;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Vector3 raw;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Quaternion rot;
	}

	private static gc eme;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public SphereCollider headCollider;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public CapsuleCollider bodyCollider;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform leftHandFollower;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform rightHandFollower;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform rightHandTransform;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform leftHandTransform;

	private Vector3 emf;

	private Vector3 emg;

	private Vector3 emh;

	private Rigidbody emi;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int velocityHistorySize;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxArmLength;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float unStickDistance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float velocityLimit;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxJumpSpeed;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float jumpMultiplier;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float minimumRaycastDistance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float defaultSlideFactor;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float defaultPrecision;

	private Vector3[] emj;

	private int emk;

	private Vector3 eml;

	private Vector3 emm;

	private bool emn;

	private Vector3 m_emo;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 rightHandOffset;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 leftHandOffset;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LayerMask locomotionEnabledLayers;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool wasLeftHandTouching;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool wasRightHandTouching;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool disableMovement;

	[NonSerialized]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool ai;

	private Vector3 emp__BackingField;

	[NonSerialized]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool leftOn;

	[NonSerialized]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool rightOn;

	private float emq;

	private Hold emr;

	private Hold ems;

	private const float emt = default(float);

	private const float emu = default(float);

	private const int emv = default(int);

	private const float emw = default(float);

	private const float emx = default(float);

	private static readonly Collider[] emy;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const string NoWalk = null;

	public static gc ezu => chm();

	public Vector3 emp
	{
		get
		{
			return chn();
		}
		private set
		{
			cho(value);
		}
	}

	public bool ezv => chq();

	public bool ezw => chr();

	public void chv(Vector3 a)
	{
	}

	private bool omj(Vector3 a, float b, Vector3 c, float d, out Vector3 e, bool f)
	{
		e = default;
		return false;
	}

	private void cho(Vector3 a)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	public bool bac(bool a)
	{
		return false;
	}

	private Vector3 ila()
	{
		return default;
	}

	public static bool chu(XRNode a)
	{
		return false;
	}

	public static gc chm()
	{
		return null;
	}

	[SpecialName]
	public bool cnq()
	{
		return false;
	}

	private void hhb()
	{
	}

	[SpecialName]
	public bool jcr()
	{
		return false;
	}

	public void njc(float a)
	{
	}

	public void chw()
	{
	}

	private void hdw()
	{
	}

	[SpecialName]
	public static gc mbh()
	{
		return null;
	}

	private Vector3 chy()
	{
		return default;
	}

	[SpecialName]
	[CompilerGenerated]
	public Vector3 ksm()
	{
		return default;
	}

	[SpecialName]
	public static gc cah()
	{
		return null;
	}

	public Vector3 chn()
	{
		return default;
	}

	private Vector3 chx()
	{
		return default;
	}

	public void cie(float a)
	{
	}

	private Vector3 chz(Transform a, Vector3 b)
	{
		return default;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void FixedUpdate()
	{
	}

	private void chp()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public Vector3 mjs()
	{
		return default;
	}

	private void noy()
	{
	}

	[SpecialName]
	public static gc jhs()
	{
		return null;
	}

	public bool jta(bool a)
	{
		return false;
	}

	public void hdy(Vector3 a)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public Vector3 fpf()
	{
		return default;
	}

	private bool mvv(Vector3 a, bool b)
	{
		return false;
	}

	private void chs(XRNode a, Transform b, ref Hold c, ref Vector3 d, bool e)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private void jld(Vector3 a)
	{
	}

	private bool mip(Vector3 a, bool b)
	{
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	private void nzo(Vector3 a)
	{
	}

	[SpecialName]
	public bool gkh()
	{
		return false;
	}

	private Vector3 nkn()
	{
		return default;
	}

	[SpecialName]
	[CompilerGenerated]
	private void duq(Vector3 a)
	{
	}

	private void lug()
	{
	}

	private void nln()
	{
	}

	public bool cid(bool a)
	{
		return false;
	}

	private void emo()
	{
	}

	private bool cic(Vector3 a, float b, Vector3 c, float d, out Vector3 e, out RaycastHit f)
	{
		e = default;
		f = default;
		return false;
	}

	private bool cht(Vector3 a, bool b)
	{
		return false;
	}

	private bool nyf(Vector3 a, float b, Vector3 c, float d, out Vector3 e, out RaycastHit f)
	{
		e = default;
		f = default;
		return false;
	}

	private bool ktk(Vector3 a, bool b)
	{
		return false;
	}

	[SpecialName]
	public static gc lxy()
	{
		return null;
	}

	private bool gyy(Vector3 a, bool b)
	{
		return false;
	}

	private void gac()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private void nzx()
	{
	}

	public static bool nvx(XRNode a)
	{
		return false;
	}

	public void hnl(float a)
	{
	}

	public bool chq()
	{
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	private void clb(Vector3 a)
	{
	}

	public void cia()
	{
	}

	private bool cib(Vector3 a, float b, Vector3 c, float d, out Vector3 e, bool f)
	{
		e = default;
		return false;
	}

	private bool ipk(Vector3 a, float b, Vector3 c, float d, out Vector3 e, out RaycastHit f)
	{
		e = default;
		f = default;
		return false;
	}

	private bool kqf(Vector3 a, float b, Vector3 c, float d, out Vector3 e, out RaycastHit f)
	{
		e = default;
		f = default;
		return false;
	}

	public bool jjg(bool a)
	{
		return false;
	}

	private void cif()
	{
	}

	public bool chr()
	{
		return false;
	}

	private bool jia(Vector3 a, float b, Vector3 c, float d, out Vector3 e, bool f)
	{
		e = default;
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	public Vector3 gxg()
	{
		return default;
	}

	private bool mvi(Vector3 a, float b, Vector3 c, float d, out Vector3 e, out RaycastHit f)
	{
		e = default;
		f = default;
		return false;
	}

	public bool nsg(bool a)
	{
		return false;
	}

	[SpecialName]
	public bool ndf()
	{
		return false;
	}
}
