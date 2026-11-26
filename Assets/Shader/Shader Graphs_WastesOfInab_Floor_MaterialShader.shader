Shader "Shader Graphs/WastesOfInab_Floor_MaterialShader" {
	Properties {
		_Texture_1_Tiling ("Texture_1_Tiling", Vector) = (1,1,0,0)
		_Texture_1_Offset ("Texture_1_Offset", Vector) = (0,0,0,0)
		[NoScaleOffset] _Texture_1_ColorMap ("Texture_1_ColorMap", 2D) = "white" {}
		_Texture_1_BaseColor ("Texture_1_BaseColor", Vector) = (1,1,1,1)
		[NoScaleOffset] _Texture_1_MAOSMap ("Texture_1_MAOSMap", 2D) = "white" {}
		_Texture_1_Metallic_Strength ("Texture_1_Metallic Strength", Range(0, 1)) = 1
		_Texture_1_Occlusion_Strength ("Texture_1_Occlusion Strength", Range(0, 1)) = 0
		_Texture_1_Smoothness_Strength ("Texture_1_Smoothness Strength", Range(0, 1)) = 0.5
		[NoScaleOffset] _Texture_1_NormalMap ("Texture_1_NormalMap", 2D) = "white" {}
		_Texture_1_BumpScale ("Texture_1_BumpScale", Float) = 1
		_Texture_1_Height_Parallax ("Texture_1_Height/Parallax", Range(0.005, 0.08)) = 0.005
		[NoScaleOffset] _Texture_1_OpacityMap ("Texture_1_OpacityMap", 2D) = "white" {}
		[NoScaleOffset] _Texture_1_EmissionMap ("Texture_1_EmissionMap", 2D) = "black" {}
		[HDR] _Texture_1_EmissionColor ("Texture_1_EmissionColor", Vector) = (1,1,1,1)
		_Texture_2_Tiling ("Texture_2_Tiling", Vector) = (1,1,0,0)
		_Texture_2_Offset ("Texture_2_Offset", Vector) = (0,0,0,0)
		[NoScaleOffset] _Texture_2_ColorMap ("Texture_2_ColorMap", 2D) = "white" {}
		_Texture_2_BaseColor ("Texture_2_BaseColor", Vector) = (1,1,1,1)
		[NoScaleOffset] _Texture_2_MAOSMap ("Texture_2_MAOSMap", 2D) = "white" {}
		_Texture_2_Metallic_Strength ("Texture_2_Metallic Strength", Range(0, 1)) = 1
		_Texture_2_Occlusion_Strength ("Texture_2_Occlusion Strength", Range(0, 1)) = 0
		_Texture_2_Smoothness_Strength ("Texture_2_Smoothness Strength", Range(0, 1)) = 0.5
		[NoScaleOffset] _Texture_2_NormalMap ("Texture_2_NormalMap", 2D) = "white" {}
		_Texture_2_BumpScale ("Texture_2_BumpScale", Float) = 1
		_Texture_2_Height_Parallax ("Texture_2_Height/Parallax", Range(0.005, 0.08)) = 0.005
		[NoScaleOffset] _Texture_2_OpacityMap ("Texture_2_OpacityMap", 2D) = "white" {}
		[NoScaleOffset] _Texture_2_EmissionMap ("Texture_2_EmissionMap", 2D) = "black" {}
		[HDR] _Texture_2_EmissionColor ("Texture_2_EmissionColor", Vector) = (1,1,1,1)
		[Toggle(_ENVIRONMENTREFLECTIONS_OFF)] _ENVIRONMENTREFLECTIONS_OFF ("Environment Reflections Off", Float) = 0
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