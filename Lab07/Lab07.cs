using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Lab07
{
    public class Lab07 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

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
                            0.1f, 500);     // set far plane to 500

        Vector3 ambient = new Vector3(0.1f, 0.1f, 0.1f);
        Vector3 diffuseColor = new Vector3(0.3f, 0.45f, 0.1f);
        Vector3 lightPosition = new Vector3(100000, 1000000, 100000);

        // *****
        Vector3 specularColor = new Vector3(1, 1, 1);
        float specularIntensity = 1.0f;
        float shininess = 20f;


        float ambientIntensity = 1.0f;
        float diffuseIntensity = 1.0f;
        Vector4 ambientColor;

        SpriteFont font;
        Model model;
        Effect effect;
        Vector3 cameraPosition = new Vector3(1, 1, 1);
        Vector3 cameraTarget = new Vector3(0,0, 0);

        float angle, angle1, angle2, angleL, angleL2;
        float distance = 50f;

        MouseState PreviousMouseState;


        Texture2D texture1, texture2, currentTexture;
        public Lab07()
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
            //font = Content.Load<SpriteFont>("font");
            model = Content.Load<Model>("Plane(1)");
            effect = Content.Load<Effect>("BumpMap");
            texture1 = Content.Load<Texture2D>("NormalMaps/monkey");
            texture2 = Content.Load<Texture2D>("NormalMaps/science");
            effect.Parameters["normalMap"].SetValue(texture1);

        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            MouseState CurrentMouseState = Mouse.GetState();

            // TODO: Add your update logic here
            if (Keyboard.GetState().IsKeyDown(Keys.Left)) angleL += 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.Right)) angleL -= 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.Up)) angleL2 += 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.Down)) angleL2 -= 0.02f;

            lightPosition = Vector3.Transform(new Vector3(0, 0, 10), Matrix.CreateRotationX(angleL2) * Matrix.CreateRotationY(angleL));

            //cameraPosition = distance * new Vector3((float)System.Math.Sin(angle), 0, (float)System.Math.Cos(angle));

            // Camera transformations
            Vector3 cameraUp = Vector3.Transform(
                Vector3.Up,
                Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));

            Vector3 camera = Vector3.Transform(
                new Vector3(0, 0, distance),
                Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));

            cameraPosition = Vector3.Transform(new Vector3(0, 0, distance),
            Matrix.CreateRotationX(angle2) *
            Matrix.CreateRotationY(angle) *
            Matrix.CreateTranslation(cameraTarget));
            view = Matrix.CreateLookAt(cameraPosition, cameraTarget,
            Vector3.Transform(Vector3.UnitY,
            Matrix.CreateRotationX(angle2) *
            Matrix.CreateRotationY(angle)));




                        view = Matrix.CreateLookAt(camera, Vector3.Zero, cameraUp);

            if ((CurrentMouseState.LeftButton == ButtonState.Pressed) && PreviousMouseState.LeftButton == ButtonState.Pressed)
            {
                angle += (PreviousMouseState.X - CurrentMouseState.X) / 100.0f;
                angle2 += (PreviousMouseState.Y - CurrentMouseState.Y) / 100.0f;
            }

            //if ((CurrentMouseState.RightButton == ButtonState.Pressed) && PreviousMouseState.RightButton == ButtonState.Pressed)
            //{
            //    angle += (PreviousMouseState.X - CurrentMouseState.X) / 100.0f;
            //    angle2 += (PreviousMouseState.Y - CurrentMouseState.Y) / 100.0f;
            //}

            // Change camera distance with right mouse button drag (zoom in/out)
            if ((CurrentMouseState.RightButton == ButtonState.Pressed) && (PreviousMouseState.RightButton == ButtonState.Pressed))
            {
                float zoomSpeed = 0.1f; // Adjust zoom sensitivity
                distance += (PreviousMouseState.Y - CurrentMouseState.Y) * zoomSpeed;

                // Clamp the distance
                distance = MathHelper.Clamp(distance, 1.0f, 50.0f);
            }

            PreviousMouseState = Mouse.GetState();


            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            GraphicsDevice.BlendState = BlendState.Opaque;
            GraphicsDevice.DepthStencilState = new DepthStencilState();
            effect.CurrentTechnique = effect.Techniques[0];
            foreach (EffectPass pass in effect.CurrentTechnique.Passes)
            {
                foreach (ModelMesh mesh in model.Meshes)
                {
                    foreach (ModelMeshPart part in mesh.MeshParts)
                    {

                        effect.Parameters["World"].SetValue(mesh.ParentBone.Transform);
                        effect.Parameters["View"].SetValue(view);
                        effect.Parameters["Projection"].SetValue(projection);

                        Matrix worldInverseTransposeMatrix = Matrix.Transpose(
                            Matrix.Invert(mesh.ParentBone.Transform));

                        effect.Parameters["WorldInverseTranspose"].SetValue(worldInverseTransposeMatrix);
                        effect.Parameters["CameraPosition"].SetValue(cameraPosition);
                        effect.Parameters["LightPosition"].SetValue(lightPosition);
                        effect.Parameters["AmbientColor"].SetValue(new Vector4(1, 1, 1, 1));
                        effect.Parameters["AmbientIntensity"].SetValue(0);
                        effect.Parameters["DiffuseColor"].SetValue(new Vector4(1, 1, 1, 1));
                        effect.Parameters["DiffuseIntensity"].SetValue(1f);
                        effect.Parameters["SpecularColor"].SetValue(new Vector4(1, 1, 1, 1));
                        effect.Parameters["Shininess"].SetValue(50f);
                        effect.Parameters["normalMap"].SetValue(currentTexture);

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
