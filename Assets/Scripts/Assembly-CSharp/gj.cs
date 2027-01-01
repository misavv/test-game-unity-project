using System.Runtime.InteropServices;
using OPS.Obfuscator.Attribute;
using UnityEngine;

public class gj : MonoBehaviour
{
	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private enum gh
	{
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		False,
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		True
	}

	[NotObfuscatedCause("Namespace: Is a nested class and has no namespace.")]
	private enum gi
	{
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		EyeLevel,
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		FloorLevel,
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
		Count
	}

	private static bool env;

	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
	private void Update()
	{
	}

	private void idb()
	{
	}

	[PreserveSig]
	[NotObfuscatedCause("Because of compatibility component: .Net Framework - Compatibility : Is Special.")]
	private static extern gh ovrp_SetTrackingOriginType(gi originType);

	private void bnj()
	{
	}

	private void ewb()
	{
	}
}
