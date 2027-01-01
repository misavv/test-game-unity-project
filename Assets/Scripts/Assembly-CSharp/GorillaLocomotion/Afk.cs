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
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	[RequireComponent(typeof(global::Svyaz.Realtime))]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	public class Afk : MonoBehaviour
	{
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class eb : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int dpu;

			private object dpv;

			public Afk dpw;

			private float dpx;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return bnb();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return bnd();
				}
			}

			[SpecialName]
			[DebuggerHidden]
			private object fgk()
			{
				return null;
			}

			[DebuggerHidden]
			private void bna()
			{
			}

			void IDisposable.Dispose()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bna
				this.bna();
			}

			[DebuggerHidden]
			private object bnb()
			{
				return null;
			}

			private bool max()
			{
				return false;
			}

			[DebuggerHidden]
			public eb(int a)
			{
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
			private void ilq()
			{
			}

			[DebuggerHidden]
			private void wv()
			{
			}

			[DebuggerHidden]
			private object bnd()
			{
				return null;
			}

			private bool hvc()
			{
				return false;
			}

			[SpecialName]
			[DebuggerHidden]
			private object ljx()
			{
				return null;
			}

			[SpecialName]
			[DebuggerHidden]
			private object cgp()
			{
				return null;
			}

			[DebuggerHidden]
			private void hig()
			{
			}

			[SpecialName]
			[DebuggerHidden]
			private object jis()
			{
				return null;
			}

			[DebuggerHidden]
			private void bnc()
			{
			}

			void IEnumerator.Reset()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bnc
				this.bnc();
			}

			[SpecialName]
			[DebuggerHidden]
			private object oek()
			{
				return null;
			}

			[SpecialName]
			[DebuggerHidden]
			private object imo()
			{
				return null;
			}
		}

		private const float dpy = default(float);

		private const float dpz = default(float);

		private const float dqa = default(float);

		private global::Svyaz.Realtime dqb;

		private Vector3 dqc;

		private Vector3 dqd;

		private Vector3 dqe;

		private Quaternion dqf;

		private float dqg;

		private bool dqh;

		private bool dqi;

		private string dqj;

		private string dqk;

		private string dql;

		private int dqm;

		private void gbv(string a)
		{
		}

		private static void bne(Scene a, LoadSceneMode b)
		{
		}

		[IteratorStateMachine(typeof(eb))]
		private IEnumerator mjr()
		{
			return null;
		}

		private bool hne(gc a)
		{
			return false;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnApplicationPause(bool paused)
		{
		}

		private bool bnf(gc a)
		{
			return false;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		private static void Hook()
		{
		}

		private void dpq()
		{
		}

		private void isr()
		{
		}

		private void dcf()
		{
		}

		private void cze(bool paused)
		{
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		private static void dqu()
		{
		}

		private static void rp(Scene a, LoadSceneMode b)
		{
		}

		private static void mss(Scene a, LoadSceneMode b)
		{
		}

		private bool mez(gc a)
		{
			return false;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
		}

		[IteratorStateMachine(typeof(eb))]
		private IEnumerator gix()
		{
			return null;
		}

		private void itv()
		{
		}

		[NotObfuscatedCause("Because the method might be a method called through reflection.")]
		private void Back()
		{
		}

		private static void cwr(Scene a, LoadSceneMode b)
		{
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		private static void htj()
		{
		}

		private void bng(string a)
		{
		}

		private void lbh(bool paused)
		{
		}

		[IteratorStateMachine(typeof(eb))]
		private IEnumerator bnh()
		{
			return null;
		}

		[IteratorStateMachine(typeof(eb))]
		private IEnumerator lxh()
		{
			return null;
		}

		private void cst(string a)
		{
		}

		private void hyo()
		{
		}

		private bool btu(gc a)
		{
			return false;
		}

		private void jhv()
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
		}
	}
}
