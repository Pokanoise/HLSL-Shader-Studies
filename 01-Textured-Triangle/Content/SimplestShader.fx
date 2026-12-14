
float4 MyVertexShader(float4 position : POSITION) : POSITION
{
    return position;
    
}
float4 MyPixelShader() : COLOR
{
    // Normalized Values, mapped from 0 - 256 -> 0 - 1
    return float4(256/256, 0, 0, 0.5);
}

technique MyTechnique
{
    pass Pass1
    {
        VertexShader = compile vs_4_0 MyVertexShader();
        PixelShader = compile ps_4_0 MyPixelShader();
    }
}