Shader "Shader Graphs/RuneMaterialShader_2" {
	Properties {
		[NoScaleOffset] _Stone_Texture_Color ("Stone_Texture_Color", 2D) = "white" {}
		[NoScaleOffset] _Stone_Texture_MAOS ("Stone_Texture_MAOS", 2D) = "white" {}
		_Stone_Height_Parallax ("Stone_Height/Parallax", Range(0.005, 0.08)) = 0.005
		[NoScaleOffset] _Stone_NormalMap ("Stone_NormalMap", 2D) = "white" {}
		_Stone_BumpScale ("Stone_BumpScale", Float) = 0.05
		_Rune_Color ("Rune_Color", Vector) = (0,0,0,1)
		[NoScaleOffset] _Rune_MaskTexture ("Rune_MaskTexture", 2D) = "white" {}
		_Rune_SmoothnessStrength ("Rune_SmoothnessStrength", Range(0, 1)) = 0.5
		[HDR] _Rune_EmissionColor ("Rune_EmissionColor", Vector) = (1,1,1,1)
		_Rune_EmissionStrength ("Rune_EmissionStrength", Float) = 2
		_Rune_BumpStrength ("Rune_BumpStrength", Range(0, 1)) = 0.02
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