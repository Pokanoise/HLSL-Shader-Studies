float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 WorldInverseTranspose;
float4x4 LightViewMatrix;
float4x4 LightProjectionMatrix;
float3 CameraPosition;
float3 LightPosition;
float AmbientColor;

Texture2D ProjectiveTexture;
SamplerState ProjectiveSampler;

struct VertexShaderInput
{
    float4 Position : POSITION0;
    float4 Normal : NORMAL0;
    float2 TexCoord : TEXCOORD0;
};

struct VertexShaderOutput
{
    float4 Position : SV_POSITION;
    float3 Normal : TEXCOORD0;
    float2 TexCoord : TEXCOORD1;
    float3 WorldPosition : TEXCOORD2;
    float4 ProjTexCoord : TEXCOORD3;
};

sampler ProjectiveTextureSampler = sampler_state
{
    Texture = <ProjectiveTexture>;
    MinFilter = none;
    MagFilter = none;
    MipFilter = none;
    AddressU = border;
    AddressV = border;
};

VertexShaderOutput VertexShaderFunction(VertexShaderInput input)
{
    VertexShaderOutput output;
    float4 worldPos = mul(input.Position, World);
    float4 viewPosition = mul(worldPos, View);
    output.Position = mul(viewPosition, Projection);
    output.WorldPosition = worldPos.xyz;
    output.Normal = normalize(mul(input.Normal, WorldInverseTranspose).xyz);
    output.TexCoord = input.TexCoord;

    // Compute projective texture coordinates
    output.ProjTexCoord = mul(mul(worldPos, LightViewMatrix), LightProjectionMatrix);

    return output;
}

float4 PixelShaderFunction(VertexShaderOutput input) : SV_Target
{
    // Step 1: Calculate projective texture coordinate
    float4 projTexCoord = input.ProjTexCoord;

    // Step 2: Perspective divide
    projTexCoord /= projTexCoord.w;

    // Step 3: Convert range from [-1,1] to [0,1]
    projTexCoord.xy = projTexCoord.xy * 0.5 + float2(0.5, 0.5);

    // Step 4: Flip the Y-coordinate
    projTexCoord.y = 1.0 - projTexCoord.y;

    // Step 5: Compute depth
    float depth = 1.0 - projTexCoord.z;

    // Step 6: Sample the texture if depth is valid
    float4 color = (depth > 0) ? ProjectiveTexture.Sample(ProjectiveSampler, projTexCoord.xy) : float4(0, 0, 0, 1);

    // Step 7: Transparent key (cyan color removal)
    if (color.x == 0 && color.y == 1 && color.z == 1)
        color.xyz = float3(0, 0, 0);

    // Step 8: Backface culling
    float3 N = normalize(input.Normal);
    float3 L = normalize(LightPosition - input.WorldPosition.xyz);
    if (dot(L, N) < 0)
        color = float4(0, 0, 0, 1);

    return color;
}

technique Project
{
    pass P0
    {
        VertexShader = compile vs_4_0 VertexShaderFunction();
        PixelShader = compile ps_4_0 PixelShaderFunction();
    }
}
