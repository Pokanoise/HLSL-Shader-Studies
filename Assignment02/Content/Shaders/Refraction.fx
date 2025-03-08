float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 WorldInverseTranspose;

float3 CameraPosition;
texture decalMap;
texture environmentMap;

float Reflectivity;
float etaRatio = 1.14f;

float fresnelBias;
float fresnelPower;
float fresnelScale;


sampler tsampler1 = sampler_state
{
    texture = <decalMap>;
};

samplerCUBE SkyBoxSampler = sampler_state
{
    texture = <environmentMap>;
};

struct VertexShaderInput
{
    float4 Position : POSITION0;
    float2 texCoord : TEXCOORD0;
    float4 normal : NORMAL0;
};

struct VertexShaderOutput
{
    float4 Position : POSITION0;
    float2 texCoord : TEXCOORD0;
    float3 worldPos : TEXCOORD1; // Pass world position to pixel shader
    float3 normal : TEXCOORD2; // Pass normal to pixel shader
};

VertexShaderOutput ReflectionVertexShaderFunction(VertexShaderInput input)
{
    VertexShaderOutput output;

    float4 worldPosition = mul(input.Position, World);
    output.worldPos = worldPosition.xyz;

    output.Position = mul(worldPosition, mul(View, Projection));

    output.normal = normalize(mul(input.normal, WorldInverseTranspose).xyz);
    
    output.texCoord = input.texCoord;
    return output;
}

float4 ReflectionPixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    float3 N = normalize(input.normal);
    float3 I = normalize(input.worldPos - CameraPosition);
    float3 R = refract(I, N, etaRatio);
    
    float4 refractedColor = texCUBE(SkyBoxSampler, R);
   
    float4 decalColor = tex2D(tsampler1, input.texCoord);

    return lerp(decalColor, refractedColor, Reflectivity);
}

technique Reflection
{
    pass Pass1
    {
        VertexShader = compile vs_4_0 ReflectionVertexShaderFunction();
        PixelShader = compile ps_4_0 ReflectionPixelShaderFunction();
    }
}
