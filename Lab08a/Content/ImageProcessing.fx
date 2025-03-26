float4x4 MatrixTransform;
float imageWidth;
float imageHeight;
texture2D modelTexture;

sampler TextureSampler: register(s0) = sampler_state
{
    Texture = <modelTexture>;
    AddressU = CLAMP;
    AddressV = CLAMP;
    MinFilter = LINEAR;
    MagFilter = LINEAR;
    MipFilter = LINEAR;
};

struct VS_Output
{
    float4 Pos : POSITION;
    float2 UV0 : TEXCOORD0;
    float4 UV1 : TESXCOORD1;
};

VS_Output vtsSh(float4 inPos: POSITION, float2 inTex: TEXCOORD0)
{
    VS_Output output;
    output.Pos = mul(inPos, MatrixTransform);
    output.UV0 = inTex;
    output.UV1 = float4 (3/imageWidth, 0, 0, 3/imageHeight);
    return output;
}

float4 pxlSh(VS_Output input) : COLOR
{
    float4 tex = tex2D(TextureSampler, input.UV0);
    tex = ceil(tex.grrr * 8) / 8;
    return tex;
}

technique ImageProcessing
{
    pass Pass1
    {
        VertexShader = compile vs_4_0 vtsSh();
        PixelShader = compile ps_4_0 pxlSh();
    }
}