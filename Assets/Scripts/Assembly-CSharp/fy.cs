using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

public class fy : MonoBehaviour
{
	[Serializable]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public class Surface
	{
		[Tooltip("tag (first add in Tags and Layers). concrete, wood and etc")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public string tag;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public AudioClip[] clips;
	}

	[Tooltip("if tag is not in list")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip[] defaultClips;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public List<Surface> surfaces;

	[Min(0f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("cooldown per hand, sec. so it not spam")]
	public float cooldown;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float volume;

	private static fy elk__BackingField;

	private gc ell;

	private AudioSource elm;

	private AudioSource eln;

	private float m_elo;

	private float elp;

	private bool elq;

	private bool elr;

	private readonly Collider[] els;

	private RealtimeAvatarManager elt;

	public static fy elk
	{
		get
		{
			return cgw();
		}
		private set
		{
			cgx(value);
		}
	}

	public static fy cgw()
	{
		return null;
	}

	private static void cgx(fy a)
	{
	}

	private Collider jsr(Vector3 a, float b, LayerMask c)
	{
		return null;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public static fy elo()
	{
		return null;
	}

	private int jqi(Collider a)
	{
		return 0;
	}

	private void bqv(bool a, bool b, ref bool c, ref float d, Transform e, AudioSource f)
	{
	}

	public AudioClip cha(int a)
	{
		return null;
	}

	public int chb(Vector3 a, float b, LayerMask c)
	{
		return 0;
	}

	public AudioClip mej(int a)
	{
		return null;
	}

	[SpecialName]
	[CompilerGenerated]
	public static fy iuq()
	{
		return null;
	}

	private int chd(Collider a)
	{
		return 0;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	private void nwu()
	{
	}

	private void ebw(bool a, bool b, ref bool c, ref float d, Transform e, AudioSource f)
	{
	}

	private Collider hdc(Vector3 a, float b, LayerMask c)
	{
		return null;
	}

	private void cgz(bool a, bool b, ref bool c, ref float d, Transform e, AudioSource f)
	{
	}

	public static AudioSource inz(Transform a)
	{
		return null;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void frf(fy a)
	{
	}

	private void hvl()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void dtn(fy a)
	{
	}

	private int csv(Collider a)
	{
		return 0;
	}

	private void gtc()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void cdf(fy a)
	{
	}

	private void doi(bool a, bool b, ref bool c, ref float d, Transform e, AudioSource f)
	{
	}

	private Collider chc(Vector3 a, float b, LayerMask c)
	{
		return null;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void dtf(fy a)
	{
	}

	public AudioClip hba(int a)
	{
		return null;
	}

	public AudioClip gvd(int a)
	{
		return null;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
	}

	private Collider gnr(Vector3 a, float b, LayerMask c)
	{
		return null;
	}

	private int byj(Collider a)
	{
		return 0;
	}

	public static AudioSource cgy(Transform a)
	{
		return null;
	}

	[SpecialName]
	[CompilerGenerated]
	public static fy czz()
	{
		return null;
	}

	private int nst(Collider a)
	{
		return 0;
	}
}
