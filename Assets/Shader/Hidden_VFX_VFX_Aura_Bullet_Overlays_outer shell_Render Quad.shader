Shader "Hidden/VFX/VFX_Aura_Bullet_Overlays/outer shell/Render Quad" {
	Properties {
		[HDR] _Color ("Color", Vector) = (0.4386792,1,1,1)
		[NoScaleOffset] _Texture2D ("Texture2D", 2D) = "white" {}
		_TextureTiling ("TextureTiling", Vector) = (2,2,0,0)
		_TextureFalloff ("TextureFalloff", Range(0, 1)) = 0.2
		_TextureTwirlStrength ("TextureTwirlStrength", Float) = 1
		_TwirlSpeed ("TwirlSpeed", Float) = -2
		_EmissionPower ("EmissionPower", Float) = 1
		_EmissionFalloff ("EmissionFalloff", Range(0, 1)) = 0.09
		[ToggleUI] _MaskY ("MaskY", Float) = 0
		_MaskYHeight ("MaskYHeight", Range(0, 1)) = 0
		_OpaqueLayerOpacity ("OpaqueLayerOpacity", Range(0, 1)) = 1
		_MaskDetailOpacity ("MaskDetailOpacity", Range(0, 1)) = 0
		_FresnelPower ("FresnelPower", Range(0, 7)) = 0.41
		_FresnelFalloff ("FresnelFalloff", Range(0, 1)) = 0.29
		_FireColor ("FireColor", Vector) = (1,0.4803739,0,1)
		_PlagueColor ("PlagueColor", Vector) = (0.7734461,1,0,1)
		[ToggleUI] _HasFire ("HasFire", Float) = 1
		[ToggleUI] _HasPlague ("HasPlague", Float) = 1
		[ToggleUI] _HasScar ("HasScar", Float) = 0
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