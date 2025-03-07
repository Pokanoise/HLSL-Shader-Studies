float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 WorldInverseTranspose;
float4x4 LightViewMatrix;
float4x4 LightProjectionMatrix;

float3 CameraPosition;
float3 LightPosition;

texture ProjectiveTexture;

sampler TextureSampler = sampler_state
{
    Texture = <ProjectiveTexture>;
    MinFilter = none;
    MagFilter = none;
    MipFilter = none;
    AddressU = border;
    AddressV = border;
};

struct VertexShaderInput
{
    float4 Position : POSITION0;
    float4 Normal : NORMAL0;
    float2 TexCoord : TEXCOORD0;
};

struct VertexShaderOutput
{
    float4 Position : POSITION0;
    float3 Normal : TEXCOORD0;
    float2 TexCoord : TEXCOORD1;
    float3 WorldPosition : TEXCOORD2;
};

VertexShaderOutput VSFunction(VertexShaderInput input)
{
    VertexShaderOutput output;
    float4 worldPos = mul(input.Position, World);
    float4 viewPosition = mul(worldPos, View);
    output.Position = mul(viewPosition, Projection);
    output.WorldPosition = worldPos.xyz;
    output.Normal = normalize(mul(input.Normal, WorldInverseTranspose).xyz);
    output.TexCoord = input.TexCoord;
    return output;
}

float4 PSFunction(VertexShaderOutput input) : COLOR0
{
    //float4 color = float4(AmbientColor, AmbientColor, AmbientColor, 1.0);
    // *** STEP 1 calculate projectcive texture coordinate ***
    float4 projTexCoord = mul(mul(float4(input.WorldPosition, 1), LightViewMatrix), LightProjectionMatrix);
    
    // *** STEP 2 divided by w
    projTexCoord = projTexCoord / projTexCoord.w;
    
    // *** STEP 3 compress [-1, 1] to [0, 1]
    projTexCoord.xy = clamp(projTexCoord.xy, 0, 1);
    projTexCoord.xy = 0.5 * projTexCoord.xy + float2(0.5, 0.5);

    
    // *** STEP 4 invert the y dimension
    projTexCoord.y = 1.0 - projTexCoord.y;
    
    // *** STEP 5 calculate the depth from the distance
    float depth = 1.0 - projTexCoord.z;
    
    // *** STEP 6 color from the image at the projTexCoord.xy only when the depth is greater than 0
    //float4 color = tex2D()
    
    float4 color = float4(depth, depth, depth, 1);
    
    // *** Step 7 
    if (color.x == 0 && color.y == 1 && color.z == 1) color.xyz = float3(0, 0, 0);
    
    // STEP 8 negative projection should be black
    float3 N = normalize(input.Normal);
    float3 L = normalize(LightPosition - input.WorldPosition);
    if (dot(L, N) < 0) color = 0;
    
    return color;
}

technique Technique1
{
    pass Pass1
    {
        VertexShader = compile vs_4_0 VSFunction();
        PixelShader = compile ps_4_0 PSFunction();
    }
}
