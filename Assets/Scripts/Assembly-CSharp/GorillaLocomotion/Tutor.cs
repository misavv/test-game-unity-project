using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace GorillaLocomotion
{
	[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
	[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
	public class Tutor : MonoBehaviour
	{
		private const int dfz = default(int);

		private const int dga = default(int);

		private const int dgb = default(int);

		[Tooltip("mimic roll every this many seconds")]
		[Header("Mimic Turn Into Tutor")]
		[Min(0.1f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float rollEvery;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("chance each roll when nobody talk near him (0-1). 0.02 = 2%")]
		[Range(0f, 1f)]
		public float chance;

		[Tooltip("he hear players' microphone this far (meter). closer = he hear better")]
		[Min(0.1f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float hearDistance;

		[Tooltip("voice this loud (0-1, same as mouth) = full loud. quieter talk count less")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Range(0.01f, 1f)]
		public float loudVoice;

		[Range(0f, 1f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("extra chance each roll if somebody was loud near him the WHOLE roll (0-1). talk half the time = half of this")]
		public float loudChance;

		[Header("Animation")]
		[Tooltip("animation when stand")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AnimationClip idle;

		[Tooltip("animation when run")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AnimationClip run;

		[Tooltip("run animation look right at this speed m/s. faster = play faster")]
		[Min(0.1f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float runAnimSpeed;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("hunting speed m/s")]
		[Header("Move")]
		public float runSpeed;

		[Tooltip("nobody to hunt - he walk around this speed")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float roamSpeed;

		[Tooltip("charge speed m/s")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float chargeSpeed;

		[Tooltip("m/s². super high = full speed instant")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float acceleration;

		[Tooltip("turn degree per second")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float turnSpeed;

		[Tooltip("his body size for path, meter")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float height;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float radius;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("biggest step up he walk")]
		public float stepHeight;

		[Tooltip("biggest drop he jump down")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float maxDrop;

		[Min(0.3f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("path grid cell, meter. small = fit tight places, slower to build. set before play")]
		public float cell;

		[Tooltip("what is ground and wall. no put Player layer here")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public LayerMask blockers;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("draw path grid in Scene view while Play")]
		public bool showPathGrid;

		[Tooltip("can see you this far")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Header("Attack")]
		public float sightRange;

		[Tooltip("seconds he stare before charge")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float stareTime;

		[Tooltip("charging + this close + see you = fly straight at your face, even up")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float lungeDistance;

		[Tooltip("charge not catch in this many sec -> stare again")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float chargeTime;

		[Tooltip("your head this close to his body = caught")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float catchDistance;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("after he catch you he ignore you this long, hunt others")]
		public float forgetTime;

		[Tooltip("chance he vanish after catching someone (0-1)")]
		[Range(0f, 1f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float leaveChance;

		[Tooltip("chance caught player go to spawn. rest get black screen")]
		[Range(0f, 1f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float respawnChance;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float blackoutTime;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public string blackoutText;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("empty = built in font")]
		public Font blackoutFont;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Color blackoutColor;

		[Tooltip("caught player leave t-pose playermodel where he got caught, with this face texture. empty = his normal face")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Texture caughtFace;

		[Tooltip("how long t-pose playermodel stay, seconds. 0 = none")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float caughtBodyLife;

		[Header("Sound")]
		[Tooltip("2D. only the player he charge at hear it")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AudioClip[] screams;

		[Range(0f, 1f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float screamVolume;

		[Tooltip("3D steps, random one each step")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AudioClip[] steps;

		[Range(0f, 1f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float stepVolume;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Min(0.05f)]
		[Tooltip("seconds between steps when he go Run Speed. faster = more often, slower = less")]
		public float stepInterval;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("3D step sound hear this far")]
		public float stepDistance;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("2D loop. everybody hear it all time tutor is on map")]
		public AudioClip loop;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Range(0f, 1f)]
		public float loopVolume;

		private static Tutor dgc__BackingField;

		private fl dgd;

		private global::Svyaz.RealtimeAvatarManager dge;

		private Vector3 dgf;

		private Vector3 dgg;

		private float dgh;

		private float dgi;

		private float dgj;

		private float dgk;

		private float dgl;

		private float dgm;

		private Vector3 dgn;

		private float dgo;

		private int dgp;

		private int dgq;

		private readonly List<Vector3> dgr;

		private int dgs;

		private bool dgt;

		private readonly Dictionary<int, float> dgu;

		private Transform dgv;

		private PlayableGraph dgw;

		private AnimationMixerPlayable dgx;

		private AnimationClipPlayable dgy;

		private AnimationClipPlayable dgz;

		private AudioSource dha;

		private AudioSource dhb;

		private AudioSource dhc;

		private Vector3 dhd;

		private float dhe;

		private float dhf;

		private int dhg;

		private int dhh;

		private const float dhi = default(float);

		private static readonly RaycastHit[] dhj;

		public static Tutor dgc
		{
			get
			{
				return bdl();
			}
			private set
			{
				bdm(value);
			}
		}

		private Vector3 eus => bdw();

		private void ehw()
		{
		}

		private void fcl(float a)
		{
		}

		private static float bec(Vector3 a)
		{
			return 0f;
		}

		private RealtimeAvatar bdv(out int a)
		{
			a = default;
			return null;
		}

		private static AudioSource dxn(GameObject a, float b)
		{
			return null;
		}

		private void dxr()
		{
		}

		private void gpg(Vector3 dir, float dt)
		{
		}

		private Vector3 kyw(Vector3 a, Vector3 b, float c, ref Vector3 d)
		{
			return default;
		}

		private void bgi(Vector3 a, float b)
		{
		}

		private void nva(fo a)
		{
		}

		private void hax(int a)
		{
		}

		private bool ipy(RealtimeAvatar a)
		{
			return false;
		}

		private void bdr(int a)
		{
		}

		[SpecialName]
		private Vector3 iok()
		{
			return default;
		}

		private bool bdx(RealtimeAvatar a)
		{
			return false;
		}

		private Vector3 beg(Vector3 a, Vector3 b, float c, ref Vector3 d)
		{
			return default;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDestroy()
		{
		}

		private void bea(Vector3 a, float b, float c)
		{
		}

		private void gzy()
		{
		}

		private void jag()
		{
		}

		private void fsj()
		{
		}

		private void bee(float a)
		{
		}

		private Vector3 bdw()
		{
			return default;
		}

		private void beo(int a)
		{
		}

		private void nbs()
		{
		}

		public static Tutor bdl()
		{
			return null;
		}

		private void jnc(fo a, int b)
		{
		}

		private void bek()
		{
		}

		private bool ntm(RealtimeAvatar a)
		{
			return false;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void bgb(Tutor a)
		{
		}

		private void bed(Vector3 a, float b, float c)
		{
		}

		private void kjf(float a)
		{
		}

		private void feb(fo a)
		{
		}

		private void bxx()
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void LateUpdate()
		{
		}

		private static void beq(AnimationClipPlayable a)
		{
		}

		private void eso()
		{
		}

		private bool ngm(Vector3 a)
		{
			return false;
		}

		[SpecialName]
		[CompilerGenerated]
		public static Tutor jvo()
		{
			return null;
		}

		private void bds(fo a)
		{
		}

		private void bei(float a, float b)
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
		}

		private void beb(float a)
		{
		}

		private void ohj(int a)
		{
		}

		private void bdz(fo a, int b)
		{
		}

		private RealtimeAvatar bdt(int a)
		{
			return null;
		}

		private void bdp()
		{
		}

		private static AudioSource ewi(GameObject a, float b)
		{
			return null;
		}

		private void bdy(fo a)
		{
		}

		private static AudioSource nsi(GameObject a, float b)
		{
			return null;
		}

		private static AudioSource mfo(GameObject a, float b)
		{
			return null;
		}

		private void bdq(fo a)
		{
		}

		private void lcq(fo a)
		{
		}

		private void fmv()
		{
		}

		private void ivw(int a)
		{
		}

		private void mzn()
		{
		}

		private static float eux(Vector3 a)
		{
			return 0f;
		}

		private Vector3 izw(Vector3 a, Vector3 b, float c, ref Vector3 d)
		{
			return default;
		}

		private void eqt(fo a)
		{
		}

		private void mes()
		{
		}

		private void loh(int a)
		{
		}

		private RealtimeAvatar eab(int a)
		{
			return null;
		}

		public void bdn(fl a)
		{
		}

		private void dcb(Vector3 a, float b, float c)
		{
		}

		private RealtimeAvatar jce(out int a)
		{
			a = default;
			return null;
		}

		private bool imi(int a)
		{
			return false;
		}

		private void hil(float a)
		{
		}

		private bool bem(Vector3 a, float b, out float c)
		{
			c = default;
			return false;
		}

		private bool js(RealtimeAvatar a)
		{
			return false;
		}

		[SpecialName]
		private Vector3 bwj()
		{
			return default;
		}

		private RealtimeAvatar ot(int a)
		{
			return null;
		}

		[SpecialName]
		private Vector3 ln()
		{
			return default;
		}

		[SpecialName]
		[CompilerGenerated]
		public static Tutor kqb()
		{
			return null;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDrawGizmosSelected()
		{
		}

		private static void bdm(Tutor a)
		{
		}

		private bool beh(Vector3 a)
		{
			return false;
		}

		private void ijk(fo a)
		{
		}

		private void edv(fo a)
		{
		}

		private void obn(fo a)
		{
		}

		[NotObfuscatedCause("Because the method might be a method called through reflection.")]
		private void Face(Vector3 dir, float dt)
		{
		}

		private void nye(Vector3 dir, float dt)
		{
		}

		private void hfx(Vector3 a, float b)
		{
		}

		private void cjg(Vector3 a, float b, float c)
		{
		}

		private void llk(fo a)
		{
		}

		private static float bat(Vector3 a)
		{
			return 0f;
		}

		private bool mt(Vector3 a)
		{
			return false;
		}

		private void lqr(Vector3 dir, float dt)
		{
		}

		private void isk()
		{
		}

		private void mzs(Vector3 a, float b, float c)
		{
		}

		private void jgb()
		{
		}

		private void gho()
		{
		}

		private void kwx(Vector3 a, float b, float c)
		{
		}

		private Vector3 clf(Vector3 a, Vector3 b, float c, ref Vector3 d)
		{
			return default;
		}

		private void bel(Vector3 a, float b)
		{
		}

		private bool bdf(int a)
		{
			return false;
		}

		private void bep()
		{
		}

		private void lyi(Vector3 a, float b)
		{
		}

		private void nic(fo a)
		{
		}

		private void zo()
		{
		}

		[SpecialName]
		private Vector3 moa()
		{
			return default;
		}

		private bool bdu(int a)
		{
			return false;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void dda(Tutor a)
		{
		}

		private void bej()
		{
		}

		private void bef(Vector3 a, float b)
		{
		}

		private void ben(fo a)
		{
		}

		private void iek()
		{
		}

		private void nii(Vector3 a, float b, float c)
		{
		}

		private void luy()
		{
		}

		private void noz(fo a)
		{
		}

		private void jpv()
		{
		}

		private void cbk(fo a)
		{
		}

		private Vector3 hih(Vector3 a, Vector3 b, float c, ref Vector3 d)
		{
			return default;
		}

		private static AudioSource bdo(GameObject a, float b)
		{
			return null;
		}

		private RealtimeAvatar dkx(int a)
		{
			return null;
		}

		private RealtimeAvatar bkk(int a)
		{
			return null;
		}

		private bool ldn(Vector3 a)
		{
			return false;
		}
	}
}
