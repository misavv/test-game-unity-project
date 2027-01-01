using OPS.Obfuscator.Attribute;
using UnityEngine;

namespace Normal.Realtime.Examples
{
	[NotObfuscatedCause("Class: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	[NotObfuscatedCause("Namespace: Because of compatibility component: Unity - Compatibility : The class or base class contains some serializeable fields and the 'Serialize Fields' settings is deactivated.")]
	public class CubePlayerManager : MonoBehaviour
	{
		[SerializeField]
		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : The field is serializable and the settings 'Obfuscate SerializeAble fields' got deactivated.")]
		private GameObject _prefab;

		private global::Normal.Realtime.Realtime enj;

		[NotObfuscatedCause("Because of compatibility component: Unity - Compatibility : Is MonoBehaviour Method.")]
		private void Awake()
		{
		}

		private void bbv()
		{
		}

		private void orj()
		{
		}

		private void cil(global::Normal.Realtime.Realtime a)
		{
		}
	}
}
