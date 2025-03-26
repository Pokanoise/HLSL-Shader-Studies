using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Reflection;

namespace Assignment03
{
    public class Assignment03 : Game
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
        Matrix projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.ToRadians(90), 1.33f, 0.1f, 1000);

        MouseState PreviousMouseState;
        KeyboardState PreviousKeyboardState;

        enum TextureList
        {
            art,
            BumpTest,
            crossHatch,
            monkey,
            round,
            saint,
            science,
            square
        }


        Dictionary<TextureList, Texture2D> textures = new Dictionary<TextureList, Texture2D>();
        TextureList activeTexture = TextureList.art;
        Texture2D currentTexture;
        TextureCube currentTextureCube, nm;

        Model torus;

        // UI displays
        bool toggleHelpScreen, showStats;
        SpriteFont font;

        Vector3 cameraPosition = new Vector3(1, 1, 1);
        float angle = 0;
        float angle2 = 0;
        float cameraAngle = 0;
        Vector3 offset;
        float distance = 15f;


        Vector3 lightPosition = new Vector3(1, 1, 1);
        float lightAngle = 0;

        Effect effect;
        public Assignment03()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _graphics.GraphicsProfile = GraphicsProfile.HiDef;

        }

        protected override void Initialize()
        {
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            
            textures.Add(TextureList.art, Content.Load<Texture2D>("Textures/art"));
            textures.Add(TextureList.BumpTest, Content.Load<Texture2D>("Textures/BumpTest"));
            textures.Add(TextureList.crossHatch, Content.Load<Texture2D>("Textures/crossHatch"));
            textures.Add(TextureList.monkey, Content.Load<Texture2D>("Textures/monkey"));
            textures.Add(TextureList.round, Content.Load<Texture2D>("Textures/round"));
            textures.Add(TextureList.saint, Content.Load<Texture2D>("Textures/saint"));
            textures.Add(TextureList.science, Content.Load<Texture2D>("Textures/science"));
            textures.Add(TextureList.square, Content.Load<Texture2D>("Textures/square"));
            currentTexture = textures[activeTexture];

            nm = Content.Load<TextureCube>("Textures/nm");
            currentTextureCube = null;

            torus = Content.Load<Model>("Models/Torus");
            effect = Content.Load<Effect>("BumpMapping");
            font = Content.Load<SpriteFont>("Font");

        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            MouseState CurrentMouseState = Mouse.GetState();
            KeyboardState keyboardState = Keyboard.GetState();

            cameraPosition = distance * new Vector3((float)Math.Sin(angle), 0, (float)Math.Cos(angle));

            // Switch Texture by Presisng 1-8
            foreach (TextureList texture in Enum.GetValues(typeof(TextureList)))
                if (Keyboard.GetState().IsKeyDown(Keys.D1 + (int)texture)) activeTexture = texture;

            // Show nm by pressing 9
            if (Keyboard.GetState().IsKeyDown(Keys.D9)) currentTextureCube = nm; else currentTextureCube = null;

            // Camera transformations
            Vector3 cameraUp = Vector3.Transform(Vector3.Up, Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));
            Vector3 camera = Vector3.Transform(new Vector3(0, 0, distance) + offset, Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));
            view = Matrix.CreateLookAt(camera, Vector3.Transform(offset, Matrix.CreateRotationX(angle2) * Matrix.CreateRotationZ(angle)), cameraUp);

            // Rotate the light
            float lightRotationFactor = 0.05f;

            if (keyboardState.IsKeyDown(Keys.Up))
                lightPosition = Vector3.Transform(lightPosition, Matrix.CreateRotationY(lightRotationFactor));
            if (keyboardState.IsKeyDown(Keys.Down))
                lightPosition = Vector3.Transform(lightPosition, Matrix.CreateRotationY(-lightRotationFactor));
            if (keyboardState.IsKeyDown(Keys.Left))
                lightPosition = Vector3.Transform(lightPosition, Matrix.CreateRotationX(-lightRotationFactor));
            if (keyboardState.IsKeyDown(Keys.Right))
                lightPosition = Vector3.Transform(lightPosition, Matrix.CreateRotationX(lightRotationFactor));

            // Rotate camera with left mouse button
            if ((CurrentMouseState.LeftButton == ButtonState.Pressed) && (PreviousMouseState.LeftButton == ButtonState.Pressed))
            {
                angle += (PreviousMouseState.X - CurrentMouseState.X) / 100.0f;
                angle2 += (PreviousMouseState.Y - CurrentMouseState.Y) / 100.0f;
            }

            // Change camera distance with right mouse button drag (zoom in/out)
            if ((CurrentMouseState.RightButton == ButtonState.Pressed) && (PreviousMouseState.RightButton == ButtonState.Pressed))
            {
                float zoomSpeed = 0.1f;
                distance += (PreviousMouseState.Y - CurrentMouseState.Y) * zoomSpeed;
                distance = MathHelper.Clamp(distance, 1.0f, 50.0f);
            }

            // Check if middle mouse button is pressed
            if ((Mouse.GetState().MiddleButton == ButtonState.Pressed) && PreviousMouseState.MiddleButton == ButtonState.Pressed)
            {
                offset.X += (PreviousMouseState.X - CurrentMouseState.X) * 0.01f;
                offset.Y -= (PreviousMouseState.Y - CurrentMouseState.Y) * 0.01f;
            }

            // Reset Camera with S
            if (Keyboard.GetState().IsKeyDown(Keys.S))
            {
                lightPosition = new Vector3(1, 1, 1);
                lightAngle = 0f;
                cameraPosition = new Vector3(1, 1, 1);

                angle = 0;
                angle2 = 0;
                distance = 10.0f;

                cameraAngle = 0;
                lightAngle = 0;
                offset = Vector3.One;
            }

            if ((Keyboard.GetState().IsKeyDown(Keys.OemQuestion)) && PreviousKeyboardState.IsKeyUp(Keys.OemQuestion)) toggleHelpScreen = !toggleHelpScreen;
            if ((Keyboard.GetState().IsKeyDown(Keys.H)) && PreviousKeyboardState.IsKeyUp(Keys.H)) showStats = !showStats;

            PreviousMouseState = Mouse.GetState();
            PreviousKeyboardState = Keyboard.GetState();

            cameraAngle = CalculateCameraAngle();
            lightAngle = CalculateLightSurfaceAngle();

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(new Color(5, 5, 80));

            GraphicsDevice.BlendState = BlendState.Opaque;
            GraphicsDevice.DepthStencilState = new DepthStencilState();

            RasterizerState originalRasterizerState = _graphics.GraphicsDevice.RasterizerState;
            RasterizerState rasterizerState = new RasterizerState();
            rasterizerState.CullMode = CullMode.None;
            _graphics.GraphicsDevice.RasterizerState = rasterizerState;
            _graphics.GraphicsDevice.RasterizerState = originalRasterizerState;
            effect.CurrentTechnique = effect.Techniques[0];

            foreach (EffectPass pass in effect.CurrentTechnique.Passes)
            {
                foreach (ModelMesh mesh in torus.Meshes)
                {
                    foreach (ModelMeshPart part in mesh.MeshParts)
                    {
                        effect.Parameters["World"].SetValue(mesh.ParentBone.Transform);
                        effect.Parameters["View"].SetValue(view);
                        effect.Parameters["Projection"].SetValue(projection);

                        Matrix worldInverseTranspose = Matrix.Transpose(Matrix.Invert(mesh.ParentBone.Transform));

                        effect.Parameters["WorldInverseTranspose"].SetValue(worldInverseTranspose);
                        effect.Parameters["CameraPosition"].SetValue(cameraPosition);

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

            _spriteBatch.Begin();
            _spriteBatch.DrawString(font, "Toggle Shader Info: H/h", new Vector2(30, 425), Color.White);
            _spriteBatch.DrawString(font, "Toggle Help: ?", new Vector2(30, 400), Color.Yellow);
            _spriteBatch.End();

            base.Draw(gameTime);

        }



        float CalculateCameraAngle()
        {
            return MathHelper.ToDegrees((float)Math.Atan2(cameraPosition.Z, cameraPosition.X));
        }

        float CalculateLightSurfaceAngle()
        {
            float lightSurfaceAngle = (float)Math.Atan2(lightPosition.X, lightPosition.Z);
            return MathHelper.ToDegrees(lightSurfaceAngle); // Convert radians to degrees
        }
    }
}
