using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GorillaLocomotion
{
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	[RequireComponent(typeof(Collider))]
	public class DeathZone : MonoBehaviour
	{
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class dg : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int dlp;

			private object dlq;

			public gc dlr;

			public DeathZone dls;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return bhy();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return bia();
				}
			}

			private bool llw()
			{
				return false;
			}

			[DebuggerHidden]
			private void bhx()
			{
			}

			void IDisposable.Dispose()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bhx
				this.bhx();
			}

			[SpecialName]
			[DebuggerHidden]
			private object bzd()
			{
				return null;
			}

			[DebuggerHidden]
			private void pa()
			{
			}

			[DebuggerHidden]
			private void bhz()
			{
			}

			void IEnumerator.Reset()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bhz
				this.bhz();
			}

			[DebuggerHidden]
			private object bia()
			{
				return null;
			}

			private bool bjp()
			{
				return false;
			}

			[DebuggerHidden]
			public dg(int a)
			{
			}

			private bool jlo()
			{
				return false;
			}

			[DebuggerHidden]
			private void zr()
			{
			}

			[SpecialName]
			[DebuggerHidden]
			private object mhc()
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

			[SpecialName]
			[DebuggerHidden]
			private object lfd()
			{
				return null;
			}

			[SpecialName]
			[DebuggerHidden]
			private object ksg()
			{
				return null;
			}

			private bool fyx()
			{
				return false;
			}

			[DebuggerHidden]
			private object bhy()
			{
				return null;
			}

			[SpecialName]
			[DebuggerHidden]
			private object cmu()
			{
				return null;
			}
		}

		[Tooltip("scene where dead player go. must be in File > Build Settings")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public string scene;

		[Tooltip("where your mimic appear. empty = where you spawned in this map")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Transform mimicSpot;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("wait before scene change, seconds. so mimic info have time to go to others")]
		[Min(0.2f)]
		public float delay;

		[Tooltip("sound when you die, only you hear. empty = nothing")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public AudioClip sound;

		[Range(0f, 1f)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float volume;

		[Tooltip("your hands touching it also kill. off = only body")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public bool hands;

		private static bool dlt;

		private Collider dlu;

		private static readonly List<Collider> dlv;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnTriggerEnter(Collider other)
		{
		}

		private void ior()
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnEnable()
		{
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
		private static void Hook()
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
		}

		public static bool npy(Vector3 a)
		{
			return false;
		}

		[IteratorStateMachine(typeof(dg))]
		private IEnumerator cpc(gc a)
		{
			return null;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Reset()
		{
		}

		private static void bu(Scene a, LoadSceneMode b)
		{
		}

		public static bool bib(Vector3 a)
		{
			return false;
		}

		private void gen()
		{
		}

		public static bool moy(Vector3 a)
		{
			return false;
		}

		private void ean()
		{
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		private static void lcm()
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDisable()
		{
		}

		private static void ire(Scene a, LoadSceneMode b)
		{
		}

		private static void bfa(Scene a, LoadSceneMode b)
		{
		}

		private void y()
		{
		}

		private static void bic(Scene a, LoadSceneMode b)
		{
		}

		private void cix()
		{
		}

		private void iwi()
		{
		}

		[IteratorStateMachine(typeof(dg))]
		private IEnumerator bid(gc a)
		{
			return null;
		}

		private void mnl()
		{
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		private static void mde()
		{
		}

		public static bool khr(Vector3 a)
		{
			return false;
		}

		public static bool dnr(Vector3 a)
		{
			return false;
		}

		private static void kit(Scene a, LoadSceneMode b)
		{
		}

		private void ixr(Collider other)
		{
		}

		private void fvh()
		{
		}

		[IteratorStateMachine(typeof(dg))]
		private IEnumerator npo(gc a)
		{
			return null;
		}
	}
}
