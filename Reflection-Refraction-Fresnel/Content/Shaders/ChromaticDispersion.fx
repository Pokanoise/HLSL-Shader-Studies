float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 WorldInverseTranspose;

float3 CameraPosition;

texture decalMap;
texture environmentMap;

float3 etaRatioRGB = float3(1.14f, 1.16f, 1.18f);
float etaRatio;
float Reflectivity;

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
    float3 worldPos : TEXCOORD1;
    float3 normal : TEXCOORD2;
};

VertexShaderOutput ChromaticDispersionVertexShaderFunction(VertexShaderInput input)
{
    VertexShaderOutput output;

    float4 worldPosition = mul(input.Position, World);
    output.worldPos = worldPosition.xyz;
    output.Position = mul(worldPosition, mul(View, Projection));
    output.normal = normalize(mul(input.normal, WorldInverseTranspose).xyz);
    output.texCoord = input.texCoord;
    return output;
}

float4 ChromaticDispersionPixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    float3 N = normalize(input.normal);
    float3 I = normalize(input.worldPos - CameraPosition);
    float3 R = reflect(I, N);

    float fresnel = fresnelBias + fresnelScale * pow(abs(1.0 - dot(N, -I)), fresnelPower);
    
    float3 RRed = refract(I, N, etaRatioRGB.r);
    float3 RGreen = refract(I, N, etaRatioRGB.g);
    float3 RBlue = refract(I, N, etaRatioRGB.b);

    float4 reflectedColor = texCUBE(SkyBoxSampler, R);

    float4 refractedColor;
    refractedColor.r = texCUBE(SkyBoxSampler, RRed).r;
    refractedColor.g = texCUBE(SkyBoxSampler, RGreen).g;
    refractedColor.b = texCUBE(SkyBoxSampler, RBlue).b;
    refractedColor.a = 1.0;

    float4 decalColor = tex2D(tsampler1, input.texCoord);

    float4 fresnelColor = lerp(reflectedColor, refractedColor, fresnel);

    return lerp(decalColor, fresnelColor, Reflectivity);
}

technique ChromaticDispersion
{
    pass Pass1
    {
        VertexShader = compile vs_4_0 ChromaticDispersionVertexShaderFunction();
        PixelShader = compile ps_4_0 ChromaticDispersionPixelShaderFunction();
    }
}
