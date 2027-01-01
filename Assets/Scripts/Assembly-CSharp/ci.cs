using System.Collections.Generic;
using GorillaLocomotion;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

public class ci : MonoBehaviour
{
	[Tooltip("seconds between fogman, random (min, max)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 every;

	[Tooltip("need this many players in lobby")]
	[Min(1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int minPlayers;

	[Tooltip("he got you = you land on one of these, random. empty = spawn")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Transform[] points;

	[Tooltip("settings + look of fogman. empty = Resources/Fogman")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Fogman fogman;

	private Svyaz.RealtimeAvatarManager czd;

	private string cze;

	private float czf;

	private readonly List<int> czg;

	public void xv(fv a)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	private void xu(fv a, int b)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private bool xw(int a)
	{
		return false;
	}

	private void ifw(fv a, int b)
	{
	}

	private void tf(fv a, int b)
	{
	}

	private void hff()
	{
	}

	private void neg()
	{
	}

	private void hfv()
	{
	}

	private void jmn()
	{
	}

	private void ckm()
	{
	}

	private void qh(fv a, int b)
	{
	}
}
