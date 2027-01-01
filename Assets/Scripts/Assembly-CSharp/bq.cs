using OPS.Obfuscator.Attribute;

internal enum bq : byte
{
	[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	Pose,
	[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
	[NotObfuscatedCause("Because of the 'Obfuscate enum values' setting.")]
	Voice
}
