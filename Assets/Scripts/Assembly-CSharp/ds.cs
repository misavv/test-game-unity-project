using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.UI;

public class ds : MonoBehaviour
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("legacy Text (not TextMeshPro) that show the count")]
	public Text text;

	[Tooltip("how many tags to open door")]
	[Min(1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int goal;

	[Tooltip("{0} = your tags, {1} = goal")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string format;

	[Header("Door")]
	[Tooltip("animator of door. default state = idle")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Animator door;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("name of open state in animator (state name, not clip name)")]
	public string openState;

	[Tooltip("this get turned on when door open. put teleporter here and make it off in scene")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public GameObject[] enableOnOpen;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("sound when door open, everybody hear it same loud on whole map. empty = nothing")]
	public AudioClip openSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float volume;

	private int dod;

	private bool doe;

	private bool dof;

	[ContextMenu("Test: +1 tag")]
	private void fzg()
	{
	}

	[ContextMenu("Test: +1 tag")]
	private void nat()
	{
	}

	[ContextMenu("Test: +1 tag")]
	private void mos()
	{
	}

	private void hdj()
	{
	}

	private void jzr(bool instant)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private void jel()
	{
	}

	private void bri(bool instant)
	{
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void Open(bool instant)
	{
	}

	private void nyg()
	{
	}

	[ContextMenu("Test: +1 tag")]
	private void bkt()
	{
	}
}
