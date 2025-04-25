float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 InverseCamera; //Inverse Camera Matrix
texture2D Texture;

bool UseTexture;

struct VertexShaderInput
{
    float4 Position : POSITION;
    float2 TexCoord : TEXCOORD0;
    float4 ParticlePosition : POSITION1;
    float4 ParticleParamater : POSITION2; // x: Scale x/y: Color
};

struct VertexShaderOutput
{
    float4 Position : POSITION;
    float2 TexCoord : TEXCOORD0;
    float4 Color : COLOR0;
};

sampler ParticleSampler = sampler_state
{
    texture = <Texture>;
    MinFilter = LINEAR;
    MagFilter = LINEAR;
    MipFilter = LINEAR;
    AddressU = clamp;
    AddressV = clamp;
    
};

sampler ParticleSamplerNoTexture = sampler_state
{
    MinFilter = LINEAR;
    MagFilter = LINEAR;
    MipFilter = LINEAR;
    AddressU = clamp;
    AddressV = clamp;
    
};

VertexShaderOutput ParticleVertexShader(VertexShaderInput input)
{
    VertexShaderOutput output;
    float4 worldPosition = mul(input.Position, InverseCamera);
    worldPosition.xyz = worldPosition.xyz * sqrt(input.ParticleParamater.x);
    worldPosition += input.ParticlePosition;
    output.Position = mul(mul(mul(worldPosition, World), View), Projection);
    output.TexCoord = input.TexCoord;
    output.Color = 1 - input.ParticleParamater.x / input.ParticleParamater.y;
    return output;
}

float4 ParticlePixelShader(VertexShaderOutput input) : COLOR
{
   float4 color = float4(1, 1, 1, 1); // Default color
    
    if (UseTexture)
    {
        color *= input.Color;
        float4 color = tex2D(ParticleSampler, input.TexCoord);
        return color;
    }
    
    else
    {
        color = tex2D(ParticleSamplerNoTexture, input.TexCoord);
        color = float4(1, 1, 1, 1);
        return color;
    }
   
}

technique ParticleSystem
{
    pass Pass1
    {
        VertexShader = compile vs_4_0 ParticleVertexShader();
        PixelShader = compile ps_4_0 ParticlePixelShader();
    }
}