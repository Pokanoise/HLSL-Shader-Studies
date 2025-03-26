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

// Helper function to generate a hash for 2D coordinates
float2 hash2(float2 p)
{
    p = float2(dot(p, float2(127.1, 311.7)), dot(p, float2(269.5, 183.3)));
    return frac(sin(p) * 43758.5453);
}

float WorleyNoise(float3 worldPos, float density)
{
    float2 uv = worldPos.xy * density;
    float2 cell = floor(uv);
    float2 inCell = frac(uv);
    
    float minDist = 2.0;

    for (int x = -1; x <= 1; x++)
    {
        for (int y = -1; y <= 1; y++)
        {
            float2 shift = float2(x, y);
            float2 seed = hash2(cell + shift);

            float2 diff = seed + shift - inCell;
            float dist = dot(diff, diff);
            
            minDist = min(minDist, dist);
        }
    }

    return sqrt(minDist);
}

float FractalWorley(float3 worldPos, float baseDensity, int octaves)
{
    float total = 0.0;
    float amplitude = 1.0;
    float frequency = 1.0;
    float sumWeights = 0.0;

    for (int i = 0; i < octaves; i++)
    {
        float noise = WorleyNoise(worldPos * frequency, baseDensity);
        total += noise * amplitude;
        
        sumWeights += amplitude;
        amplitude *= 0.5; // Reduce influence
        frequency *= 2.0; // Increase detail
    }

    return total / sumWeights; // Normalize
}

VertexShaderOutput VertexShaderFunction(VertexShaderInput input)
{
    VertexShaderOutput output;
    float4 worldPosition = mul(input.Position, World);
    output.WorldPos = worldPosition.xyz;
    
    float3 worldNormal = normalize(mul(input.Normal, (float3x3) World));

    float density = 5.5;
    int octaves = 10; // Add more variation
    float noise = FractalWorley(worldPosition.xyz, density, octaves);

    float displacementStrength = 0.3;
    worldPosition.xyz += worldNormal * (noise - 0.5) * displacementStrength;

    float4x4 WorldViewProjection = mul(mul(World, View), Projection);
    output.Position = mul(worldPosition, WorldViewProjection);
    output.Normal = worldNormal;

    return output;
}

float4 PixelShaderFunction(VertexShaderOutput input) : SV_TARGET
{
    float density = 3.0;
    int octaves = 4;
    float noise = FractalWorley(input.WorldPos, density, octaves);

    float3 coralColor1 = float3(209.0 / 255.0, 182.0 / 255.0, 142.0 / 255.0);
    float3 coralColor2 = float3(100 / 255, 149 / 255, 237 / 255.0);
    float3 coralColor3 = float3(255.0 / 255.0, 105.0 / 255.0, 180.0 / 255.0); // Pinkish color
    float3 coralColor4 = float3(255.0 / 255.0, 140.0 / 255.0, 0.0); // Orange color

    // Blend between 4 colors
    float3 coralColor = lerp(   lerp(coralColor1, coralColor2, noise),
                                lerp(coralColor3, coralColor4, noise),
                                noise);
    
    // Add some light-based color variation
    float3 lightDir = normalize(LightDirection - input.WorldPos);
    float diffuse = max(dot(input.Normal, lightDir), 0.0);
    float3 finalColor = coralColor * (0.5 + 0.5 * diffuse);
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
