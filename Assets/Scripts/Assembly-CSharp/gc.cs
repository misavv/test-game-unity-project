using System;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.XR;

public class gc : MonoBehaviour
{
	private struct Hold
	{
		public bool bad;

		public bool has;

		public int good;

		public Vector3 at;

		public Vector3 raw;

		public Quaternion rot;
	}

	private static gc eme;

	public SphereCollider headCollider;

	public CapsuleCollider bodyCollider;

	public Transform leftHandFollower;

	public Transform rightHandFollower;

	public Transform rightHandTransform;

	public Transform leftHandTransform;

	private Vector3 emf;

	private Vector3 emg;

	private Vector3 emh;

	private Rigidbody emi;

	public int velocityHistorySize;

	public float maxArmLength;

	public float unStickDistance;

	public float velocityLimit;

	public float maxJumpSpeed;

	public float jumpMultiplier;

	public float minimumRaycastDistance;

	public float defaultSlideFactor;

	public float defaultPrecision;

	private Vector3[] emj;

	private int emk;

	private Vector3 eml;

	private Vector3 emm;

	private bool emn;

	private Vector3 m_emo;

	public Vector3 rightHandOffset;

	public Vector3 leftHandOffset;

	public LayerMask locomotionEnabledLayers;

	public bool wasLeftHandTouching;

	public bool wasRightHandTouching;

	public bool disableMovement;

	[NonSerialized]
	public bool ai;

	private Vector3 emp__BackingField;

	[NonSerialized]
	public bool leftOn;

	[NonSerialized]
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
