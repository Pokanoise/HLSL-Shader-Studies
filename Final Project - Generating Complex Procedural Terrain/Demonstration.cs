using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CPI411.SimpleEngine;
using System;
using System.Collections.Generic;
using System.Diagnostics;



namespace Cellular_Shading_for_Organic_Topology
{
    public class Demonstration : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        // *** Matrices *** \\
        Matrix world = Matrix.Identity;
        Matrix view = Matrix.CreateLookAt(new Vector3(1, 0, 25), new Vector3(), new Vector3(0, 1, 0));
        Matrix projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.ToRadians(90), 1.33f, 0.1f, 50000);

        Vector3 cameraPosition = new Vector3(1, 1, 1);
        Vector3 cameraTarget = new Vector3(0, 0, 0);

        float angle, angle1, angle2, angleL, angleL2;
        float distance = 1000;
        Vector3 offset;


        MouseState PreviousMouseState;

        Effect effect;

        Skybox oceanBG;

        string[] skyboxTextures =   {
                                        "Skybox/nx", "Skybox/px",
                                        "Skybox/ny", "Skybox/py",
                                        "Skybox/nz", "Skybox/pz"
                                    };

        // Coral Base
        Model tableCoral, brainCoral, currentCoral;


        private List<Vector3> spherePositions = new List<Vector3>();


        Vector3 ambient = new Vector3(0.1f, 0.1f, 0.1f);
        Vector3 diffuseColor = new Vector3(0.3f, 0.45f, 0.1f);
        Vector3 lightDirection = new Vector3(-1, -1, -1); // Light pointing downward
        Vector3 lightColor = new Vector3(1.0f, 0.9f, 0.8f); // Warm light color
        Vector3 specularColor = new Vector3(1, 1, 1); // White specular highlights
        float specularPower = 32f; // Shininess of the material

        float ambientIntensity = 0.5f;
        float diffuseIntensity = 1.0f;

        Texture2D pixel;
        LSystem lSystem;
        Vector3 position;
        Stack<TurtleState> stateStack;
        Model cylinderModel;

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
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            tableCoral = Content.Load<Model>("Models/Table_Coral");
            brainCoral = Content.Load<Model>("Models/BrainCoral");
            currentCoral = tableCoral;
            effect = Content.Load<Effect>("Shaders/CellularShading");
            oceanBG = new Skybox(skyboxTextures, Content, GraphicsDevice);

            // Iterate through all meshes in the model
            foreach (var mesh in tableCoral.Meshes)
            {
                foreach (var part in mesh.MeshParts)
                {
                    var vertexDeclaration = part.VertexBuffer.VertexDeclaration;
                    Console.WriteLine("Vertex Format for Mesh: " + mesh.Name);

                    foreach (var element in vertexDeclaration.GetVertexElements())
                    {
                        Debug.WriteLine($"Element: {element.VertexElementFormat}, Usage: {element.VertexElementUsage}");
                    }

                }
            }
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            MouseState CurrentMouseState = Mouse.GetState();

            Vector3 cameraUp = Vector3.Transform(Vector3.Up, Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));
            Vector3 camera = Vector3.Transform(new Vector3(0, 0, distance) + offset, Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));
            view = Matrix.CreateLookAt(camera, Vector3.Transform(offset, Matrix.CreateRotationX(angle2) * Matrix.CreateRotationZ(angle)), cameraUp);

            cameraPosition = Vector3.Transform(new Vector3(0, 0, distance),
            Matrix.CreateRotationX(angle2) *
            Matrix.CreateRotationY(angle) *
            Matrix.CreateTranslation(cameraTarget));
         

            if ((CurrentMouseState.LeftButton == ButtonState.Pressed) && PreviousMouseState.LeftButton == ButtonState.Pressed)
            {
                angle += (PreviousMouseState.X - CurrentMouseState.X) / 100.0f;
                angle2 += (PreviousMouseState.Y - CurrentMouseState.Y) / 100.0f;
            }

            if ((CurrentMouseState.RightButton == ButtonState.Pressed) && (PreviousMouseState.RightButton == ButtonState.Pressed))
            {
                float zoomSpeed = 0.5f; // Adjust zoom sensitivity
                distance += (PreviousMouseState.Y - CurrentMouseState.Y) * zoomSpeed;
                distance = MathHelper.Clamp(distance, 300.0f, 5000.0f);
            }

            if ((Mouse.GetState().MiddleButton == ButtonState.Pressed) && PreviousMouseState.MiddleButton == ButtonState.Pressed)
            {
                offset.X += (PreviousMouseState.X - CurrentMouseState.X) * 0.01f;
                offset.Y -= (PreviousMouseState.Y - CurrentMouseState.Y) * 0.01f;
            }

            for (int i = 1; i < 3; i++)
            {
                if (Keyboard.GetState().IsKeyDown((Keys)Enum.Parse(typeof(Keys), $"D{i}")))
                {
                    currentCoral = i == 1 ? tableCoral : brainCoral;
                }
            }




            PreviousMouseState = Mouse.GetState();

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            GraphicsDevice.BlendState = BlendState.Opaque;
            GraphicsDevice.DepthStencilState = new DepthStencilState();

            RasterizerState originalRasterizerState = _graphics.GraphicsDevice.RasterizerState;

            RasterizerState rasterizerState = new RasterizerState();
            rasterizerState.CullMode = CullMode.None;
            GraphicsDevice.RasterizerState = rasterizerState;

            // Draw skybox background
            oceanBG.Draw(view * Matrix.CreateScale(200f), projection, cameraPosition);

            _graphics.GraphicsDevice.RasterizerState = originalRasterizerState;


            // Scale the world matrix
            Matrix world = Matrix.CreateScale(0.1f)
                         * Matrix.CreateRotationY(MathHelper.ToRadians(180))
                         * Matrix.CreateRotationZ(MathHelper.ToRadians(90));

            float scaleFactor = 0.7f;
            Matrix scalingMatrix = Matrix.CreateScale(scaleFactor, scaleFactor, scaleFactor);

            // Set the active shader technique
            effect.CurrentTechnique = effect.Techniques[0];

            foreach (EffectPass pass in effect.CurrentTechnique.Passes)
            {
                foreach (ModelMesh mesh in currentCoral.Meshes)
                {
                    foreach (ModelMeshPart part in mesh.MeshParts)
                    {
                        effect.Parameters["World"].SetValue(mesh.ParentBone.Transform * world * scalingMatrix); // Apply scale
                        effect.Parameters["View"].SetValue(view);
                        effect.Parameters["Projection"].SetValue(projection);

                        Matrix worldInverseTranspose = Matrix.Transpose(Matrix.Invert(mesh.ParentBone.Transform * world));
                        effect.Parameters["WorldInverseTranspose"].SetValue(worldInverseTranspose);
                        effect.Parameters["CameraPosition"].SetValue(cameraPosition);
                        effect.Parameters["LightDirection"].SetValue(lightDirection);
                        effect.Parameters["AmbientColor"].SetValue(ambient);
                        effect.Parameters["AmbientIntensity"].SetValue(ambientIntensity);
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
