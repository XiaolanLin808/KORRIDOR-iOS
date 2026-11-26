Shader "Shader Graphs/FireVFX" {
	Properties {
		_Blend_Opacity ("Blend Opacity", Range(0, 1)) = 1
		_Base_Speed ("Base Speed", Float) = 0.1
		_Base_Scale ("Base Scale", Float) = 5
		_Overlay_Speed ("Overlay Speed", Float) = 4
		_Overlay_Scale ("Overlay Scale", Float) = 10
		[HDR] _Color_1 ("Color 1", Vector) = (3.294381,1.041149,1.041149,0)
		[HDR] _Color_2 ("Color 2", Vector) = (2.373669,1.426506,0.5710242,0)
		_Core_Strength ("Core Strength", Float) = 3
		_Core_Power ("Core Power", Float) = 0.1
		_Width_Adjustment ("Width Adjustment", Float) = 1
		_Radial_Gradient_Power ("Radial Gradient Power", Float) = 0.75
		_Vertical_Gradient_Power ("Vertical Gradient Power", Float) = 2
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