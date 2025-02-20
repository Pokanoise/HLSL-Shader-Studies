

texture MyTexture;
sampler mySampler = sampler_state
{
    Texture = <MyTexture>;
};

struct VertexPositionTexture
{
    float4 Position : POSITION;
    float2 TextureCoordinate : TEXCOORD0;
};

VertexPositionTexture MyVertexShader(VertexPositionTexture input)
{
	return input;
}
float4 MyPixelShader(VertexPositionTexture input) : COLOR
{
    // Normalized Values, mapped from 0 - 256 -> 0 - 1
	
    //return input.Color;

    //float4 color = input.Color;
    //color += 0.3f;
    //return color;
    
    return tex2D(mySampler, input.TextureCoordinate);
	
}

technique MyTechnique
{
	pass Pass1
	{
		VertexShader = compile vs_4_0 MyVertexShader();
		PixelShader = compile ps_4_0 MyPixelShader();
	}
}