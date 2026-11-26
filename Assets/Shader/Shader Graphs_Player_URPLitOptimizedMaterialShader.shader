Shader "Shader Graphs/Player_URPLitOptimizedMaterialShader" {
	Properties {
		_Offset ("Offset", Vector) = (0,0,0,0)
		_Tiling ("Tiling", Vector) = (1,1,0,0)
		[NoScaleOffset] _ColorMap ("ColorMap", 2D) = "white" {}
		_TintColor ("TintColor", Vector) = (1,1,1,1)
		[NoScaleOffset] _MAOSMap ("MAOSMap", 2D) = "white" {}
		_Metallic_Strength ("Metallic Strength", Range(0, 1)) = 1
		_Occlusion_Strength ("Occlusion Strength", Range(0, 1)) = 0
		_Smoothness_Strength ("Smoothness Strength", Range(0, 1)) = 0.5
		[NoScaleOffset] _NormalMap ("NormalMap", 2D) = "white" {}
		_BumpScale ("BumpScale", Float) = 1
		_Height_Parallax ("Height/Parallax", Range(0.005, 0.08)) = 0.005
		[NoScaleOffset] _OpacityMap ("OpacityMap", 2D) = "white" {}
		[NoScaleOffset] _EmissionMap ("EmissionMap", 2D) = "black" {}
		[HDR] _EmissionColor ("EmissionColor", Vector) = (1,1,1,1)
		[Toggle(_ENVIRONMENTREFLECTIONS_OFF)] _ENVIRONMENTREFLECTIONS_OFF ("Environment Reflections Off", Float) = 0
		[NoScaleOffset] _BloodlustFXMap ("BloodlustFXMap", 2D) = "black" {}
		[HDR] _BloodlustColor ("BloodlustColor", Vector) = (1,0,0,1)
		_BloodlustStrength ("BloodlustStrength", Float) = 2
		[NoScaleOffset] _HolyFXMap ("HolyFXMap", 2D) = "black" {}
		[HDR] _HolyColor ("HolyColor", Vector) = (0.9811321,0.87831,0.1712353,1)
		_HolyStrength ("HolyStrength", Float) = 1
		[NoScaleOffset] _RevengeFXMap ("RevengeFXMap", 2D) = "black" {}
		[HDR] _RevengeColor ("RevengeColor", Vector) = (0.05942385,0.00353312,0.7490196,1)
		_RevengeStrength ("RevengeStrength", Range(0, 1)) = 1
		[NoScaleOffset] _AvengeFXMap ("AvengeFXMap", 2D) = "black" {}
		[HDR] _AvengeColor ("AvengeColor", Vector) = (0.730461,0.00699541,0.5088814,1)
		_AvengeStrength ("AvengeStrength", Range(0, 1)) = 1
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