using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace GorillaLocomotion
{
	public class Tiho : MonoBehaviour
	{
		private sealed class cq : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int ddy;

			private object ddz;

			public Tiho dea;

			private float deb;

			private float ded;

			private float dee;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return bbf();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return bbh();
				}
			}

			[DebuggerHidden]
			public cq(int a)
			{
			}

			[DebuggerHidden]
			private void bbe()
			{
			}

			void IDisposable.Dispose()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bbe
				this.bbe();
			}

			[DebuggerHidden]
			private void llh()
			{
			}

			[DebuggerHidden]
			private object bbf()
			{
				return null;
			}

			[DebuggerHidden]
			private void bbg()
			{
			}

			void IEnumerator.Reset()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bbg
				this.bbg();
			}

			private bool one()
			{
				return false;
			}

			[SpecialName]
			[DebuggerHidden]
			private object ltz()
			{
				return null;
			}

			[DebuggerHidden]
			private void kdu()
			{
			}

			[DebuggerHidden]
			private void lic()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			private object bbh()
			{
				return null;
			}

			private bool fgd()
			{
				return false;
			}

			private bool fol()
			{
				return false;
			}

			private bool kcn()
			{
				return false;
			}

			[DebuggerHidden]
			private void ndw()
			{
			}
		}

		[Tooltip("sprite renderer of тихо (in this prefab). empty = make one")]
		[Header("look")]
		public SpriteRenderer face;

		[Tooltip("eyes closed. empty = placeholder face")]
		public Sprite closedEyes;

		[Tooltip("eyes open. empty = placeholder face")]
		public Sprite openEyes;

		[Tooltip("meter in front of your face")]
		public float distance;

		[Tooltip("how tall, meter")]
		public float size;

		[Tooltip("meter per second he slide to front of your face when you turn. same speed always, no smooth")]
		public float follow;

		[Tooltip("shushing when he come (the warning). empty = generated shhh")]
		[Header("sounds")]
		public AudioClip shush;

		[Range(0f, 1f)]
		public float shushVolume;

		[Tooltip("when he open eyes. empty = generated thump")]
		public AudioClip open;

		[Range(0f, 1f)]
		public float openVolume;

		[Tooltip("while he here every other sound in game is off (voices, steps, music...). only him")]
		public bool muteWorld;

		[Tooltip("seconds with closed eyes after shush, before he open them")]
		[Header("time")]
		public float warnTime;

		[Tooltip("seconds he listen with open eyes")]
		public float listenTime;

		[Tooltip("seconds after he close eyes before he vanish")]
		public float goneAfter;

		[Range(0f, 1f)]
		[Header("listen")]
		[Tooltip("mic this loud = you talked (0-1). too easy/hard? after attack console say '[Tiho] мик макс'")]
		public float loudness;

		[Tooltip("this many seconds loud = talk. small noise dont count")]
		public float talkTime;

		[Header("red screen (eyes open)")]
		[ColorUsage(false)]
		public Color redTint;

		[Range(0f, 2f)]
		public float redSaturation;

		[Range(0f, 2f)]
		public float redContrast;

		[Header("lair")]
		[Tooltip("scene of тихо lair. must be in Build Settings. Tools > Gorilla Setup > Tiho - make lair scene")]
		public string lairScene;

		public static bool FakeTalk;

		private static Tiho current;

		private static Sprite def;

		private static Sprite deg;

		private static AudioClip deh;

		private static AudioClip dei;

		private Transform dej;

		private AudioSource dek;

		private be del;

		private ColorGrade.j dem;

		private readonly List<AudioSource> den;

		public static bool euh => bbi();

		private static AudioClip bbs()
		{
			return null;
		}

		[IteratorStateMachine(typeof(cq))]
		private IEnumerator lpx()
		{
			return null;
		}

		public static void bgb()
		{
		}

		private float cny()
		{
			return 0f;
		}

		private void LateUpdate()
		{
		}

		private Vector3 bbl()
		{
			return default;
		}

		[IteratorStateMachine(typeof(cq))]
		private IEnumerator blo()
		{
			return null;
		}

		private void bbp(AudioClip a, float b)
		{
		}

		private static Sprite cvy(bool a)
		{
			return null;
		}

		private void iqp()
		{
		}

		private float mav()
		{
			return 0f;
		}

		private static AudioClip kzw()
		{
			return null;
		}

		private float mpp()
		{
			return 0f;
		}

		[IteratorStateMachine(typeof(cq))]
		private IEnumerator bbm()
		{
			return null;
		}

		private static AudioClip bbt()
		{
			return null;
		}

		private float bbn()
		{
			return 0f;
		}

		private static Sprite bbr(bool a)
		{
			return null;
		}

		private void gvt(bool a)
		{
		}

		private void hlx(bool a)
		{
		}

		public static void ioe(Tiho a)
		{
		}

		[IteratorStateMachine(typeof(cq))]
		private IEnumerator jnv()
		{
			return null;
		}

		private void iso()
		{
		}

		private void jqu()
		{
		}

		private static AudioClip cgq()
		{
			return null;
		}

		public static void kfz()
		{
		}

		private void enf(bool a)
		{
		}

		public static void bbj(Tiho a)
		{
		}

		private void nms()
		{
		}

		private void qc()
		{
		}

		public static void bbu()
		{
		}

		private void bbk()
		{
		}

		private void cdq()
		{
		}

		[SpecialName]
		public static bool eqm()
		{
			return false;
		}

		private void bbo(bool a)
		{
		}

		private float fnf()
		{
			return 0f;
		}

		private void ncw()
		{
		}

		[SpecialName]
		public static bool ijj()
		{
			return false;
		}

		public static void hzd(Tiho a)
		{
		}

		private static Sprite jjd(bool a)
		{
			return null;
		}

		private static AudioClip hu()
		{
			return null;
		}

		public static bool bbi()
		{
			return false;
		}

		private static Sprite ncj(bool a)
		{
			return null;
		}

		public static void jho()
		{
		}

		private void oen(bool a)
		{
		}

		private static Sprite mkj(bool a)
		{
			return null;
		}

		private void Start()
		{
		}

		private void jst()
		{
		}

		private void OnDestroy()
		{
		}

		[SpecialName]
		public static bool eao()
		{
			return false;
		}

		public static void er()
		{
		}

		private void bbq(bool a)
		{
		}
	}
}
