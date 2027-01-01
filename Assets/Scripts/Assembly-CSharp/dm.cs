using System.Runtime.CompilerServices;
using GorillaLocomotion;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;

public class dm : MonoBehaviour
{
	[Tooltip("key show only if player has this save. same as HeavenGate 'Give'")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string need;

	[Tooltip("picked up = saved with this name, never come back. empty = come back every time map load")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string give;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("key object in scene, NOT this object (child ok). need collider - hand touch = pick up. hidden till it spawn")]
	public GameObject key;

	[Header("where")]
	[Tooltip("places it can be, random one. empty = anywhere you can walk on map (need Resources/Tutor)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform[] spots;

	[Tooltip("anywhere mode: meter over ground")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float height;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("at least this far from spawn (meter), if can")]
	public float awayFromSpawn;

	[Tooltip("at least this far from the player where he is when key appear (meter), if can. spots too")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float awayFromPlayer;

	[Tooltip("spin around, degrees per second. 0 = no")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spin;

	[Header("appear")]
	[Tooltip("plays at the key when it finally appear. 3d - you hear where. empty = quiet")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip spawnSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spawnVolume;

	[Tooltip("hear it this far, meter (key is at least Away From Player)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float spawnHear;

	[Header("pick up")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip pickSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float pickVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("anything else you want when picked")]
	public UnityEvent onPick;

	private Collider dmv;

	private Vector3 dmw;

	private Quaternion dmx;

	private Tutor dmy;

	private bool dmz;

	private bool dna;

	private bool dnb;

	private bool dnc;

	private float dnd;

	private bool evn => bjd();

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	private void bjj(Vector3 a)
	{
	}

	[SpecialName]
	private bool sd()
	{
		return false;
	}

	private void bje()
	{
	}

	private Transform bjg()
	{
		return null;
	}

	private void oku(Vector3 a)
	{
	}

	private void brv(Vector3 a)
	{
	}

	public void bjl()
	{
	}

	private void jjn()
	{
	}

	private void bfx(Vector3 a)
	{
	}

	private float bjf(Vector3 a)
	{
		return 0f;
	}

	private void dop(Vector3 a)
	{
	}

	private bool bjd()
	{
		return false;
	}

	private void ehg()
	{
	}

	private void hut()
	{
	}

	private void fxw()
	{
	}

	private void nzn(Vector3 a)
	{
	}

	private void ktq()
	{
	}

	private void kwo()
	{
	}

	private void bji(Vector3 a, Quaternion b)
	{
	}

	private void bjk()
	{
	}

	private void cex(Vector3 a, Quaternion b)
	{
	}

	private void loz()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private void nyc(Vector3 a, Quaternion b)
	{
	}

	private void drb(Vector3 a, Quaternion b)
	{
	}

	private void bjh(Vector3 a)
	{
	}

	private void egp(Vector3 a, Quaternion b)
	{
	}

	private void cbo()
	{
	}

	private void odo(Vector3 a)
	{
	}

	private void jzn()
	{
	}
}
