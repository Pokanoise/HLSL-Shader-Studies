// MATRICES
float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 WorldInverseTranspose;

// CAMERA & LIGHTING
float3 CameraPosition;
float3 LightPosition;

float4 AmbientColor;
float AmbientIntensity;
float4 DiffuseColor;
float DiffuseIntensity;
float4 SpecularColor;
float SpecularIntensity;
float Shininess;

// TEXTURES
Texture2D TerrainTexture;
SamplerState TerrainSampler;

Texture3D noiseVol;
SamplerState TrilinearRepeat;

// VERTEX INPUT STRUCTURE
struct VertexShaderInput
{
    float4 Position : POSITION;
    float3 Normal : NORMAL;
    float2 TexCoord : TEXCOORD0;
};

// VERTEX OUTPUT STRUCTURE
struct VertexShaderOutput
{
    float4 Position : SV_POSITION;
    float3 WorldNormal : TEXCOORD0;
    float3 WorldPosition : TEXCOORD1;
    float2 TexCoord : TEXCOORD2;
};

// DENSITY FUNCTION FOR TERRAIN
float DensityFunction(float3 ws)
{
    float density = -ws.y; // Ground level at y = 0

    // Procedural noise sampling (3 octaves)
    density += noiseVol.Sample(TrilinearRepeat, ws * 0.1).x * 0.8;
    density += noiseVol.Sample(TrilinearRepeat, ws * 0.2).x * 0.4;
    density += noiseVol.Sample(TrilinearRepeat, ws * 0.4).x * 0.2;

    return density;
}

// VERTEX SHADER FUNCTION
VertexShaderOutput VertexShaderFunction(VertexShaderInput input)
{
    VertexShaderOutput output;
    
    // Transform vertex position to world space
    float4 worldPosition = mul(input.Position, World);
    output.WorldPosition = worldPosition.xyz;
    
    // Transform normal to world space
    output.WorldNormal = normalize(mul(float4(input.Normal, 0), WorldInverseTranspose).xyz);

    // Apply projection (correct order)
    output.Position = mul(worldPosition, mul(View, Projection));

    // Pass texture coordinates
    output.TexCoord = input.TexCoord;

    return output;
}

// PIXEL SHADER FUNCTION
float4 PixelShaderFunction(VertexShaderOutput input) : SV_Target
{
    //// Sample terrain texture
    //float4 textureColor = TerrainTexture.Sample(TerrainSampler, input.TexCoord);
    
    //// Normalization of vectors
    //float3 N = normalize(input.WorldNormal);
    //float3 L = normalize(LightPosition - input.WorldPosition);
    //float3 V = normalize(CameraPosition - input.WorldPosition);
    //float3 R = reflect(-L, N);

    //// Compute Ambient Light
    //float4 ambient = AmbientColor * AmbientIntensity;

    //// Compute Diffuse Light
    //float diffuseFactor = max(dot(N, L), 0);
    //float4 diffuse = DiffuseIntensity * DiffuseColor * diffuseFactor;

    //// Compute Specular Light (Prevent negative pow() issue)
    //float specularFactor = (dot(R, V) > 0) ? pow(dot(R, V), Shininess) : 0;
    //float4 specular = SpecularIntensity * SpecularColor * specularFactor;

    //// Combine Lighting and Texture
    //float4 finalColor = saturate((ambient + diffuse + specular) * textureColor);

    //return finalColor;
    
    return float4(0, 1, 0, 1);
}

// SHADER TECHNIQUE
technique TerrainShader
{
    pass P0
    {
        VertexShader = compile vs_4_0 VertexShaderFunction();
        PixelShader = compile ps_4_0 PixelShaderFunction();
    }
}
