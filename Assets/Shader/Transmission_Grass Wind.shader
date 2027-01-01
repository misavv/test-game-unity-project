Shader "Transmission/Grass Wind" {
	Properties {
		_MainTex ("Grass RGBA", 2D) = "white" {}
		_Color ("Tint", Vector) = (0.65,0.8,0.5,1)
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.45
		_WindStrength ("wind (metres)", Range(0, 2)) = 0.15
		_WindSpeed ("Wind speed", Range(0, 10)) = 2
		_WindScale ("gust freq", Range(0.01, 5)) = 0.6
		_WindDirection ("Wind direction XZ", Vector) = (1,0,0.3,0)
		_RootHeight ("bend start height (m)", Float) = 0
		_BladeHeight ("bend full height (m)", Float) = 1
		[HideInInspector] _GrassFade ("fade start/end (grass field set it)", Vector) = (10000,10001,0,0)
		[HideInInspector] _ProbeLight ("baked light (grass field set it)", Vector) = (1,1,1,1)
		[Header(Bakery)] [Toggle(BAKERY_VOLUME)] _BakeryVolume ("Bakery volume", Float) = 0
		[Toggle(BAKERY_VOLROTATION)] _BakeryVolRotation ("Volume supports rotation", Float) = 0
		[Toggle] _BakeryVolumeMask ("main light shadow from volume mask", Float) = 0
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;
			float4 _MainTex_ST;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
				float2 uv : TEXCOORD0;
			};

			struct Vertex_Stage_Output
			{
				float2 uv : TEXCOORD0;
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.uv = (input.uv.xy * _MainTex_ST.xy) + _MainTex_ST.zw;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;
			float4 _Color;

			struct Fragment_Stage_Input
			{
				float2 uv : TEXCOORD0;
			};

			float4 frag(Fragment_Stage_Input input) : SV_TARGET
			{
				return _MainTex.Sample(sampler_MainTex, input.uv.xy) * _Color;
			}

			ENDHLSL
		}
	}
}