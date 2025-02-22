using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Content;

namespace CPI411.SimpleEngine
{
    public class Skybox
    {
        private Model skyBox;
        public TextureCube skyBoxTexture;
        private Effect skyBoxEffect;
        private float size = 50f;

        public Skybox(string[] skyboxTextures, ContentManager Content, GraphicsDevice g)
        {
            skyBox = Content.Load<Model>("Skybox/cube");
            skyBoxEffect = Content.Load<Effect>("Skybox/Skybox");
            skyBoxTexture = new TextureCube(g, 512, false, SurfaceFormat.Color);

            // First Side
            byte[] data = new byte[512 * 512 * 4];
            Texture2D tempTexture = Content.Load<Texture2D>("Skybox/"+ skyboxTextures[0]);
            tempTexture.GetData<byte>(data);
            skyBoxTexture.SetData<byte>(CubeMapFace.PositiveX, data);

            // Second Side
            for (int i = 1; i < 6; i++)
            {
                tempTexture = Content.Load<Texture2D>("Skybox/" + skyboxTextures[i]);
                tempTexture.GetData<byte>(data);
                skyBoxTexture.SetData<byte>((CubeMapFace)i, data);
            }
            //// Third Side
            //tempTexture = Content.Load<Texture2D>(skyboxTextures[2]);
            //tempTexture.GetData<byte>(data);
            //skyBoxTexture.SetData<byte>(CubeMapFace.PositiveY, data);

            //// Fourth Side
            //tempTexture = Content.Load<Texture2D>(skyboxTextures[3]);
            //tempTexture.GetData<byte>(data);
            //skyBoxTexture.SetData<byte>(CubeMapFace.NegativeY, data);

            //// Fifth Side
            //tempTexture = Content.Load<Texture2D>(skyboxTextures[4]);
            //tempTexture.GetData<byte>(data);
            //skyBoxTexture.SetData<byte>(CubeMapFace.PositiveZ, data);

            //// Sixth Side
            //tempTexture = Content.Load<Texture2D>(skyboxTextures[5]);
            //tempTexture.GetData<byte>(data);
            //skyBoxTexture.SetData<byte>(CubeMapFace.NegativeZ, data);


        }

        public void Draw(Matrix view, Matrix projection, Vector3 cameraPosition)
        {

            foreach (EffectPass pass in skyBoxEffect.CurrentTechnique.Passes)
            {
                foreach (ModelMesh mesh in skyBox.Meshes)
                {
                    foreach (ModelMeshPart part in mesh.MeshParts)
                    {
                        part.Effect = skyBoxEffect;
                        part.Effect.Parameters["World"].SetValue(
                        Matrix.CreateScale(size) *
                        Matrix.CreateTranslation(cameraPosition));
                        part.Effect.Parameters["View"].SetValue(view);
                        part.Effect.Parameters["Projection"].SetValue(projection);
                        part.Effect.Parameters["SkyBoxTexture"].SetValue(skyBoxTexture);
                        part.Effect.Parameters["CameraPosition"].SetValue(cameraPosition);
                    }
                    mesh.Draw();

                }
            }
        }
    } 
}
