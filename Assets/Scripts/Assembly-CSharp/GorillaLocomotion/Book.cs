using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace GorillaLocomotion
{
	[DefaultExecutionOrder(100)]
	public class Book : MonoBehaviour
	{
		[Serializable]
		public class Hinge
		{
			[Tooltip("cover / half of the book. its pivot must be on the spine (make empty parent on spine if not)")]
			public Transform part;

			[Tooltip("turn around this axis, local of the part")]
			public Vector3 axis;

			[Tooltip("open angle, degrees. other hinge usually minus")]
			public float angle;
		}

		[Header("open")]
		public Hinge[] hinges;

		[Tooltip("seconds to open fully (same speed whole way)")]
		public float openTime;

		[Tooltip("seconds to close")]
		public float closeTime;

		public AudioClip openSound;

		public AudioClip closeSound;

		[Range(0f, 1f)]
		public float volume;

		public float hear;

		[Tooltip("hand this close (meter) + grip = grab")]
		[Header("hold")]
		public float grabDistance;

		[Tooltip("extra turn so open pages look at the face. play, hold it, change till its right")]
		public Vector3 faceTurn;

		[Tooltip("move from hand, meter, in book space (hand on edge not middle)")]
		public Vector3 holdOffset;

		[Tooltip("how fast it turn to face, bigger = snappier")]
		public float faceSpeed;

		[Tooltip("fall, meter per second per second")]
		[Header("drop")]
		public float gravity;

		[Tooltip("throw = hand speed x this")]
		public float throwPower;

		[Tooltip("max throw speed, meter per second")]
		public float maxSpeed;

		[Tooltip("size when it hit floor and walls, meter")]
		public float radius;

		[Tooltip("fall below this height (world y) = back to its place in scene")]
		public float resetY;

		[Tooltip("left somewhere else this many seconds = back to its place in scene. 0 = never")]
		[Min(0f)]
		public float respawnAfter;

		[Tooltip("colliders on book off in game (fake physics dont need them, hand dont climb on book)")]
		public bool offColliders;

		[Header("text")]
		[TextArea(4, 14)]
		public string leftPage;

		[TextArea(4, 14)]
		public string rightPage;

		public TextMesh leftText;

		public TextMesh rightText;

		[Tooltip("letters in one line, then next line. 0 = only where you press enter")]
		public int lineLength;

		public Color textColor;

		public static bool AllOpen;

		public static readonly List<Book> all;

		private static readonly Book[] djc;

		private bool djd__BackingField;

		private AudioSource dje;

		private Quaternion[] djf;

		private Quaternion djg;

		private Quaternion djh;

		private Vector3 dji;

		private Vector3 djj;

		private float djk;

		private float djl;

		private int djm;

		private bool djn;

		private bool djo;

		private bool djp;

		private bool djq;

		private bool djr;

		private readonly bool[] djs;

		private readonly bool[] djt;

		private readonly Vector3[] dju;

		private readonly Vector3[] djv;

		public bool djd
		{
			get
			{
				return bgc();
			}
			set
			{
				bgd(value);
			}
		}

		public bool eva => bge();

		public bool evb => bgf();

		private void mpk(TextMesh a, string b, bool c)
		{
		}

		private void cha()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void nov(bool a)
		{
		}

		private void lxt()
		{
		}

		private void bbd()
		{
		}

		private void jvd(float a)
		{
		}

		private void dpr(int a)
		{
		}

		[SpecialName]
		public bool gfa()
		{
			return false;
		}

		private void gmb()
		{
		}

		private static bool imb(int i)
		{
			return false;
		}

		private void dvn(float a)
		{
		}

		private void cap(float a)
		{
		}

		private void cd()
		{
		}

		private void cjj(TextMesh a, string b, bool c)
		{
		}

		private void fun(gc a)
		{
		}

		private void fvl()
		{
		}

		private void nhu(gc a)
		{
		}

		private static bool Grip(int i)
		{
			return false;
		}

		private static bool mnr(int i)
		{
			return false;
		}

		[SpecialName]
		[CompilerGenerated]
		public void fod(bool a)
		{
		}

		private void bgp(float a)
		{
		}

		private void OnDrawGizmosSelected()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void ilr(bool a)
		{
		}

		private void mtd()
		{
		}

		private void ixh(int a)
		{
		}

		public void eed(string a, string b)
		{
		}

		private void bgm(gc a)
		{
		}

		private void bgo(float a)
		{
		}

		private void kss(int a)
		{
		}

		private void cxp()
		{
		}

		[SpecialName]
		public bool min()
		{
			return false;
		}

		private void Update()
		{
		}

		public bool bgf()
		{
			return false;
		}

		private void inq()
		{
		}

		private void odk()
		{
		}

		private void bgj(int a)
		{
		}

		public bool bge()
		{
			return false;
		}

		private void onw()
		{
		}

		private static Transform feu(gc a, int b)
		{
			return null;
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)4)]
		private static void Clear()
		{
		}

		private void euv(TextMesh a, string b, bool c)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void dws(bool a)
		{
		}

		public void nyc(string a, string b)
		{
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)4)]
		private static void dcq()
		{
		}

		private static string ioy(string a, int b)
		{
			return null;
		}

		[SpecialName]
		public bool hmk()
		{
			return false;
		}

		[SpecialName]
		public bool les()
		{
			return false;
		}

		private static Transform qo(gc a, int b)
		{
			return null;
		}

		public void bgd(bool a)
		{
		}

		private static string bgi(string a, int b)
		{
			return null;
		}

		private static Transform cox(gc a, int b)
		{
			return null;
		}

		private void osq()
		{
		}

		public void vr(string a, string b)
		{
		}

		private void nfm(float a)
		{
		}

		private void hkd(float a)
		{
		}

		[SpecialName]
		public bool kcs()
		{
			return false;
		}

		private void dmd()
		{
		}

		private static Transform bgn(gc a, int b)
		{
			return null;
		}

		private void bgh(TextMesh a, string b, bool c)
		{
		}

		public void bgl()
		{
		}

		private void lxg()
		{
		}

		public bool bgc()
		{
			return false;
		}

		private void bgk()
		{
		}

		public void bgg(string a, string b)
		{
		}

		private void eih()
		{
		}

		private static Transform orp(gc a, int b)
		{
			return null;
		}

		private static bool imq(int i)
		{
			return false;
		}

		private void OnDisable()
		{
		}

		private void LateUpdate()
		{
		}

		private void ime(gc a)
		{
		}

		private void dkp(float a)
		{
		}

		private static string clv(string a, int b)
		{
			return null;
		}

		private static string mqo(string a, int b)
		{
			return null;
		}

		private static string geq(string a, int b)
		{
			return null;
		}

		private void gxc(float a)
		{
		}

		private void koo()
		{
		}

		public void hnp(string a, string b)
		{
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}
	}
}
