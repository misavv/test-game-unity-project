using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GorillaLocomotion;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

public class cm : MonoBehaviour
{
	[Header("when")]
	[Tooltip("seconds between feeding times, random (min, max)")]
	public Vector2 every;

	[Tooltip("need this many players in lobby")]
	[Min(1f)]
	public int minPlayers;

	[Tooltip("seconds to bring flesh to plate")]
	public float timer;

	[Tooltip("flesh appear this far from plate, meter (if plate have no Flesh Areas / Flesh Spots)")]
	public Vector2 fleshDistance;

	[Tooltip("everybody hear when flesh appear, 2d")]
	public AudioClip startSound;

	[Range(0f, 1f)]
	public float startVolume;

	[Tooltip("loop for everybody while timer go, 2d. empty = nothing")]
	public AudioClip timerLoop;

	[Range(0f, 1f)]
	public float timerVolume;

	[Header("baby")]
	[Tooltip("animator on your model that play Run/Fed/Idle. its controller get turned off on baby (we play clips ourself, synced). empty = first animator in children")]
	public Animator animator;

	[Tooltip("sprint animation, loop")]
	public AnimationClip run;

	[Tooltip("eating animation, play once. food gone when it end")]
	public AnimationClip fed;

	[Tooltip("stand animation, loop. when he look at you")]
	public AnimationClip idle;

	[Tooltip("meter per second")]
	public float runSpeed;

	[Tooltip("run animation look right at this speed")]
	public float runAnimSpeed;

	[Tooltip("eat seconds if no Fed animation")]
	public float fedTime;

	[Tooltip("3d steps when he sprint, random one")]
	public AudioClip[] steps;

	[Range(0f, 1f)]
	public float stepVolume;

	[Tooltip("one step every this many meter")]
	public float stepEvery;

	[Tooltip("steps and eating heard this far, meter")]
	public float soundDistance;

	[Tooltip("3d sound when he eat")]
	public AudioClip eatSound;

	[Range(0f, 1f)]
	public float eatVolume;

	[Header("empty plate")]
	[Tooltip("seconds he look at plate (empty...)")]
	public float findOut;

	[Tooltip("seconds from coming to plate to end of world. he look at you")]
	public float lookTime;

	[Tooltip("seconds until game crash")]
	[Header("end of the world")]
	public float endTime;

	[Tooltip("loop, 2d")]
	public AudioClip alarm;

	[Range(0f, 1f)]
	public float alarmVolume;

	[Tooltip("siren red -> black -> red, times per second")]
	public float sirenSpeed;

	[ColorUsage(false, true)]
	public Color sirenRed;

	[ColorUsage(false, true)]
	public Color sirenBlack;

	[Tooltip("meshes get random one of this, color white")]
	public Texture[] corruptTextures;

	[Tooltip("meshes corrupted per second (start, end)")]
	public Vector2 corruptRate;

	[Tooltip("glitches per second (start, end)")]
	public Vector2 glitchRate;

	[Tooltip("mimics per second (start, end). they only stare")]
	public Vector2 mimicRate;

	[Tooltip("tutors per second (start, end). dont kill, just stand")]
	public Vector2 tutorRate;

	[Tooltip("game freeze this long before it close, seconds. like real crash")]
	public float crashFreeze;

	[Tooltip("on = REAL crash in build (ForceCrash). off = game just close. editor = stop play always")]
	public bool realCrash;

	private Flesh dbd;

	private bw dbe;

	private Svyaz.Realtime dbf;

	private List<Vector3> dbg;

	private float[] dbh;

	private float dbi;

	private float dbj;

	private float dbk;

	private float dbl;

	private double dbm;

	private bool dbn;

	private bool dbo;

	private bool dbp;

	private Vector3 dbq;

	private AudioSource dbr;

	private Renderer[] dbs;

	private Transform dbt;

	private PlayableGraph dbu;

	private AnimationMixerPlayable dbv;

	private readonly AnimationClipPlayable[] dbw;

	public float etx => yu();

	private void ghf(Vector3 a, float b)
	{
	}

	[SpecialName]
	public float gdt()
	{
		return 0f;
	}

	public float yv(float a)
	{
		return 0f;
	}

	public cm tr(Flesh a, bw b, List<Vector3> c, bool d, double e)
	{
		return null;
	}

	[SpecialName]
	public float oom()
	{
		return 0f;
	}

	private void OnDrawGizmosSelected()
	{
	}

	public float yt(float a)
	{
		return 0f;
	}

	public float nwz(float a)
	{
		return 0f;
	}

	private void yy(float a, bool b, float c)
	{
	}

	public cm gui(Flesh a, bw b, List<Vector3> c, bool d, double e)
	{
		return null;
	}

	private void lnr(float a, bool b, float c)
	{
	}

	private void ihm(float a, bool b, float c)
	{
	}

	[SpecialName]
	public float lgm()
	{
		return 0f;
	}

	private void zd(Animator a)
	{
	}

	private void Update()
	{
	}

	[SpecialName]
	public float oe()
	{
		return 0f;
	}

	private void ez(Quaternion a, float b)
	{
	}

	public float bgt(float a)
	{
		return 0f;
	}

	public float kxq(float a)
	{
		return 0f;
	}

	private void caj()
	{
	}

	private void zb(bool a)
	{
	}

	private void OnDestroy()
	{
	}

	public cm gjm(Flesh a, bw b, List<Vector3> c, bool d, double e)
	{
		return null;
	}

	private void ze()
	{
	}

	private void di(Quaternion a, float b)
	{
	}

	private void zc(int a, float b, float c)
	{
	}

	public float nog(float a)
	{
		return 0f;
	}

	private void ixx()
	{
	}

	private void lkk(Flesh a, bw b, List<Vector3> c, bool d, double e)
	{
	}

	private void yx(Flesh a, bw b, List<Vector3> c, bool d, double e)
	{
	}

	private void za(Quaternion a, float b)
	{
	}

	public float yu()
	{
		return 0f;
	}

	private void yz(Vector3 a, float b)
	{
	}

	private void itu(float a, bool b, float c)
	{
	}

	private void lsf(Quaternion a, float b)
	{
	}

	public float lba(float a)
	{
		return 0f;
	}

	public cm yw(Flesh a, bw b, List<Vector3> c, bool d, double e)
	{
		return null;
	}

	private void xj()
	{
	}

	private void mfj(Quaternion a, float b)
	{
	}

	public cm sa(Flesh a, bw b, List<Vector3> c, bool d, double e)
	{
		return null;
	}
}
