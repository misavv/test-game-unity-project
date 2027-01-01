using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

public class eu : MonoBehaviour
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("layer of body. must be in Locomotion Enabled Layers of player, or hands go through him. 0 = Default")]
	public int layer;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("only if no local player found. normal it copy Capsule from your rig")]
	public float radius;

	[Tooltip("only if no local player found. normal it copy Capsule from your rig")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float height;

	[Tooltip("only if no local player found. from head, rig Capsule have (0, -0.24, -0.06)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 offset;

	private Transform dwe;

	private Transform dwf;

	private Collider dwg__BackingField;

	public Collider dwg
	{
		get
		{
			return bru();
		}
		private set
		{
			brv(value);
		}
	}

	private void kzz()
	{
	}

	public Collider bru()
	{
		return null;
	}

	[SpecialName]
	[CompilerGenerated]
	private void csu(Collider a)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private void fqw(Collider a)
	{
	}

	private void ijf()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private void onl(Collider a)
	{
	}

	private void brv(Collider a)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private void gzp(Collider a)
	{
	}

	private void ncg()
	{
	}

	private void jju()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	private void mnz()
	{
	}

	private void dgv()
	{
	}
}
