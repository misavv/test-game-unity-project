using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class dr : MonoBehaviour
{
	[Tooltip("one character from Sun Code > Characters = types it. del = erase one")]
	public string key;

	[NonSerialized]
	public Collider box;

	[NonSerialized]
	public bool held;
}
