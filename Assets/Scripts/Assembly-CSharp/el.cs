using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(bm))]
public class el : bg<em>
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ej
	{
		public string dub;

		internal void bph()
		{
		}

		internal void jei()
		{
		}

		internal void lgc()
		{
		}

		internal void kyp()
		{
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ek : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int duc;

		private object dud;

		public el due;

		private GameObject duf;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return bpj();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return bpl();
			}
		}

		[DebuggerHidden]
		private void bou()
		{
		}

		[DebuggerHidden]
		private void ibh()
		{
		}

		[DebuggerHidden]
		private void bds()
		{
		}

		[DebuggerHidden]
		private object bpj()
		{
			return null;
		}

		[DebuggerHidden]
		private void bpi()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bpi
			this.bpi();
		}

		[DebuggerHidden]
		private void bpk()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bpk
			this.bpk();
		}

		[SpecialName]
		[DebuggerHidden]
		private object cry()
		{
			return null;
		}

		[DebuggerHidden]
		private object bpl()
		{
			return null;
		}

		[DebuggerHidden]
		public ek(int a)
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object kpd()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object tl()
		{
			return null;
		}

		[DebuggerHidden]
		private void iwk()
		{
		}

		[DebuggerHidden]
		private void gcz()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object mbk()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object jsd()
		{
			return null;
		}

		private bool kyw()
		{
			return false;
		}

		[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static el Instance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("how many second between feast. random x to y")]
	[Header("feast when")]
	public Vector2 every;

	[Tooltip("he kill this much = feast over. not enough people = less")]
	[Min(1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public int killsToEnd;

	[Tooltip("he dont kill this long (second) = game crash and he go to lair of тихо")]
	[Min(1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float lairAfter;

	[Tooltip("lair scene name. empty = take from тихо (Resources/Tiho). must be in Build Settings")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public string lairScene;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("knife prefab. NO collider on him or eater climb on own knife")]
	[Header("knife (everybody see)")]
	public GameObject knifePrefab;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("knife in right hand. off = left")]
	public bool rightHand;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("move knife in hand until it look good")]
	public Vector3 knifeLocalPosition;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 knifeLocalEuler;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Vector3 knifeLocalScale;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0f)]
	[Tooltip("hand this close to body = dead, meter")]
	public float knifeReach;

	[Tooltip("second wait after kill. so 1 swing = 1 kill not 50")]
	[Min(0.1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float killCooldown;

	[Header("eater see (only him)")]
	[Tooltip("food pictures. every player become one. empty = players look normal")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Sprite[] foods;

	[Tooltip("how tall food is, meter")]
	[Min(0.1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float foodSize;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("screen color")]
	public Color tint;

	[Range(0f, 1f)]
	[Tooltip("how much color when max")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxTint;

	[Tooltip("second until color and music is max")]
	[Min(0.5f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float rampTime;

	[Tooltip("music get louder slow. empty = no music")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip music;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float maxMusicVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Header("FEAST text (only him)")]
	public string feastText;

	[Tooltip("empty = default font")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Font feastFont;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Color feastColor;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("FEAST come every x-y second. more fast when he dont kill")]
	public Vector2 flashEvery;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0.02f)]
	[Tooltip("how long FEAST stay, second")]
	public float flashTime;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0.5f)]
	[Tooltip("meter in front of your eyes. far = easy to read with two eyes (close = double vision)")]
	public float feastDistance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("how tall the letters are at that distance, meter")]
	[Min(0.05f)]
	public float feastHeight;

	[Tooltip("play every time FEAST flash. only eater hear, 2d. empty = nothing")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip flashSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float flashVolume;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("chance eater see stinger when he kill")]
	[Range(0f, 1f)]
	[Header("kill")]
	public float stingerChance;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("picture eater see. empty = nothing")]
	public Sprite stingerImage;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip stingerSound;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("how long picture stay, second")]
	[Min(0.05f)]
	public float stingerTime;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("everybody hear this on dead guy, 3d. empty = nothing")]
	public AudioClip killSound;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Range(0f, 1f)]
	public float killVolume;

	[Header("fake crash")]
	[Tooltip("broken sound when crash. empty = nothing")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public AudioClip crashSound;

	[Range(0f, 1f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float crashVolume;

	[Min(0.1f)]
	[Tooltip("dead guy crash this long then respawn, second")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float victimCrash;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Min(0.1f)]
	[Tooltip("eater crash this long then lair, second")]
	public float lairCrash;

	private RealtimeAvatarManager dug;

	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is a special name.")]
	private float next;

	private int duh;

	private string dui;

	private GameObject duj;

	private int duk;

	private bool dul;

	private bool dum;

	private bool dun;

	private float duo;

	private float dup;

	private float duq;

	private float dur;

	private float dus;

	private GameObject dut;

	private Image duu;

	private TextMesh duv;

	private Renderer duw;

	private Material dux;

	private AudioSource duy;

	private Dictionary<int, GameObject> duz;

	private Dictionary<int, List<Renderer>> dva;

	private Dictionary<int, float> dvb;

	private void gzx()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Awake()
	{
	}

	private void mim()
	{
	}

	private void bpm(int a)
	{
	}

	private static bool bpp(int a)
	{
		return false;
	}

	private void bps()
	{
	}

	private void hfy(AudioClip a, Vector3 b, float c, float d)
	{
	}

	private void gdj()
	{
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void Mute(bool on)
	{
	}

	private void bpn()
	{
	}

	private void lgi()
	{
	}

	private void jrr()
	{
	}

	[IteratorStateMachine(typeof(ek))]
	private IEnumerator bpt()
	{
		return null;
	}

	private static bool euk(int a)
	{
		return false;
	}

	private void bpo(int a, GameObject b, Vector3 c, Transform d)
	{
	}

	public static void bpx()
	{
	}

	[IteratorStateMachine(typeof(ek))]
	private IEnumerator hcj()
	{
		return null;
	}

	private void fur()
	{
	}

	[IteratorStateMachine(typeof(ek))]
	private IEnumerator lrv()
	{
		return null;
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private void Eat(int me)
	{
	}

	private void exp(int me)
	{
	}

	private void ktv()
	{
	}

	private void jt()
	{
	}

	private void bbl()
	{
	}

	private void cpr()
	{
	}

	private void juw()
	{
	}

	private void bnj()
	{
	}

	private void bpq()
	{
	}

	public static void jwm()
	{
	}

	private static bool bnk(int a)
	{
		return false;
	}

	private static bool epl(int a)
	{
		return false;
	}

	public static void fkx()
	{
	}

	private static GameObject loe(string a, Camera b, int c, float d = 0f)
	{
		return null;
	}

	private static GameObject bpv(string a, Camera b, int c, float d = 0f)
	{
		return null;
	}

	public static void ddj()
	{
	}

	private void bpr()
	{
	}

	protected override void os(em a, em b)
	{
	}

	private void mra(int me)
	{
	}

	private void bpu(AudioClip a, Vector3 b, float c, float d)
	{
	}

	private void oin()
	{
	}

	private void iiu()
	{
	}

	private void cuf(int a, GameObject b, Vector3 c, Transform d)
	{
	}

	private void bcn(AudioClip a, Vector3 b, float c, float d)
	{
	}

	private static GameObject njz(Transform a)
	{
		return null;
	}

	private void gji(AudioClip a, Vector3 b, float c, float d)
	{
	}

	private static GameObject nko(string a, Camera b, int c, float d = 0f)
	{
		return null;
	}

	private void okv(int me)
	{
	}

	[IteratorStateMachine(typeof(ek))]
	private IEnumerator jbo()
	{
		return null;
	}

	private void hqj(AudioClip a, Vector3 b, float c, float d)
	{
	}

	private static bool hmw(int a)
	{
		return false;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private static GameObject bpw(Transform a)
	{
		return null;
	}

	[IteratorStateMachine(typeof(ek))]
	private IEnumerator wy()
	{
		return null;
	}

	public static void ctm()
	{
	}

	private void nea()
	{
	}

	private static GameObject fla(string a, Camera b, int c, float d = 0f)
	{
		return null;
	}
}
