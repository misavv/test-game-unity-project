using System;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace Svyaz
{
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[DefaultExecutionOrder(-90)]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[AddComponentMenu("Svyaz/Realtime Avatar")]
	public class RealtimeAvatar : bg<ba>
	{
		[Serializable]
		[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
		[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		public class LocalPlayer
		{
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			public Transform root;

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			public Transform head;

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			public Transform leftHand;

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			public Transform rightHand;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[SerializeField]
		private Transform _head;

		[SerializeField]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		private Transform _leftHand;

		[SerializeField]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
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

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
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

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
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

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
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

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void FixedUpdate()
		{
		}

		public Transform mb()
		{
			return null;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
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
