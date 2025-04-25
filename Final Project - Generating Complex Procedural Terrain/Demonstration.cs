using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CPI411.SimpleEngine;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using SharpDX.MediaFoundation;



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

        float angle, angle1, angle2, angleL, angleL2, cameraAngle;
        float distance = 1000;
        Vector3 offset;


        MouseState PreviousMouseState;
        KeyboardState PreviousKeyboardState;


        Effect effect;

        Skybox oceanBG;

        string[] skyboxTextures =   {
                                        "Skybox/nx", "Skybox/px",
                                        "Skybox/ny", "Skybox/py",
                                        "Skybox/nz", "Skybox/pz"
                                    };

        // Coral Base
        Model tableCoral, brainCoral, currentCoral, cylinder, lSystemCoral;


        Vector3 ambient = new Vector3(0.1f, 0.1f, 0.1f);
        Vector3 diffuseColor = new Vector3(0.3f, 0.45f, 0.1f);
        Vector3 lightDirection = new Vector3(-1, -1, -1); // Light pointing downward
        Vector3 lightColor = new Vector3(1.0f, 0.9f, 0.8f); // Warm light color
        Vector3 specularColor = new Vector3(1, 1, 1); // White specular highlights
        float specularPower = 32f; // Shininess of the material

        float ambientIntensity = 0.5f;
        float diffuseIntensity = 1.0f;
        float noiseDensity = 0.1f;
        float amplitude = 0.5f; 
        int octaves = 3;
        bool invertAmplitude = false;

        Vector3 coralColor = new Vector3(0.3f, 0.8f, 0.8f);

        Texture2D pixel;
        LSystem lSystem;
        int iterations = 3;

        bool showStats, toggleHelpScreen;
        SpriteFont font; 

        struct TurtleState
        {
            public Vector3 Position;
            public Vector3 Forward;
            public Vector3 Up;
            public Matrix World;
        }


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
            lSystem = new LSystem("F");
            lSystem.AddRule('F', "F[+F]F[-F]F");
            lSystem.Generate(iterations);
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            tableCoral = Content.Load<Model>("Models/Table_Coral");
            brainCoral = Content.Load<Model>("Models/BrainCoral");
            cylinder = Content.Load<Model>("Models/cylinder");
            currentCoral = tableCoral;
            lSystemCoral = cylinder;

            effect = Content.Load<Effect>("Shaders/CellularShading");
            oceanBG = new Skybox(skyboxTextures, Content, GraphicsDevice);
            font = Content.Load<SpriteFont>("font");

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
                    currentCoral = i == 1 ? tableCoral : lSystemCoral;
                }
            }

            if (Keyboard.GetState().IsKeyDown((Keys.D1))) currentCoral = tableCoral;
            if (Keyboard.GetState().IsKeyDown((Keys.D2))) currentCoral = lSystemCoral;


            if ((Keyboard.GetState().IsKeyDown(Keys.OemQuestion)) && PreviousKeyboardState.IsKeyUp(Keys.OemQuestion)) toggleHelpScreen = !toggleHelpScreen;
            if ((Keyboard.GetState().IsKeyDown(Keys.H)) && PreviousKeyboardState.IsKeyUp(Keys.H)) showStats = !showStats;

            // Noise Density, Amplitude, and Octives ...
            noiseDensity += (Keyboard.GetState().IsKeyDown(Keys.D) && !Keyboard.GetState().IsKeyDown(Keys.LeftShift)) ? 0.01f : 0.0f;
            noiseDensity -= (Keyboard.GetState().IsKeyDown(Keys.D) && Keyboard.GetState().IsKeyDown(Keys.LeftShift)) ? 0.01f : 0.0f;
            noiseDensity = Math.Clamp(noiseDensity, 0.0001f, 2.0f);

            amplitude += (Keyboard.GetState().IsKeyDown(Keys.A) && !Keyboard.GetState().IsKeyDown(Keys.LeftShift)) ? 0.1f : 0.0f;
            amplitude -= (Keyboard.GetState().IsKeyDown(Keys.A) && Keyboard.GetState().IsKeyDown(Keys.LeftShift)) ? 0.1f : 0.0f;
            amplitude = Math.Clamp(amplitude, 0.01f, 100.0f);

            octaves += (Keyboard.GetState().IsKeyDown(Keys.OemPlus) && !PreviousKeyboardState.IsKeyDown(Keys.OemPlus)) ? 1 : 0;
            octaves -= (Keyboard.GetState().IsKeyDown(Keys.OemMinus) && !PreviousKeyboardState.IsKeyDown(Keys.OemMinus)) ? 1 : 0;
            octaves = Math.Clamp(octaves, 1, 10);

            if (Keyboard.GetState().IsKeyDown(Keys.Tab) && PreviousKeyboardState.IsKeyUp(Keys.Tab))
            {
                invertAmplitude = !invertAmplitude;
            }

            // Reset
            if (Keyboard.GetState().IsKeyDown(Keys.R) && PreviousKeyboardState.IsKeyUp(Keys.R))
            {
                angle = angle2 = angleL = angleL2 = 0;
                distance = 1000;
                cameraTarget = Vector3.Zero;
                offset = Vector3.Zero;

                noiseDensity = 0.1f;
                amplitude = 0.5f;
                octaves = 3;
                coralColor = new Vector3(0.3f, 0.8f, 0.8f);
            }

            cameraAngle = CalculateCameraAngle();
            CalculateCameraAngle();

            PreviousMouseState = Mouse.GetState();
            PreviousKeyboardState = Keyboard.GetState();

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

            if (currentCoral == lSystemCoral)
            {

                // Assuming you have a view/projection setup
                RenderLSystem(lSystem.GetResult(), view, projection);

            }

            if (currentCoral != lSystemCoral)
            {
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
                            effect.Parameters["LightDirection"].SetValue(lightDirection);

                            // Pass in the density, octaves, and color variables
                            effect.Parameters["Density"].SetValue(noiseDensity);
                            effect.Parameters["Amplitude"].SetValue(amplitude);
                            effect.Parameters["Octaves"].SetValue(octaves);
                            effect.Parameters["CoralColor"].SetValue(coralColor);
                            effect.Parameters["InvertAmplitude"].SetValue(invertAmplitude);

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

            if (showStats)
            {
                string techniqueName = effect.CurrentTechnique.Name;

                int startY = 30;
                int spacing = 30;

                String CoralTechnique()
                {
                    if (currentCoral == tableCoral)
                    {
                        return "Coral Model + Worley Noise";
                    }

                    else
                    {
                        return "L-System + Worley Noise";
                    }
                }

                String CheckAmplitudeType()
                {
                    if (invertAmplitude)
                    {
                        return "Inverted Amplitude";
                    }
                    else
                    {
                        return "Normal Amplitude";
                    }
                }

                _spriteBatch.Begin();
                _spriteBatch.DrawString(font, "Camera Angle: " + cameraAngle.ToString("0.00") + "\u00B0", new Vector2(30, startY), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Camera Position (X,Y,Z):", new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "___________________", new Vector2(30, startY + 5), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "( " + offset.X.ToString("0.000") + ", " + offset.Y.ToString("0.000") + ", " + offset.Z.ToString("0.000") + " )", new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Camera Distance: " + distance.ToString("0.00"), new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Coral Technique: " + CoralTechnique(), new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Noise Density: " + noiseDensity, new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Amplitude: " + amplitude, new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Invert Amplitude: " + CheckAmplitudeType(), new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Noise Octives: " + octaves, new Vector2(30, startY += spacing), Color.LemonChiffon);



                if (currentCoral == lSystemCoral)
                {
                    _spriteBatch.DrawString(font, "Current L-System Rule", new Vector2(30, startY += spacing), Color.LemonChiffon);
                }

                
                _spriteBatch.End();
            }

            if (toggleHelpScreen)
            {
                _spriteBatch.Begin();
                _spriteBatch.DrawString(font, "Controls:", new Vector2(1550, 20), Color.Yellow);
                _spriteBatch.DrawString(font, "Rotate Camera: Left Mouse Drag", new Vector2(1550, 50), Color.White);
                _spriteBatch.DrawString(font, "Zoom: Right Mouse Drag", new Vector2(1550, 70), Color.White);
                _spriteBatch.DrawString(font, "Pan: Middle Mouse Drag", new Vector2(1550, 90), Color.White);
                _spriteBatch.DrawString(font, "Rotate Light: Arrow Keys", new Vector2(1550, 110), Color.White);
                _spriteBatch.DrawString(font, "Reset Camera & Light: S", new Vector2(1550, 130), Color.White);
                _spriteBatch.DrawString(font, "Change Noise Density: D (+), Shift + D (-)", new Vector2(1550, 150), Color.White);
                _spriteBatch.DrawString(font, "Change Noise Octaves: +/-", new Vector2(1550, 170), Color.White);
                _spriteBatch.DrawString(font, "", new Vector2(1550, 190), Color.White);
                _spriteBatch.DrawString(font, "", new Vector2(1550, 210), Color.White);
                _spriteBatch.DrawString(font, "Toggle Help Screen: ?", new Vector2(1550, 230), Color.White);
                _spriteBatch.DrawString(font, "Show Parameter Values: H", new Vector2(1550, 250), Color.White);
                _spriteBatch.End();
            }


            base.Draw(gameTime);
        }

        void RenderLSystem(string instructions, Matrix view, Matrix projection)
        {
            Stack<TurtleState> stack = new();
            TurtleState turtle = new()
            {
                Position = Vector3.Zero,
                Forward = Vector3.Up,
                Up = Vector3.Forward
            };

            float segmentLength = 1f;
            float rotationAngle = MathHelper.ToRadians(25f);

            foreach (char c in instructions)
            {
                switch (c)
                {
                    case 'F':
                        Vector3 start = turtle.Position;
                        Vector3 end = start + turtle.Forward * segmentLength;

                        // Build transform
                        Matrix scale = Matrix.CreateScale(0.1f * 20, segmentLength / 2f, 0.1f * 20);
                        Matrix orientation = Matrix.CreateWorld(start, turtle.Forward, turtle.Up);
                        Matrix translation = Matrix.CreateTranslation(start + turtle.Forward * (segmentLength / 2f));
                        Matrix world = scale * orientation * translation;

                        foreach (ModelMesh mesh in cylinder.Meshes)
                        {
                            foreach (BasicEffect effect in mesh.Effects)
                            {
                                effect.World = world;
                                effect.View = view;
                                effect.Projection = projection;
                                effect.EnableDefaultLighting();
                            }
                            mesh.Draw();
                        }

                        turtle.Position = end;
                        break;

                    case '+':
                        turtle.Forward = Vector3.Transform(turtle.Forward, Matrix.CreateFromAxisAngle(turtle.Up, rotationAngle));
                        break;

                    case '-':
                        turtle.Forward = Vector3.Transform(turtle.Forward, Matrix.CreateFromAxisAngle(turtle.Up, -rotationAngle));
                        break;

                    case '[':
                        stack.Push(turtle);
                        break;

                    case ']':
                        turtle = stack.Pop();
                        break;
                }
            }
        }

        float CalculateCameraAngle()
        {
            return MathHelper.ToDegrees((float)Math.Atan2(cameraPosition.Z, cameraPosition.X));
        }
    }
}