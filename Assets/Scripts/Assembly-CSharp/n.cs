using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

[DisallowMultipleComponent]
public class n : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private enum k
	{
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Lurk,
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Flee,
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		Charge
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("Model")]
	public Animator animator;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("head bone of HIM, inside his model (not the camera!). empty = he find it by himself")]
	public Transform head;

	[Tooltip("state name in animator. he stand and run away with this one")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string idleState;

	[Tooltip("state name in animator. when he go fly at you")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string chargeState;

	[Tooltip("how much head is turning to you, degree")]
	[Range(0f, 90f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float headTurn;

	[Header("Spotted")]
	[Tooltip("part of your real view (headset eyes) where he get noticed. 1 = all view to the edge, 0.3 = only middle")]
	[Range(0.1f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float noticeArea;

	[Tooltip("seconds you look until he know he is seen")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float noticeTime;

	[Tooltip("chance he jump you. rest is he run away")]
	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float chargeChance;

	[Tooltip("nobody see him this many second -> he leave quiet when you not look")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float lurkTime;

	[Tooltip("what is blocking the view (wall). no put Player layer here")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public LayerMask blockers;

	[Header("Run Away")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("meter per second")]
	public float fleeSpeed;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("after this many second he gone anyway")]
	public float fleeMaxTime;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("meter per second. go through everything")]
	[Header("Charge")]
	public float chargeSpeed;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("his head this close to yours -> he gone, sound stop")]
	public float catchDistance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioSource screamSource;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip[] screams;

	private k clc;

	private float cld;

	private float cle;

	private Vector3 clf;

	private Camera clg;

	private Transform clh;

	private bool cli;

	public float eqd => gy();

	private Vector3 eqe => gz();

	private Vector3 eqf => ha();

	public float gy()
	{
		return 0f;
	}

	private void cho(Camera a)
	{
	}

	[SpecialName]
	private Vector3 jmv()
	{
		return default;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	public void hb()
	{
	}

	public void jxr()
	{
	}

	private void dzv()
	{
	}

	public void hd(Vector3 a, Camera b)
	{
	}

	private bool mrn(float a)
	{
		return false;
	}

	public void lgj()
	{
	}

	private void he(Camera a)
	{
	}

	private void kay()
	{
	}

	private Vector3 gz()
	{
		return default;
	}

	private void hh()
	{
	}

	private void hi()
	{
	}

	public static bool hk(Camera a, Vector3 b, float c, LayerMask d)
	{
		return false;
	}

	[SpecialName]
	private Vector3 dxm()
	{
		return default;
	}

	public static bool ecz(Camera a, Vector3 b, float c, LayerMask d)
	{
		return false;
	}

	private static bool hm(Matrix4x4 a, float b, float c, float d)
	{
		return false;
	}

	private void ebt()
	{
	}

	[SpecialName]
	public float kii()
	{
		return 0f;
	}

	private void hxx()
	{
	}

	private bool hj(float a)
	{
		return false;
	}

	public static bool hl(Camera a, Vector3 b, float c)
	{
		return false;
	}

	public void nxu()
	{
	}

	[SpecialName]
	private Vector3 ifr()
	{
		return default;
	}

	private void hg()
	{
	}

	[SpecialName]
	private Vector3 ekr()
	{
		return default;
	}

	public static bool kmz(Camera a, Vector3 b, float c)
	{
		return false;
	}

	private void otx()
	{
	}

	[SpecialName]
	public float jxj()
	{
		return 0f;
	}

	private void enb(Camera a)
	{
	}

	private void glb()
	{
	}

	public void hf()
	{
	}

	public void jsl()
	{
	}

	[SpecialName]
	public float hlb()
	{
		return 0f;
	}

	private void jyz()
	{
	}

	private void fja()
	{
	}

	public void fab()
	{
	}

	public void gbp()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
	}

	private void dox(Camera a)
	{
	}

	public void hgt(Vector3 a, Camera b)
	{
	}

	public static bool lek(Camera a, Vector3 b, float c)
	{
		return false;
	}

	private void jfo()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
	}

	private Transform hc()
	{
		return null;
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void Face()
	{
	}

	[SpecialName]
	private Vector3 zn()
	{
		return default;
	}

	public void jcg(Vector3 a, Camera b)
	{
	}

	private Transform ibw()
	{
		return null;
	}

	private Vector3 ha()
	{
		return default;
	}
}
