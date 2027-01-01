using System;
using OPS.Obfuscator.Attribute;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class dr : MonoBehaviour
{
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	[Tooltip("one character from Sun Code > Characters = types it. del = erase one")]
	public string key;

	[NonSerialized]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public Collider box;

	[NonSerialized]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The class is a Unity class (MonoBehaviour/...) and the setting 'Obfuscate Public unity fields' is deactivated.")]
	public bool held;
}
