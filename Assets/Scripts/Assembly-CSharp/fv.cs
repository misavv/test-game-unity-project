using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

[RequireComponent(typeof(bm))]
public class fv : bg<fw>
{
	private static fv ejz__BackingField;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("texture on body of tagged monkey. color go white (1) so texture look like it is. empty = just white")]
	public Texture taggedTexture;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0f)]
	[Tooltip("how close your hand must be to his body or head, meter")]
	public float tagRadius;

	[Tooltip("seconds wait after everybody tagged, then new tagger")]
	[Min(0f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float restartDelay;

	[Min(0f)]
	[Tooltip("seconds wait when second player come, before first round")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float startDelay;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("somebody get tagged. 3d on him, normal loud if it is you")]
	[Header("Sounds")]
	public AudioClip tagSound;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("everybody tagged, round over")]
	public AudioClip roundEndSound;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("new tagger picked, round start. empty = no sound")]
	public AudioClip roundStartSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float volume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	[Tooltip("chance (0-1) that tagged player get replaced by mimic. he fly back to spawn, mimic play tag in his place. need 2+ real players, one mimic at a time")]
	[Header("Mimic")]
	public float mimicChance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("seconds mimic play before he vanish. random between x and y")]
	public Vector2 mimicLife;

	[Min(0f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("when mimic vanish, hangman come for this many random players")]
	public int hangmanPlayers;

	[Tooltip("mimic prefab name. must be in a Resources folder")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string mimicPrefab;

	[Tooltip("face texture the real player get when mimic replace him. everybody see it. empty = no change")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Texture replacedFace;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0f)]
	[Tooltip("how long he have that face, seconds")]
	public float faceTime;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(1f)]
	[Tooltip("player fall in DeathZone: mimic stand in his place this many seconds, with Replaced Face")]
	public float deathMimicLife;

	[Tooltip("only 1 player in lobby: mimic come by himself after this many seconds alone. random between x and y. 0,0 = never. he dont leave until you tag him or he tag you, then he live Mimic Life like normal")]
	[Header("Lonely Mimic")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 loneMimicAfter;

	[Tooltip("he spawn this far from you, meter. min, max. try behind you first")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector2 loneMimicDistance;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("his chance to turn tutor = normal chance x this. .5 = 2 times less")]
	public float loneTutorChance;

	private const int eka = default(int);

	private const int ekb = default(int);

	private const int ekc = default(int);

	private RealtimeAvatarManager ekd;

	private AudioSource eke;

	private readonly Dictionary<int, fk> ekf;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static readonly Dictionary<int, fk> Extra;

	private readonly List<int> ekg;

	private readonly List<int> ekh;

	private int eki;

	private int ekj;

	private float ekk;

	private string ekl;

	private string ekm;

	private float ekn;

	private readonly Dictionary<int, float> eko;

	private float ekp__BackingField;

	private int ekq__BackingField;

	public static fv ejz
	{
		get
		{
			return cel();
		}
		private set
		{
			cem(value);
		}
	}

	public IReadOnlyDictionary<int, fk> ezd => cen();

	public int eze => ceo();

	public float ekp
	{
		get
		{
			return cep();
		}
		private set
		{
			ceq(value);
		}
	}

	public int ekq
	{
		get
		{
			return ces();
		}
		set
		{
			cet(value);
		}
	}

	public bool ezf => ceu();

	public string ezg
	{
		get
		{
			return cew();
		}
		set
		{
			cex(value);
		}
	}

	public string ezh
	{
		get
		{
			return cey();
		}
		set
		{
			cez(value);
		}
	}

	[SpecialName]
	public int nnt()
	{
		return 0;
	}

	private void msh(int a, fc b, Vector3 c, float d, Vector3 e, Vector3 f, int g, int h)
	{
	}

	public int ces()
	{
		return 0;
	}

	[SpecialName]
	[CompilerGenerated]
	public float mzx()
	{
		return 0f;
	}

	protected virtual void mp(fw a, fw b)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	private void njc()
	{
	}

	[SpecialName]
	public bool hfk()
	{
		return false;
	}

	private bool cfn(int a)
	{
		return false;
	}

	public IReadOnlyDictionary<int, fk> cen()
	{
		return null;
	}

	private void fpv(int a)
	{
	}

	[SpecialName]
	public int ctd()
	{
		return 0;
	}

	public static bool cfh(gc a, Vector2 b, out Vector3 c)
	{
		c = default;
		return false;
	}

	private void hub(int a)
	{
	}

	public bool gqj(int a)
	{
		return false;
	}

	protected override void os(fw a, fw b)
	{
	}

	private bool eey(int a, fk b, int c, int d)
	{
		return false;
	}

	public bool cfa(int a)
	{
		return false;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	public void cfk(Vector3 a, float b, int c, bool d)
	{
	}

	[SpecialName]
	public string lzl()
	{
		return null;
	}

	private void gbs(int a, int b)
	{
	}

	private void kps()
	{
	}

	private void gnj(int a)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public void gxu(int a)
	{
	}

	[SpecialName]
	public void gyq(string a)
	{
	}

	public static void cfi()
	{
	}

	private void cfl(int a)
	{
	}

	[SpecialName]
	public void bey(string a)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public void bjv(int a)
	{
	}

	private void cfm(int a)
	{
	}

	private bool cfc(int a, fk b, int c, int d)
	{
		return false;
	}

	private void baw(fk a, bool b)
	{
	}

	public void cez(string a)
	{
	}

	public float cep()
	{
		return 0f;
	}

	private void cfd(int a, fc b, Vector3 c, Vector3 d, int e, int f)
	{
	}

	private void mve()
	{
	}

	private void fun(int a, fc b, Vector3 c, Vector3 d, int e, int f)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	private static void nwv(fv a)
	{
	}

	private void dnq()
	{
	}

	private void iib(int a)
	{
	}

	[SpecialName]
	public bool lgz()
	{
		return false;
	}

	private void cfb(int a, fc b, Vector3 c, float d, Vector3 e, Vector3 f, int g, int h)
	{
	}

	private void cff(int a)
	{
	}

	public float icg(int a)
	{
		return 0f;
	}

	private void hdo(int a, fc b, Vector3 c, float d, Vector3 e, Vector3 f, int g, int h)
	{
	}

	private void cqc()
	{
	}

	[SpecialName]
	public IReadOnlyDictionary<int, fk> ngp()
	{
		return null;
	}

	[SpecialName]
	[CompilerGenerated]
	public int lpi()
	{
		return 0;
	}

	[SpecialName]
	public string jyh()
	{
		return null;
	}

	private void ltp(AudioClip a)
	{
	}

	protected virtual void bkx(fw a, fw b)
	{
	}

	public void cex(string a)
	{
	}

	private void ceq(float a)
	{
	}

	[SpecialName]
	public void ila(string a)
	{
	}

	public void olk()
	{
	}

	private void gme(int a, fc b, Vector3 c, float d, Vector3 e, Vector3 f, int g, int h)
	{
	}

	[SpecialName]
	public void cob(string a)
	{
	}

	private bool ipz(float a)
	{
		return false;
	}

	public void cev()
	{
	}

	public float jow(int a)
	{
		return 0f;
	}

	private void knj(int a)
	{
	}

	private void gjr()
	{
	}

	private void kmg(int a)
	{
	}

	private void cfo(int a, int b)
	{
	}

	private void cfq(int a)
	{
	}

	[SpecialName]
	public void mxa(string a)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
	}

	[SpecialName]
	public string exr()
	{
		return null;
	}

	private void biq(int a)
	{
	}

	[SpecialName]
	public string ewn()
	{
		return null;
	}

	private void rd()
	{
	}

	private void cfg()
	{
	}

	public bool gzb(int a)
	{
		return false;
	}

	public void cfj()
	{
	}

	private void lvw(int a)
	{
	}

	private bool cfe(int a, Vector3 b, float c, Vector3 d, Vector3 e, int f, int g)
	{
		return false;
	}

	public static void enw()
	{
	}

	private void cfs(fk a, bool b)
	{
	}

	public float cer(int a)
	{
		return 0f;
	}

	private bool cly(int a)
	{
		return false;
	}

	public static void jwa()
	{
	}

	public string cew()
	{
		return null;
	}

	public bool ceu()
	{
		return false;
	}

	private static void cem(fv a)
	{
	}

	private void hyj()
	{
	}

	[SpecialName]
	public void lr(string a)
	{
	}

	private void heh(int a)
	{
	}

	[SpecialName]
	public IReadOnlyDictionary<int, fk> lgx()
	{
		return null;
	}

	public int ceo()
	{
		return 0;
	}

	public float dzc(int a)
	{
		return 0f;
	}

	public static fv cel()
	{
		return null;
	}

	private void hjj(int a, fc b, Vector3 c, float d, Vector3 e, Vector3 f, int g, int h)
	{
	}

	private bool cfp(float a)
	{
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	public float cnf()
	{
		return 0f;
	}

	public void gol()
	{
	}

	public void elz()
	{
	}

	private void eop()
	{
	}

	private void dfs(int a)
	{
	}

	private void gju(int a)
	{
	}

	private void lrk(int a)
	{
	}

	public void gwz()
	{
	}

	private bool hnx(int a, Vector3 b, float c, Vector3 d, Vector3 e, int f, int g)
	{
		return false;
	}

	private bool ogq(int a)
	{
		return false;
	}

	private void sx()
	{
	}

	[SpecialName]
	public void gwu(string a)
	{
	}

	private void dgo(int a, int b)
	{
	}

	private bool jwv(int a, Vector3 b, float c, Vector3 d, Vector3 e, int f, int g)
	{
		return false;
	}

	private bool hki(float a)
	{
		return false;
	}

	private void ehq(AudioClip a)
	{
	}

	private void cfr(AudioClip a)
	{
	}

	private void nww(int a)
	{
	}

	public string cey()
	{
		return null;
	}

	public void cet(int a)
	{
	}

	private void mgs(AudioClip a)
	{
	}

	private void mu(int a)
	{
	}

	private void oph(AudioClip a)
	{
	}

	[SpecialName]
	[CompilerGenerated]
	public void ua(int a)
	{
	}

	private void gtk(int a)
	{
	}

	private void lms(fk a, bool b)
	{
	}
}
