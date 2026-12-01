"""Create the Roco cutout companion, retaining the project's shared toon lighting."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
folder=ROOT/'Assets/LittleGame/Shaders/Roco'
shared=folder/'RocoCharacter.hlsl'
h=shared.read_text(encoding='utf-8-sig')
if '#if defined(ROCO_ALPHA_CUTOUT)' not in h:
    h=h.replace('    half4 _BaseColor;','    half4 _BaseColor;\n#if defined(ROCO_ALPHA_CUTOUT)\n    half _Cutoff;\n#endif',1)
normalized=h.replace('\r\n','\n').encode('utf-8')
if shared.read_bytes()!=normalized:
    temporary=shared.with_suffix('.tmp')
    temporary.write_bytes(normalized)
    temporary.replace(shared)
s=(folder/'Roco_Character.shader').read_text(encoding='utf-8-sig')
first=s.index('        Pass\n');second=s.index('        Pass\n',first+15)
s=s[:first]+s[second:] # Cutout cards have no inverse-hull outline, as in Demo's intended split.
s=s.replace('Shader "Roco/Character"','Shader "Roco/CharacterCutout"',1)
s=s.replace('        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)','        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)\n        _Cutoff("Alpha Cutoff", Range(0, 1)) = 0.5\n        [Enum(UnityEngine.Rendering.CullMode)] _Cull("Cull Mode", Float) = 0',1)
s=s.replace('"RenderType" = "Opaque"','"RenderType" = "TransparentCutout"').replace('"Queue" = "Geometry"','"Queue" = "AlphaTest"')
s=s.replace('Cull Back','Cull [_Cull]')
s=s.replace('            #include "RocoCharacter.hlsl"','            #define ROCO_ALPHA_CUTOUT 1\n            #include "RocoCharacter.hlsl"')
s=s.replace('                RocoBuildSurface(input.uv,','                clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).a * _BaseColor.a - _Cutoff);\n                RocoBuildSurface(input.uv,')
s=s.replace('                half4 _BaseColor;','                half4 _BaseColor;\n                half _Cutoff;')
s=s.replace('            CBUFFER_END','            CBUFFER_END\n            TEXTURE2D(_BaseMap);\n            SAMPLER(sampler_BaseMap);')
def section(name):
    center=s.index('Name "'+name+'"')
    start=s.rfind('        Pass\n',0,center)
    end=s.find('        Pass\n',center)
    if end<0:end=s.index('    }\n',s.index('            ENDHLSL',center))+6
    return start,end,s[start:end]
for name,vert,frag in [('ShadowCaster','ShadowVert','ShadowFrag'),('DepthOnly','DepthVert','DepthFrag')]:
    a,b,t=section(name)
    t=t.replace('float3 normalOS : NORMAL;','float3 normalOS : NORMAL;\n                float2 uv : TEXCOORD0;') if name=='ShadowCaster' else t.replace('float4 positionOS : POSITION;','float4 positionOS : POSITION;\n                float2 uv : TEXCOORD0;')
    t=t.replace('float4 positionCS : SV_POSITION;','float4 positionCS : SV_POSITION;\n                float2 uv : TEXCOORD0;')
    t=t.replace('                return output;','                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);\n                return output;')
    t=t.replace('                return 0;','                UNITY_SETUP_INSTANCE_ID(input);\n                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);\n                clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, input.uv).a * _BaseColor.a - _Cutoff);\n                return 0;')
    s=s[:a]+t+s[b:]
# Match clipping in depth-normal cameras as well as forward/depth/shadow.
a,b,t=section('DepthOnly')
t=t.replace('Name "DepthOnly"','Name "DepthNormals"').replace('"LightMode" = "DepthOnly"','"LightMode" = "DepthNormals"').replace('            ColorMask R\n','')
t=t.replace('#pragma fragment DepthFrag','#pragma fragment DepthFrag\n            #pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT')
t=t.replace('#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"','#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"\n            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Packing.hlsl"')
t=t.replace('float4 positionOS : POSITION;','float4 positionOS : POSITION;\n                float3 normalOS : NORMAL;')
t=t.replace('float4 positionCS : SV_POSITION;','float4 positionCS : SV_POSITION;\n                half3 normalWS : TEXCOORD1;')
t=t.replace('                output.uv =','                output.normalWS = TransformObjectToWorldNormal(input.normalOS);\n                output.uv =')
t=t.replace('                return 0;','                half3 normalWS = NormalizeNormalPerPixel(input.normalWS);\n#if defined(_GBUFFER_NORMALS_OCT)\n                float2 oct = PackNormalOctQuadEncode(normalWS);\n                return half4(PackFloat2To888(saturate(oct * 0.5 + 0.5)), 0);\n#else\n                return half4(normalWS, 0);\n#endif')
s=s[:b]+'\n'+t+s[b:]
(folder/'Roco_CharacterCutout.shader').write_text('// Alpha clipping follows Demo Scene/Cutout; lighting follows this project Roco/Character.\n'+s,encoding='utf-8')
print('Created Roco/CharacterCutout with forward, shadow, depth and normal clipping')
