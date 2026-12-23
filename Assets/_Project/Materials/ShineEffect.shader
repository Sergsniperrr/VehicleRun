Shader "UI/ShineEffect"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)

        _ShineWidth ("Shine Width", Range(0, 0.5)) = 0.05
        _Speed ("Shine Speed", Range(0.1, 5)) = 1
        _Delay ("Shine Delay (sec)", Range(0, 5)) = 1
        _ShineAlpha ("Shine Alpha", Range(0, 1)) = 1
        _StartPos ("Shine Start Position", Range(-1, 1)) = -0.5
        _Angle ("Shine Angle (deg)", Range(0, 360)) = 45
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "UnityCG.cginc"
            #include "UnityUI.cginc"

            struct appdata_t
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 texcoord : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv     : TEXCOORD0;
                float4 color  : COLOR;
            };

            sampler2D _MainTex;
            fixed4 _Color;
            fixed4 _TextureSampleAdd;

            float _ShineWidth;
            float _Speed;
            float _Delay;
            float _ShineAlpha;
            float _StartPos;
            float _Angle;
            float _UnscaledTime;

            v2f vert(appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = (tex2D(_MainTex, i.uv) + _TextureSampleAdd) * i.color;

                float rad = radians(_Angle);
                float2 dir = float2(cos(rad), sin(rad));

                float proj = dot(i.uv, dir);

                float shineDistance = 1.0 + _ShineWidth - _StartPos;

                float cycleTime = shineDistance / _Speed + _Delay;

                float t = fmod(_UnscaledTime, cycleTime); 

                float shineProgress = t * _Speed + _StartPos;

                float active = step(shineProgress, 1.0 + _ShineWidth);

                float shine = smoothstep(shineProgress - _ShineWidth, shineProgress, proj) *
                              smoothstep(shineProgress + _ShineWidth, shineProgress, proj) *
                              active;

                col.rgb += shine * col.a * _ShineAlpha;

                return col;
            }
            ENDCG
        }
    }
}