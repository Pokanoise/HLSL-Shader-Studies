float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 WorldInverseTranspose;

float3 CameraPosition;
float3 LightPosition;

// Light Uniforms
float AmbientColor;
float AmbientIntensity;

float4 DiffuseColor;
float DiffuseIntensity;

float4 SpecularColor;
float SpecularIntensity;
float Shininess;

texture normalMap;
texture decalMap;

float bumpHeight; // Parameter to control bump height
float2 UVScale; // New parameter to control UV scale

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

bool useSelfShadowing = false;

struct VertexShaderInput
{
    float4 Position : POSITION0;
    float4 Normal : NORMAL0;
    float4 Tangent : TANGENT0;
    float4 Binormal : BINORMAL0;
    float2 TexCoord : TEXCOORD0;
};

struct VertexShaderOutput
{
    float4 Position : POSITION0;
    float3 Normal : TEXCOORD0;
    float3 Tangent : TEXCOORD1;
    float3 Binormal : TEXCOORD2;
    float2 TexCoord : TEXCOORD3;
    float3 Position3D : TEXCOORD4;
};

VertexShaderOutput VertexShaderFunction(VertexShaderInput input)
{
    VertexShaderOutput output;

    float4 worldPosition = mul(input.Position, World);
    float4 viewPosition = mul(worldPosition, View);
    output.Position = mul(viewPosition, Projection);

    // World Space looks better IMO
    output.Normal = mul(input.Normal, WorldInverseTranspose).xyz;
    output.Tangent = mul(input.Tangent, WorldInverseTranspose).xyz;
    output.Binormal = mul(input.Binormal, WorldInverseTranspose).xyz;

    output.Position3D = worldPosition.xyz;
    output.TexCoord = input.TexCoord * UVScale; // Apply UV scale
    return output;
}

float4 PixelShaderFunctionF3(VertexShaderOutput input) : COLOR0
{
    float3 L = normalize(LightPosition - input.Position3D);
    float3 V = normalize(CameraPosition - input.Position3D);
    float3 N = normalize(input.Normal);
    float3 T = normalize(input.Tangent);
    float3 B = normalize(input.Binormal);
    float3 H = normalize(L + V);

    float3 normalMapSample;
    if (useMipMapping)
    {
        normalMapSample = tex2D(tsamplerLinear, input.TexCoord).xyz;
    }
    else
    {
        normalMapSample = tex2D(tsamplerNone, input.TexCoord).xyz;
    }
    normalMapSample = normalize(2.0 * (normalMapSample - float3(0.5, 0.5, 0.5))); // Normalize the normal map sample
    normalMapSample *= bumpHeight;

    float3x3 TBN = float3x3(T, B, N);
    float3 bumpNormal = mul(normalMapSample, TBN);

    float4 diffuse = DiffuseColor * DiffuseIntensity * max(0, dot(bumpNormal, L));
    diffuse.a = 1.0;

    float4 specular = SpecularColor * SpecularIntensity * pow(saturate(dot(H, bumpNormal)), Shininess);
    specular.a = 1.0;

    return diffuse + specular;
}

float4 PixelShaderFunctionF6(VertexShaderOutput input) : COLOR0
{
    float3 L = normalize(LightPosition - input.Position3D);
    float3 V = normalize(CameraPosition - input.Position3D);
    float3 N = input.Normal;
    float3 T = input.Tangent;
    float3 B = input.Binormal;
    float3 H = normalize(L + V);

    float3 normalMapSample;
    if (useMipMapping)
    {
        normalMapSample = tex2D(tsamplerLinear, input.TexCoord).xyz;
    }
    else
    {
        normalMapSample = tex2D(tsamplerNone, input.TexCoord).xyz;
    }
    normalMapSample = 2.0 * (normalMapSample - float3(0.5, 0.5, 0.5));
    normalMapSample *= bumpHeight;

    float3x3 TBN = float3x3(T, B, N);
    float3 bumpNormal = mul(normalMapSample, TBN);

    float4 diffuse = DiffuseColor * DiffuseIntensity * max(0, dot(bumpNormal, L));
    diffuse.a = 1.0;

    float4 specular = SpecularColor * SpecularIntensity * pow(saturate(dot(H, bumpNormal)), Shininess);
    specular.a = 1.0;

    return diffuse + specular;
}

