using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

[DefaultExecutionOrder(50)]
public class es : MonoBehaviour
{
	[Serializable]
	public class Arm
	{
		[Tooltip("where arm reach to. Left Hand / Right Hand of avatar")]
		public Transform target;

		public Transform upperArm;

		public Transform lowerArm;

		[Tooltip("hand bone. empty = first child of lower arm")]
		public Transform hand;

		[Tooltip("empty = it make itself on start")]
		public Transform pole;

		[Tooltip("hand rotated wrong? rotate here (in Play mode)")]
		public Vector3 handRotationOffset;

		[NonSerialized]
		public Quaternion upperRest;

		[NonSerialized]
		public Quaternion lowerRest;

		[NonSerialized]
		public Quaternion handRest;

		[NonSerialized]
		public bool ready;
	}

	public Arm left;

	public Arm right;

	[Tooltip("poles attach here. empty = Body from GorillaAvatar, or root")]
	public Transform poleParent;

	[Tooltip("how far pole from elbow (m)")]
	public float poleDistance;

	public bool matchHandRotation;

	private Transform brs(Arm a, string b)
	{
		return null;
	}

	private void OnDrawGizmosSelected()
	{
	}

	private Transform nqi(Arm a, string b)
	{
		return null;
	}

	private void brt(Arm a)
	{
	}

	private Transform gue(Arm a, string b)
	{
		return null;
	}

	private Transform gkp(Arm a, string b)
	{
		return null;
	}

	private void gkt()
	{
	}

	private void csr()
	{
	}

	private void brr(Arm a, string b)
	{
	}

	private void Start()
	{
	}

	private void LateUpdate()
	{
	}
}
