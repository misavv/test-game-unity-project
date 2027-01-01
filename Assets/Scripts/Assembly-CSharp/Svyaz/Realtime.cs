using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using LiteNetLib;
using LiteNetLib.Utils;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Svyaz
{
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[AddComponentMenu("Svyaz/Realtime")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[DefaultExecutionOrder(-100)]
	public class Realtime : MonoBehaviour
	{
		[Serializable]
		[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
		[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
		[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
		public class JoinRoomOnStartOptions
		{
			[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
			public enum y
			{
				[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
				[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
				RoomName,
				[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
				[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
				NextAvailableRoom,
				[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
				[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
				OfflineRoom
			}

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[SerializeField]
			private bool _enabled;

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[SerializeField]
			private y _mode;

			[SerializeField]
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			private string _roomName;

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[SerializeField]
			private string _roomGroupName;

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			[SerializeField]
			private int _roomCapacity;

			public bool eqk
			{
				get
				{
					return ii();
				}
				set
				{
					ij(value);
				}
			}

			public y eql
			{
				get
				{
					return ik();
				}
				set
				{
					il(value);
				}
			}

			public string eqm
			{
				get
				{
					return im();
				}
				set
				{
					@in(value);
				}
			}

			public string eqn
			{
				get
				{
					return io();
				}
				set
				{
					ip(value);
				}
			}

			public int eqo
			{
				get
				{
					return iq();
				}
				set
				{
					ir(value);
				}
			}

			[SpecialName]
			public void @int(y a)
			{
			}

			[SpecialName]
			public string ifu()
			{
				return null;
			}

			[SpecialName]
			public int gfy()
			{
				return 0;
			}

			public void il(y a)
			{
			}

			[SpecialName]
			public bool bqr()
			{
				return false;
			}

			public void ij(bool a)
			{
			}

			public void ip(string a)
			{
			}

			public void @in(string a)
			{
			}

			public string io()
			{
				return null;
			}

			[SpecialName]
			public y bzp()
			{
				return (y)0;
			}

			public string im()
			{
				return null;
			}

			[SpecialName]
			public string ow()
			{
				return null;
			}

			[SpecialName]
			public int oty()
			{
				return 0;
			}

			[SpecialName]
			public bool cgk()
			{
				return false;
			}

			[SpecialName]
			public void buj(string a)
			{
			}

			public bool ii()
			{
				return false;
			}

			[SpecialName]
			public void njo(int a)
			{
			}

			public int iq()
			{
				return 0;
			}

			[SpecialName]
			public string bpa()
			{
				return null;
			}

			[SpecialName]
			public bool jiy()
			{
				return false;
			}

			[SpecialName]
			public string jlx()
			{
				return null;
			}

			[SpecialName]
			public void drf(y a)
			{
			}

			[SpecialName]
			public string dlf()
			{
				return null;
			}

			[SpecialName]
			public string qx()
			{
				return null;
			}

			[SpecialName]
			public bool med()
			{
				return false;
			}

			[SpecialName]
			public void hag(bool a)
			{
			}

			public y ik()
			{
				return (y)0;
			}

			[SpecialName]
			public void bvh(string a)
			{
			}

			[SpecialName]
			public void dhq(int a)
			{
			}

			public void ir(int a)
			{
			}
		}

		[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
		[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		public struct InstantiateOptions
		{
			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			public bool ownedByClient;

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			public bool preventOwnershipTakeover;

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			public bool destroyWhenOwnerLeaves;

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			public bool destroyWhenLastClientLeaves;

			[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
			public global::Svyaz.Realtime useInstance;
		}

		[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
		internal sealed class z
		{
			public global::Svyaz.Realtime cmf;

			public uint cmg;

			public int cmh;

			public int cmi;

			public byte cmj;

			public byte[] cmk;

			public readonly Dictionary<ushort, byte[]> cml;

			public readonly Dictionary<ushort, int> cmm;

			public bm cmn;

			public bool cmo;

			public bool cmp;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public static readonly InstantiateOptions Defaults;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[SerializeField]
		[Tooltip("join by itself on Start. most maps: OFF (GroupTravel does it, with version)")]
		private JoinRoomOnStartOptions _joinRoomOnStartOptions;

		[Tooltip("relay ip:port. empty = from gist server.txt (normal)")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public string server;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		[Tooltip("move updates per second (avatars, RealtimeTransform)")]
		public float sendRate;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public static string gistServer;

		private static global::Svyaz.Realtime cmq__BackingField;

		private static Action<double> cmr__BackingField;

		private static double cms;

		private static Action<string> cmt__BackingField;

		private string cmu__BackingField;

		private bool cmv__BackingField;

		private bool cmw__BackingField;

		private bn cmx__BackingField;

		private int cmy__BackingField;

		private int cmz__BackingField;

		private int cna__BackingField;

		private bool cnb__BackingField;

		private Action<global::Svyaz.Realtime> cnc__BackingField;

		private Action<global::Svyaz.Realtime> cnd__BackingField;

		private Action<global::Svyaz.Realtime, int> cne__BackingField;

		private Action<global::Svyaz.Realtime, int> cnf__BackingField;

		private Action<global::Svyaz.Realtime> cng__BackingField;

		internal Action<int, NetDataReader> cnh;

		private NetManager cni;

		private NetPeer cnj;

		private bool cnk;

		private bool cnl;

		private bool cnm;

		private bool cnn;

		private bool cno;

		private int cnp;

		private byte[] cnq;

		private Task<IPAddress[]> cnr;

		private int cns;

		private readonly NetDataWriter cnu;

		private readonly NetDataWriter cnv;

		private readonly List<int> cnw;

		private readonly Dictionary<uint, z> cnx;

		private readonly List<bi> cny;

		private readonly System.Random cnz;

		private readonly HashSet<uint> coa;

		private float cob;

		private float coc;

		private float cod;

		private float coe;

		private double cof;

		private double cog;

		private int coh;

		private static readonly List<bm> coi;

		private const string coj = null;

		public JoinRoomOnStartOptions eqp => iv();

		public static global::Svyaz.Realtime cmq
		{
			get
			{
				return iw();
			}
			private set
			{
				ix(value);
			}
		}

		public string cmu
		{
			get
			{
				return jc();
			}
			private set
			{
				jd(value);
			}
		}

		public bool cmv
		{
			get
			{
				return je();
			}
			private set
			{
				jf(value);
			}
		}

		public bool cmw
		{
			get
			{
				return jg();
			}
			private set
			{
				jh(value);
			}
		}

		public bool eqq => ji();

		public bn cmx
		{
			get
			{
				return jj();
			}
			private set
			{
				jk(value);
			}
		}

		public int cmy
		{
			get
			{
				return jl();
			}
			private set
			{
				jm(value);
			}
		}

		public IReadOnlyList<int> eqr => jn();

		public int cmz
		{
			get
			{
				return jo();
			}
			private set
			{
				jp(value);
			}
		}

		public int cna
		{
			get
			{
				return jq();
			}
			private set
			{
				jr(value);
			}
		}

		public int eqs => js();

		public bool cnb
		{
			get
			{
				return jt();
			}
			private set
			{
				ju(value);
			}
		}

		internal double eqt => kf();

		public static event Action<double> cmr
		{
			add
			{
				iy(value);
			}
			remove
			{
				iz(value);
			}
		}

		public static event Action<string> cmt
		{
			add
			{
				ja(value);
			}
			remove
			{
				jb(value);
			}
		}

		public event Action<global::Svyaz.Realtime> cnc
		{
			add
			{
				jv(value);
			}
			remove
			{
				jw(value);
			}
		}

		public event Action<global::Svyaz.Realtime> cnd
		{
			add
			{
				jx(value);
			}
			remove
			{
				jy(value);
			}
		}

		public event Action<global::Svyaz.Realtime, int> cne
		{
			add
			{
				jz(value);
			}
			remove
			{
				ka(value);
			}
		}

		public event Action<global::Svyaz.Realtime, int> cnf
		{
			add
			{
				kb(value);
			}
			remove
			{
				kc(value);
			}
		}

		public event Action<global::Svyaz.Realtime> cng
		{
			add
			{
				kd(value);
			}
			remove
			{
				ke(value);
			}
		}

		private void lq(z a, ushort b, byte[] c)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void otc(Action<global::Svyaz.Realtime> a)
		{
		}

		private void kr()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void fvw(int a)
		{
		}

		private void juv(bo a)
		{
		}

		public static void ja(Action<string> a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public string lcf()
		{
			return null;
		}

		private void gin()
		{
		}

		private static void wu(DisconnectInfo a, out double b, out string c)
		{
			b = default;
			c = null;
		}

		[CompilerGenerated]
		private void lgn(NetPeer a, NetPacketReader b, byte c, DeliveryMethod d)
		{
		}

		internal void jez(z a, ushort b, bi c)
		{
		}

		public void ke(Action<global::Svyaz.Realtime> a)
		{
		}

		private bool kn(string a)
		{
			return false;
		}

		[SpecialName]
		[CompilerGenerated]
		public string hvj()
		{
			return null;
		}

		private static string exl(Transform a)
		{
			return null;
		}

		internal void lo(z a)
		{
		}

		private void kyh()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public int nzw()
		{
			return 0;
		}

		private static void lx(bm a, global::Svyaz.Realtime b)
		{
		}

		public int jo()
		{
			return 0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int ggo()
		{
			return 0;
		}

		private void idq(NetDataReader a)
		{
		}

		private void la(NetDataReader a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public static global::Svyaz.Realtime jzr()
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		public bn nxv()
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		private void fah(int a)
		{
		}

		private GameObject bor(z a, GameObject b)
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		public void gnd(Action<global::Svyaz.Realtime, int> a)
		{
		}

		private static void ix(global::Svyaz.Realtime a)
		{
		}

		public static GameObject jzj(string a)
		{
			return null;
		}

		private static void mkn(bm a, global::Svyaz.Realtime b)
		{
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		private static void lnh()
		{
		}

		[CompilerGenerated]
		private void gof(NetPeer a, NetPacketReader b, byte c, DeliveryMethod d)
		{
		}

		public void bxk(string a, bn.ConnectOptions b = default(bn.ConnectOptions))
		{
		}

		private static void kv(DisconnectInfo a, out double b, out string c)
		{
			b = default;
			c = null;
		}

		private void mhr()
		{
		}

		private void bnr(DeliveryMethod a = (DeliveryMethod)2)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void hej(Action<global::Svyaz.Realtime> a)
		{
		}

		public void jv(Action<global::Svyaz.Realtime> a)
		{
		}

		private void lb()
		{
		}

		public static void jb(Action<string> a)
		{
		}

		public static GameObject li(string a, Vector3 b, Quaternion c, InstantiateOptions d)
		{
			return null;
		}

		public void gkl()
		{
		}

		private void bvk()
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
		}

		public static void lm(GameObject a)
		{
		}

		private void led()
		{
		}

		public void ki(string a, bn.ConnectOptions b = default(bn.ConnectOptions))
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void cxx(Action<global::Svyaz.Realtime> a)
		{
		}

		public void kg(string a, int b, bn.ConnectOptions c = default(bn.ConnectOptions), bn.QuickmatchOptions d = default(bn.QuickmatchOptions))
		{
		}

		public void fan(string a, string b, bn.ConnectOptions c = default(bn.ConnectOptions), bn.QuickmatchOptions d = default(bn.QuickmatchOptions))
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void dsf(Action<global::Svyaz.Realtime, int> a)
		{
		}

		private GameObject opq(string a, Vector3 b, Quaternion c, InstantiateOptions d)
		{
			return null;
		}

		private void kp()
		{
		}

		public int jl()
		{
			return 0;
		}

		[SpecialName]
		[CompilerGenerated]
		public static void otz(Action<double> a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void mka(Action<global::Svyaz.Realtime> a)
		{
		}

		public static global::Svyaz.Realtime iw()
		{
			return null;
		}

		private void jk(bn a)
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
		}

		private GameObject dca(string a, Vector3 b, Quaternion c, InstantiateOptions d)
		{
			return null;
		}

		[SpecialName]
		public IReadOnlyList<int> nwj()
		{
			return null;
		}

		public static GameObject lg(string a)
		{
			return null;
		}

		public void nfy(string a, bn.ConnectOptions b = default(bn.ConnectOptions))
		{
		}

		public void kb(Action<global::Svyaz.Realtime, int> a)
		{
		}

		private void ein()
		{
		}

		private void mzz(DeliveryMethod a = (DeliveryMethod)2)
		{
		}

		private void le(z a, ushort b, byte[] c)
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void LateUpdate()
		{
		}

		public bool jg()
		{
			return false;
		}

		[SpecialName]
		public int jgo()
		{
			return 0;
		}

		private GameObject lj(string a, Vector3 b, Quaternion c, InstantiateOptions d)
		{
			return null;
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		private static void dw()
		{
		}

		private GameObject lk(z a, GameObject b)
		{
			return null;
		}

		private void ko(byte[] a)
		{
		}

		public static void iy(Action<double> a)
		{
		}

		private void ku(NetPeer a, DisconnectInfo b)
		{
		}

		public void dwm(string a, int b, bn.ConnectOptions c = default(bn.ConnectOptions), bn.QuickmatchOptions d = default(bn.QuickmatchOptions))
		{
		}

		internal void lp(z a, ushort b, bi c)
		{
		}

		private void nol()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void koh(Action<global::Svyaz.Realtime, int> a)
		{
		}

		public void ccg()
		{
		}

		private void lt(int a, NetDataReader b)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public static global::Svyaz.Realtime okb()
		{
			return null;
		}

		public void jy(Action<global::Svyaz.Realtime> a)
		{
		}

		public static void iz(Action<double> a)
		{
		}

		private void jd(string a)
		{
		}

		public void jx(Action<global::Svyaz.Realtime> a)
		{
		}

		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		private static void hxh()
		{
		}

		public static GameObject bot(string a)
		{
			return null;
		}

		private void jm(int a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public static void bbp(Action<double> a)
		{
		}

		private void kkg(bo a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void eex(string a)
		{
		}

		[SpecialName]
		public IReadOnlyList<int> hcu()
		{
			return null;
		}

		public static GameObject ory(string a, InstantiateOptions b)
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		public static void fcl(Action<double> a)
		{
		}

		private static void lv(Scene a, LoadSceneMode b)
		{
		}

		private void nzu(NetDataReader a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void hmr(Action<global::Svyaz.Realtime> a)
		{
		}

		public void ib()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public static global::Svyaz.Realtime kmm()
		{
			return null;
		}

		private void ln(bm a, z b)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public bool iof()
		{
			return false;
		}

		[CompilerGenerated]
		private void ixf(NetPeer a, NetPacketReader b, byte c, DeliveryMethod d)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void jfe(bool a)
		{
		}

		private static string dtq(Transform a)
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool ocz()
		{
			return false;
		}

		[SpecialName]
		[CompilerGenerated]
		public static void mnk(Action<double> a)
		{
		}

		public string jc()
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		private void gfs(int a)
		{
		}

		private GameObject fyj(z a, GameObject b)
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		public bn hon()
		{
			return null;
		}

		private void cmw(int a, NetDataReader b)
		{
		}

		public void jz(Action<global::Svyaz.Realtime, int> a)
		{
		}

		public void jzo(string a, string b, bn.ConnectOptions c = default(bn.ConnectOptions), bn.QuickmatchOptions d = default(bn.QuickmatchOptions))
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void chf(int a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void dtr(int a)
		{
		}

		private void jf(bool a)
		{
		}

		public bool jt()
		{
			return false;
		}

		private void jh(bool a)
		{
		}

		[SpecialName]
		public IReadOnlyList<int> egx()
		{
			return null;
		}

		public void faq()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public int nbz()
		{
			return 0;
		}

		private static void ew(bm a, global::Svyaz.Realtime b)
		{
		}

		public void oqb()
		{
		}

		private void mhx(DeliveryMethod a = (DeliveryMethod)2)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void blh(int a)
		{
		}

		[SpecialName]
		public bool kqm()
		{
			return false;
		}

		public void kh(string a, string b, bn.ConnectOptions c = default(bn.ConnectOptions), bn.QuickmatchOptions d = default(bn.QuickmatchOptions))
		{
		}

		internal void coz(z a, ushort b, bi c)
		{
		}

		public void mow(string a, bn.ConnectOptions b = default(bn.ConnectOptions))
		{
		}

		public static void epo(GameObject a)
		{
		}

		private void jto()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public bool gvx()
		{
			return false;
		}

		public int jq()
		{
			return 0;
		}

		public static void nij(bm a)
		{
		}

		public void jsw()
		{
		}

		public void kj()
		{
		}

		internal void drq(z a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void bfy(Action<global::Svyaz.Realtime, int> a)
		{
		}

		private GameObject evc(string a, Vector3 b, Quaternion c, InstantiateOptions d)
		{
			return null;
		}

		private void lnz(NetDataReader a)
		{
		}

		private void lf(double a, double b)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void jwc(Action<global::Svyaz.Realtime> a)
		{
		}

		private void msz(bm a, z b)
		{
		}

		private void fav(DeliveryMethod a = (DeliveryMethod)2)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void fho(Action<global::Svyaz.Realtime> a)
		{
		}

		private void nww()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void kty(bool a)
		{
		}

		private void nms()
		{
		}

		private static string lpe(Transform a)
		{
			return null;
		}

		private void lak()
		{
		}

		private void epx()
		{
		}

		private void lxf(string a)
		{
		}

		private void jr(int a)
		{
		}

		public static GameObject lh(string a, InstantiateOptions b)
		{
			return null;
		}

		[SpecialName]
		public int nvy()
		{
			return 0;
		}

		[CompilerGenerated]
		private void ly(NetPeer a, NetPacketReader b, byte c, DeliveryMethod d)
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnEnable()
		{
		}

		public JoinRoomOnStartOptions iv()
		{
			return null;
		}

		private void fcr()
		{
		}

		private static string lw(Transform a)
		{
			return null;
		}

		public static GameObject ljy(string a)
		{
			return null;
		}

		private void kl()
		{
		}

		private void fkt(int a, NetDataReader b)
		{
		}

		private void jyt()
		{
		}

		private void iti(int a, NetDataReader b)
		{
		}

		private void iab()
		{
		}

		public void kd(Action<global::Svyaz.Realtime> a)
		{
		}

		private void kz(NetDataReader a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void gll(Action<global::Svyaz.Realtime, int> a)
		{
		}

		private void kq(string a)
		{
		}

		[SpecialName]
		public bool cag()
		{
			return false;
		}

		private void nsb()
		{
		}

		public static void ll(bm a)
		{
		}

		private void iys(z a, ushort b, byte[] c)
		{
		}

		public void nev()
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDestroy()
		{
		}

		internal void jch(z a)
		{
		}

		private void jp(int a)
		{
		}

		public void dws()
		{
		}

		private void nau()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public int jrk()
		{
			return 0;
		}

		public static void hcy(bm a)
		{
		}

		private static void lcp(bm a, global::Svyaz.Realtime b)
		{
		}

		private void ks()
		{
		}

		public bool je()
		{
			return false;
		}

		public void jw(Action<global::Svyaz.Realtime> a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void dns(bool a)
		{
		}

		private void dgm()
		{
		}

		private void ls()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void htz(string a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void dyx(Action<global::Svyaz.Realtime> a)
		{
		}

		[SpecialName]
		public bool ltl()
		{
			return false;
		}

		private void dnr(string a)
		{
		}

		private void nxw()
		{
		}

		internal void lu(NetDataWriter a, DeliveryMethod b, int c = -1)
		{
		}

		private z ld(uint a)
		{
			return null;
		}

		private bool kcj(string a)
		{
			return false;
		}

		internal void fbk(z a)
		{
		}

		public void kk()
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Has RuntimeInitializeOnLoadMethodAttribute.")]
		[RuntimeInitializeOnLoadMethod((RuntimeInitializeLoadType)1)]
		private static void Hook()
		{
		}

		private void njp(bo a)
		{
		}

		private void kw(bo a)
		{
		}

		private void k()
		{
		}

		private void dbf()
		{
		}

		public int js()
		{
			return 0;
		}

		public void fsz(string a, string b, bn.ConnectOptions c = default(bn.ConnectOptions), bn.QuickmatchOptions d = default(bn.QuickmatchOptions))
		{
		}

		private void lcj()
		{
		}

		private void mub()
		{
		}

		private void irw()
		{
		}

		public void km()
		{
		}

		private void jtp(NetDataReader a)
		{
		}

		private void kt(NetPeer a)
		{
		}

		public void ka(Action<global::Svyaz.Realtime, int> a)
		{
		}

		private void ju(bool a)
		{
		}

		private void hhi(NetDataReader a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void mtf(bool a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void epj(Action<global::Svyaz.Realtime, int> a)
		{
		}

		public void kc(Action<global::Svyaz.Realtime, int> a)
		{
		}

		private void nlo()
		{
		}

		private z dps(uint a)
		{
			return null;
		}

		internal void isk(NetDataWriter a, DeliveryMethod b, int c = -1)
		{
		}

		public IReadOnlyList<int> jn()
		{
			return null;
		}

		private void djn()
		{
		}

		private void lr()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public bool hff()
		{
			return false;
		}

		private void lmi()
		{
		}

		private void cvv()
		{
		}

		public static GameObject ltr(string a, InstantiateOptions b)
		{
			return null;
		}

		private GameObject myt(string a, Vector3 b, Quaternion c, InstantiateOptions d)
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		public int hml()
		{
			return 0;
		}

		private void jco()
		{
		}

		public bool ji()
		{
			return false;
		}

		[SpecialName]
		public bool kff()
		{
			return false;
		}

		private void ipc()
		{
		}

		private void mbx()
		{
		}

		public static void jde(bm a)
		{
		}

		[SpecialName]
		public int cir()
		{
			return 0;
		}

		private void ky(NetDataReader a)
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Start()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void fdk(Action<global::Svyaz.Realtime> a)
		{
		}

		private void nbs(string a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public static void eir(Action<double> a)
		{
		}

		internal void onc(z a, ushort b, bi c)
		{
		}

		private void jcy()
		{
		}

		private void ijd()
		{
		}

		private void lc()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public bn jwt()
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		public void jts(Action<global::Svyaz.Realtime> a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public bool jbf()
		{
			return false;
		}

		private void duz()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void fkg(string a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void gx(Action<global::Svyaz.Realtime> a)
		{
		}

		private void naw(z a, ushort b, byte[] c)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void ine(Action<global::Svyaz.Realtime> a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void dsc(int a)
		{
		}

		private bool xp(string a)
		{
			return false;
		}

		[SpecialName]
		[CompilerGenerated]
		public void bfv(Action<global::Svyaz.Realtime> a)
		{
		}

		public bn jj()
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		public void idl(Action<global::Svyaz.Realtime> a)
		{
		}

		private void fgy(NetDataReader a)
		{
		}

		private void ecw()
		{
		}

		private void kx(DeliveryMethod a = (DeliveryMethod)2)
		{
		}

		[CompilerGenerated]
		private void bfw(NetPeer a, NetPacketReader b, byte c, DeliveryMethod d)
		{
		}

		private void njb()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		private void ehg(int a)
		{
		}

		internal double kf()
		{
			return 0.0;
		}
	}
}
