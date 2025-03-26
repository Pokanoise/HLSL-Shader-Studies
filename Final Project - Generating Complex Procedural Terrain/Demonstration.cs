using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CPI411.SimpleEngine;
using System;


namespace Final_Project___Generating_Complex_Procedural_Terrain
{
    public class Demonstration : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        // *** Matrices *** \\
        Matrix world = Matrix.Identity;
        Matrix view = Matrix.CreateLookAt(new Vector3(1, 0, 25), new Vector3(), new Vector3(0, 1, 0));
        Matrix projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.ToRadians(90), 1.33f, 0.1f, 500);

        Vector3 cameraPosition = new Vector3(1, 1, 1);
        Vector3 cameraTarget = new Vector3(0, 0, 0);

        float angle, angle1, angle2, angleL, angleL2;
        float distance = 20f;

        MouseState PreviousMouseState;

        Effect effect;

        Skybox oceanBG;

        string[] skyboxTextures =   { 
                                        "Skybox/nx", "Skybox/px", 
                                        "Skybox/ny", "Skybox/py", 
                                        "Skybox/nz", "Skybox/pz" 
                                    };

        // Coral Base
        Model rockBase;

        Vector3 ambient = new Vector3(0.1f, 0.1f, 0.1f);
        Vector3 diffuseColor = new Vector3(0.3f, 0.45f, 0.1f);
        Vector3 lightDirection = new Vector3(-1, -1, -1); // Light pointing downward
        Vector3 lightColor = new Vector3(1.0f, 0.9f, 0.8f); // Warm light color
        Vector3 specularColor = new Vector3(1, 1, 1); // White specular highlights
        float specularPower = 32f; // Shininess of the material

        float ambientIntensity = 0.5f;
        float diffuseIntensity = 1.0f;
        public Demonstration()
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

            rockBase = Content.Load<Model>("Models/Sphere");
            effect = Content.Load<Effect>("Shaders/CellularShading");
            oceanBG = new Skybox(skyboxTextures, Content, GraphicsDevice);

        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            MouseState CurrentMouseState = Mouse.GetState();


            // TODO: Add your update logic here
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

            if ((CurrentMouseState.LeftButton == ButtonState.Pressed) && PreviousMouseState.LeftButton == ButtonState.Pressed)
            {
                angle += (PreviousMouseState.X - CurrentMouseState.X) / 100.0f;
                angle2 += (PreviousMouseState.Y - CurrentMouseState.Y) / 100.0f;
            }

            // Change camera distance with right mouse button drag (zoom in/out)
            if ((CurrentMouseState.RightButton == ButtonState.Pressed) && (PreviousMouseState.RightButton == ButtonState.Pressed))
            {
                float zoomSpeed = 0.1f; // Adjust zoom sensitivity
                distance += (PreviousMouseState.Y - CurrentMouseState.Y) * zoomSpeed;

                // Clamp the distance
                distance = MathHelper.Clamp(distance, 3.0f, 50.0f);
            }

            PreviousMouseState = Mouse.GetState();

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.BlendState = BlendState.Opaque;
            GraphicsDevice.DepthStencilState = new DepthStencilState();
            GraphicsDevice.Clear(Color.CornflowerBlue);

            RasterizerState rasterizerState = new RasterizerState();
            rasterizerState.CullMode = CullMode.None;
            GraphicsDevice.RasterizerState = rasterizerState;
            oceanBG.Draw(view, projection, cameraPosition);

            effect.CurrentTechnique = effect.Techniques[0];

            // Base world matrix for the layered structure
            Matrix baseWorld = Matrix.CreateTranslation(0, 0, 0);

            // Function to draw a sphere with a given transformation
            void DrawSphere(Matrix transform)
            {
                foreach (EffectPass pass in effect.CurrentTechnique.Passes)
                {
                    foreach (ModelMesh mesh in rockBase.Meshes)
                    {
                        foreach (ModelMeshPart part in mesh.MeshParts)
                        {
                            Matrix finalWorld = mesh.ParentBone.Transform * transform;

                            effect.Parameters["World"].SetValue(finalWorld);
                            effect.Parameters["View"].SetValue(view);
                            effect.Parameters["Projection"].SetValue(projection);

                            Matrix worldInverseTransposeMatrix = Matrix.Transpose(Matrix.Invert(finalWorld));
                            effect.Parameters["WorldInverseTranspose"].SetValue(worldInverseTransposeMatrix);
                            effect.Parameters["CameraPosition"].SetValue(cameraPosition);
                            effect.Parameters["LightDirection"].SetValue(lightDirection);
                            effect.Parameters["AmbientColor"].SetValue(ambient);
                            effect.Parameters["AmbientIntensity"].SetValue(ambientIntensity);
                            effect.Parameters["DiffuseColor"].SetValue(diffuseColor);
                            effect.Parameters["DiffuseIntensity"].SetValue(diffuseIntensity);
                            effect.Parameters["SpecularColor"].SetValue(specularColor);
                            effect.Parameters["SpecularIntensity"].SetValue(1.0f);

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

            // Render multiple spheres in layers
            DrawSphere(baseWorld); // Base sphere,
            DrawSphere(Matrix.CreateScale(0.5f) * Matrix.CreateTranslation(0, 0, 0) * baseWorld); // Larger sphere below
            DrawSphere(Matrix.CreateScale(0.7f) * Matrix.CreateTranslation(0, 0.5f, 0) * baseWorld);  // Smaller sphere on top
            DrawSphere(Matrix.CreateScale(0.5f) * Matrix.CreateTranslation(0, 1f, 0) * baseWorld);  // Even smaller one above
            DrawSphere(Matrix.CreateScale(0.8f) * Matrix.CreateTranslation(0.5f, 0.5f, 0) * baseWorld); // Slight offset

            base.Draw(gameTime);
        }
    }
}
