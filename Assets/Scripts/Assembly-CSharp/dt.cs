using OPS.Obfuscator.Attribute;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class dt : MonoBehaviour
{
	[Tooltip("where you appear. empty = gear menu -> Make Empty Map")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform destination;

	[Tooltip("sound when teleport. empty = nothing")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip sound;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float volume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("your hands touching it also count. off = only body")]
	public bool hands;

	private Collider dog;

	private bool doh;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Reset()
	{
	}

	private void cfn()
	{
	}

	public static bool jmy(Collider a, gc b)
	{
		return false;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnTriggerEnter(Collider other)
	{
	}

	private void btf()
	{
	}

	private void gxx()
	{
	}

	private void guy()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private void oth()
	{
	}

	public static bool bku(Collider a, gc b)
	{
		return false;
	}

	public static bool dzf(Collider a, gc b)
	{
		return false;
	}

	private static bool bkv(Collider a, Transform b)
	{
		return false;
	}

	private void bkw(gc a)
	{
	}

	private static bool mep(Collider a, Transform b)
	{
		return false;
	}
}
