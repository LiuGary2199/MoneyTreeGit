Shader "Unlit/Flash"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _FlashTex ("FlashTex",2D) = "white" {}
        _FlashPower("FlashPower",float) =1 
        _FlashOffset ("FlashOffset",float ) = 1
        _FlashRotation ("FlashRotation", Range(0, 360)) = 0
        _RotationCenter ("RotationCenter", Vector) = (0.5, 0.5, 0, 0)
        _FlashSpeed("FlashSpeed",float) = 1

        [Toggle(_ENABLE_OFFSET_ANIMATION)] _EnableOffsetAnimation ("Enable Offset Animation", Float) = 1
        [Toggle(_ENABLE_ROTATION_ANIMATION)] _EnableRotationAnimation ("Enable Rotation Animation", Float) = 1
    }
    
    SubShader
    {
        Tags { "RenderType" = "Opaque" 
               "RenderPipeline" = "UniversalPipeline"
               "Queue" = "Transparent" }
        LOD 100
        
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        struct a2v
        {
            float4 positionOS:POSITION;
            float2 uv:TEXCOORD0;
        };

        struct v2f
        {
            float4 positionCS:SV_POSITION;
            float2 uv:TEXCOORD0;
            float2 uv_1:TEXCOORD1;
        };

        CBUFFER_START(UnityPerMaterial)
        float4 _MainTex_ST;
        float4 _FlashTex_ST;
        float _FlashRotation;
        float2 _RotationCenter;
        float _FlashOffset;
        float _FlashPower;
        float _FlashSpeed;
        CBUFFER_END

        TEXTURE2D(_MainTex);
        SAMPLER(sampler_MainTex);
        TEXTURE2D(_FlashTex);
        SAMPLER(sampler_FlashTex);

        ENDHLSL

        Pass
        {
            Tags{ "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha 
            
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature _ENABLE_OFFSET_ANIMATION
            #pragma shader_feature _ENABLE_ROTATION_ANIMATION

            // 旋转函数
            float2 RotateUV(float2 uv, float rotation, float2 center)
            {
                rotation = radians(rotation);
                float2 centeredUV = uv - center;
                float sinRot = sin(rotation);
                float cosRot = cos(rotation);
                
                float2 rotatedUV;
                rotatedUV.x = centeredUV.x * cosRot - centeredUV.y * sinRot;
                rotatedUV.y = centeredUV.x * sinRot + centeredUV.y * cosRot;
                
                return rotatedUV + center;
            }

            v2f Vert(a2v i)
            {
                v2f o;
                o.positionCS = TransformObjectToHClip(i.positionOS.xyz);
                o.uv = TRANSFORM_TEX(i.uv, _MainTex);
                o.uv_1 = TRANSFORM_TEX(i.uv, _FlashTex); // 只做简单的UV变换
                return o;
            }

            half4 Frag(v2f i):SV_TARGET
            {
                // 1. 获取原始Flash UV
                float2 flashUV = i.uv_1;
                
                // 2. 应用旋转（如果需要）
                #if _ENABLE_ROTATION_ANIMATION
                    float rotationAngle = _FlashRotation * _Time.x / 2;
                #else
                    float rotationAngle = _FlashRotation;
                #endif
                flashUV = RotateUV(flashUV, rotationAngle, _RotationCenter);
                
                // 3. 应用水平偏移（如果需要）
                #if _ENABLE_OFFSET_ANIMATION
                    float offset = max(0, sin(_Time.y * _FlashSpeed));
                #else
                    float offset = _FlashOffset-0.45;
                #endif
                flashUV.x += offset;
                
                // 4. 采样纹理
                half4 tex = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, i.uv);
                half4 FlashTex = SAMPLE_TEXTURE2D(_FlashTex, sampler_FlashTex, flashUV);
                
                // 5. 颜色叠加
                tex.rgb += FlashTex.rgb * FlashTex.a * _FlashPower;
                return tex;
            }
            ENDHLSL
        }
    }
}