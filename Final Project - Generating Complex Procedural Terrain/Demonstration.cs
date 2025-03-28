using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CPI411.SimpleEngine;
using System;


namespace Cellular_Shading_for_Organic_Topology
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
        float distance = 10f;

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

        Random random = new Random();
        private const int rowCount = 5;
        private const int colCount = 10;
        private const int depthCount = 5; // Add a depth dimension
        private Vector3[,,] spherePositions = new Vector3[rowCount, colCount, depthCount]; // 3D array

        private void InitializeSpherePositions()
        {
            float clusterRadius = 0.8f; // Controls the size of the cluster

            // Populate the 3D array with positions for each sphere
            for (int row = 0; row < rowCount; row++) // 5 rows
            {
                for (int col = 0; col < colCount; col++) // 10 columns
                {
                    for (int depth = 0; depth < depthCount; depth++) // 5 depths (layers)
                    {
                        // Apply a random displacement to create a clustered effect
                        float x = (float)(random.NextDouble() * random.Next() - 1) * clusterRadius;
                        float y = (float)(random.NextDouble() * random.Next() - 1) * clusterRadius;
                        float z = (float)(random.NextDouble() * random.Next() - 1) * clusterRadius;

                        // Make sure the cluster is contained within the desired radius
                        float length = (float)Math.Sqrt(x * x + y * y + z * z);
                        if (length > clusterRadius)
                        {
                            // Normalize the position to stay inside the cluster
                            float factor = clusterRadius / length;
                            x *= factor;
                            y *= factor;
                            z *= factor;
                        }

                        // Apply random variations for more natural look
                        x += (float)(random.NextDouble());
                        y += (float)(random.NextDouble());
                        z += (float)(random.NextDouble());

                        spherePositions[row, col, depth] = new Vector3(x, y, z);
                    }
                }
            }
        }





        Vector3 ambient = new Vector3(0.1f, 0.1f, 0.1f);
        Vector3 diffuseColor = new Vector3(0.3f, 0.45f, 0.1f);
        Vector3 lightDirection = new Vector3(-1, -1, -1); // Light pointing downward
        Vector3 lightColor = new Vector3(1.0f, 0.9f, 0.8f); // Warm light color
        Vector3 specularColor = new Vector3(1, 1, 1); // White specular highlights
        float specularPower = 32f; // Shininess of the material

        bool drewSurface = false;

        float ambientIntensity = 0.5f;
        float diffuseIntensity = 1.0f;
        public Demonstration()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _graphics.GraphicsProfile = GraphicsProfile.HiDef;
            _graphics.PreferredBackBufferWidth = 1920;
            _graphics.PreferredBackBufferHeight = 1080;

        }

        protected override void Initialize()
        {
            InitializeSpherePositions();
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

            // Set the active shader technique
            effect.CurrentTechnique = effect.Techniques[0];

            // Iterate over the 2D array of positions and draw spheres
            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 10; col++)
                {
                    for (int depthCount = 0; depthCount < 5; depthCount++)
                    {
                        // Draw each sphere at its position in the array
                        DrawSphere(Matrix.CreateScale(0.5f) * Matrix.CreateTranslation(spherePositions[row, col, depthCount]));
                    }
                }
            }

            base.Draw(gameTime);
        }

        private void DrawSphere(Matrix transform)
        {
            foreach (EffectPass pass in effect.CurrentTechnique.Passes)
            {
                foreach (ModelMesh mesh in rockBase.Meshes)
                {
                    foreach (ModelMeshPart part in mesh.MeshParts)
                    {
                        Matrix finalWorld = mesh.ParentBone.Transform * transform;

                        // Apply shader parameters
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

    }
}
