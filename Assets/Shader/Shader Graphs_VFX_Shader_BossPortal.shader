Shader "Shader Graphs/VFX_Shader_BossPortal" {
	Properties {
		[NoScaleOffset] _TextureMap ("TextureMap", 2D) = "white" {}
		[HDR] _BackgroundColor ("BackgroundColor", Vector) = (0.1320755,0,0.00241321,1)
		[HDR] _Color ("Color", Vector) = (1.528302,0.3942672,0,1)
		_Radial_Motion_Speed ("Radial Motion Speed", Float) = 0.25
		_Gradient_Mask_Start ("Gradient Mask Start", Range(0, 0.5)) = 0.45
		_Gradient_Mask_End ("Gradient Mask End", Range(0.5, 1)) = 0.54
		_Gradient_Edge_Falloff ("Gradient Edge Falloff", Range(0.5, 5)) = 5
		[HideInInspector] _QueueOffset ("_QueueOffset", Float) = 0
		[HideInInspector] _QueueControl ("_QueueControl", Float) = -1
		[HideInInspector] [NoScaleOffset] unity_Lightmaps ("unity_Lightmaps", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_LightmapsInd ("unity_LightmapsInd", 2DArray) = "" {}
		[HideInInspector] [NoScaleOffset] unity_ShadowMasks ("unity_ShadowMasks", 2DArray) = "" {}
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

			float4 _Color;

			float4 frag(Vertex_Stage_Output input) : SV_TARGET
			{
				return _Color; // RGBA
			}

			ENDHLSL
		}
	}
	Fallback "Hidden/Shader Graph/FallbackError"
	//CustomEditor "UnityEditor.ShaderGraph.GenericShaderGraphMaterialGUI"
}