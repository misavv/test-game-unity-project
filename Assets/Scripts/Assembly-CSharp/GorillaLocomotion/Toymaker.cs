using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace GorillaLocomotion
{
	[RequireComponent(typeof(bm), typeof(bl))]
	[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
	[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
	public class Toymaker : bg<cx>
	{
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class cw : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int dff;

			private object dfg;

			public Toymaker dfh;

			private string dfi;

			private string dfj;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return bcn();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return bcp();
				}
			}

			[SpecialName]
			[DebuggerHidden]
			private object ctu()
			{
				return null;
			}

			[DebuggerHidden]
			private object bcp()
			{
				return null;
			}

			[DebuggerHidden]
			private object bcn()
			{
				return null;
			}

			[SpecialName]
			[DebuggerHidden]
			private object kjf()
			{
				return null;
			}

			[DebuggerHidden]
			private void egp()
			{
			}

			[DebuggerHidden]
			private void bcm()
			{
			}

			void IDisposable.Dispose()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bcm
				this.bcm();
			}

			[DebuggerHidden]
			private void iqx()
			{
			}

			[SpecialName]
			[DebuggerHidden]
			private object bfv()
			{
				return null;
			}

			[SpecialName]
			[DebuggerHidden]
			private object dle()
			{
				return null;
			}

			[SpecialName]
			[DebuggerHidden]
			private object hwq()
			{
				return null;
			}

			[DebuggerHidden]
			private void bco()
			{
			}

			void IEnumerator.Reset()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bco
				this.bco();
			}

			[SpecialName]
			[DebuggerHidden]
			private object mzs()
			{
				return null;
			}

			[DebuggerHidden]
			public cw(int a)
			{
			}

			[DebuggerHidden]
			private void hrz()
			{
			}

			[DebuggerHidden]
			private void hst()
			{
			}

			[SpecialName]
			[DebuggerHidden]
			private object dqb()
			{
				return null;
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

			[DebuggerHidden]
			private void dtb()
			{
			}
		}

		[Tooltip("his only animation, loop forever no matter what. empty = model Animator do what it want (no model = placeholder wobble)")]
		[Header("look")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AnimationClip loop;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("animation speed, 1 = normal")]
		public float animSpeed;

		[Tooltip("walk, meter per second")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Header("move")]
		public float speed;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("this close to player (meter, flat) = take him")]
		public float reach;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("cant reach player this many seconds (he hide up high...) = toymaker just appear next to him")]
		public float blinkAfter;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("colliders on model off in game. he walk by himself, nobody climb on him")]
		public bool offColliders;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("3d loop on him all the time (music box?). empty = silent")]
		[Header("sound")]
		public AudioClip loopSound;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Range(0f, 1f)]
		public float loopVolume;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("hear loop this far, meter")]
		public float hear;

		[Tooltip("2d, only player he take hear it")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AudioClip takeSound;

		[Range(0f, 1f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float takeVolume;

		[Tooltip("seconds taken player stand frozen, then new level")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float takeDelay;

		private static Toymaker dfk__BackingField;

		private bl dfl;

		private global::Svyaz.RealtimeAvatarManager dfm;

		private Tutor dfn;

		private Transform dfo;

		private PlayableGraph dfp;

		private AnimationClipPlayable dfq;

		private readonly List<Vector3> dfr;

		private int dfs;

		private float dft;

		private float dfu;

		private bool dfv;

		public static Toymaker dfk
		{
			get
			{
				return bcq();
			}
			private set
			{
				bcr(value);
			}
		}

		private static int euo => bcs();

		private int nsd(out RealtimeAvatar a)
		{
			a = null;
			return 0;
		}

		public void hpu(string a, string b)
		{
		}

		private void bca()
		{
		}

		private int jki(out RealtimeAvatar a)
		{
			a = null;
			return 0;
		}

		private void kce()
		{
		}

		private void bdd()
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
		}

		private void bcu()
		{
		}

		private static Vector3 gxl(Vector3 a)
		{
			return default;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void etq(Toymaker a)
		{
		}

		public static Toymaker bcq()
		{
			return null;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
		}

		private void bcz(Vector3 a)
		{
		}

		[NotObfuscatedCause("Because the method might be a method called through reflection.")]
		private void Walk(Vector3 goal, float dt)
		{
		}

		private void fdn()
		{
		}

		public void rr(string a, string b)
		{
		}

		private static Vector3 bdc(Vector3 a)
		{
			return default;
		}

		private void jtu(float a)
		{
		}

		private static Vector3 ltb(Vector3 a)
		{
			return default;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDestroy()
		{
		}

		private void kni(Vector3 a)
		{
		}

		[IteratorStateMachine(typeof(cw))]
		private IEnumerator fxz()
		{
			return null;
		}

		private int uz(out RealtimeAvatar a)
		{
			a = null;
			return 0;
		}

		private void bda(Vector3 a)
		{
		}

		private void kxa()
		{
		}

		private bool jlv()
		{
			return false;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDrawGizmosSelected()
		{
		}

		private void mdx()
		{
		}

		private static int bcs()
		{
			return 0;
		}

		[IteratorStateMachine(typeof(cw))]
		private IEnumerator jbm()
		{
			return null;
		}

		public void bct(string a, string b)
		{
		}

		private void esv()
		{
		}

		private void fav()
		{
		}

		private void bfi()
		{
		}

		private void lra()
		{
		}

		private void jp(float a)
		{
		}

		private int bcy(out RealtimeAvatar a)
		{
			a = null;
			return 0;
		}

		private void jrk()
		{
		}

		private static Vector3 fan(Vector3 a)
		{
			return default;
		}

		private void cx()
		{
		}

		private static Vector3 bdb(Vector3 a)
		{
			return default;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void guv(Toymaker a)
		{
		}

		private void bde()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public static Toymaker wq()
		{
			return null;
		}

		private static void bcr(Toymaker a)
		{
		}

		private void cty(Vector3 a)
		{
		}

		[SpecialName]
		private static int ild()
		{
			return 0;
		}

		[SpecialName]
		[CompilerGenerated]
		private static void gce(Toymaker a)
		{
		}

		private void nei(Vector3 a)
		{
		}

		private static Vector3 hgg(Vector3 a)
		{
			return default;
		}

		private bool bcw()
		{
			return false;
		}

		private static Vector3 hag(Vector3 a)
		{
			return default;
		}

		[IteratorStateMachine(typeof(cw))]
		private IEnumerator bcv()
		{
			return null;
		}

		private void dwn()
		{
		}

		private void bcx(float a)
		{
		}

		private void max()
		{
		}

		private void glf()
		{
		}

		private int ebf(out RealtimeAvatar a)
		{
			a = null;
			return 0;
		}
	}
}
