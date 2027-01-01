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
	[RequireComponent(typeof(Collider))]
	public class SceneTeleporter : MonoBehaviour
	{
		private sealed class dn : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int dne;

			private object dnf;

			public gc dng;

			public SceneTeleporter dnh;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return bjn();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return bjp();
				}
			}

			private bool yb()
			{
				return false;
			}

			[DebuggerHidden]
			private void ye()
			{
			}

			[DebuggerHidden]
			private void we()
			{
			}

			[SpecialName]
			[DebuggerHidden]
			private object iuf()
			{
				return null;
			}

			private bool ftg()
			{
				return false;
			}

			[SpecialName]
			[DebuggerHidden]
			private object kvq()
			{
				return null;
			}

			[DebuggerHidden]
			private void ksj()
			{
			}

			[DebuggerHidden]
			private void fhe()
			{
			}

			[DebuggerHidden]
			private void bjm()
			{
			}

			void IDisposable.Dispose()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bjm
				this.bjm();
			}

			[DebuggerHidden]
			public dn(int a)
			{
			}

			[DebuggerHidden]
			private void bjo()
			{
			}

			void IEnumerator.Reset()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bjo
				this.bjo();
			}

			[SpecialName]
			[DebuggerHidden]
			private object mqz()
			{
				return null;
			}

			[SpecialName]
			[DebuggerHidden]
			private object fkd()
			{
				return null;
			}

			[DebuggerHidden]
			private object bjn()
			{
				return null;
			}

			[DebuggerHidden]
			private object bjp()
			{
				return null;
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
			private void gfx()
			{
			}

			[DebuggerHidden]
			private void mey()
			{
			}

			[SpecialName]
			[DebuggerHidden]
			private object mcp()
			{
				return null;
			}

			[DebuggerHidden]
			private void blz()
			{
			}
		}

		[Tooltip("scene name to load. must be in File > Build Settings")]
		public string scene;

		[Tooltip("sound when you go, only you hear. empty = nothing")]
		public AudioClip sound;

		[Range(0f, 1f)]
		public float volume;

		[Min(0f)]
		[Tooltip("wait before load, seconds")]
		public float delay;

		[Tooltip("your hands touching it also count. off = only body")]
		public bool hands;

		private static bool dni;

		private Collider dnj;

		private bool dnk;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		[IteratorStateMachine(typeof(dn))]
		private IEnumerator bjs(gc a)
		{
			return null;
		}

		private void mch()
		{
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		private static void ddb()
		{
		}

		private static void bjq(Scene a, LoadSceneMode b)
		{
		}

		private void mcw()
		{
		}

		private void jjb()
		{
		}

		private static void fmz(Scene a, LoadSceneMode b)
		{
		}

		private void fwb()
		{
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		private static void Hook()
		{
		}

		private void bvo()
		{
		}

		private void bqj()
		{
		}

		private void iun()
		{
		}

		private void Reset()
		{
		}

		private static void cch(Scene a, LoadSceneMode b)
		{
		}

		private void mpw()
		{
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		private static void dkh()
		{
		}

		private static void ifo(Scene a, LoadSceneMode b)
		{
		}

		private void ibf()
		{
		}

		private void kvp(gc a)
		{
		}

		private void hmj()
		{
		}

		private void OnTriggerEnter(Collider other)
		{
		}

		private void bjr(gc a)
		{
		}
	}
}
