using CPI411.SimpleEngine;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Lab06
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Skybox skybox;

        string[] skyboxTextures =
            {
                "SunsetPNG1",   "SunsetPNG2",
                "SunsetPNG3",   "SunsetPNG4",
                "SUnsetPNG5",   "SunsetPNG6"
            };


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

        Effect effect;

        Vector3 ambient = new Vector3(0.1f, 0.1f, 0.1f);
        Vector3 diffuseColor = new Vector3(0.3f, 0.45f, 0.1f);
        Vector3 lightPosition = new Vector3(100000, 1000000, 100000);

        // *****
        Vector3 specularColor = new Vector3(1, 1, 1);
        float specularIntensity = 1.0f;
        float shininess = 20f;


        float ambientIntensity = 1.0f;
        float diffuseIntensity = 1.0f;

        float angle = 0;
        float angle2 = 0;
        float distance = 5f;

        MouseState PreviousMouseState;

        SpriteFont font;

        int currentTechnique = 0;

        Vector3 cameraPosition = new Vector3(1, 1, 1);

        Model model;
        Texture2D texture;

        public Game1()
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
            skybox = new Skybox(skyboxTextures, Content, _graphics.GraphicsDevice);
            model = Content.Load<Model>("Helicopter");
            effect = Content.Load<Effect>("Reflection");
            texture = Content.Load<Texture2D>("HelicopterTexture");
            font = Content.Load<SpriteFont>("Font");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            MouseState CurrentMouseState = Mouse.GetState();

            cameraPosition = distance * new Vector3((float)System.Math.Sin(angle), 0, (float)System.Math.Cos(angle));

            // Camera transformations
            Vector3 cameraUp = Vector3.Transform(
                Vector3.Up,
                Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));

            Vector3 camera = Vector3.Transform(
                new Vector3(0, 0, distance),
                Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));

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

            GraphicsDevice.BlendState = BlendState.Opaque;
            _spriteBatch.Begin();
            _spriteBatch.DrawString(font, "angle:" + angle, Vector2.UnitX +
            Vector2.UnitY * 12, Color.White);
            _spriteBatch.End();

            // TODO: Add your drawing code here
            RasterizerState originalRasterizerState = _graphics.GraphicsDevice.RasterizerState;
            RasterizerState rasterizerState = new RasterizerState();
            rasterizerState.CullMode = CullMode.None;
            _graphics.GraphicsDevice.RasterizerState = rasterizerState;
            skybox.Draw(view, projection, cameraPosition);
            _graphics.GraphicsDevice.RasterizerState = originalRasterizerState;
            DrawModelWithEffect(model);

            base.Draw(gameTime);
        }

        protected void DrawModelWithEffect(Model model)
        {
            effect.CurrentTechnique = effect.Techniques[0];
            foreach (EffectPass pass in effect.CurrentTechnique.Passes)
            {
                foreach (ModelMesh mesh in model.Meshes)
                {
                    foreach (ModelMeshPart part in mesh.MeshParts)
                    {
                        ///...
                        effect.Parameters["World"].SetValue(mesh.ParentBone.Transform);
                        effect.Parameters["View"].SetValue(view);
                        effect.Parameters["Projection"].SetValue(projection);

                        Matrix worldInverseTranspose =
                            Matrix.Transpose(Matrix.Invert(mesh.ParentBone.Transform));

                        effect.Parameters["WorldInverseTranspose"].SetValue(worldInverseTranspose);
                        effect.Parameters["CameraPosition"].SetValue(cameraPosition);
                        effect.Parameters["environmentMap"].SetValue(skybox.skyBoxTexture);
                        effect.Parameters["decalMap"].SetValue(texture);

                        ///...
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
        }
    }
}
