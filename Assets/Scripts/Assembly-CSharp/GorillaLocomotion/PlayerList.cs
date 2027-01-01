using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;

namespace GorillaLocomotion
{
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	public class PlayerList : MonoBehaviour
	{
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
		[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
		private class Row
		{
			public Transform egm;

			public TextMesh egn;

			public MeshRenderer ego;

			public fs egp;

			public fs egq;

			public int egr;
		}

		private const float egs = default(float);

		private const float egt = default(float);

		private const float egu = default(float);

		private const float egv = default(float);

		private const float egw = default(float);

		private const float egx = default(float);

		private const float egy = default(float);

		private const float egz = default(float);

		private const int eha = default(int);

		private const int ehb = default(int);

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("mute button picture. words are in the picture, code writes nothing")]
		[Header("mute / report buttons (next to every player, not you)")]
		public Sprite mute;

		[Tooltip("when muted. empty = mute picture in 'On Color'")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Sprite muted;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("report button picture")]
		public Sprite report;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("when reported. empty = report picture in 'On Color'")]
		public Sprite reported;

		[Tooltip("button height (meter). width from the picture. one row of text ~ .032")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float buttonSize;

		[Tooltip("space between mute and report (meter)")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float buttonGap;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("muted / reported without own picture = this color")]
		public Color onColor;

		[Tooltip("ray points at it = this much bigger")]
		[Range(0f, 1f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float hoverGrow;

		private static bool ehc__BackingField;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public static readonly List<fs> Buttons;

		private static PlayerList ehd;

		private static readonly HashSet<int> ehe;

		private static readonly HashSet<int> ehf;

		private static readonly HashSet<int> ehg;

		private static bool ehh;

		private static bool ehi;

		private static string ehj;

		private Transform ehk;

		private Transform ehl;

		private Material ehm;

		private Material ehn;

		private global::Svyaz.Realtime eho;

		private global::Svyaz.RealtimeAvatarManager ehp;

		private bool ehq;

		private float ehr;

		private float ehs;

		private readonly StringBuilder eht;

		private readonly List<int> ehu;

		private readonly List<Row> ehv;

		private readonly List<(string text, int id)> ehw;

		private readonly Dictionary<RealtimeAvatar, (be voice, ev color)> ehx;

		private fl ehy;

		private static float ehz__BackingField;

		private static float eia__BackingField;

		private static float eib__BackingField;

		private string eic;

		private fl eid;

		private int eie;

		private static readonly string[] eif;

		private static readonly string[] eig;

		public static bool ehc
		{
			get
			{
				return cbh();
			}
			private set
			{
				cbi(value);
			}
		}

		public static Transform eyy => cbj();

		public static float ehz
		{
			get
			{
				return cbk();
			}
			private set
			{
				cbl(value);
			}
		}

		public static float eia
		{
			get
			{
				return cbm();
			}
			private set
			{
				cbn(value);
			}
		}

		public static float eib
		{
			get
			{
				return cbo();
			}
			private set
			{
				cbp(value);
			}
		}

		private void deh()
		{
		}

		public static void lqz()
		{
		}

		private int gbf(fl a)
		{
			return 0;
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)0)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
		private static void Make()
		{
		}

		private void ld(int a, bool b)
		{
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)0)]
		private static void fic()
		{
		}

		private static void cbi(bool a)
		{
		}

		public static float cbm()
		{
			return 0f;
		}

