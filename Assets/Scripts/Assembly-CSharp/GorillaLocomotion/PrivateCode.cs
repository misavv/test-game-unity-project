using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

namespace GorillaLocomotion
{
	public class PrivateCode : MonoBehaviour
	{
		public const int MaxLength = default(int);

		private const string eit = null;

		private static string eiu__BackingField;

		private static bool eiv__BackingField;

		[Header("parts")]
		[Tooltip("'private code' button, sits under the player list")]
		public Transform openButton;

		[Tooltip("the code menu (shows instead of player list)")]
		public Transform codeMenu;

		[Tooltip("code you are typing, above the buttons")]
		public TextMesh typedText;

		[Tooltip("'you are in ...' at the bottom")]
		public TextMesh inText;

		public LineRenderer leftRay;

		public LineRenderer rightRay;

		[Tooltip("picture on the rays. empty = plain line. stretch or repeat it: Texture Mode on Ray Left / Ray Right")]
		public Texture rayTexture;

		[Header("sounds - empty = no sound")]
		[Tooltip("loops while the code menu is open")]
		public AudioClip tune;

		[Tooltip("pressing 1-5 / del")]
		public AudioClip typeSound;

		[Tooltip("enter")]
		public AudioClip successSound;

		[Tooltip("plays the tune (set volume here)")]
		public AudioSource tunePlayer;

		[Tooltip("plays type/success (set volume here)")]
		public AudioSource clickPlayer;

		[Header("text (old unity text, low quality on purpose)")]
		[Tooltip("font for all menu text. empty = unity's old built-in one")]
		public Font font;

		[Range(6f, 64f)]
		[Tooltip("lower = more pixelated / low quality, higher = sharper. text size stays the same")]
		public int pixelSize;

		[Header("feel")]
		public float rayLength;

		[Tooltip("tilt rays down (+) / up (-) in degrees if they dont go where your hand points")]
		public float rayTilt;

		[Tooltip("gap between player list and the 'private code' button")]
		public float openGap;

		private static PrivateCode eiw;

		private static PrivateCode eix;

		private static bool eiy;

		private static string eiz;

		private static float eja;

		private fs[] ejb;

		private readonly bool[] ejc;

		private readonly Dictionary<Material, Material> ejd;

		private string eje;

		private Font ejf;

		private Material ejg;

		private global::Svyaz.Realtime ejh;

		public static string eiu
		{
			get
			{
				return ccu();
			}
			private set
			{
				ccv(value);
			}
		}

		public static bool eiv
		{
			get
			{
				return ccw();
			}
			private set
			{
				ccx(value);
			}
		}

		public static Transform ezb => cda();

		private void ccb(int a, bool b)
		{
		}

		private void cde(int a, bool b)
		{
		}

		public static string imr(string a)
		{
			return null;
		}

		public static void ya()
		{
		}

		public static Transform cda()
		{
			return null;
		}

		public static void ccy()
		{
		}

		private void cdj()
		{
		}

		private void LateUpdate()
		{
		}

		public static bool bca(string a)
		{
			return false;
		}

		private void dsb(AudioClip a)
		{
		}

		private void iqb()
		{
		}

		public static string hsb(string a)
		{
			return null;
		}

		public static void ccz()
		{
		}

		public static bool cdc(string a)
		{
			return false;
		}

		public static void cdd()
		{
		}

		private void inr()
		{
		}

		private void cdg(fs a)
		{
		}

		private static bool cdh(char a)
		{
			return false;
		}

		private void jfa(fs a)
		{
		}

		public static void ntm()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public static string ieh()
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		public static string fhe()
		{
			return null;
		}

		private void cdm(TextMesh a, string b)
		{
		}

		private void lqd(TextMesh a, string b)
		{
		}

		private void cdi()
		{
		}

		private fs cdf(Ray a, out float b)
		{
			b = default;
			return null;
		}

		private void OnDestroy()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private static void cqb(bool a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public static string hbi()
		{
			return null;
		}

		private void fts()
		{
		}

		public static void Kicked()
		{
		}

		public static string jcv(string a)
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void isw(bool a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private static void mst(bool a)
		{
		}

		[SpecialName]
		public static Transform hud()
		{
			return null;
		}

		private void cdl()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private static void dlh(bool a)
		{
		}

		private void cdk(AudioClip a)
		{
		}

		private void cci()
		{
		}

		private void ktu()
		{
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)4)]
		private static void Clear()
		{
		}

		public static bool ccw()
		{
			return false;
		}

		private void bqc(int a, bool b)
		{
		}

		public static string ccu()
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		public static string nqq()
		{
			return null;
		}

		private static void ccx(bool a)
		{
		}

		private void llm()
		{
		}

		public static void naq()
		{
		}

		public static void jtn()
		{
		}

		private fs dpo(Ray a, out float b)
		{
			b = default;
			return null;
		}

		private void gsg(int a, bool b)
		{
		}

		public static string cdb(string a)
		{
			return null;
		}

		private void knm()
		{
		}

		private void mbd()
		{
		}

		public static void iwz()
		{
		}

		private Material cdn(Material a)
		{
			return null;
		}

		private void drc(int a, bool b)
		{
		}

		private static void ccv(string a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public static bool bzi()
		{
			return false;
		}

		private void kvh()
		{
		}

		private static bool eon(char a)
		{
			return false;
		}

		private void Awake()
		{
		}

		public static void oqr()
		{
		}

		[SpecialName]
		public static Transform hzm()
		{
			return null;
		}

		[SpecialName]
		public static Transform exz()
		{
			return null;
		}

		private void lmb()
		{
		}

		private void mxn()
		{
		}

		public static void igx()
		{
		}

		private void odj(TextMesh a, string b)
		{
		}
	}
}
