Shader "Shader Graphs/Bloodlust_VFX_Cone_BloodTrails" {
	Properties {
		_BloodlustColor ("BloodlustColor", Vector) = (0.8207547,0,0,1)
		[NoScaleOffset] _VFXMap ("VFXMap", 2D) = "black" {}
		_SmokeTiling ("SmokeTiling", Vector) = (1,1,0,0)
		_SmokeOffset ("SmokeOffset", Vector) = (0,0,0,0)
		_SmokeYSpeed ("SmokeYSpeed", Float) = 0.5
		_SmokeMask_StartHeight ("SmokeMask_StartHeight", Float) = -0.09
		_SmokeMask_HeightRange ("SmokeMask_HeightRange", Float) = 0.27
		_BloodTrailsTiling ("BloodTrailsTiling", Vector) = (1,1,0,0)
		_BloodTrailsOffset ("BloodTrailsOffset", Vector) = (0,0,0,0)
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
			};

			struct Vertex_Stage_Output
			{
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return float4(1.0, 1.0, 1.0, 1.0); // RGBA
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/Shader Graph/FallbackError"
	//CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
}