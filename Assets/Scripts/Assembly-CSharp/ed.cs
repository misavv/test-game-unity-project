using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

public class ed : MonoBehaviour
{
	private sealed class ec : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int dqn;

		private object dqo;

		public ed dqp;

		private float dqq;

		private float dqr;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return bnj();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return bnl();
			}
		}

		private bool ize()
		{
			return false;
		}

		[DebuggerHidden]
		private void nky()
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
		private void jav()
		{
		}

		[DebuggerHidden]
		public ec(int a)
		{
		}

		[DebuggerHidden]
		private object bnl()
		{
			return null;
		}

		[DebuggerHidden]
		private void elj()
		{
		}

		[DebuggerHidden]
		private void mwz()
		{
		}

		[DebuggerHidden]
		private void cta()
		{
		}

		[DebuggerHidden]
		private void bnk()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bnk
			this.bnk();
		}

		private bool mun()
		{
			return false;
		}

		[DebuggerHidden]
		private object bnj()
		{
			return null;
		}

		[DebuggerHidden]
		private void jme()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object ebj()
		{
			return null;
		}

		private bool jis()
		{
			return false;
		}

		[DebuggerHidden]
		private void bni()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in bni
			this.bni();
		}

		private bool mty()
		{
			return false;
		}

		[DebuggerHidden]
		private void fbm()
		{
		}
	}

	[Tooltip("plays when it spawns. prefab deleted when longest clip ends")]
	[Header("animation")]
	public Animator anim;

	[Tooltip("0 = as long as animation. more = stay this many seconds")]
	public float life;

	[Header("vomit")]
	[Tooltip("particles from mouth. move/rotate it where you want")]
	public ParticleSystem vomit;

	[Tooltip("seconds after spawn, then vomit starts")]
	public float vomitDelay;

	[Tooltip("vomit this many seconds. 0 = until end")]
	public float vomitTime;

	[Tooltip("his face turns into this when vomit starts. empty = face stays")]
	public Texture vomitFace;

	[Tooltip("face mesh. empty = finds Cube.001")]
	public Renderer face;

	[Tooltip("when it spawns. 3d")]
	[Header("sounds")]
	public AudioClip spawnSound;

	[Range(0f, 1f)]
	public float spawnVolume;

	[Tooltip("when vomit starts, from mouth. 3d")]
	public AudioClip vomitSound;

	[Range(0f, 1f)]
	public float vomitVolume;

	[Tooltip("hear this far, meter")]
	public float hear;

	[Header("banned player (only on his screen)")]
	[Tooltip("loops for HIM while YOU ARE BANNED is up. not 3d. empty = silence")]
	public AudioClip bannedTune;

	[Range(0f, 1f)]
	public float bannedVolume;

	[Tooltip("every material in the world get this texture. empty = textures stay")]
	[Header("banned player came back (next launch, or server refused him)")]
	public Texture rejoinTexture;

	[Tooltip("the only sound he hear, loops, everything else muted. empty = Banned Tune")]
	public AudioClip rejoinSound;

	[Range(0f, 1f)]
	public float rejoinVolume;

	[Tooltip("every this many seconds roll the dice")]
	public float quitEvery;

	[Range(0f, 1f)]
	[Tooltip("chance each roll the game close by itself (0-1). .01 = 1%")]
	public float quitChance;

	private static readonly int dqs;

	private static readonly int dqt;

	private AudioSource hgy(Transform a)
	{
		return null;
	}

	private void Face(Texture t)
	{
	}

	[IteratorStateMachine(typeof(ec))]
	private IEnumerator brp()
	{
		return null;
	}

	public static ed mjp(ed a, Transform b, Transform c)
	{
		return null;
	}

	private void bnn(Transform a)
	{
	}

	private AudioSource jwk(Transform a)
	{
		return null;
	}

	public static ed bnm(ed a, Transform b, Transform c)
	{
		return null;
	}

	public static ed kp(ed a, Transform b, Transform c)
	{
		return null;
	}

	private AudioSource bnp(Transform a)
	{
		return null;
	}

	public static ed khr(ed a, Transform b, Transform c)
	{
		return null;
	}

	private float bno()
	{
		return 0f;
	}

	private void cpb(Texture t)
	{
	}

	private void blq(Texture t)
	{
	}

	private void byl(Texture t)
	{
	}

	private AudioSource egl(Transform a)
	{
		return null;
	}

	private AudioSource ilr(Transform a)
	{
		return null;
	}

	[IteratorStateMachine(typeof(ec))]
	private IEnumerator Start()
	{
		return null;
	}
}
