using System;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace Svyaz
{
	[DefaultExecutionOrder(-90)]
	[AddComponentMenu("Svyaz/Realtime Avatar")]
	public class RealtimeAvatar : bg<ba>
	{
		[Serializable]
		public class LocalPlayer
		{
			public Transform root;

			public Transform head;

			public Transform leftHand;

			public Transform rightHand;
		}

		[SerializeField]
		private Transform _head;

		[SerializeField]
		private Transform _leftHand;

		[SerializeField]
		private Transform _rightHand;

		private LocalPlayer cok__BackingField;

		private bool com__BackingField;

		private RealtimeAvatarManager con;

		public Transform equ => lz();

		public Transform eqv => ma();

		public Transform eqw => mb();

		public LocalPlayer cok
		{
			get
			{
				return mc();
			}
			private set
			{
				md(value);
			}
		}

		public bool com
		{
			get
			{
				return mf();
			}
			private set
			{
				mg(value);
			}
		}

		private static void mbc(Transform a, Transform b)
		{
		}

		public bool mf()
		{
			return false;
		}

		internal void jcy(LocalPlayer a)
		{
		}

		private void jxh()
		{
		}

		private void ctj()
		{
		}

		private void mi()
		{
		}

		private void mg(bool a)
		{
		}

		private void Start()
		{
		}

		[SpecialName]
		public Transform bnh()
		{
			return null;
		}

		private void lsx()
		{
		}

		internal void kqw(LocalPlayer a)
		{
		}

		public LocalPlayer mc()
		{
			return null;
		}

		private void LateUpdate()
		{
		}

		private void ngs()
		{
		}

		private static void mj(Transform a, Transform b)
		{
		}

		public Transform lz()
		{
			return null;
		}

		internal void mvw(LocalPlayer a)
		{
		}

		private void ktq()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void kwh(LocalPlayer a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public LocalPlayer nsd()
		{
			return null;
		}

		[SpecialName]
		public Transform loj()
		{
			return null;
		}

		internal void mh(LocalPlayer a)
		{
		}

		private void iq()
		{
		}

		private void db()
		{
		}

		private void Update()
		{
		}

		private void clq()
		{
		}

		private static void nre(Transform a, Transform b)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void lni(LocalPlayer a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void ocj(bool a)
		{
		}

		public Transform ma()
		{
			return null;
		}

		[SpecialName]
		public Transform fbx()
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		private void ceq(LocalPlayer a)
		{
		}

		internal void hny(LocalPlayer a)
		{
		}

		private void FixedUpdate()
		{
		}

		public Transform mb()
		{
			return null;
		}

		private void OnDestroy()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void sr(LocalPlayer a)
		{
		}

		private void bnj()
		{
		}

		private void md(LocalPlayer a)
		{
		}

		private void gid()
		{
		}

		private void gei()
		{
		}
	}
}
