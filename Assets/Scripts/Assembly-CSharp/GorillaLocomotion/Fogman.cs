using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.InputSystem.XR;

namespace GorillaLocomotion
{
	public class Fogman : MonoBehaviour
	{
		private sealed class bx : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int cvk;

			private object cvl;

			public Fogman cvm;

			private Quaternion cvn;

			private float cvo;

			private bool cvp;

			private float cvq;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return ue();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return ug();
				}
			}

			[DebuggerHidden]
			private object ue()
			{
				return null;
			}

			[SpecialName]
			[DebuggerHidden]
			private object hfu()
			{
				return null;
			}

			[SpecialName]
			[DebuggerHidden]
			private object lzn()
			{
				return null;
			}

			[DebuggerHidden]
			private void ud()
			{
			}

			void IDisposable.Dispose()
			{
				//ILSpy generated this explicit interface implementation from .override directive in ud
				this.ud();
			}

			[DebuggerHidden]
			private void fic()
			{
			}

			[DebuggerHidden]
			private object ug()
			{
				return null;
			}

			[SpecialName]
			[DebuggerHidden]
			private object lts()
			{
				return null;
			}

			[DebuggerHidden]
			public bx(int a)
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
			private void uf()
			{
			}

			void IEnumerator.Reset()
			{
				//ILSpy generated this explicit interface implementation from .override directive in uf
				this.uf();
			}

			[DebuggerHidden]
			private void fsz()
			{
			}
		}

		[Header("look (2d sprite, always face you, see through walls)")]
		[Tooltip("sprite renderer of fogman (in this prefab). empty = make one")]
		public SpriteRenderer body;

		[Tooltip("his sprite")]
		public Sprite sprite;

		[Tooltip("his sprite from half way of rush")]
		public Sprite rushSprite;

		[Tooltip("how tall, meter")]
		public float size;

		[Tooltip("his middle this high from your eyes (meter). minus = lower")]
		public float height;

		[Tooltip("on = turn only left/right to face you, stand straight. off = tilt up/down too")]
		public bool upright;

		[Tooltip("seen through walls")]
		public bool throughWalls;

		[Header("1 - breathing (he not here yet)")]
		[Tooltip("loop, in your head")]
		public AudioClip breathing;

		[Range(0f, 1f)]
		public float breathingVolume;

		[Tooltip("seconds from silent to full. then he come")]
		public float breathingTime;

		[Tooltip("while breathing he stand this far (meter, random min max), glued to you: you move - he move the same. 0 = not seen while breathing")]
		public Vector2 far;

		[Tooltip("on = all other sounds (players, music, monsters) gone already while breathing. off = gone when he appear")]
		public bool quietWhileBreathing;

		[Header("2 - he come (behind you)")]
		[Tooltip("meter behind you, random (min, max)")]
		public Vector2 behind;

		[Tooltip("degree left/right from straight behind you, random")]
		[Range(0f, 90f)]
		public float spread;

		[Range(0f, 1f)]
		[Tooltip("crackle and rush sound: 0 = in your head, 1 = from him (louder when close)")]
		public float spatial;

		[Range(1f, 60f)]
		[Tooltip("you look at him this close (degree from middle of your view) = he got you")]
		public float lookAngle;

		[Tooltip("you never look at him this many seconds = he leave. 0 = wait forever")]
		public float giveUp;

		[Header("3 - camera stuck on him")]
		[Tooltip("when you look at him and your camera lock on him (not when he appear)")]
		public AudioClip crackle;

		[Range(0f, 1f)]
		public float crackleVolume;

		[Tooltip("seconds your view take to snap onto him")]
		public float snapTime;

		[Tooltip("seconds he walk to you slowly before rush")]
		public float stare;

		[Tooltip("how fast he come closer while you stare, meter per second. 0 = he just stand there")]
		public float approachSpeed;

		[Tooltip("meter per second")]
		[Header("4 - rush")]
		public float rushSpeed;

		[Tooltip("when he start run")]
		public AudioClip rush;

		[Range(0f, 1f)]
		public float rushVolume;

		[Tooltip("he this close to your eyes = got you, teleport (meter)")]
		public float reach;

		[Tooltip("in your head, right when he got you and you land in the new place")]
		public AudioClip caught;

		[Range(0f, 1f)]
		public float caughtVolume;

		[Tooltip("on your screen right when he got you, over everything. no sound. empty = nothing")]
		public Sprite caughtImage;

		[Tooltip("seconds the image stay, then gone")]
		public float caughtImageTime;

		[Tooltip("1 = fill your whole view, less = smaller in the middle")]
		[Range(0.1f, 1f)]
		public float caughtImageSize;

		[Header("console (bottom left while camera stuck)")]
		public ch.Settings console;

		private float cvr__BackingField;

		private static Fogman current;

		private static bool cvs;

		private Transform cvt;

		private Transform[] cvu;

		private AudioSource cvv;

		private AudioSource cvw;

		private Material cvx;

		private TrackedPoseDriver cvy;

		private TrackedPoseDriver.TrackingType cvz;

		private bool cwa;

		private bool cwb;

		private bool cwc;

		private bool cwd;

		private bool cwe;

		private bool cwf;

		private Quaternion cwg;

		private Vector3 cwh;

		private ch cwi;

		private global::Svyaz.RealtimeAvatarManager cwj;

		private float cwk;

		private readonly List<Renderer> cwl;

		private readonly List<Collider> cwm;

		private readonly List<AudioSource> cwn;

		public static bool esz => uh();

		public static bool eta => ui();

		public float cvr
		{
			get
			{
				return uj();
			}
			private set
			{
				uk(value);
			}
		}

		public float uj()
		{
			return 0f;
		}

		private void os(GameObject a, bool b)
		{
		}

		public static void ul(Fogman a, Transform[] b)
		{
		}

		public static void hcb(bool a)
		{
		}

		private void uu(bool a)
		{
		}

		private void na()
		{
		}

		private void kvc()
		{
		}

		private AudioSource um(float a)
		{
			return null;
		}

		private bool uo(float a)
		{
			return false;
		}

		private void hox(GameObject a, bool b)
		{
		}

		public static bool ui()
		{
			return false;
		}

		private void iqs()
		{
		}

		private void gvi(GameObject a, bool b)
		{
		}

		private Vector3 ur()
		{
			return default;
		}

		private Quaternion us()
		{
			return default;
		}

		private bool ut()
		{
			return false;
		}

		private void uw(Sprite a)
		{
		}

		private void lrl()
		{
		}

		private void uv(GameObject a, bool b)
		{
		}

		private void llp(Sprite a)
		{
		}

		private AudioSource gna(float a)
		{
			return null;
		}

		[SpecialName]
		public static bool pk()
		{
			return false;
		}

		public static void jzz(Fogman a, Transform[] b)
		{
		}

		public static void uy(bool a)
		{
		}

		[IteratorStateMachine(typeof(bx))]
		private IEnumerator hcs()
		{
			return null;
		}

		private bool ocg()
		{
			return false;
		}

		private void mct(GameObject a, bool b)
		{
		}

		private AudioSource kyb(float a)
		{
			return null;
		}

		private void cyu()
		{
		}

		private void LateUpdate()
		{
		}

		private void fkt()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void gri(float a)
		{
		}

		private Vector3 gru()
		{
			return default;
		}

		private AudioSource gpl(float a)
		{
			return null;
		}

		[IteratorStateMachine(typeof(bx))]
		private IEnumerator gqa()
		{
			return null;
		}

		private bool mn()
		{
			return false;
		}

		[IteratorStateMachine(typeof(bx))]
		private IEnumerator mzj()
		{
			return null;
		}

		private void lko()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public float dyc()
		{
			return 0f;
		}

		private void lhi()
		{
		}

		public static void haz(Fogman a, Transform[] b)
		{
		}

		private void uq()
		{
		}

		private void Start()
		{
		}

		public static void fwc(bool a)
		{
		}

		private AudioSource bmu(float a)
		{
			return null;
		}

		private Vector3 itr()
		{
			return default;
		}

		private void up()
		{
		}

		private void eza()
		{
		}

		private bool ost()
		{
			return false;
		}

		private void ux(bool a)
		{
		}

		private void uk(float a)
		{
		}

		private Quaternion bsd()
		{
			return default;
		}

		private bool euz()
		{
			return false;
		}

		private Quaternion hec()
		{
			return default;
		}

		private void gcf()
		{
		}

		public static bool uh()
		{
			return false;
		}

		private Vector3 end()
		{
			return default;
		}

		[IteratorStateMachine(typeof(bx))]
		private IEnumerator un()
		{
			return null;
		}

		private void OnDestroy()
		{
		}

		public static void ksy(bool a)
		{
		}

		public static void bok(bool a)
		{
		}

		private bool igi(float a)
		{
			return false;
		}

		private void miq(Sprite a)
		{
		}

		public static void obh(Fogman a, Transform[] b)
		{
		}
	}
}