float4 PixelShaderFunctionF7(VertexShaderOutput input) : COLOR0
{
    float3 L = normalize(LightPosition - input.Position3D);
    float3 V = normalize(CameraPosition - input.Position3D);
    float3 N = input.Normal;
    float3 T = input.Tangent;
    float3 B = input.Binormal;
    float3 H = normalize(L + V);

    float3 normalMapSample;
    if (useMipMapping)
    {
        normalMapSample = tex2D(tsamplerLinear, input.TexCoord).xyz;
    }
    else
    {
        normalMapSample = tex2D(tsamplerNone, input.TexCoord).xyz;
    }
    normalMapSample = 2.0 * (normalMapSample - float3(0.5, 0.5, 0.5));
    normalMapSample *= bumpHeight;

    float3x3 TBN = float3x3(T, B, N);
    float3 bumpNormal = mul(normalMapSample, TBN);

    float4 diffuse = DiffuseColor * DiffuseIntensity * max(0, dot(bumpNormal, L));
    diffuse.a = 1.0;

    float4 specular = SpecularColor * SpecularIntensity * pow(saturate(dot(H, bumpNormal)), Shininess);
    specular.a = 1.0;

    return diffuse + specular;
}

float4 PixelShaderFunctionF8(VertexShaderOutput input) : COLOR0
{
    float3 L = normalize(LightPosition - input.Position3D);
    float3 V = normalize(CameraPosition - input.Position3D);
    float3 N = normalize(input.Normal);
    float3 T = normalize(input.Tangent);
    float3 B = normalize(input.Binormal);
    float3 H = normalize(L + V);

    float3 normalMapSample;
    if (useMipMapping)
    {
        normalMapSample = tex2D(tsamplerLinear, input.TexCoord).xyz;
    }
    else
    {
        normalMapSample = tex2D(tsamplerNone, input.TexCoord).xyz;
    }
    normalMapSample = 2.0 * (normalMapSample - float3(0.5, 0.5, 0.5));
    normalMapSample *= bumpHeight;

    float3x3 TBN = float3x3(T, B, N);
    float3 bumpNormal = mul(normalMapSample, TBN);

    float4 diffuse = DiffuseColor * DiffuseIntensity * max(0, dot(bumpNormal, L));
    diffuse.a = 1.0;

    float4 specular = SpecularColor * SpecularIntensity * pow(saturate(dot(H, bumpNormal)), Shininess);
    specular.a = 1.0;

    return diffuse + specular;
}

float4 PixelShaderFunctionF9(VertexShaderOutput input) : COLOR0
{
    float3 L = normalize(LightPosition - input.Position3D);
    float3 V = normalize(CameraPosition - input.Position3D);
    float3 N = normalize(input.Normal);
    float3 T = normalize(input.Tangent);
    float3 B = normalize(input.Binormal);
    float3 H = normalize(L + V);

    float3 normalMapSample;
    if (useMipMapping)
    {
        normalMapSample = tex2D(tsamplerLinear, input.TexCoord).xyz;
    }
    else
    {
        normalMapSample = tex2D(tsamplerNone, input.TexCoord).xyz;
    }
    normalMapSample = 2.0 * (normalMapSample - float3(0.5, 0.5, 0.5));
    normalMapSample *= bumpHeight;

    float3x3 TBN = float3x3(T, B, N);
    float3 bumpNormal = mul(normalMapSample, TBN);

    float4 diffuse = DiffuseColor * DiffuseIntensity * max(0, dot(bumpNormal, L));
    diffuse.a = 1.0;

    float4 specular = SpecularColor * SpecularIntensity * pow(saturate(dot(H, normalize(bumpNormal))), Shininess);
    specular.a = 1.0;

    return diffuse + specular;
}

float4 PixelShaderFunctionF10(VertexShaderOutput input) : COLOR0
{
    float3 normalMapSample;
    if (useMipMapping)
    {
        normalMapSample = tex2D(tsamplerLinear, input.TexCoord).xyz;
    }
    else
    {
        normalMapSample = tex2D(tsamplerNone, input.TexCoord).xyz;
    }
    
    return float4(normalMapSample, 1.0); // Convert float3 to float4 by adding alpha component
}

technique TechniqueF3
{
    pass P0
    {
        VertexShader = compile vs_4_0 VertexShaderFunction();
        PixelShader = compile ps_4_0 PixelShaderFunctionF3();
    }
}

technique TechniqueF6
{
    pass P0
    {
        VertexShader = compile vs_4_0 VertexShaderFunction();
        PixelShader = compile ps_4_0 PixelShaderFunctionF6();
    }
}

technique TechniqueF7
{
    pass P0
    {
        VertexShader = compile vs_4_0 VertexShaderFunction();
        PixelShader = compile ps_4_0 PixelShaderFunctionF7();
    }
}

technique TechniqueF8
{
    pass P0
    {
        VertexShader = compile vs_4_0 VertexShaderFunction();
        PixelShader = compile ps_4_0 PixelShaderFunctionF8();
    }
}

technique TechniqueF9
{
    pass P0
    {
        VertexShader = compile vs_4_0 VertexShaderFunction();
        PixelShader = compile ps_4_0 PixelShaderFunctionF9();
    }
}

technique TechniqueF10
{
    pass P0
    {
        VertexShader = compile vs_4_0 VertexShaderFunction();
        PixelShader = compile ps_4_0 PixelShaderFunctionF10();
    }
}
