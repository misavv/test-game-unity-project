using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using GorillaLocomotion;
using OPS.Obfuscator.Attribute;
using UnityEngine;

public class ch : MonoBehaviour
{
	[Serializable]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	public class Settings
	{
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[Tooltip("where on your view (meter): x minus = left, y minus = down, z = how far")]
		public Vector3 at;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[Tooltip("text size (player list = .28)")]
		public float size;

		[Min(1f)]
		[Tooltip("lines on screen. old lines go up and away")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int lines;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[Tooltip("letters per second when command typed (like a person)")]
		public float typeSpeed;

		[Tooltip("letters per second of output")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public float outputSpeed;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[ColorUsage(false)]
		public Color color;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[Tooltip("empty = built in font")]
		public Font font;
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class by : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int cwo;

		private string cwp;

		private int cwq;

		public ch cwr;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return va();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return vc();
			}
		}

		[DebuggerHidden]
		private void jyw()
		{
		}

		[DebuggerHidden]
		private void vb()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in vb
			this.vb();
		}

		[DebuggerHidden]
		private string va()
		{
			return null;
		}

		[DebuggerHidden]
		private void uz()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in uz
			this.uz();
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
		private IEnumerator ve()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ve
			return this.ve();
		}

		[DebuggerHidden]
		private void kpp()
		{
		}

		[DebuggerHidden]
		private object vc()
		{
			return null;
		}

		[DebuggerHidden]
		private void ftx()
		{
		}

		[DebuggerHidden]
		public by(int a)
		{
		}

		private bool ks()
		{
			return false;
		}

		private bool hor()
		{
			return false;
		}

		private bool lha()
		{
			return false;
		}

		[DebuggerHidden]
		private void eeh()
		{
		}

		[DebuggerHidden]
		private IEnumerator<string> vd()
		{
			return null;
		}

		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in vd
			return this.vd();
		}

		[SpecialName]
		[DebuggerHidden]
		private string inc()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private string fes()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private string bjg()
		{
			return null;
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class bz : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int cws;

		private string cwt;

		private int cwu;

		public ch cwv;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return vg();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return vi();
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
		private void vh()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in vh
			this.vh();
		}

		[DebuggerHidden]
		private IEnumerator kjp()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private string gzs()
		{
			return null;
		}

		[DebuggerHidden]
		private object vi()
		{
			return null;
		}

		[DebuggerHidden]
		private void gt()
		{
		}

		[DebuggerHidden]
		public bz(int a)
		{
		}

		[DebuggerHidden]
		private IEnumerator vk()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in vk
			return this.vk();
		}

		[DebuggerHidden]
		private void vf()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in vf
			this.vf();
		}

		[SpecialName]
		[DebuggerHidden]
		private object mce()
		{
			return null;
		}

		[DebuggerHidden]
		private string vg()
		{
			return null;
		}

		[DebuggerHidden]
		private void gyw()
		{
		}

		[DebuggerHidden]
		private IEnumerator<string> vj()
		{
			return null;
		}

		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in vj
			return this.vj();
		}

		[SpecialName]
		[DebuggerHidden]
		private object fjc()
		{
			return null;
		}

		[DebuggerHidden]
		private void lrc()
		{
		}

		[DebuggerHidden]
		private void jbo()
		{
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ca : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int cww;

		private string cwx;

		private int cwy;

		public ch cwz;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return vm();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return vo();
			}
		}

		[DebuggerHidden]
		private object vo()
		{
			return null;
		}

		[DebuggerHidden]
		private void exn()
		{
		}

		[DebuggerHidden]
		private IEnumerator vq()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in vq
			return this.vq();
		}

		private bool iuq()
		{
			return false;
		}

		[DebuggerHidden]
		private IEnumerator fkv()
		{
			return null;
		}

		[DebuggerHidden]
		private string vm()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator<string> dj()
		{
			return null;
		}

		[DebuggerHidden]
		private void vl()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in vl
			this.vl();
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

		private bool ckr()
		{
			return false;
		}

		[DebuggerHidden]
		private IEnumerator dnv()
		{
			return null;
		}

		[DebuggerHidden]
		private void osi()
		{
		}

		[DebuggerHidden]
		private IEnumerator<string> gac()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator<string> vp()
		{
			return null;
		}

		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in vp
			return this.vp();
		}

		[DebuggerHidden]
		private void gbg()
		{
		}

		[DebuggerHidden]
		private IEnumerator<string> kbb()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator<string> mtr()
		{
			return null;
		}

		[DebuggerHidden]
		public ca(int a)
		{
		}

		[DebuggerHidden]
		private void vn()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in vn
			this.vn();
		}

		[SpecialName]
		[DebuggerHidden]
		private string eye()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator coq()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator hrx()
		{
			return null;
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class cb : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int cxa;

		private string cxb;

		private int cxc;

		public ch cxd;

		private int cxe;

		private int cxf;

		private int cxg;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return vs();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return vu();
			}
		}

		[DebuggerHidden]
		private object vu()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator cps()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object gia()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator<string> euu()
		{
			return null;
		}

		[DebuggerHidden]
		private void vt()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in vt
			this.vt();
		}

		[DebuggerHidden]
		private string vs()
		{
			return null;
		}

		[DebuggerHidden]
		private void nqp()
		{
		}

		[DebuggerHidden]
		private IEnumerator vw()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in vw
			return this.vw();
		}

		[SpecialName]
		[DebuggerHidden]
		private object bih()
		{
			return null;
		}

		[DebuggerHidden]
		private void vr()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in vr
			this.vr();
		}

		[DebuggerHidden]
		private IEnumerator buf()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object jfm()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator<string> vv()
		{
			return null;
		}

		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in vv
			return this.vv();
		}

		[DebuggerHidden]
		public cb(int a)
		{
		}

		[DebuggerHidden]
		private IEnumerator lcl()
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
		private void emn()
		{
		}

		[DebuggerHidden]
		private IEnumerator bme()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator<string> ncc()
		{
			return null;
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class cc : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int cxh;

		private string cxi;

		private int cxj;

		public ch cxk;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return vz();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return wb();
			}
		}

		[SpecialName]
		[DebuggerHidden]
		private object jzz()
		{
			return null;
		}

		[DebuggerHidden]
		private void bus()
		{
		}

		[DebuggerHidden]
		public cc(int a)
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private string omd()
		{
			return null;
		}

		[DebuggerHidden]
		private void inf()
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

		[SpecialName]
		[DebuggerHidden]
		private string glv()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private string irz()
		{
			return null;
		}

		[DebuggerHidden]
		private void byj()
		{
		}

		[DebuggerHidden]
		private IEnumerator wd()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in wd
			return this.wd();
		}

		[DebuggerHidden]
		private object wb()
		{
			return null;
		}

		[DebuggerHidden]
		private void erf()
		{
		}

		[DebuggerHidden]
		private void vx()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in vx
			this.vx();
		}

		[DebuggerHidden]
		private void wa()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in wa
			this.wa();
		}

		[DebuggerHidden]
		private string vz()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private string fcg()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator<string> wc()
		{
			return null;
		}

		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in wc
			return this.wc();
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class cd : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int cxl;

		private string cxm;

		private int cxn;

		public ch cxo;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return wf();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return wh();
			}
		}

		[DebuggerHidden]
		public cd(int a)
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private string kbd()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private string cdm()
		{
			return null;
		}

		[DebuggerHidden]
		private string wf()
		{
			return null;
		}

		[DebuggerHidden]
		private void wg()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in wg
			this.wg();
		}

		[DebuggerHidden]
		private void npu()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private string cay()
		{
			return null;
		}

		[DebuggerHidden]
		private void kjx()
		{
		}

		[DebuggerHidden]
		private IEnumerator<string> wi()
		{
			return null;
		}

		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in wi
			return this.wi();
		}

		[DebuggerHidden]
		private IEnumerator<string> mbb()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object bzm()
		{
			return null;
		}

		[DebuggerHidden]
		private void ghz()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object nbu()
		{
			return null;
		}

		[DebuggerHidden]
		private void we()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in we
			this.we();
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
		private void ejr()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private string xd()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator wj()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in wj
			return this.wj();
		}

		[DebuggerHidden]
		private object wh()
		{
			return null;
		}

		[DebuggerHidden]
		private void hbw()
		{
		}

		[DebuggerHidden]
		private IEnumerator<string> gsu()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator bfl()
		{
			return null;
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class ce : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int cxp;

		private string cxq;

		private int cxr;

		public ch cxs;

		private int cxt;

		private IEnumerator<string> cxu;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return wm();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return wo();
			}
		}

		[DebuggerHidden]
		private object wo()
		{
			return null;
		}

		[DebuggerHidden]
		private void lmo()
		{
		}

		private void njd()
		{
		}

		private bool lts()
		{
			return false;
		}

		[DebuggerHidden]
		private void hrt()
		{
		}

		private void ihf()
		{
		}

		[DebuggerHidden]
		private IEnumerator wq()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in wq
			return this.wq();
		}

		private void gsx()
		{
		}

		[DebuggerHidden]
		public ce(int a)
		{
		}

		private bool ffm()
		{
			return false;
		}

		[DebuggerHidden]
		private void wk()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in wk
			this.wk();
		}

		private bool lal()
		{
			return false;
		}

		[DebuggerHidden]
		private void wn()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in wn
			this.wn();
		}

		private void wl()
		{
		}

		[DebuggerHidden]
		private string wm()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator<string> lri()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator<string> wp()
		{
			return null;
		}

		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in wp
			return this.wp();
		}

		[DebuggerHidden]
		private IEnumerator ftc()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator klm()
		{
			return null;
		}

		[DebuggerHidden]
		private void bju()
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

		private void duy()
		{
		}

		[DebuggerHidden]
		private IEnumerator gwv()
		{
			return null;
		}

		[DebuggerHidden]
		private void bwb()
		{
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class cf : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int cxv;

		private string cxw;

		private int cxx;

		public ch cxy;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return ws();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return wu();
			}
		}

		[SpecialName]
		[DebuggerHidden]
		private object vg()
		{
			return null;
		}

		private bool ezp()
		{
			return false;
		}

		[SpecialName]
		[DebuggerHidden]
		private object juw()
		{
			return null;
		}

		[DebuggerHidden]
		private void ejp()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private string cxn()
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
		private void bmi()
		{
		}

		[DebuggerHidden]
		private void kqa()
		{
		}

		[SpecialName]
		[DebuggerHidden]
		private object nnf()
		{
			return null;
		}

		[DebuggerHidden]
		private void lio()
		{
		}

		[DebuggerHidden]
		private IEnumerator nww()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator<string> egp()
		{
			return null;
		}

		[DebuggerHidden]
		private string ws()
		{
			return null;
		}

		private bool ckz()
		{
			return false;
		}

		[SpecialName]
		[DebuggerHidden]
		private object dbt()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator ww()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in ww
			return this.ww();
		}

		[DebuggerHidden]
		public cf(int a)
		{
		}

		[DebuggerHidden]
		private void wt()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in wt
			this.wt();
		}

		[DebuggerHidden]
		private void dl()
		{
		}

		[DebuggerHidden]
		private void wr()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in wr
			this.wr();
		}

		[DebuggerHidden]
		private object wu()
		{
			return null;
		}

		[DebuggerHidden]
		private void xr()
		{
		}

		[DebuggerHidden]
		private IEnumerator<string> wv()
		{
			return null;
		}

		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in wv
			return this.wv();
		}

		[DebuggerHidden]
		private void ohb()
		{
		}

		[DebuggerHidden]
		private void onn()
		{
		}
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private sealed class cg : IEnumerable<string>, IEnumerable, IEnumerator<string>, IEnumerator, IDisposable
	{
		private int cxz;

		private string cya;

		private int cyb;

		public ch cyc;

		private int cyd;

		string IEnumerator<string>.Current
		{
			[DebuggerHidden]
			get
			{
				return wy();
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return xa();
			}
		}

		[DebuggerHidden]
		private IEnumerator fck()
		{
			return null;
		}

		[DebuggerHidden]
		private void hke()
		{
		}

		[DebuggerHidden]
		private void cet()
		{
		}

		[DebuggerHidden]
		private object xa()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object nee()
		{
			return null;
		}

		[DebuggerHidden]
		private string wy()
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
		private IEnumerator mpf()
		{
			return null;
		}

		[DebuggerHidden]
		public cg(int a)
		{
		}

		[DebuggerHidden]
		private IEnumerator imi()
		{
			return null;
		}

		[SpecialName]
		[DebuggerHidden]
		private object ieq()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator xc()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in xc
			return this.xc();
		}

		[DebuggerHidden]
		private IEnumerator<string> cpx()
		{
			return null;
		}

		[DebuggerHidden]
		private IEnumerator<string> xb()
		{
			return null;
		}

		IEnumerator<string> IEnumerable<string>.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in xb
			return this.xb();
		}

		[DebuggerHidden]
		private IEnumerator nll()
		{
			return null;
		}

		[DebuggerHidden]
		private void wx()
		{
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in wx
			this.wx();
		}

		[DebuggerHidden]
		private void wz()
		{
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in wz
			this.wz();
		}
	}

	private const char cye = default(char);

	private const char cyf = default(char);

	private static readonly CultureInfo cyg;

	private Settings cyh;

	private Fogman cyi;

	private TextMesh cyj;

	private Material cyk;

	private Font cyl;

	private IEnumerator<string> cym;

	private readonly List<string> cyn;

	private readonly StringBuilder cyo;

	private readonly System.Random cyp;

	private string cyq;

	private string cyr;

	private string cys;

	private string cyt;

	private int cyu;

	private int cyv;

	private int cyw;

	private int cyx;

	private int cyy;

	private bool cyz;

	private float cza;

	private float czb;

	private static readonly string[] czc;

	private string ett => xi();

	[SpecialName]
	private string lzd()
	{
		return null;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void OnDestroy()
	{
	}

	private string xl()
	{
		return null;
	}

	[IteratorStateMachine(typeof(cg))]
	private IEnumerable<string> cdd()
	{
		return null;
	}

	private double loc()
	{
		return 0.0;
	}

	private void xe()
	{
	}

	private static string xg(string a, string b)
	{
		return null;
	}

	private void cki()
	{
	}

	[IteratorStateMachine(typeof(by))]
	private IEnumerable<string> xo()
	{
		return null;
	}

	private string xi()
	{
		return null;
	}

	[IteratorStateMachine(typeof(cc))]
	private IEnumerable<string> xs()
	{
		return null;
	}

	[IteratorStateMachine(typeof(cf))]
	private IEnumerable<string> hio()
	{
		return null;
	}

	[IteratorStateMachine(typeof(cb))]
	private IEnumerable<string> cxi()
	{
		return null;
	}

	[IteratorStateMachine(typeof(cb))]
	private IEnumerable<string> xq()
	{
		return null;
	}

	private string fxt()
	{
		return null;
	}

	[IteratorStateMachine(typeof(ce))]
	private IEnumerable<string> xh()
	{
		return null;
	}

	[IteratorStateMachine(typeof(bz))]
	private IEnumerable<string> fo()
	{
		return null;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	[IteratorStateMachine(typeof(cf))]
	private IEnumerable<string> xr()
	{
		return null;
	}

	private void gaf()
	{
	}

	private string ofn()
	{
		return null;
	}

	[IteratorStateMachine(typeof(cg))]
	private IEnumerable<string> xp()
	{
		return null;
	}

	private string nhh()
	{
		return null;
	}

	[IteratorStateMachine(typeof(bz))]
	private IEnumerable<string> xt()
	{
		return null;
	}

	private double cst()
	{
		return 0.0;
	}

	private float xf(float a, float b)
	{
		return 0f;
	}

	private void fus()
	{
	}

	private string xj()
	{
		return null;
	}

	private string jzs()
	{
		return null;
	}

	[IteratorStateMachine(typeof(cf))]
	private IEnumerable<string> mmp()
	{
		return null;
	}

	[IteratorStateMachine(typeof(cd))]
	private IEnumerable<string> xm()
	{
		return null;
	}

	[IteratorStateMachine(typeof(by))]
	private IEnumerable<string> ibb()
	{
		return null;
	}

	private void xd()
	{
	}

	[IteratorStateMachine(typeof(ce))]
	private IEnumerable<string> fhe()
	{
		return null;
	}

	[IteratorStateMachine(typeof(ca))]
	private IEnumerable<string> xn()
	{
		return null;
	}

	private double gzs()
	{
		return 0.0;
	}

	[NotObfuscatedCause("Because the method might be a method called through reflection.")]
	public static ch Open(Transform cam, Settings s, Fogman f)
	{
		return null;
	}

	public static ch ns(Transform cam, Settings s, Fogman f)
	{
		return null;
	}

	[IteratorStateMachine(typeof(cg))]
	private IEnumerable<string> fwb()
	{
		return null;
	}

	[IteratorStateMachine(typeof(ca))]
	private IEnumerable<string> kfn()
	{
		return null;
	}

	private string kgc()
	{
		return null;
	}

	[IteratorStateMachine(typeof(by))]
	private IEnumerable<string> ejq()
	{
		return null;
	}

	[IteratorStateMachine(typeof(ce))]
	private IEnumerable<string> ekc()
	{
		return null;
	}

	[IteratorStateMachine(typeof(bz))]
	private IEnumerable<string> vp()
	{
		return null;
	}

	private double oob()
	{
		return 0.0;
	}

	[IteratorStateMachine(typeof(ca))]
	private IEnumerable<string> idi()
	{
		return null;
	}

	[IteratorStateMachine(typeof(cf))]
	private IEnumerable<string> bgz()
	{
		return null;
	}

	[IteratorStateMachine(typeof(bz))]
	private IEnumerable<string> vs()
	{
		return null;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private double xk()
	{
		return 0.0;
	}
}
