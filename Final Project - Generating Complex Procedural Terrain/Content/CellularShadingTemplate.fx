float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 WorldInverseTranspose;

float3 CameraPosition;
float3 LightDirection;
float3 LightColor;
float3 SpecularColor;
float SpecularPower;

float4 AmbientColor;
float AmbientIntensity;
float4 DiffuseColor;
float DiffuseIntensity;
float SpecularIntensity;

struct VertexShaderInput
{
    float4 Position : POSITION;
    float3 Normal : NORMAL;
    float2 UV : TEXCOORD0;
};

struct VertexShaderOutput
{
    float4 Position : SV_POSITION;
    float3 WorldPos : TEXCOORD0;
    float3 Normal : TEXCOORD1;
};

float2 hash2(float2 p)
{
    // p = float2(???);
    // return frac(sin(p) * ???);
    return 0;
}

float WorleyNoise(float3 worldPos, float density)
{
    // ...
    // ...
    return 0;
}

float FractalWorley(float3 worldPos, float baseDensity, int octaves)
{
    // ...
    // ...
    return 0;
}


float4 VertexShaderFunction(float4 position : POSITION) : POSITION
{
    return position;
    
}
float4 PixelShaderFunction() : COLOR
{
    return float4(0, 1, 1, 0.5);
}

technique CellularShading
{
    pass Pass1
    {
        VertexShader = compile vs_4_0 VertexShaderFunction();
        PixelShader = compile ps_4_0 PixelShaderFunction();
    }
}