		private static void cbn(float a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private static void beo(float a)
		{
		}

		private fs ccb(Transform a, string b)
		{
			return null;
		}

		private void fdk()
		{
		}

		public static float cbk()
		{
			return 0f;
		}

		[SpecialName]
		[CompilerGenerated]
		public static float gci()
		{
			return 0f;
		}

		private Transform gvr(string a, Color b, int c)
		{
			return null;
		}

		private void omc()
		{
		}

		private void cbu()
		{
		}

		private void ccc(fs a, Sprite b, Sprite c, bool d)
		{
		}

		private Transform cbw(string a, Color b, int c)
		{
			return null;
		}

		private void cok(int a, bool b)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private static void ksj(float a)
		{
		}

		private int dge(fl a)
		{
			return 0;
		}

		private void cca(Row a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public static float ne()
		{
			return 0f;
		}

		public static void ebf()
		{
		}

		private bool cbv()
		{
			return false;
		}

		private float cce(Sprite a)
		{
			return 0f;
		}

		[SpecialName]
		public static Transform ezh()
		{
			return null;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
		}

		private static string cch(System.Random a)
		{
			return null;
		}

		private static string cci(System.Random a)
		{
			return null;
		}

		private Row mdg()
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void lux(bool a)
		{
		}

		public static Transform cbj()
		{
			return null;
		}

		private float cgn(Sprite a)
		{
			return 0f;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void myw(float a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private static void rw(bool a)
		{
		}

		private void cbt(int a, bool b)
		{
		}

		private static Material nzu(int a)
		{
			return null;
		}

		private void dqo(Row a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public static float dqi()
		{
			return 0f;
		}

		private void jln(Row a)
		{
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)4)]
		private static void ogb()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public static float ccs()
		{
			return 0f;
		}

		private void bby()
		{
		}

		[SpecialName]
		public static Transform oqw()
		{
			return null;
		}

		private float nad(Sprite a)
		{
			return 0f;
		}

		[SpecialName]
		public static Transform jfi()
		{
			return null;
		}

		private int ccg(fl a)
		{
			return 0;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void ebj(float a)
		{
		}

		private void ccf(fl a)
		{
		}

		private int elh(fl a)
		{
			return 0;
		}

		public static bool cbs(string a)
		{
			return false;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void mmy(bool a)
		{
		}

		public static bool cbh()
		{
			return false;
		}

		private void oir(Row a)
		{
		}

		private Row cbz()
		{
			return null;
		}

		private void lsq(fl a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private static void hol(float a)
		{
		}

		private float omh(Sprite a)
		{
			return 0f;
		}

		private Transform dse(string a, Color b, int c)
		{
			return null;
		}

		private void ccj()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public static float yo()
		{
			return 0f;
		}

		public static void cbq()
		{
		}

		public static float cbo()
		{
			return 0f;
		}

		private bool fpn()
		{
			return false;
		}

		public static void cbr()
		{
		}

		private void deo()
		{
		}

		private float ccd(Sprite a, Sprite b)
		{
			return 0f;
		}

		[SpecialName]
		[CompilerGenerated]
		public static float daj()
		{
			return 0f;
		}

		private int hcy(fl a)
		{
			return 0;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void ffz(bool a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private static void icg(float a)
		{
		}

		private static void cbl(float a)
		{
		}

		private Row maq()
		{
			return null;
		}

		private bool iri()
		{
			return false;
		}

		private Transform lim(string a, Color b, int c)
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		public static float kar()
		{
			return 0f;
		}

		private void oui()
		{
		}

		private void jlt(Row a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private static void eox(float a)
		{
		}

		private Row yp()
		{
			return null;
		}

		private static Material cbx(int a)
		{
			return null;
		}

		private Transform zx(string a, Color b, int c)
		{
			return null;
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)0)]
		private static void gyx()
		{
		}

		private static void cbp(float a)
		{
		}

		private void omt()
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)4)]
		private static void Clear()
		{
		}

		private void enq(Color a)
		{
		}

		private static string ktw(System.Random a)
		{
			return null;
		}

		private void eyd()
		{
		}

		private void dos()
		{
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)0)]
		private static void heb()
		{
		}

		private void kbp(int a, bool b)
		{
		}

		private static string bmz(System.Random a)
		{
			return null;
		}

		private void cck(Color a)
		{
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)0)]
		private static void kyo()
		{
		}

		private void cby()
		{
		}

		[SpecialName]
		public static Transform cl()
		{
			return null;
		}

		private void hlc()
		{
		}

		private Row dky()
		{
			return null;
		}
	}
}
