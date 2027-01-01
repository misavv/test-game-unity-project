using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
[AddComponentMenu("VR Physics Rig/Grass Field")]
public class go : MonoBehaviour
{
	[Serializable]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public struct Blade
	{
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Vector3 position;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Quaternion rotation;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public float scale;
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private class gk
	{
		public Matrix4x4[] enw;

		public int enx;

		public Vector3 eny;

		public Vector3 enz;

		public float eoa;

		public Bounds eob;

		public int eoc;

		public readonly Vector4[] eod;

		public readonly MaterialPropertyBlock eoe;
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private class gl
	{
		public MonoBehaviour eof;

		public Bounds eog;

		public bool eoh;

		public readonly MaterialPropertyBlock eoi;
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private static class gm
	{
		public static readonly Type eoj;

		private static readonly FieldInfo eok;

		private static readonly FieldInfo eol;

		private static readonly FieldInfo eom;

		private static readonly FieldInfo eon;

		private static readonly FieldInfo eoo;

		private static readonly FieldInfo eop;

		private static readonly FieldInfo eoq;

		private static readonly MethodInfo eor;

		private static readonly int eos;

		private static readonly int eot;

		private static readonly int eou;

		private static readonly int eov;

		private static readonly int eow;

		private static readonly int eox;

		private static readonly int eoy;

		private static readonly HashSet<Texture> eoz;

		public static bool lfb(gl a)
		{
			return false;
		}

		private static FieldInfo ekc(string a)
		{
			return null;
		}

		public static bool cjf(gl a)
		{
			return false;
		}

		private static FieldInfo knq(string a)
		{
			return null;
		}

		private static Type imj(string a)
		{
			return null;
		}

		public static bool bvo(gl a)
		{
			return false;
		}

		private static Type fvp(string a)
		{
			return null;
		}

		private static Type cje(string a)
		{
			return null;
		}

		private static FieldInfo kkh(string a)
		{
			return null;
		}

		private static FieldInfo cjd(string a)
		{
			return null;
		}

		public static bool cpp(gl a)
		{
			return false;
		}

		public static bool dfk(gl a)
		{
			return false;
		}

		private static FieldInfo iqw(string a)
		{
			return null;
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class gn
	{
		public Vector3 epa;

		public float epb;

		internal bool bhr(Blade a)
		{
			return false;
		}

		internal bool cjg(Blade a)
		{
			return false;
		}
	}

	[Tooltip("grass mesh. stand up on Y, pivot at bottom. all submesh same material")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Mesh mesh;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("Transmission/Grass Wind or any with instancing. it draw a copy, instancing turn on by itself")]
	public Material material;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(1f)]
	[Tooltip("how far it draw, meter. per batch")]
	public float drawDistance;

	[Tooltip("batch size (m). smaller = better cull, bigger = less draw calls")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(1f)]
	public float cellSize;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0f)]
	[Tooltip("last N meter before drawDistance grass get thin and go in ground. 0 = hard edge")]
	public float fadeDistance;

	[Tooltip("blades small at edge of painted area, this many meter inside. 0 = off. update after you paint")]
	[Range(0f, 3f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float edgeSoftness;

	[Tooltip("extra bounds for wind (m). not less than wind strength")]
	[Min(0f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float windPadding;

	[Tooltip("cast shadow. only if shader have shadow caster")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool castShadows;

	[Tooltip("receive shadow")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool receiveShadows;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("Baked Lighting")]
	[Tooltip("grass take light from baked light probes where it stand (no probes = sky ambient), update by itself after bake. Place Light Probes put them every this many meter, then Generate Lighting")]
	[Min(0.5f)]
	public float probeSpacing;

	[Header("Bakery")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("light from Bakery Volumes, every batch get own volume (Volume Receiver not work here, no renderer). turn on in material too")]
	public bool bakeryVolumes;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("not needed. one volume for all grass")]
	public MonoBehaviour bakeryVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0.05f)]
	[Header("Painting")]
	public float brushRadius;

	[Tooltip("blades per m². not stack up, only until this")]
	[Range(0.1f, 30f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float density;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("random size")]
	public Vector2 scaleRange;

	[Tooltip("paint only on this layers. collider is needed")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LayerMask paintLayers;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 90f)]
	[Tooltip("max slope, degree")]
	public float maxSlope;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("tilt with surface. off = straight up")]
	public bool alignToSurface;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("rotation of every blade. mesh lying down (blender)? put (-90, 0, 0)")]
	public Vector3 rotationOffset;

	[Tooltip("random tilt, degree")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 45f)]
	public float randomTilt;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[HideInInspector]
	public List<Blade> instances;

	private int epc__BackingField;

	private int epd__BackingField;

	private const int epe = default(int);

	private readonly List<gk> epf;

	private readonly List<gl> epg;

	private float eph;

	private readonly Dictionary<Vector3Int, gk> epi;

	private readonly Plane[] epj;

	private Material epk;

	private Material epl;

	private Matrix4x4 epm;

	private Mesh epn;

	private float epo;

	private float epp;

	private float epq;

	private float epr;

	private float eps;

	private int ept;

	private bool epu;

	private static readonly int epv;

	private static readonly int epw;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public const float ProbeHeight = default(float);

	private readonly List<Vector3> epx;

	private readonly List<SphericalHarmonicsL2> epy;

	private readonly List<Vector4> epz;

	private SphericalHarmonicsL2 eqa;

	private int eqb;

	private bool eqc;

	public int ezx => cjh();

	public int ezy => cji();

	public int epc
	{
		get
		{
			return cjj();
		}
		private set
		{
			cjk(value);
		}
	}

	public int ezz => cjl();

	public int epd
	{
		get
		{
			return cjm();
		}
		private set
		{
			cjn(value);
		}
	}

	private void kej()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private void fll(int a)
	{
	}

	public void cjr()
	{
	}

	private void bru(ScriptableRenderContext a, Camera b)
	{
	}

	private void nbz()
	{
	}

	private void bls(gk a, int b)
	{
	}

	private void onl()
	{
	}

	private int ckc(Vector3 a)
	{
		return 0;
	}

	private gk cjv(in Blade blade, float a = 1f)
	{
		return null;
	}

	private void ckb(bool a)
	{
	}

	public void cjp(Vector3 a, Quaternion b, float c)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public int keq()
	{
		return 0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void tw(int a)
	{
	}

	public void dif(Vector3 a, Quaternion b, float c)
	{
	}

	private void cjw()
	{
	}

	private void huk()
	{
	}

	private void byw()
	{
	}

	private void ctr()
	{
	}

	[SpecialName]
	public int fff()
	{
		return 0;
	}

	private void cjy(gk a, int b)
	{
	}

	private static float cjz(SphericalHarmonicsL2 a, int b)
	{
		return 0f;
	}

	private void itp()
	{
	}

	[SpecialName]
	public int jf()
	{
		return 0;
	}

	private void gaz(ScriptableRenderContext a, Camera b)
	{
	}

	private static void dd(UnityEngine.Object a)
	{
	}

	private void cke(Camera a)
	{
	}

	private void nzl()
	{
	}

	private void fcg()
	{
	}

	private bool jyj()
	{
		return false;
	}

	private void hmb(Camera a)
	{
	}

	private void cjk(int a)
	{
	}

	[SpecialName]
	public int dmu()
	{
		return 0;
	}

	public void hre(Vector3 a, Quaternion b, float c)
	{
	}

	private void cjx()
	{
	}

	private float[] mtc()
	{
		return null;
	}

	private bool jdy()
	{
		return false;
	}

	private void jyt()
	{
	}

	[SpecialName]
	public int eix()
	{
		return 0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int gyu()
	{
		return 0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int mts()
	{
		return 0;
	}

	[SpecialName]
	[CompilerGenerated]
	private void eal(int a)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnEnable()
	{
	}

	private static int cka()
	{
		return 0;
	}

	private static void ckf(UnityEngine.Object a)
	{
	}

	public int cjl()
	{
		return 0;
	}

	private void fqa()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public int bfp()
	{
		return 0;
	}

	private void gap()
	{
	}

	[ContextMenu("Rebuild")]
	public void cjo()
	{
	}

	private static int fgm()
	{
		return 0;
	}

	private void ckd(ScriptableRenderContext a, Camera b)
	{
	}

	private bool mos()
	{
		return false;
	}

	private bool mxm()
	{
		return false;
	}

	public int cji()
	{
		return 0;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDisable()
	{
	}

	public int cjq(Vector3 a, float b)
	{
		return 0;
	}

	private static int kwu()
	{
		return 0;
	}

	private float[] cju()
	{
		return null;
	}

	private static float gzi(SphericalHarmonicsL2 a, int b)
	{
		return 0f;
	}

	private void cjn(int a)
	{
	}

	private void ocd()
	{
	}

	private void iqc()
	{
	}

	private void hgk()
	{
	}

	private void jjw()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private void kpp(int a)
	{
	}

	public int cjj()
	{
		return 0;
	}

	[SpecialName]
	public int cxg()
	{
		return 0;
	}

	public int cjm()
	{
		return 0;
	}

	public void hxj(Vector3 a, Quaternion b, float c)
	{
	}

	private void cjt()
	{
	}

	private bool cjs()
	{
		return false;
	}

	[SpecialName]
	public int gei()
	{
		return 0;
	}

	private static float dow(SphericalHarmonicsL2 a, int b)
	{
		return 0f;
	}

	private void bhr()
	{
	}

	public int cjh()
	{
		return 0;
	}

	private void ghi(ScriptableRenderContext a, Camera b)
	{
	}

	private void fha(Camera a)
	{
	}

	public int hwy(Vector3 a, float b)
	{
		return 0;
	}

	private static int isv()
	{
		return 0;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
	}

	[SpecialName]
	public int ofh()
	{
		return 0;
	}

	private void fiy()
	{
	}
}
