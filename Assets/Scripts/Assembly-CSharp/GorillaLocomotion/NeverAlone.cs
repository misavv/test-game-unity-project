using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using Svyaz;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GorillaLocomotion
{
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	[RequireComponent(typeof(global::Svyaz.Realtime))]
	public class NeverAlone : MonoBehaviour
	{
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class fq : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int eft;

			private object efu;

			public NeverAlone efv;

			private string efw;

			private int efx;

			private float efy;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return cav();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return cax();
				}
			}

			[DebuggerHidden]
			public fq(int a)
			{
			}

			[SpecialName]
			[DebuggerHidden]
			private object cfx()
			{
				return null;
			}

			private bool jcg()
			{
				return false;
			}

			[DebuggerHidden]
			private object cav()
			{
				return null;
			}

			[DebuggerHidden]
			private void caw()
			{
			}

			void IEnumerator.Reset()
			{
				//ILSpy generated this explicit interface implementation from .override directive in caw
				this.caw();
			}

			private bool gfi()
			{
				return false;
			}

			[SpecialName]
			[DebuggerHidden]
			private object opw()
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
			private object ltp()
			{
				return null;
			}

			[DebuggerHidden]
			private void cau()
			{
			}

			void IDisposable.Dispose()
			{
				//ILSpy generated this explicit interface implementation from .override directive in cau
				this.cau();
			}

			[SpecialName]
			[DebuggerHidden]
			private object ta()
			{
				return null;
			}

			[DebuggerHidden]
			private void epi()
			{
			}

			[DebuggerHidden]
			private object cax()
			{
				return null;
			}
		}

		[Tooltip("people left you alone -> after this many seconds (random x-y) go look for room with people")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Vector2 aloneTime;

		[Tooltip("didnt find people -> try again after this many seconds")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float maxWait;

		[Tooltip("alone in private room (group came by bells/baby) this long -> go to normal rooms. friends need time to load")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float privateWait;

		private global::Svyaz.Realtime efz;

		private global::Svyaz.RealtimeAvatarManager ega;

		private float egb;

		private float egc;

		private int egd;

		private bool ege;

		private bool egf;

		private string egg;

		private readonly List<string> egh;

		private static void ish(Scene a, LoadSceneMode b)
		{
		}

		private static void cay(Scene a, LoadSceneMode b)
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

		private static void dqi(Scene a, LoadSceneMode b)
		{
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		private static void hyu()
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		private static void hvg()
		{
		}

		private static void lkp(Scene a, LoadSceneMode b)
		{
		}

		private static void dgx(Scene a, LoadSceneMode b)
		{
		}

		[IteratorStateMachine(typeof(fq))]
		private IEnumerator caz()
		{
			return null;
		}

		private void hcv()
		{
		}
	}
}
