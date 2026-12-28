Shader "OceanRush/Beacon"
{
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
        Pass
        {
            Blend SrcAlpha One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V {float3 p:POSITION;float2 uv:TEXCOORD0;};
            struct F {float4 clip:SV_POSITION;float fade:TEXCOORD0;};
            F vert(V i){F o;o.clip=TransformObjectToHClip(i.p);o.fade=1-i.uv.x;return o;}
            half4 frag(F i):SV_Target{return half4(1,.87,.46,.29*i.fade*i.fade);}
            ENDHLSL
        }
    }
}