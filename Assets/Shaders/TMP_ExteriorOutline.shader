Shader "TextMeshPro/Distance Field Exterior Outline"
{
    Properties
    {
        _FaceTex            ("Face Texture", 2D) = "white" {}
        _FaceUVSpeedX       ("Face UV Speed X", Range(-5, 5)) = 0.0
        _FaceUVSpeedY       ("Face UV Speed Y", Range(-5, 5)) = 0.0
        _FaceColor          ("Face Color", Color) = (1,1,1,1)
        _FaceDilate         ("Face Dilate", Range(-1,1)) = 0

        _OutlineColor       ("Outline Color", Color) = (0,0,0,1)
        _OutlineTex         ("Outline Texture", 2D) = "white" {}
        _OutlineUVSpeedX    ("Outline UV Speed X", Range(-5, 5)) = 0.0
        _OutlineUVSpeedY    ("Outline UV Speed Y", Range(-5, 5)) = 0.0
        _OutlineWidth       ("Outline Thickness", Range(0, 10)) = 0
        _OutlineSoftness    ("Outline Softness", Range(0,1)) = 0

        _Bevel              ("Bevel", Range(0,1)) = 0.5
        _BevelOffset        ("Bevel Offset", Range(-0.5,0.5)) = 0
        _BevelWidth         ("Bevel Width", Range(-.5,0.5)) = 0
        _BevelClamp         ("Bevel Clamp", Range(0,1)) = 0
        _BevelRoundness     ("Bevel Roundness", Range(0,1)) = 0

        _LightAngle         ("Light Angle", Range(0.0, 6.2831853)) = 3.1416
        _SpecularColor      ("Specular", Color) = (1,1,1,1)
        _SpecularPower      ("Specular", Range(0,4)) = 2.0
        _Reflectivity       ("Reflectivity", Range(5.0,15.0)) = 10
        _Diffuse            ("Diffuse", Range(0,1)) = 0.5
        _Ambient            ("Ambient", Range(1,0)) = 0.5

        _BumpMap            ("Normal map", 2D) = "bump" {}
        _BumpOutline        ("Bump Outline", Range(0,1)) = 0
        _BumpFace           ("Bump Face", Range(0,1)) = 0

        _ReflectFaceColor   ("Reflection Color", Color) = (0,0,0,1)
        _ReflectOutlineColor("Reflection Color", Color) = (0,0,0,1)
        _Cube               ("Reflection Cubemap", Cube) = "black" { /* TexGen CubeReflect */ }
        _EnvMatrixRotation  ("Texture Rotation", vector) = (0, 0, 0, 0)

        _UnderlayColor      ("Border Color", Color) = (0,0,0, 0.5)
        _UnderlayOffsetX    ("Border OffsetX", Range(-1,1)) = 0
        _UnderlayOffsetY    ("Border OffsetY", Range(-1,1)) = 0
        _UnderlayDilate     ("Border Dilate", Range(-1,1)) = 0
        _UnderlaySoftness   ("Border Softness", Range(0,1)) = 0

        _GlowColor          ("Color", Color) = (0, 1, 0, 0.5)
        _GlowOffset         ("Offset", Range(-1,1)) = 0
        _GlowInner          ("Inner", Range(0,1)) = 0.05
        _GlowOuter          ("Outer", Range(0,1)) = 0.05
        _GlowPower          ("Falloff", Range(1, 0)) = 0.75

        _WeightNormal       ("Weight Normal", float) = 0
        _WeightBold         ("Weight Bold", float) = 0.5

        _ShaderFlags        ("Flags", float) = 0
        _ScaleRatioA        ("Scale RatioA", float) = 1
        _ScaleRatioB        ("Scale RatioB", float) = 1
        _ScaleRatioC        ("Scale RatioC", float) = 1

        _MainTex            ("Font Atlas", 2D) = "white" {}
        _TextureWidth       ("Texture Width", float) = 512
        _TextureHeight      ("Texture Height", float) = 512
        _GradientScale      ("Gradient Scale", float) = 5.0
        _ScaleX             ("Scale X", float) = 1.0
        _ScaleY             ("Scale Y", float) = 1.0
        _PerspectiveFilter  ("Perspective Correction", Range(0, 1)) = 0.875
        _Sharpness          ("Sharpness", Range(-1,1)) = 0

        _VertexOffsetX      ("Vertex OffsetX", float) = 0
        _VertexOffsetY      ("Vertex OffsetY", float) = 0

        _MaskCoord          ("Mask Coordinates", vector) = (0, 0, 32767, 32767)
        _ClipRect           ("Clip Rect", vector) = (-32767, -32767, 32767, 32767)
        _MaskSoftnessX      ("Mask SoftnessX", float) = 0
        _MaskSoftnessY      ("Mask SoftnessY", float) = 0

        _StencilComp        ("Stencil Comparison", Float) = 8
        _Stencil            ("Stencil ID", Float) = 0
        _StencilOp          ("Stencil Operation", Float) = 0
        _StencilWriteMask   ("Stencil Write Mask", Float) = 255
        _StencilReadMask    ("Stencil Read Mask", Float) = 255

        _CullMode           ("Cull Mode", Float) = 0
        _ColorMask          ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull [_CullMode]
        ZWrite Off
        Lighting Off
        Fog { Mode Off }
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha
        ColorMask [_ColorMask]

        CGINCLUDE
        #include "UnityCG.cginc"
        #include "UnityUI.cginc"
        #include "Assets/TextMesh Pro/Shaders/TMPro_Properties.cginc"

        struct vertex_t
        {
            UNITY_VERTEX_INPUT_INSTANCE_ID
            float4  position    : POSITION;
            float3  normal      : NORMAL;
            fixed4  color       : COLOR;
            float4  texcoord0   : TEXCOORD0;
            float2  texcoord1   : TEXCOORD1;
        };

        struct outline_pixel_t
        {
            UNITY_VERTEX_INPUT_INSTANCE_ID
            UNITY_VERTEX_OUTPUT_STEREO
            float4  position        : SV_POSITION;
            fixed4  outlineColor    : COLOR;
            float2  atlasUV         : TEXCOORD0;
            float2  outlineUV       : TEXCOORD1;
            half2   param           : TEXCOORD2;
            half4   mask            : TEXCOORD3;
        };

        struct face_pixel_t
        {
            UNITY_VERTEX_INPUT_INSTANCE_ID
            UNITY_VERTEX_OUTPUT_STEREO
            float4  position        : SV_POSITION;
            fixed4  faceColor       : COLOR;
            float2  atlasUV         : TEXCOORD0;
            float2  faceUV          : TEXCOORD1;
            half2   param           : TEXCOORD2;
            half4   mask            : TEXCOORD3;
        };

        float4 _FaceTex_ST;
        float4 _OutlineTex_ST;
        float _UIMaskSoftnessX;
        float _UIMaskSoftnessY;
        int _UIVertexColorAlwaysGammaSpace;

        void ComputeTMPMetrics(vertex_t input, out float4 vert, out float4 vPosition, out float2 pixelSize, out float scale, out float weight)
        {
            float bold = step(input.texcoord0.w, 0);

            vert = input.position;
            vert.x += _VertexOffsetX;
            vert.y += _VertexOffsetY;

            vPosition = UnityObjectToClipPos(vert);

            pixelSize = vPosition.w;
            pixelSize /= float2(_ScaleX, _ScaleY) * abs(mul((float2x2)UNITY_MATRIX_P, _ScreenParams.xy));

            scale = rsqrt(dot(pixelSize, pixelSize));
            scale *= abs(input.texcoord0.w) * _GradientScale * (_Sharpness + 1);
            if (UNITY_MATRIX_P[3][3] == 0)
            {
                scale = lerp(abs(scale) * (1 - _PerspectiveFilter), scale, abs(dot(UnityObjectToWorldNormal(input.normal.xyz), normalize(WorldSpaceViewDir(vert)))));
            }

            weight = lerp(_WeightNormal, _WeightBold, bold) / 4.0;
            weight = (weight + _FaceDilate) * _ScaleRatioA * 0.5;
        }

        half4 ComputeMask(float4 vert, float4 clampedRect, float2 pixelSize)
        {
            const half2 maskSoftness = half2(max(_UIMaskSoftnessX, _MaskSoftnessX), max(_UIMaskSoftnessY, _MaskSoftnessY));
            return half4(vert.xy * 2 - clampedRect.xy - clampedRect.zw, 0.25 / (0.25 * maskSoftness + pixelSize.xy));
        }

        half SampleGlyphCoverage(float2 atlasUV, half scale, half bias)
        {
            half d = tex2D(_MainTex, atlasUV).a * scale;
            return saturate(d - bias);
        }

        half SampleDilatedGlyph(float2 atlasUV, half scale, half bias, float radiusTexels)
        {
            half maxAlpha = SampleGlyphCoverage(atlasUV, scale, bias);
            if (radiusTexels <= 0.001)
            {
                return maxAlpha;
            }

            float2 texel = float2(1.0 / _TextureWidth, 1.0 / _TextureHeight);
            float2 outer = texel * radiusTexels;
            float2 inner = outer * 0.5;
            float2 outerDiag = outer * 0.70710678;
            float2 innerDiag = inner * 0.70710678;

            maxAlpha = max(maxAlpha, SampleGlyphCoverage(atlasUV + float2( outer.x, 0.0), scale, bias));
            maxAlpha = max(maxAlpha, SampleGlyphCoverage(atlasUV + float2(-outer.x, 0.0), scale, bias));
            maxAlpha = max(maxAlpha, SampleGlyphCoverage(atlasUV + float2(0.0,  outer.y), scale, bias));
            maxAlpha = max(maxAlpha, SampleGlyphCoverage(atlasUV + float2(0.0, -outer.y), scale, bias));

            maxAlpha = max(maxAlpha, SampleGlyphCoverage(atlasUV + float2( outerDiag.x,  outerDiag.y), scale, bias));
            maxAlpha = max(maxAlpha, SampleGlyphCoverage(atlasUV + float2(-outerDiag.x,  outerDiag.y), scale, bias));
            maxAlpha = max(maxAlpha, SampleGlyphCoverage(atlasUV + float2( outerDiag.x, -outerDiag.y), scale, bias));
            maxAlpha = max(maxAlpha, SampleGlyphCoverage(atlasUV + float2(-outerDiag.x, -outerDiag.y), scale, bias));

            maxAlpha = max(maxAlpha, SampleGlyphCoverage(atlasUV + float2( inner.x, 0.0), scale, bias));
            maxAlpha = max(maxAlpha, SampleGlyphCoverage(atlasUV + float2(-inner.x, 0.0), scale, bias));
            maxAlpha = max(maxAlpha, SampleGlyphCoverage(atlasUV + float2(0.0,  inner.y), scale, bias));
            maxAlpha = max(maxAlpha, SampleGlyphCoverage(atlasUV + float2(0.0, -inner.y), scale, bias));

            maxAlpha = max(maxAlpha, SampleGlyphCoverage(atlasUV + float2( innerDiag.x,  innerDiag.y), scale, bias));
            maxAlpha = max(maxAlpha, SampleGlyphCoverage(atlasUV + float2(-innerDiag.x,  innerDiag.y), scale, bias));
            maxAlpha = max(maxAlpha, SampleGlyphCoverage(atlasUV + float2( innerDiag.x, -innerDiag.y), scale, bias));
            maxAlpha = max(maxAlpha, SampleGlyphCoverage(atlasUV + float2(-innerDiag.x, -innerDiag.y), scale, bias));

            return maxAlpha;
        }

        outline_pixel_t OutlineVert(vertex_t input)
        {
            outline_pixel_t output;

            UNITY_INITIALIZE_OUTPUT(outline_pixel_t, output);
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_TRANSFER_INSTANCE_ID(input, output);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

            if (_UIVertexColorAlwaysGammaSpace && !IsGammaSpace())
            {
                input.color.rgb = UIGammaToLinear(input.color.rgb);
            }

            float4 vert;
            float4 vPosition;
            float2 pixelSize;
            float scale;
            float weight;
            ComputeTMPMetrics(input, vert, vPosition, pixelSize, scale, weight);

            scale /= 1 + (_OutlineSoftness * _ScaleRatioA * scale);
            float bias = (0.5 - weight) * scale - 0.5;
            float4 clampedRect = clamp(_ClipRect, -2e10, 2e10);
            output.position = vPosition;
            output.outlineColor = _OutlineColor;
            output.outlineColor.a *= input.color.a;
            output.atlasUV = input.texcoord0.xy;
            output.outlineUV = TRANSFORM_TEX(input.texcoord1, _OutlineTex);
            output.param = half2(scale, bias);
            output.mask = ComputeMask(vert, clampedRect, pixelSize);

            return output;
        }

        fixed4 OutlineFrag(outline_pixel_t input) : SV_Target
        {
            UNITY_SETUP_INSTANCE_ID(input);

            float outlineTexels = _OutlineWidth * _ScaleRatioA * _GradientScale;
            float softnessTexels = _OutlineSoftness * _ScaleRatioA * _GradientScale;

            half faceAlpha = SampleGlyphCoverage(input.atlasUV, input.param.x, input.param.y);
            half expandedAlpha = SampleDilatedGlyph(input.atlasUV, input.param.x, input.param.y, outlineTexels);
            half softExpandedAlpha = SampleDilatedGlyph(input.atlasUV, input.param.x, input.param.y, outlineTexels + softnessTexels);
            half shellAlpha = saturate(expandedAlpha - faceAlpha);

            if (softnessTexels > 0.001)
            {
                half softShellAlpha = saturate(softExpandedAlpha - faceAlpha);
                shellAlpha = saturate((shellAlpha + softShellAlpha) * 0.5);
            }

            fixed4 outlineColor = input.outlineColor * tex2D(_OutlineTex, input.outlineUV + float2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.y);
            outlineColor.rgb *= outlineColor.a;

            fixed4 c = outlineColor * shellAlpha;

            #if UNITY_UI_CLIP_RECT
            half2 m = saturate((_ClipRect.zw - _ClipRect.xy - abs(input.mask.xy)) * input.mask.zw);
            c *= m.x * m.y;
            #endif

            #if UNITY_UI_ALPHACLIP
            clip(c.a - 0.001);
            #endif

            return c;
        }

        face_pixel_t FaceVert(vertex_t input)
        {
            face_pixel_t output;

            UNITY_INITIALIZE_OUTPUT(face_pixel_t, output);
            UNITY_SETUP_INSTANCE_ID(input);
            UNITY_TRANSFER_INSTANCE_ID(input, output);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

            if (_UIVertexColorAlwaysGammaSpace && !IsGammaSpace())
            {
                input.color.rgb = UIGammaToLinear(input.color.rgb);
            }

            float4 vert;
            float4 vPosition;
            float2 pixelSize;
            float scale;
            float weight;
            ComputeTMPMetrics(input, vert, vPosition, pixelSize, scale, weight);

            scale /= 1 + (_OutlineSoftness * _ScaleRatioA * scale);
            float bias = (0.5 - weight) * scale - 0.5;

            float4 clampedRect = clamp(_ClipRect, -2e10, 2e10);
            output.position = vPosition;
            output.faceColor = fixed4(input.color.rgb, input.color.a) * _FaceColor;
            output.atlasUV = input.texcoord0.xy;
            output.faceUV = TRANSFORM_TEX(input.texcoord1, _FaceTex);
            output.param = half2(scale, bias);
            output.mask = ComputeMask(vert, clampedRect, pixelSize);

            return output;
        }

        fixed4 FaceFrag(face_pixel_t input) : SV_Target
        {
            UNITY_SETUP_INSTANCE_ID(input);

            half d = tex2D(_MainTex, input.atlasUV).a * input.param.x;
            half faceAlpha = saturate(d - input.param.y);

            fixed4 faceColor = input.faceColor * tex2D(_FaceTex, input.faceUV + float2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.y);
            faceColor.rgb *= faceColor.a;

            fixed4 c = faceColor * faceAlpha;

            #if UNITY_UI_CLIP_RECT
            half2 m = saturate((_ClipRect.zw - _ClipRect.xy - abs(input.mask.xy)) * input.mask.zw);
            c *= m.x * m.y;
            #endif

            #if UNITY_UI_ALPHACLIP
            clip(c.a - 0.001);
            #endif

            return c;
        }
        ENDCG

        Pass
        {
            Name "Outline"
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex OutlineVert
            #pragma fragment OutlineFrag
            #pragma multi_compile __ UNITY_UI_CLIP_RECT
            #pragma multi_compile __ UNITY_UI_ALPHACLIP
            ENDCG
        }

        Pass
        {
            Name "Face"
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex FaceVert
            #pragma fragment FaceFrag
            #pragma multi_compile __ UNITY_UI_CLIP_RECT
            #pragma multi_compile __ UNITY_UI_ALPHACLIP
            ENDCG
        }
    }

    Fallback "TextMeshPro/Mobile/Distance Field"
    CustomEditor "TMPro.EditorUtilities.TMP_SDFShaderGUI"
}
