using System;
using System.Collections.Generic;
using OPS.Obfuscator.Attribute;
using UnityEngine;
using UnityEngine.XR;

[DefaultExecutionOrder(60)]
public class ez : bg<fa>
{
	public enum ex
	{
		Left,
		Right
	}

	public enum ey
	{
		Grip,
		Trigger
	}

	[Serializable]
	public class Finger
	{
		[Tooltip("finger bone. first bone of finger is best")]
		public Transform bone;

		public ex hand;

		[Tooltip("what button bend this finger")]
		public ey input;

		[Tooltip("rotation when button full pressed, degree, local axis of bone. try (0,0,-70) or (-70,0,0), check in Play mode")]
		public Vector3 rotation;

		[Range(1f, 4f)]
		[Tooltip("how many bones down the finger also bend (child of child). 1 = only this bone")]
		public int segments;

		[NonSerialized]
		public readonly List<Transform> bones;

		[NonSerialized]
		public readonly List<Quaternion> rest;
	}

	public Finger[] fingers;

	[Range(1f, 40f)]
	[Tooltip("bigger = faster follow, smaller = smoother")]
	public float smoothing;

	private float dxa;

	private float dxb;

	private float dxc;

	private float dxd;

	public static readonly float[] TestInput;

	[NonSerialized]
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

	private void Start()
	{
	}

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
