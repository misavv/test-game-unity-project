using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace Svyaz
{
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[AddComponentMenu("Svyaz/Realtime Avatar Manager")]
	[RequireComponent(typeof(global::Svyaz.Realtime))]
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	public class RealtimeAvatarManager : MonoBehaviour
	{
		[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
		public delegate void AvatarCreatedDestroyed(RealtimeAvatarManager avatarManager, RealtimeAvatar avatar, bool isLocalAvatar);

		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		private sealed class bb
		{
			public RealtimeAvatar coo;

			public Func<KeyValuePair<int, RealtimeAvatar>, bool> cop;

			internal bool nyg(KeyValuePair<int, RealtimeAvatar> a)
			{
				return false;
			}

			internal bool ml(KeyValuePair<int, RealtimeAvatar> a)
			{
				return false;
			}

			internal bool elj(KeyValuePair<int, RealtimeAvatar> a)
			{
				return false;
			}

			internal bool gth(KeyValuePair<int, RealtimeAvatar> a)
			{
				return false;
			}
		}

		[Tooltip("must be in a Resources folder")]
		[SerializeField]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		private GameObject _localAvatarPrefab;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[SerializeField]
		private RealtimeAvatar.LocalPlayer _localPlayer;

		private RealtimeAvatar coq__BackingField;

		private readonly Dictionary<int, RealtimeAvatar> cor__BackingField;

		private AvatarCreatedDestroyed cos__BackingField;

		private AvatarCreatedDestroyed cot__BackingField;

		private global::Svyaz.Realtime cou;

		public GameObject eqx
		{
			get
			{
				return mm();
			}
			set
			{
				mn(value);
			}
		}

		public RealtimeAvatar.LocalPlayer eqy => mo();

		public RealtimeAvatar coq
		{
			get
			{
				return mp();
			}
			private set
			{
				mq(value);
			}
		}

		public Dictionary<int, RealtimeAvatar> cor => mr();

		public event AvatarCreatedDestroyed cos
		{
			add
			{
				ms(value);
			}
			remove
			{
				mt(value);
			}
		}

		public event AvatarCreatedDestroyed cot
		{
			add
			{
				mu(value);
			}
			remove
			{
				mv(value);
			}
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
		}

		[SpecialName]
		public GameObject esj()
		{
			return null;
		}

		public RealtimeAvatar.LocalPlayer mo()
		{
			return null;
		}

		public void mx()
		{
		}

		private void lwr()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void irf(AvatarCreatedDestroyed a)
		{
		}

		[SpecialName]
		public GameObject ess()
		{
			return null;
		}

		private void df()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void jbe(AvatarCreatedDestroyed a)
		{
		}

		public void mv(AvatarCreatedDestroyed a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void jjj(AvatarCreatedDestroyed a)
		{
		}

		public void ial()
		{
		}

		public RealtimeAvatar mp()
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		public void lhh(AvatarCreatedDestroyed a)
		{
		}

		public void ms(AvatarCreatedDestroyed a)
		{
		}

		internal void ccp(RealtimeAvatar a)
		{
		}

		internal void mz(int a, RealtimeAvatar b)
		{
		}

		public Dictionary<int, RealtimeAvatar> mr()
		{
			return null;
		}

		public void mt(AvatarCreatedDestroyed a)
		{
		}

		[SpecialName]
		public RealtimeAvatar.LocalPlayer odr()
		{
			return null;
		}

		public void mu(AvatarCreatedDestroyed a)
		{
		}

		private void zq()
		{
		}

		[SpecialName]
		public GameObject fep()
		{
			return null;
		}

		private void cnz()
		{
		}

		internal void eaq(int a, RealtimeAvatar b)
		{
		}

		private void p()
		{
		}

		private void nkv()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public RealtimeAvatar hjg()
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		public Dictionary<int, RealtimeAvatar> lum()
		{
			return null;
		}

		[SpecialName]
		public RealtimeAvatar.LocalPlayer jms()
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		private void huo(RealtimeAvatar a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void ccw(AvatarCreatedDestroyed a)
		{
		}

		internal void ohv(RealtimeAvatar a)
		{
		}

		public void my()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void mok(RealtimeAvatar a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public Dictionary<int, RealtimeAvatar> gjd()
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		public Dictionary<int, RealtimeAvatar> eai()
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		private void bio(RealtimeAvatar a)
		{
		}

		[SpecialName]
		public GameObject byq()
		{
			return null;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnEnable()
		{
		}

		[SpecialName]
		public RealtimeAvatar.LocalPlayer brd()
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		public void iln(AvatarCreatedDestroyed a)
		{
		}

		public void ndv()
		{
		}

		public GameObject mm()
		{
			return null;
		}

		private void kk()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void jeb(AvatarCreatedDestroyed a)
		{
		}

		private void jia()
		{
		}

		internal void na(RealtimeAvatar a)
		{
		}

		private void ope()
		{
		}

		private void fgk()
		{
		}

		private void gl()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void nsz(AvatarCreatedDestroyed a)
		{
		}

		private void cif()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void npc(AvatarCreatedDestroyed a)
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDisable()
		{
		}

		private void mw(global::Svyaz.Realtime a)
		{
		}

		public void mn(GameObject a)
		{
		}

		private void ob()
		{
		}

		public void bdo()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void cty(AvatarCreatedDestroyed a)
		{
		}

		public void nkj()
		{
		}

		private void mq(RealtimeAvatar a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public Dictionary<int, RealtimeAvatar> itt()
		{
			return null;
		}

		internal void kpa(int a, RealtimeAvatar b)
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDestroy()
		{
		}

		[SpecialName]
		public RealtimeAvatar.LocalPlayer ibg()
		{
			return null;
		}

		internal void dms(RealtimeAvatar a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void buy(RealtimeAvatar a)
		{
		}
	}
}
