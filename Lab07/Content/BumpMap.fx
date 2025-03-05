float4x4 World;
float4x4 View;
float4x4 Projection;
float4x4 WorldInverseTranspose;
float3 CameraPosition;
float3 LightPosition;
float4 AmbientColor;
float AmbientIntensity;
float4 DiffuseColor;
float DiffuseIntensity;
float4 SpecularColor;
float SpecularIntensity;
float Shininess;
texture normalMap;

sampler tsampler1 = sampler_state
{
    texture = <normalMap>;
    magfilter = LINEAR;
    minfilter = LINEAR;
    mipfilter = LINEAR;
    AddressU = Wrap;
    AddressV = Wrap;
};

struct VertexShaderInput
{
    float4 Position: POSITION0;
    float2 TexCoord: TEXCOORD0;
    float4 Normal: NORMAL0;
    float4 Binormal: BINORMAL0;
    float4 Tangent : TANGENT0;
};

struct VertexShaderOutput
{
    float4 Position : POSITION0;
    float3 Normal : TEXCOORD0;
    float3 Tangent : TEXCOORD1;
    float3 Binormal : TEXCOORD2;
    float2 TexCoord : TEXCOORD3;
    float3 WorldPosition : TEXCOORD4;
};

VertexShaderOutput VertexShaderFunction(VertexShaderInput input)
{
    VertexShaderOutput output;
    float4 worldPosition = mul(input.Position, World);
    float4 viewPosition = mul(worldPosition, View);
    
    output.Position = mul(viewPosition, Projection);
    output.WorldPosition = worldPosition.xyz;
    output.TexCoord = input.TexCoord;
    
    float3 N = normalize(mul(input.Normal, WorldInverseTranspose).xyz);
    float3 T = normalize(mul(input.Tangent, WorldInverseTranspose).xyz);
    float3 B = normalize(mul(input.Binormal, WorldInverseTranspose).xyz);
    
    output.Normal = N;
    output.Tangent = T;
    output.Binormal = B;
    return output;
}

float4 PixelShaderFunction(VertexShaderOutput input) : COLOR0
{
    float3 normalTex = tex2D(tsampler1, input.TexCoord).xyz;

    float3 N = normalize(input.Normal);
    float3 T = normalize(input.Tangent);
    float3 B = normalize(input.Binormal);
    float3 L = normalize(LightPosition - input.WorldPosition);
    float3 V = normalize(CameraPosition - input.WorldPosition);
    float3 H = normalize(L + V);    
    
    float3 bumpNormal = normalize(N + normalTex.x * T + normalTex.y * B);
    float4 diffuse = DiffuseColor * DiffuseIntensity * max(0, dot(bumpNormal, L));
    float4 specular = SpecularColor * SpecularIntensity * pow(saturate (dot(bumpNormal, H)), Shininess);
    float4 finalColor = diffuse + specular;
    finalColor.a = 1;
    return finalColor;
    
    
    //float4 normalMapColor = tex2D(tsampler1, input.TexCoord);
    //float3 normalMapSample = normalMapColor.rgb * 2 - 1;
    
    //float3 Nmap = normalize(normalMapSample.x * T + normalMapSample.y * B + normalMapSample.z * N);
   
    //float3 R = reflect(-L, Nmap);
    
    //float4 ambient = AmbientColor * AmbientIntensity;
    //float4 diffuse = DiffuseIntensity * DiffuseColor * max(0, dot(Nmap, L));
    //float4 specular = pow(max(0, dot(V, R)), Shininess) * SpecularColor * SpecularIntensity;
    
    //return saturate(ambient + diffuse + specular);
    
   
    
    
    //return tex2D(tsampler1, input.TexCoord);
}

technique BumpMap
{
    pass P0
    {
        VertexShader = compile vs_4_0 VertexShaderFunction();
        PixelShader = compile ps_4_0 PixelShaderFunction();
    }
}
