using System.Runtime.CompilerServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace GorillaLocomotion
{
	[NotObfuscatedCause("Class: Because the type might be a type called through reflection.")]
	[NotObfuscatedCause("Namespace: Because the type might be a type called through reflection.")]
	[RequireComponent(typeof(bl))]
	public class Flesh : bg<bu>
	{
		[Tooltip("hand this close (meter) + grip = grab")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float grabDistance;

		[Tooltip("fall, meter per second per second")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float gravity;

		[Tooltip("throw = hand speed x this")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float throwPower;

		[Tooltip("max throw speed, meter per second")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float maxSpeed;

		[Tooltip("size when it hit floor and walls, meter")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float radius;

		[Tooltip("fall below this height (world y) = back where it was before somebody grabbed it")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public float resetY;

		[Tooltip("it always have this rotation (world). dont matter how you hold or throw")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Vector3 lockedRotation;

		[Tooltip("color on placeholder model. white = no change (for your own model)")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
		public Color tint;

		private static Flesh cux__BackingField;

		private bool cuy__BackingField;

		private bl cuz;

		private Renderer[] cva;

		private int cvb;

		private bool cvc;

		private bool cvd;

		private Vector3 cve;

		private Vector3 cvf;

		private readonly bool[] cvg;

		private readonly bool[] cvh;

		private readonly Vector3[] cvi;

		private readonly Vector3[] cvj;

		public static Flesh cux
		{
			get
			{
				return tr();
			}
			private set
			{
				ts(value);
			}
		}

		public bu esv => tt();

		public bool cuy
		{
			get
			{
				return tu();
			}
			set
			{
				tv(value);
			}
		}

		private Quaternion esw => tw();

		public static Flesh tr()
		{
			return null;
		}

		private static void ts(Flesh a)
		{
		}

		private static Transform lpw(gc a, int b)
		{
			return null;
		}

		public bool tu()
		{
			return false;
		}

		public void tv(bool a)
		{
		}

		public bu tt()
		{
			return null;
		}

		public void nsm(double a, Vector3 b)
		{
		}

		private static bool boq(int i)
		{
			return false;
		}

		[SpecialName]
		[CompilerGenerated]
		public static Flesh im()
		{
			return null;
		}

		private void kro()
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Update()
		{
		}

		private void fvo(int a)
		{
		}

		private static bool gur(int i)
		{
			return false;
		}

		private void cyg(gc a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public static Flesh myj()
		{
			return null;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDestroy()
		{
		}

		private void ua(float a)
		{
		}

		[NotObfuscatedCause("Because the method might be a method called through reflection.")]
		private static bool Grip(int i)
		{
			return false;
		}

		private void lze()
		{
		}

		private void luu(float a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public bool bus()
		{
			return false;
		}

		public void tx(double a, Vector3 b)
		{
		}

		private static Transform mvm(gc a, int b)
		{
			return null;
		}

		private static Transform xv(gc a, int b)
		{
			return null;
		}

		private void fwn(gc a)
		{
		}

		private void gvg(float a)
		{
		}

		private void kmk(float a)
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void otz(bool a)
		{
		}

		private void tz(int a)
		{
		}

		private void huj()
		{
		}

		private void va()
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
		}

		private static Transform uc(gc a, int b)
		{
			return null;
		}

		private static Transform hrp(gc a, int b)
		{
			return null;
		}

		private void exb()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public bool nij()
		{
			return false;
		}

		private void etv()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void fjd(bool a)
		{
		}

		private void kjn(int a)
		{
		}

		private void ty(gc a)
		{
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void OnDrawGizmosSelected()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public bool biu()
		{
			return false;
		}

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void LateUpdate()
		{
		}

		[SpecialName]
		[CompilerGenerated]
		public void cjp(bool a)
		{
		}

		private bool ub()
		{
			return false;
		}

		private Quaternion tw()
		{
			return default;
		}

		[SpecialName]
		[CompilerGenerated]
		public static Flesh mkw()
		{
			return null;
		}

		[SpecialName]
		[CompilerGenerated]
		public void fip(bool a)
		{
		}

		private void bvu(float a)
		{
		}
	}
}
