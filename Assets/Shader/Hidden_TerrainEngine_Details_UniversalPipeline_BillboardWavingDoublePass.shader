Shader "Hidden/TerrainEngine/Details/UniversalPipeline/BillboardWavingDoublePass" {
	Properties {
		_WavingTint ("Fade Color", Vector) = (0.7,0.6,0.5,0)
		_MainTex ("Base (RGB) Alpha (A)", 2D) = "white" {}
		_WaveAndDistance ("Wave and distance", Vector) = (12,3.6,1,1)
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
			float4 _WaveAndDistance;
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
				
				float3 pos = input.pos.xyz;
				float2 uv = input.uv;
				
				// Waving vertex animation for billboards
				float4 wave = _WaveAndDistance;
				float h = sin(_Time.y * wave.x + pos.x * wave.y + pos.z * wave.z) * wave.w;
				pos.x += h * 0.1;
				pos.z += h * 0.1;
				
				// Billboard - align to camera
				float3 viewDir = normalize(UNITY_MATRIX_V[0].xyz);
				float3 right = cross(viewDir, float3(0, 1, 0));
				float3 up = cross(right, viewDir);
				pos = mul(UNITY_MATRIX_M, float4(pos.x * right + pos.y * up + pos.z * viewDir, 1)).xyz;
				
				output.uv = TRANSFORM_TEX(uv, _MainTex);
				output.pos = TransformObjectToHClip(pos);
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
			float4 _WaveAndDistance;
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
				
				float3 pos = input.pos.xyz;
				float2 uv = input.uv;
				
				// Waving vertex animation for billboards
				float4 wave = _WaveAndDistance;
				float h = sin(_Time.y * wave.x + pos.x * wave.y + pos.z * wave.z) * wave.w;
				pos.x += h * 0.1;
				pos.z += h * 0.1;
				
				// Billboard - align to camera
				float3 viewDir = normalize(UNITY_MATRIX_V[0].xyz);
				float3 right = cross(viewDir, float3(0, 1, 0));
				float3 up = cross(right, viewDir);
				pos = mul(UNITY_MATRIX_M, float4(pos.x * right + pos.y * up + pos.z * viewDir, 1)).xyz;
				
				output.uv = TRANSFORM_TEX(uv, _MainTex);
				output.pos = TransformObjectToHClip(pos);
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