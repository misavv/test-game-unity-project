using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.Events;

[DefaultExecutionOrder(1000)]
[RequireComponent(typeof(bm))]
public class dd : bg<de>
{
	[Header("puzzle")]
	[Tooltip("books in the RIGHT order, first = slot 1 (K N O W L E D G E)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Book[] books;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("places on shelf, same order. rotate each so a book stand right in it")]
	public Transform[] slots;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("let go of a book this close to a free place = it stand there, meter")]
	public float snapDistance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip placeSound;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float placeVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("all places full but wrong order. books stay, change them")]
	public AudioClip wrongSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float wrongVolume;

	[Tooltip("the only sound left, loops, everything else muted. not 3d")]
	[Header("solved (everybody in lobby)")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip drone;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float droneVolume;

	[Tooltip("every text in the map turn into this")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string solvedText;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("seconds from solved to new map")]
	[Min(0f)]
	public float delay;

	[Tooltip("everybody go here, all in one room. must be in File > Build Settings")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string scene;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("anything else you want when solved")]
	public UnityEvent onSolved;

	private static dd djw__BackingField;

	private Book[] djx;

	private string djy;

	private string djz;

	private int dka;

	private bool dkb;

	private bool dkc;

	private float dkd;

	private AudioSource dke;

	private readonly Dictionary<Object, string> dkf;

	public static dd djw
	{
		get
		{
			return bgq();
		}
		private set
		{
			bgr(value);
		}
	}

	public static bool evc => bgs();

	private bool evd => bgt();

	public static bool bgs()
	{
		return false;
	}

	private void bha()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void oce(dd a)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public static dd kem()
	{
		return null;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
	}

	public void fig(Book a)
	{
	}

	private void bgv(Book a, int b)
	{
	}

	public void bgw(Book a)
	{
	}

	private void bgx()
	{
	}

	private void hhd()
	{
	}

	public bool bgu(Book a)
	{
		return false;
	}

	[SpecialName]
	public static bool ifr()
	{
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	private static void bwx(dd a)
	{
	}

	private void ghj()
	{
	}

	private void kov()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private void bhd()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDrawGizmosSelected()
	{
	}

	private void jji()
	{
	}

	private void enr(Book a, int b)
	{
	}

	private void cox()
	{
	}

	private static void bgr(dd a)
	{
	}

	private void ibu(Component a, string b)
	{
	}

	private void bgy()
	{
	}

	private void igp(Book a, int b)
	{
	}

	private void bbr()
	{
	}

	private void fjj()
	{
	}

	private void ltt(Component a, string b)
	{
	}

	private void ddb()
	{
	}

	[SpecialName]
	private bool ceh()
	{
		return false;
	}

	private void nqa()
	{
	}

	private void dio()
	{
	}

	[SpecialName]
	public static bool kmq()
	{
		return false;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
	}

	private void niy()
	{
	}

	private void enh()
	{
	}

	private void bcc()
	{
	}

	public void emo(Book a)
	{
	}

	private void kvk()
	{
	}

	private void oal()
	{
	}

	private void ing()
	{
	}

	private void dhu()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public static dd sv()
	{
		return null;
	}

	private void juv()
	{
	}

	private void ljs()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void eak(dd a)
	{
	}

	private void ngf()
	{
	}

	private void ejo()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public static dd fsy()
	{
		return null;
	}

	public bool jte(Book a)
	{
		return false;
	}

	private void bhc()
	{
	}

	private void bgz()
	{
	}

	private void neg()
	{
	}

	private void bhb(Component a, string b)
	{
	}

	private void doo()
	{
	}

	public static dd bgq()
	{
		return null;
	}

	public void dgo(Book a)
	{
	}

	[SpecialName]
	public static bool dqh()
	{
		return false;
	}

	public void bim(Book a)
	{
	}

	[SpecialName]
	private bool jhy()
	{
		return false;
	}

	private void cvb()
	{
	}

	private bool bgt()
	{
		return false;
	}

	private void im(Component a, string b)
	{
	}

	private void bcl()
	{
	}

	private void ncy()
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public static dd lcp()
	{
		return null;
	}

	private void hjd()
	{
	}
}
