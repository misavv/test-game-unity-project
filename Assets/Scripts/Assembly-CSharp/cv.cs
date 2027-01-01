using System.Collections.Generic;
using GorillaLocomotion;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

public class cv : MonoBehaviour
{
	[Tooltip("seconds between тихо, random (min, max)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 every;

	[Tooltip("how many players he come for, random (min, max). less players in lobby = all of them")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2Int victims;

	[Min(1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("need this many players in lobby")]
	public int minPlayers;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("settings + look of тихо. empty = Resources/Tiho")]
	public GorillaLocomotion.Tiho tiho;

	private Svyaz.RealtimeAvatarManager dfb;

	private string dfc;

	private float dfd;

	private readonly List<int> dfe;

	public void bcj(fv a)
	{
	}

	private bool bck(int a)
	{
		return false;
	}

	private void gas()
	{
	}

	private void ggo()
	{
	}

	private void dsk(fv a, int b)
	{
	}

	public void gsp(fv a)
	{
	}

	private void bci(fv a, int b)
	{
	}

	public void emm(fv a)
	{
	}

	public void jqt(fv a)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}
}
