float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 WorldInverseTranspose;

float3 CameraPosition;
texture normalMap;
texture environmentMap;

float Reflectivity;
float etaRatio = 1.14f;

float fresnelBias;
float fresnelPower;
float fresnelScale;

float3 LightPosition;

float4 AmbientColor;
float4 DiffuseColor;
float DiffuseIntensity;
float4 SpecularColor;
float SpecularIntensity;

float Shininess;

float bumpHeight;
float2 UVScale;
bool useMipMapping;

sampler tsamplerLinear = sampler_state
{
    texture = <normalMap>;
    magfilter = LINEAR;
    minfilter = LINEAR;
    mipfilter = LINEAR; // Enable mip-mapping
    AddressU = Wrap;
    AddressV = Wrap;
};

sampler tsamplerNone = sampler_state
{
    texture = <normalMap>;
    magfilter = LINEAR;
    minfilter = LINEAR;
    mipfilter = NONE; // Disable mip-mapping
    AddressU = Wrap;
    AddressV = Wrap;
};


samplerCUBE SkyBoxSampler = sampler_state
{
    texture = <environmentMap>;
};

struct VertexShaderInput
{
    float4 Position : POSITION0;
    float2 texCoord : TEXCOORD0;
    float3 Normal : NORMAL0;
    float3 Tangent : TANGENT0;
    float3 Binormal : BINORMAL0;
};

struct VertexShaderOutput
{
    float4 Position : POSITION0;
    float2 texCoord : TEXCOORD0;
    float3 worldPos : TEXCOORD1;
    float3 Normal : TEXCOORD2;
    float3 Tangent : TEXCOORD3;
    float3 Binormal : TEXCOORD4;
    float3 R : TEXCOORD5;
};

VertexShaderOutput ReflectionVertexShaderFunction(VertexShaderInput input)
{
    VertexShaderOutput output;

    // Transform position to world space
    float4 worldPosition = mul(input.Position, World);
    output.worldPos = worldPosition.xyz;

    // Transform normal to world space (ignore tangent and binormal)
    output.Normal = normalize(mul((float3x3) WorldInverseTranspose, input.Normal));

    // Compute view direction (from world position to camera)
    float3 viewDir = normalize(CameraPosition - output.worldPos);

    // Compute reflection vector (without normal mapping)
    output.R = reflect(-viewDir, output.Normal);

    // Transform position to clip space
    output.Position = mul(worldPosition, mul(View, Projection));

    // Pass texture coordinates
    output.texCoord = input.texCoord * UVScale;

    // Pass tangent and binormal
    output.Tangent = normalize(mul((float3x3) WorldInverseTranspose, input.Tangent));
    output.Binormal = normalize(mul((float3x3) WorldInverseTranspose, input.Binormal));

    return output;
}

float4 ReflectionPixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    // Sample the normal map using the correct sampler based on mip-mapping state
    float3 normalMapSample;

    if (useMipMapping) normalMapSample = tex2D(tsamplerLinear, input.texCoord).rgb;
    
    else normalMapSample = tex2D(tsamplerNone, input.texCoord).rgb;

    // Transform the normal map sample from [0, 1] to [-1, 1]
    normalMapSample = normalMapSample * 2.0f - 1.0f;
    
    normalMapSample *= bumpHeight;

    // Reconstruct the perturbed normal in world space
    float3 perturbedNormal = normalize(normalMapSample.x * input.Tangent + normalMapSample.y * input.Binormal + normalMapSample.z * input.Normal);

    // Compute view direction (from world position to camera)
    float3 I = normalize(CameraPosition - input.worldPos);

    // Compute the reflection vector using the perturbed normal
    float3 R = reflect(-I, perturbedNormal);

    // Sample the cubemap for the reflected color
    float4 reflectedColor = texCUBE(SkyBoxSampler, R);

    return reflectedColor;
}

technique Reflection
{
    pass Pass1
    {
        VertexShader = compile vs_4_0 ReflectionVertexShaderFunction();
        PixelShader = compile ps_4_0 ReflectionPixelShaderFunction();
    }
}
