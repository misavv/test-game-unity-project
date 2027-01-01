using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

public class eg : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ef : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int drv;

		private object drw;

		public eg drx;

		public Camera dry;

		public AudioClip drz;

		public float dsa;

		public float dsb;

		private gc dsc;

		private bool dsd;

		private float dse;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return bof();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return boh();
			}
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
		private void bvg()
		{
		}

		[DebuggerHidden]
		private void ggj()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object kin()
		{
			return null;
		}

		[DebuggerHidden]
		private void bog()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bog
			this.bog();
		}

		[DebuggerHidden]
		private void nww()
		{
		}

		[DebuggerHidden]
		private void hhf()
		{
		}

		private bool oca()
		{
			return false;
		}

		[DebuggerHidden]
		private void boe()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in boe
			this.boe();
		}

		[DebuggerHidden]
		private object bof()
		{
			return null;
		}

		[DebuggerHidden]
		public ef(int a)
		{
		}

		[DebuggerHidden]
		private object boh()
		{
			return null;
		}
	}

	private static eg dsf;

	private const float dsg = default(float);

	private Material dsh;

	private Action dsi;

	private float dsj;

	private bool dsk;

	public static void dow(float a, AudioClip b, float c, Action d)
	{
	}

	public static void lpq(float a, AudioClip b, float c, Action d)
	{
	}

	[IteratorStateMachine(typeof(ef))]
	private IEnumerator nia(Camera a, float b, AudioClip c, float d)
	{
		return null;
	}

	public static void boi(float a, AudioClip b, float c, Action d)
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
	}

	public static void fr(float a, AudioClip b, float c, Action d)
	{
	}

	private GameObject dxy(string n)
	{
		return null;
	}

	[IteratorStateMachine(typeof(ef))]
	private IEnumerator boj(Camera a, float b, AudioClip c, float d)
	{
		return null;
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	private GameObject Kid(string n)
	{
		return null;
	}

	private GameObject ndt(string n)
	{
		return null;
	}

	private GameObject kbh(string n)
	{
		return null;
	}
}
