float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 WorldInverseTranspose;

float3 LightDirection;

// Variables to Pass to GPU
float Density;
float Amplitude;
int Octaves;

float3 CoralColor;
bool InvertAmplitude;

struct VertexShaderInput
{
    float4 Position : POSITION;
    float4 Normal : NORMAL0;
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
    p = frac(p * 0.3183099 + float3(0.1, 0.2, 0.3));
    p *= 17.0;
    return frac(p.x * p.y * p.z * (p + float3(0.1, 0.2, 0.3)));
}

float WorleyNoise(float3 pos, float density)
{
    float3 uv = pos * density;
    float3 cell = floor(uv);
    float3 inCell = frac(uv);

    float minDist = 10.0;

    for (int x = -1; x <= 1; x++)
        for (int y = -1; y <= 1; y++)
            for (int z = -1; z <= 1; z++)
            {
                float3 offset = float3(x, y, z);
                float3 seed = hash3(cell + offset);
                float3 diff = offset + seed - inCell;
                float dist = dot(diff, diff);
                minDist = min(minDist, dist);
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
        total += noise * amplitude;
        sumWeights += amplitude;

        amplitude *= 0.5;
        frequency *= 2.0;
    }

    return total / sumWeights;
}

VertexShaderOutput VertexShaderFunction(VertexShaderInput input)
{
    VertexShaderOutput output;
    float4 worldPosition = mul(input.Position, World);
    float3 worldNormal = normalize(mul(input.Normal, WorldInverseTranspose).xyz);

    float noise = FractalWorley(worldPosition.xyz, Density, Octaves);

    if (!InvertAmplitude)
    {
        worldPosition.xyz += worldNormal * pow(abs(noise), 1.5) * Amplitude;
    }
    else
    {
        worldPosition.xyz -= worldNormal * pow(abs(noise), 1.5) * Amplitude;
    }
    

    float4x4 WorldViewProjection = mul(mul(World, View), Projection);
    output.Position = mul(worldPosition, WorldViewProjection);
    output.WorldPos = worldPosition.xyz;
    output.Normal = worldNormal;
       
    return output;
}

//float4 PixelShaderFunction(VertexShaderOutput input) : SV_TARGET
//{
//    float density = 3.0;
//    int octaves = 4;
//    float noise = FractalWorley(input.WorldPos, density, octaves);

//    float3 coralColor1 = float3(209.0 / 255.0, 182.0 / 255.0, 142.0 / 255.0);
//    float3 coralColor2 = float3(100 / 255, 149 / 255, 237 / 255.0);
//    float3 coralColor3 = float3(255.0 / 255.0, 105.0 / 255.0, 180.0 / 255.0); // Pinkish
//    float3 coralColor4 = float3(255.0 / 255.0, 140.0 / 255.0, 0.0); // Orange

//    float3 blendA = lerp(coralColor1, coralColor2, noise);
//    float3 blendB = lerp(coralColor3, coralColor4, noise);
//    float3 coralColor = lerp(blendA, blendB, noise);

//    float3 lightDir = normalize(LightDirection - input.WorldPos);
//    float diffuse = max(dot(input.Normal, lightDir), 0.0);
//    float3 finalColor = coralColor * (0.5 + 0.5 * diffuse);

//    return float4(finalColor, 1.0);
//}

float4 PixelShaderFunction(VertexShaderOutput input) : SV_TARGET
{
    float noise = FractalWorley(input.WorldPos, Density, Octaves);
    
    float3 emissiveColor = float3(CoralColor.x, CoralColor.y, CoralColor.z); // pinkish glow
    float3 baseColor = float3(noise, noise, noise);
    
    float3 glow = emissiveColor * pow(noise, 4.0) * 1;
    float3 finalColor = baseColor + glow;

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

technique Voronoi
{
    pass P0
    {
        VertexShader = compile vs_4_0 VertexShaderFunction();
        PixelShader = compile ps_4_0 PixelShaderFunction();
    }
}

