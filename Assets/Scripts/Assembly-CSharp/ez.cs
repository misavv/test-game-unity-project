using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.XR;

[DefaultExecutionOrder(60)]
public class ez : bg<fa>
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public enum ex
	{
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		Left,
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Right
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public enum ey
	{
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Grip,
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		Trigger
	}

	[Serializable]
	[NotObfuscatedCause("Class: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: .Net Framework - Compatibility : Because of the 'Do not obfuscate serializable classes' settings.")]
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	public class Finger
	{
		[Tooltip("finger bone. first bone of finger is best")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public Transform bone;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public ex hand;

		[Tooltip("what button bend this finger")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public ey input;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[Tooltip("rotation when button full pressed, degree, local axis of bone. try (0,0,-70) or (-70,0,0), check in Play mode")]
		public Vector3 rotation;

		[Range(1f, 4f)]
		[Tooltip("how many bones down the finger also bend (child of child). 1 = only this bone")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public int segments;

		[NonSerialized]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public readonly List<Transform> bones;

		[NonSerialized]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		public readonly List<Quaternion> rest;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Finger[] fingers;

	[Range(1f, 40f)]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("bigger = faster follow, smaller = smoother")]
	public float smoothing;

	private float dxa;

	private float dxb;

	private float dxc;

	private float dxd;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public static readonly float[] TestInput;

	[NonSerialized]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public float[] manual;

	private void fv()
	{
	}

	private void juk()
	{
	}

	private void ihe()
	{
	}

	private void ww()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Start()
	{
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void LateUpdate()
	{
	}

	private void dih()
	{
	}

	private static float kqp(XRNode a, InputFeatureUsage<float> b)
	{
		return 0f;
	}

	private static float mea(float a, float b)
	{
		return 0f;
	}

	private static float btl(XRNode a, InputFeatureUsage<float> b)
	{
		return 0f;
	}

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private static float btm(float a, float b)
	{
		return 0f;
	}

	private float btk(int a, XRNode b, InputFeatureUsage<float> c)
	{
		return 0f;
	}
}
