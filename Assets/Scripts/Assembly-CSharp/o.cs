using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

public class o : MonoBehaviour
{
	[Tooltip("lurker in scene or the prefab, both is ok")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public n lurker;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("spot behind wall where his feet stand. empty = all child of this object")]
	public Transform[] spots;

	[Tooltip("second between he come, random. count start after he gone")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 delay;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("from player, meter. min and max")]
	public Vector2 distance;

	private static o clj__BackingField;

	private n clk;

	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is a special name.")]
	private float next;

	private bool cll;

	public static o clj
	{
		get
		{
			return hn();
		}
		private set
		{
			ho(value);
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmos()
	{
	}

	[ContextMenu("Spawn Now")]
	private void nfh()
	{
	}

	private void cva()
	{
	}

	public static o hn()
	{
		return null;
	}

	[CompilerGenerated]
	private bool hu(Transform a)
	{
		return false;
	}

	public void hq()
	{
	}

	[ContextMenu("Spawn Now")]
	private void bsd()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void boh(o a)
	{
	}

	private static void lmg(Transform a)
	{
	}

	private bool bya(Camera a)
	{
		return false;
	}

	[CompilerGenerated]
	private bool dnk(Transform a)
	{
		return false;
	}

	private bool btk(Camera a)
	{
		return false;
	}

	private void lul()
	{
	}

	private void dhu()
	{
	}

	public void hwu()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private void nxu()
	{
	}

	[ContextMenu("Spawn Now")]
	private void bam()
	{
	}

	private bool hr(Camera a)
	{
		return false;
	}

	private static void ht(Transform a)
	{
	}

	private static void map(Transform a)
	{
	}

	private static void llz(Transform a)
	{
	}

	[CompilerGenerated]
	private bool fke(Transform a)
	{
		return false;
	}

	private static void ho(o a)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
	}

	public static void hp()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void @for(o a)
	{
	}

	[ContextMenu("Spawn Now")]
	private void hs()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	private bool dip(Camera a)
	{
		return false;
	}

	public void bou()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	private void ilt()
	{
	}

	public void fgt()
	{
	}
}
