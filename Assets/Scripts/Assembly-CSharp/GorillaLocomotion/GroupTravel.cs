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
	[DefaultExecutionOrder(1000)]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
	public class GroupTravel : MonoBehaviour
	{
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class dh : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int dlw;

			private object dlx;

			public Vector3 dly;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return bif();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return bih();
				}
			}

			[DebuggerHidden]
			private void big()
			{
			}

			void IEnumerator.Reset()
			{
				//ILSpy generated this explicit interface implementation from .override directive in big
				this.big();
			}

			[SpecialName]
			[DebuggerHidden]
			private object cnt()
			{
				return null;
			}

			[DebuggerHidden]
			private void kzm()
			{
			}

			[DebuggerHidden]
			private void cjk()
			{
			}

			private bool hys()
			{
				return false;
			}

			[DebuggerHidden]
			private void bie()
			{
			}

			void IDisposable.Dispose()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bie
				this.bie();
			}

			[SpecialName]
			[DebuggerHidden]
			private object ceb()
			{
				return null;
			}

			private bool cnv()
			{
				return false;
			}

			[SpecialName]
			[DebuggerHidden]
			private object cqa()
			{
				return null;
			}

			[SpecialName]
			[DebuggerHidden]
			private object jza()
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
			private object bif()
			{
				return null;
			}

			[SpecialName]
			[DebuggerHidden]
			private object czq()
			{
				return null;
			}

			[DebuggerHidden]
			private void htb()
			{
			}

			[DebuggerHidden]
			private object bih()
			{
				return null;
			}

			[DebuggerHidden]
			public dh(int a)
			{
			}
		}

		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class di : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int dlz;

			private object dma;

			public GroupTravel dmb;

			private global::Svyaz.Realtime dmc;

			private string dmd;

			private string dme;

			private float dmf;

			private int dmg;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return bij();
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return bil();
				}
			}

			[DebuggerHidden]
			public di(int a)
			{
			}

			[DebuggerHidden]
			private void bik()
			{
			}

			void IEnumerator.Reset()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bik
				this.bik();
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
			private object bij()
			{
				return null;
			}

			[DebuggerHidden]
			private object bil()
			{
				return null;
			}

			[DebuggerHidden]
			private void frp()
			{
			}

			[SpecialName]
			[DebuggerHidden]
			private object jhg()
			{
				return null;
			}

			[DebuggerHidden]
			private void hvz()
			{
			}

			[DebuggerHidden]
			private void fgq()
			{
			}

			private bool ntc()
			{
				return false;
			}

			[DebuggerHidden]
			private void eec()
			{
			}

			[DebuggerHidden]
			private void bii()
			{
			}

			void IDisposable.Dispose()
			{
				//ILSpy generated this explicit interface implementation from .override directive in bii
				this.bii();
			}

			[SpecialName]
			[DebuggerHidden]
			private object lum()
			{
				return null;
			}

			private bool hmg()
			{
				return false;
			}

			[SpecialName]
			[DebuggerHidden]
			private object kgm()
			{
				return null;
			}
		}

		[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is a special name.")]
		private static string next;

		private static string dmh;

		private static Vector3? dmi;

		private string dmj;

		private string dmk;

		private Vector3? dml;

		[NotObfuscatedCause("Because the method might be a method called through reflection.")]
		public static void Back(string scene, string room, string code, Vector3? at)
		{
		}

		public static void bau()
		{
		}

		public static int bio(global::Svyaz.Realtime a)
		{
			return 0;
		}

		[IteratorStateMachine(typeof(di))]
		private IEnumerator jkq()
		{
			return null;
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		private static void ept()
		{
		}

		[IteratorStateMachine(typeof(di))]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private IEnumerator Start()
		{
			return null;
		}

		private static uint bis(string a)
		{
			return 0u;
		}

		public static string bip(string a, global::Svyaz.Realtime b)
		{
			return null;
		}

		private static void bit(Scene a, LoadSceneMode b)
		{
		}

		private static uint nrw(string a)
		{
			return 0u;
		}

		public static void isi()
		{
		}

		public static string ben(string a, global::Svyaz.Realtime b)
		{
			return null;
		}

		public static void bir()
		{
		}

		public static int mwh(global::Svyaz.Realtime a)
		{
			return 0;
		}

		public static int cvh(global::Svyaz.Realtime a)
		{
			return 0;
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		private static void jks()
		{
		}

		public static void lbw(string scene, string room, string code, Vector3? at)
		{
		}

		private static uint blp(string a)
		{
			return 0u;
		}

		[IteratorStateMachine(typeof(di))]
		private IEnumerator dii()
		{
			return null;
		}

		private static string mrg(string a)
		{
			return null;
		}

		private static void bxb(Scene a, LoadSceneMode b)
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		private static void Hook()
		{
		}

		private static string bin(string a)
		{
			return null;
		}

		public static int izy(global::Svyaz.Realtime a)
		{
			return 0;
		}

		public static void biq(string a, string b)
		{
		}

		private static string kxj(string a)
		{
			return null;
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		private static void cbr()
		{
		}

		public static string bim(global::Svyaz.Realtime a)
		{
			return null;
		}

		[IteratorStateMachine(typeof(dh))]
		private IEnumerator biu(Vector3 a)
		{
			return null;
		}

		public static string dwo(string a, global::Svyaz.Realtime b)
		{
			return null;
		}

		[IteratorStateMachine(typeof(di))]
		private IEnumerator fgb()
		{
			return null;
		}
	}
}
