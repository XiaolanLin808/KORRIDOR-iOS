Shader "Hidden/TerrainEngine/Details/UniversalPipeline/Vertexlit" {
	Properties {
		_MainTex ("Main Texture", 2D) = "white" {}
		_Cutoff ("Cutoff", Float) = 0.5
	}
	SubShader {
		Tags { "RenderType" = "TransparentCutout" "RenderPipeline" = "UniversalPipeline" "IgnoreProjector" = "True" }
		LOD 200

		Pass {
			Name "ShadowCaster"
			Tags { "LightMode" = "ShadowCaster" }
			ZWrite On
			ColorMask 0
			
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 4.5
			#pragma multi_compile_instancing
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			
			CBUFFER_START(UnityPerMaterial)
			float4 _MainTex_ST;
			CBUFFER_END
			
			struct Vertex_Stage_Input {
				float4 pos : POSITION;
				float2 uv : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};
			
			struct Vertex_Stage_Output {
				float2 uv : TEXCOORD0;
				float4 pos : SV_POSITION;
				UNITY_VERTEX_OUTPUT_STEREO
			};
			
			Vertex_Stage_Output vert(Vertex_Stage_Input input) {
				Vertex_Stage_Output output;
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_TRANSFER_INSTANCE_ID(input, output);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
				output.uv = TRANSFORM_TEX(input.uv, _MainTex);
				output.pos = TransformObjectToHClip(input.pos.xyz);
				return output;
			}
			
			Texture2D _MainTex;
			SamplerState sampler_MainTex;
			
			half4 frag(Vertex_Stage_Output input) : SV_TARGET {
				half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
				clip(tex.a - _Cutoff);
				return 0;
			}
			ENDHLSL
		}

		Pass {
			Name "UniversalForward"
			Tags { "LightMode" = "UniversalForward" }
			
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 4.5
			#pragma multi_compile_instancing
			#pragma multi_compile _ _ALPHATEST_ON
			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
			
			CBUFFER_START(UnityPerMaterial)
			float4 _MainTex_ST;
			float _Cutoff;
			CBUFFER_END
			
			struct Vertex_Stage_Input {
				float4 pos : POSITION;
				float2 uv : TEXCOORD0;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};
			
			struct Vertex_Stage_Output {
				float2 uv : TEXCOORD0;
				float4 pos : SV_POSITION;
				UNITY_VERTEX_OUTPUT_STEREO
			};
			
			Vertex_Stage_Output vert(Vertex_Stage_Input input) {
				Vertex_Stage_Output output;
				UNITY_SETUP_INSTANCE_ID(input);
				UNITY_TRANSFER_INSTANCE_ID(input, output);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
				output.uv = TRANSFORM_TEX(input.uv, _MainTex);
				output.pos = TransformObjectToHClip(input.pos.xyz);
				return output;
			}
			
			Texture2D _MainTex;
			SamplerState sampler_MainTex;
			
			half4 frag(Vertex_Stage_Output input) : SV_TARGET {
				half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, input.uv);
				clip(tex.a - _Cutoff);
				return tex;
			}
			ENDHLSL
		}
	}
}