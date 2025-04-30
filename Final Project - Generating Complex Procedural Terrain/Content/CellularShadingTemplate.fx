float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 WorldInverseTranspose;

// Variables to Pass to GPU

// ???
// ???
// ???
// ???
// ???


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
    float2 TexCoord : TEXCOORD2;
};

float3 hash3(float3 p)
{
    p = ???
    p *= 17.0;
    return frac(?? * ?? * ?? * (p + float3(0.1, 0.2, 0.3)));
}

float WorleyNoise(float3 pos, float density)
{
    float3 uv = pos * density;
    float3 cell = floor(???);
    float3 inCell = frac(???);

    float minDist = 10.0;

    for (int x = -1; x <= 1; x++)
        for (int y = -1; y <= 1; y++)
            for (int z = -1; z <= 1; z++)
            {
                float3 offset = float3(x, y, z);
                float3 seed = hash3(??? + ???);
                float3 diff = offset + seed - inCell;
                float dist = dot(???, ???);
                minDist = min(???, ???);
            }

    return sqrt(minDist);
}


float FractalWorley(float3 pos, float baseDensity, int octaves)
{
    float total = 0.0;
    float amplitude = 1.0;
    float frequency = 1.0;
    float sumWeights = 0.0;

    for (int i = 0; i < octaves; i++)
    {
        float noise = WorleyNoise(pos * frequency, baseDensity);
        total += ??? * ???;
        sumWeights += amplitude;

        amplitude *= 0.5;
        frequency *= 2.0;
    }

    return ??? / ???;
}


VertexShaderOutput VertexShaderFunction(VertexShaderInput input)
{
    VertexShaderOutput output;
    float4 worldPosition = mul(input.Position, World);
    float3 worldNormal = normalize(mul(input.Normal, WorldInverseTranspose).xyz);

    float noise = FractalWorley(worldPosition.xyz, ???, ???);

    if (!???)
    {
        worldPosition.xyz += worldNormal * pow(abs(???), 1.5) * ???;
    }
    else
    {
        worldPosition.xyz -= worldNormal * pow(abs(???), 1.5) * ???;
    }
    
    float4x4 WorldViewProjection = mul(mul(World, View), Projection);
    output.Position = mul(worldPosition, WorldViewProjection);
    output.WorldPos = worldPosition.xyz;
    output.Normal = worldNormal;
    output.TexCoord = input.Position.xy;
    return output;
}

float4 PixelShaderFunction(VertexShaderOutput input) : SV_TARGET
{
    float noise = FractalWorley(input.WorldPos, ???, ???);
    
    float3 emissiveColor = float3(???.x, ???.y, ???.z);
    float3 baseColor = float3(noise, noise, noise);
    
    float3 glow = ??? * pow(???, 4.0) * 1;
    float3 finalColor = ??? + ???;

    return float4(finalColor, 1.0);
}

technique CellularShading
{
    pass P0
    {
        VertexShader = compile vs_4_0 VertexShaderFunction();
        PixelShader = compile ps_4_0 PixelShaderFunction();
    }
}
