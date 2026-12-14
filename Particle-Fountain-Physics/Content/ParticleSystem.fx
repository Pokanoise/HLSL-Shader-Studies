float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 InverseCamera;
texture2D Texture;

bool UseTexture;
float Alpha;

struct VertexShaderInput
{
    float4 Position : POSITION;
    float2 TexCoord : TEXCOORD0;
    float4 ParticlePosition : POSITION1;
    float4 ParticleParamater : POSITION2; // x: Scale, y: MaxAge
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

    // Calculate alpha based on age
    float age = input.ParticleParamater.z; // Current age
    float maxAge = input.ParticleParamater.y; // Maximum age
    float alpha = 1 - saturate(age / maxAge); // Ensure alpha is clamped between 0 and 1

    output.Color = float4(1, 1, 1, alpha); // Fading alpha
    return output;
}


float4 ParticlePixelShader(VertexShaderOutput input) : COLOR
{
    if (UseTexture)
    {
        float4 texColor = tex2D(ParticleSampler, input.TexCoord);
        texColor *= input.Color;
        texColor.a *= Alpha;
        return texColor;
    }
    else
    {
        float4 color = tex2D(ParticleSamplerNoTexture, input.TexCoord);
        color = float4(1, 1, 1, Alpha);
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
