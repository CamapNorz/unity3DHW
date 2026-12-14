Shader "Nightfall/Layered Energy"
{
    Properties
    {
        _BaseMap("Texture",2D)="white"{}
        [HDR]_Tint("Tint",Color)=(1,1,1,1)
        _Intensity("Intensity",Float)=1
        [Enum(UnityEngine.Rendering.BlendMode)]_SrcBlend("Source blend",Float)=5
        [Enum(UnityEngine.Rendering.BlendMode)]_DstBlend("Destination blend",Float)=1
    }
    SubShader
    {
        Tags{"RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline"}
        Pass
        {
            Tags{"LightMode"="SRPDefaultUnlit"}
            Blend [_SrcBlend] [_DstBlend]
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes{float4 positionOS:POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;};
            struct Varyings{float4 positionCS:SV_POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;};
            TEXTURE2D(_BaseMap);SAMPLER(sampler_BaseMap);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;half4 _Tint;float _Intensity;
            CBUFFER_END
            Varyings vert(Attributes v){Varyings o;o.positionCS=TransformObjectToHClip(v.positionOS.xyz);o.uv=TRANSFORM_TEX(v.uv,_BaseMap);o.color=v.color*_Tint;return o;}
            half4 frag(Varyings i):SV_Target{half4 c=SAMPLE_TEXTURE2D(_BaseMap,sampler_BaseMap,i.uv)*i.color;return half4(c.rgb*_Intensity,c.a);}
            ENDHLSL
        }
    }
}
