using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Lab03
{
    public class Lab03 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Model model;

        // *** World Matrix *** \\
        Matrix world = Matrix.Identity;

        // *** View Matrix *** \\
        Matrix view = Matrix.CreateLookAt(
                                            new Vector3(1, 0, 25),
                                            new Vector3(),
                                            new Vector3(0, 1, 0));

        // *** Projection Matrix *** \\
        Matrix projection = Matrix.CreatePerspectiveFieldOfView(
                            MathHelper.ToRadians(90),
                            1.33f,
                            0.1f, 100);

        Effect effect;

        Vector3 ambient = new Vector3(0.1f, 0.1f, 0.1f);
        Vector3 diffuseColor = new Vector3(0.3f, 0.45f, 0.1f);
        Vector3 lightPosition = new Vector3(1, 1, 1);

        float ambientIntensity = 0.5f;
        float diffuseIntensity = 1.0f;

        Vector3 cameraPosition = new Vector3(1, 1, 1);

        float angle = 0;
        float angle2 = 0;
        float distance = 15f;

        MouseState PreviousMouseState;


        public Lab03()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _graphics.GraphicsProfile = GraphicsProfile.HiDef;

        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            model = Content.Load<Model>("bunny");
            effect = Content.Load<Effect>("Diffuse");

        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            MouseState CurrentMouseState = Mouse.GetState();

            cameraPosition = distance * new Vector3((float)System.Math.Sin(angle), 0, (float)System.Math.Cos(angle));

            Vector3 camera = Vector3.Transform(
            new Vector3(0, 0, 20),
            Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));
            view = Matrix.CreateLookAt(camera, Vector3.Zero, Vector3.UnitY);

            if ((CurrentMouseState.LeftButton == ButtonState.Pressed) && PreviousMouseState.LeftButton == ButtonState.Pressed)
            {
                angle += (PreviousMouseState.X - CurrentMouseState.X) / 100.0f;
                angle2 += (PreviousMouseState.Y - CurrentMouseState.Y) / 100.0f;
            }


            PreviousMouseState = Mouse.GetState();

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Bisque);

            // TODO: Add your drawing code here
            //foreach (ModelMesh mesh in model.Meshes)
            //{
            //    foreach (ModelMeshPart part in mesh.MeshParts)
            //    {
            //        GraphicsDevice.SetVertexBuffer(part.VertexBuffer);
            //        GraphicsDevice.Indices = part.IndexBuffer;
            //        GraphicsDevice.DrawIndexedPrimitives(
            //        PrimitiveType.TriangleList, part.VertexOffset, 0,
            //        part.NumVertices, part.StartIndex, part.PrimitiveCount);
            //    }
            //}

            //foreach (ModelMesh mesh in model.Meshes)
            //{
            //    foreach (BasicEffect effect in mesh.Effects)
            //    {
            //        effect.EnableDefaultLighting();
            //        effect.World = mesh.ParentBone.Transform;
            //        effect.View = view;
            //        effect.Projection = projection;

            //    }

            //    mesh.Draw();
            //}

            effect.CurrentTechnique = effect.Techniques[0];
            foreach (EffectPass pass in effect.CurrentTechnique.Passes)
            {
                foreach (ModelMesh mesh in model.Meshes)
                {
                    foreach(ModelMeshPart part in mesh.MeshParts)
                    {
                        effect.Parameters["World"].SetValue(mesh.ParentBone.Transform);
                        effect.Parameters["View"].SetValue(view);
                        effect.Parameters["Projection"].SetValue(projection);

                        Matrix worldInverseTranspose =
                            Matrix.Transpose(Matrix.Invert(mesh.ParentBone.Transform));
                        effect.Parameters["WorldInverseTranspose"].SetValue(worldInverseTranspose);

                        effect.Parameters["AmbientColor"].SetValue(ambient);
                        effect.Parameters["AmbientIntensity"].SetValue(ambientIntensity);
                        effect.Parameters["DiffuseIntensity"].SetValue(diffuseIntensity);
                        effect.Parameters["DiffuseLightDirection"].SetValue(lightPosition);
                        effect.Parameters["DiffuseColor"].SetValue(diffuseColor);
                        
                        pass.Apply();
                        GraphicsDevice.SetVertexBuffer(part.VertexBuffer);
                        GraphicsDevice.Indices = part.IndexBuffer;

                        GraphicsDevice.DrawIndexedPrimitives(
                        PrimitiveType.TriangleList,
                        part.VertexOffset,
                        part.StartIndex,
                        part.PrimitiveCount);

                    }
                }
            }

            base.Draw(gameTime);
        }
    }
}
