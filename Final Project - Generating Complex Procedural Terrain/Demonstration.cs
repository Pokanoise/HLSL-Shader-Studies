using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CPI411.SimpleEngine;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;

using XNAButtonState = Microsoft.Xna.Framework.Input.ButtonState;
using XNAKeys = Microsoft.Xna.Framework.Input.Keys;
using MessageBox = System.Windows.Forms.MessageBox;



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

        Vector3 cameraPosition = Vector3.One;
        Vector3 cameraTarget = Vector3.Zero;

        float angle, angle2, cameraAngle;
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
        Model tableCoral, currentModel, cylinder, lSystemCoral, sphere, plane;

        float noiseDensity = 0.1f;
        float amplitude = 0.5f; 
        int octaves = 3;
        bool invertAmplitude = false;

        Vector3 coralColor = new Vector3(0.3f, 0.8f, 0.8f);

        LSystem lSystem;
        int iterations = 5;
        bool needsRegenerateLSystem = false;

        bool showStats, toggleHelpScreen;
        SpriteFont font;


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

            plane      = Content.Load<Model>("Models/Plane(1)");
            sphere     = Content.Load<Model>("Models/Sphere");
            tableCoral = Content.Load<Model>("Models/Table_Coral");
            cylinder   = Content.Load<Model>("Models/cylinder");

            currentModel = tableCoral;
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
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == XNAButtonState.Pressed || Keyboard.GetState().IsKeyDown(XNAKeys.Escape))
                Exit();

            MouseState CurrentMouseState = Mouse.GetState();

            Vector3 cameraUp = Vector3.Transform(Vector3.Up, Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));
            Vector3 camera = Vector3.Transform(new Vector3(0, 0, distance) + offset, Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));
            view = Matrix.CreateLookAt(camera, Vector3.Transform(offset, Matrix.CreateRotationX(angle2) * Matrix.CreateRotationZ(angle)), cameraUp);

            cameraPosition = Vector3.Transform(new Vector3(0, 0, distance),
            Matrix.CreateRotationX(angle2) *
            Matrix.CreateRotationY(angle) *
            Matrix.CreateTranslation(cameraTarget));

            if ((CurrentMouseState.LeftButton == XNAButtonState.Pressed) && PreviousMouseState.LeftButton == XNAButtonState.Pressed)
            {
                angle += (PreviousMouseState.X - CurrentMouseState.X) / 100.0f;
                angle2 += (PreviousMouseState.Y - CurrentMouseState.Y) / 100.0f;
            }

            if ((CurrentMouseState.RightButton == XNAButtonState.Pressed) && (PreviousMouseState.RightButton == XNAButtonState.Pressed))
            {
                float zoomSpeed = 0.5f; // Adjust zoom sensitivity
                distance += (PreviousMouseState.Y - CurrentMouseState.Y) * zoomSpeed;
                distance = MathHelper.Clamp(distance, 300.0f, 5000.0f);
            }

            if ((Mouse.GetState().MiddleButton == XNAButtonState.Pressed) && PreviousMouseState.MiddleButton == XNAButtonState.Pressed)
            {
                offset.X += (PreviousMouseState.X - CurrentMouseState.X) * 0.01f;
                offset.Y -= (PreviousMouseState.Y - CurrentMouseState.Y) * 0.01f;
            }

            if (Keyboard.GetState().IsKeyDown(XNAKeys.D1)) currentModel = tableCoral;
            if (Keyboard.GetState().IsKeyDown(XNAKeys.D2)) currentModel = lSystemCoral;
            if (Keyboard.GetState().IsKeyDown(XNAKeys.D3)) currentModel = plane;
            if (Keyboard.GetState().IsKeyDown(XNAKeys.D4)) currentModel = sphere;

            if ((Keyboard.GetState().IsKeyDown(XNAKeys.OemQuestion)) && PreviousKeyboardState.IsKeyUp(XNAKeys.OemQuestion)) toggleHelpScreen = !toggleHelpScreen;
            if ((Keyboard.GetState().IsKeyDown(XNAKeys.H)) && PreviousKeyboardState.IsKeyUp(XNAKeys.H)) showStats = !showStats;

            // Noise Density, Amplitude, and Octives ...
            noiseDensity += (Keyboard.GetState().IsKeyDown(XNAKeys.D) && !Keyboard.GetState().IsKeyDown(XNAKeys.LeftShift)) ? 0.001f : 0.0f;
            noiseDensity -= (Keyboard.GetState().IsKeyDown(XNAKeys.D) && Keyboard.GetState().IsKeyDown(XNAKeys.LeftShift)) ? 0.001f : 0.0f;

            // Faster Scale 10x faster
            noiseDensity += (Keyboard.GetState().IsKeyDown(XNAKeys.D) && !Keyboard.GetState().IsKeyDown(XNAKeys.LeftShift) && Keyboard.GetState().IsKeyDown(XNAKeys.LeftControl)) ? 0.01f : 0.0f;
            noiseDensity -= (Keyboard.GetState().IsKeyDown(XNAKeys.D) && Keyboard.GetState().IsKeyDown(XNAKeys.LeftShift) && Keyboard.GetState().IsKeyDown(XNAKeys.LeftControl)) ? 0.01f : 0.0f;

            noiseDensity = Math.Clamp(noiseDensity, 0.0001f, 2.0f);

            amplitude += (Keyboard.GetState().IsKeyDown(XNAKeys.A) && !Keyboard.GetState().IsKeyDown(XNAKeys.LeftShift)) ? 0.1f : 0.0f;
            amplitude -= (Keyboard.GetState().IsKeyDown(XNAKeys.A) && Keyboard.GetState().IsKeyDown(XNAKeys.LeftShift)) ? 0.1f : 0.0f;

            // Faster Scale 10x faster
            amplitude += (Keyboard.GetState().IsKeyDown(XNAKeys.D) && !Keyboard.GetState().IsKeyDown(XNAKeys.LeftShift) && Keyboard.GetState().IsKeyDown(XNAKeys.LeftControl)) ? 1f : 0.0f;
            amplitude -= (Keyboard.GetState().IsKeyDown(XNAKeys.D) && Keyboard.GetState().IsKeyDown(XNAKeys.LeftShift) && Keyboard.GetState().IsKeyDown(XNAKeys.LeftControl)) ? 1f : 0.0f;

            amplitude = Math.Clamp(amplitude, 0.01f, 100.0f);

            octaves += (Keyboard.GetState().IsKeyDown(XNAKeys.OemPlus) && !PreviousKeyboardState.IsKeyDown(XNAKeys.OemPlus)) ? 1 : 0;
            octaves -= (Keyboard.GetState().IsKeyDown(XNAKeys.OemMinus) && !PreviousKeyboardState.IsKeyDown(XNAKeys.OemMinus)) ? 1 : 0;
            octaves = Math.Clamp(octaves, 1, 10);

            // L-System iterations
            if (currentModel == lSystemCoral)
            {
                iterations += (Keyboard.GetState().IsKeyDown(XNAKeys.Up) && !PreviousKeyboardState.IsKeyDown(XNAKeys.Up)) ? 1 : 0;
                iterations -= (Keyboard.GetState().IsKeyDown(XNAKeys.Down) && !PreviousKeyboardState.IsKeyDown(XNAKeys.Down)) ? 1 : 0;
                iterations = Math.Clamp(iterations, 1, 7);
                needsRegenerateLSystem = true;
            }

            if (needsRegenerateLSystem)
            {
                lSystem.Generate(iterations);
                needsRegenerateLSystem = false;
            }


            if (Keyboard.GetState().IsKeyDown(XNAKeys.Tab) && PreviousKeyboardState.IsKeyUp(XNAKeys.Tab))
            {
                invertAmplitude = !invertAmplitude;
            }


            float adjustment = Keyboard.GetState().IsKeyDown(XNAKeys.LeftShift) ? -0.01f : 0.01f;

            // Adjust light color components
            if (Keyboard.GetState().IsKeyDown(XNAKeys.R))
                coralColor.X = MathHelper.Clamp(coralColor.X + adjustment, 0f, 1f);
            if (Keyboard.GetState().IsKeyDown(XNAKeys.G))
                coralColor.Y = MathHelper.Clamp(coralColor.Y + adjustment, 0f, 1f);
            if (Keyboard.GetState().IsKeyDown(XNAKeys.B))
                coralColor.Z = MathHelper.Clamp(coralColor.Z + adjustment, 0f, 1f);

            // Reset
            if (Keyboard.GetState().IsKeyDown(XNAKeys.S) && PreviousKeyboardState.IsKeyUp(XNAKeys.S))
            {
                angle = angle2  = 0;
                distance = 1000;
                cameraTarget = Vector3.Zero;
                offset = Vector3.Zero;

                noiseDensity = 0.1f;
                amplitude = 0.5f;
                invertAmplitude = false;
                octaves = 3;
                coralColor = new Vector3(0.3f, 0.8f, 0.8f);
            }

            if (Keyboard.GetState().IsKeyDown(XNAKeys.C) && PreviousKeyboardState.IsKeyUp(XNAKeys.C))
            {
                string input = Microsoft.VisualBasic.Interaction.InputBox(
                    "Choose a predefined rule by number, or enter your own:\n\n" +
                    " 1. Staghorn Coral  :  F[+F]F[-F]F\n" +
                    " 2. Brain Coral         :  F[+F]F[-F]F[-F]F[+F]\n" +
                    " 3. Elkhorn Coral     :  F[+F]F[-F][F]\n" +
                    " 4. Fan Coral            :  F[+F]F[-F]F[+F]F[-F]\n\n" +
                    "Or enter your own L-system rule directly.",
                    "Custom L-System Rule",
                    "F[+F]F[-F]F");

                if (!string.IsNullOrWhiteSpace(input))
                {
                    input = input.Trim();

                    Dictionary<string, string> predefinedRules = new Dictionary<string, string>
                    {
                        { "1", "F[+F]F[-F]F" },
                        { "2", "F[+F]F[-F]F[-F]F[+F]" },
                        { "3", "F[+F]F[-F][F]" },
                        { "4", "F[+F]F[-F]F[+F]F[-F]" }
                    };

                    if (predefinedRules.ContainsKey(input))
                    {
                        input = predefinedRules[input];
                    }

                    lSystem = new LSystem("F");
                    lSystem.AddRule('F', input);
                    lSystem.Generate(iterations);

                    MessageBox.Show("Custom L-System rule applied!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }



            // Write L-System to a text file
            if (Keyboard.GetState().IsKeyDown(XNAKeys.L) && PreviousKeyboardState.IsKeyUp(XNAKeys.L))
            {
                string lSystemRules = lSystem.GetResult();
                string filePath = "LSystemRules.txt";

                System.IO.File.WriteAllText(filePath, lSystemRules);

                try
                {
                    // Windows
                    if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Windows))
                    {
                        Process.Start(new ProcessStartInfo("notepad.exe", filePath) { UseShellExecute = true });
                    }

                    // MacOS
                    else if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.OSX))
                    {
                        Process.Start("open", filePath);
                    }

                    // Linux
                    else if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Linux))
                    {
                        Process.Start("xdg-open", filePath); 
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Could not open the file: " + ex.Message);
                }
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
            RasterizerState rasterizerState = new();
            rasterizerState.CullMode = CullMode.None;
            GraphicsDevice.RasterizerState = rasterizerState;

            // Draw skybox background
            oceanBG.Draw(view * Matrix.CreateScale(200f), projection, cameraPosition);

            _graphics.GraphicsDevice.RasterizerState = originalRasterizerState;


            Matrix world = Matrix.Identity;
            float scaleFactor = 1f;

            if (currentModel == tableCoral)
            {
                world = Matrix.CreateScale(0.1f)
                      * Matrix.CreateRotationY(MathHelper.ToRadians(180))
                      * Matrix.CreateRotationZ(MathHelper.ToRadians(90));
                scaleFactor = 0.7f;
            }
            else if (currentModel == plane || currentModel == sphere)
            {
                world = Matrix.CreateScale(10f)
                      * Matrix.CreateRotationY(MathHelper.ToRadians(180))
                      * Matrix.CreateRotationZ(MathHelper.ToRadians(90));

                scaleFactor = 1f;
            }
            else if (currentModel == lSystemCoral)
            {
                world = Matrix.Identity;
                scaleFactor = 1f;
            }

            Matrix scalingMatrix = Matrix.CreateScale(scaleFactor, scaleFactor, scaleFactor);


            effect.CurrentTechnique = effect.Techniques[0];

            if (currentModel == lSystemCoral) RenderLSystem(lSystem.GetResult(), view, projection);

         
            if (currentModel != lSystemCoral)
            {
                foreach (EffectPass pass in effect.CurrentTechnique.Passes)
                {
                    foreach (ModelMesh mesh in currentModel.Meshes)
                    {
                        foreach (ModelMeshPart part in mesh.MeshParts)
                        {
                            if (currentModel == sphere || currentModel == plane) scaleFactor = 100f;
                            
                            effect.Parameters["World"].SetValue(mesh.ParentBone.Transform * world * scalingMatrix); // Apply scale
                            effect.Parameters["View"].SetValue(view);
                            effect.Parameters["Projection"].SetValue(projection);

                            Matrix worldInverseTranspose = Matrix.Transpose(Matrix.Invert(mesh.ParentBone.Transform * world));

                            effect.Parameters["WorldInverseTranspose"].SetValue(worldInverseTranspose);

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
                    return currentModel switch
                    {
                        var model when model == tableCoral => "Coral Model + Worley Noise",
                        var model when model == lSystemCoral => "L-System",
                        var model when model == sphere => "Sphere + Worley Noise",
                        var model when model == plane => "Plane + Worley Noise",
                        _ => "Unknown"
                    };
                }

                String CheckAmplitudeType()
                {
                    if (invertAmplitude) return "Inverted Amplitude";
                    else return "Normal Amplitude";
                }

                _spriteBatch.Begin();
                _spriteBatch.DrawString(font, "Camera Angle: " + cameraAngle.ToString("0.00") + "\u00B0", new Vector2(30, startY), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Camera Position (X,Y,Z):", new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "___________________", new Vector2(30, startY + 5), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "( " + offset.X.ToString("0.000") + ", " + offset.Y.ToString("0.000") + ", " + offset.Z.ToString("0.000") + " )", new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Camera Distance: " + distance.ToString("0.00"), new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Technique: " + CoralTechnique(), new Vector2(30, startY += spacing), Color.LemonChiffon);

                if (currentModel == lSystemCoral)
                {                    
                    _spriteBatch.DrawString(font, "Current L-System Rule: Press 'L'", new Vector2(30, startY += spacing), Color.LemonChiffon);
                    _spriteBatch.DrawString(font, "L-System Iterations: " + iterations, new Vector2(30, startY += spacing), Color.LemonChiffon);
                    _spriteBatch.DrawString(font, "L-System Result Length: " + lSystem.GetResult().Length, new Vector2(30, startY += spacing), Color.LemonChiffon);
                }

                if (currentModel != lSystemCoral)
                {
                    _spriteBatch.DrawString(font, "Noise Density: " + noiseDensity, new Vector2(30, startY += spacing), Color.LemonChiffon);
                    _spriteBatch.DrawString(font, "Amplitude: " + amplitude, new Vector2(30, startY += spacing), Color.LemonChiffon);
                    _spriteBatch.DrawString(font, "Amplitude Type: " + CheckAmplitudeType(), new Vector2(30, startY += spacing), Color.LemonChiffon);
                    _spriteBatch.DrawString(font, "Noise Octives: " + octaves, new Vector2(30, startY += spacing), Color.LemonChiffon);
                }

                _spriteBatch.DrawString(font, $"Coral Color (RGB): ({coralColor.X:0.00}, {coralColor.Y:0.00}, {coralColor.Z:0.00})", new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.End();
            }

            if (toggleHelpScreen)
            {
                int startY = 20;
                int spacing = 30;

                _spriteBatch.Begin();
                _spriteBatch.DrawString(font, "Controls:", new Vector2(1300, startY), Color.Yellow);
                _spriteBatch.DrawString(font, "Rotate Camera: Left Mouse Drag", new Vector2(1320, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Zoom: Right Mouse Drag", new Vector2(1320, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Pan: Middle Mouse Drag", new Vector2(1320, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Reset Camera & Stats: S", new Vector2(1320, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Noise:", new Vector2(1300, startY += spacing), Color.DarkBlue);
                _spriteBatch.DrawString(font, "Change Noise Density: D (+), Shift + D (-) ", new Vector2(1320, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Change Noise Density (fast): CNTRL + [ D (+), Shift + D (-) ]", new Vector2(1320, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Change Noise Amplitude: A (+), Shift + A (-) ", new Vector2(1320, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Change Noise Amplitude (fast): CNTRL + [ A (+), Shift + A (-) ]", new Vector2(1320, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Toggle Invert Amplitude: Tab", new Vector2(1320, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Change Noise Octaves: +/-", new Vector2(1320, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Change Coral Color: R(Red+), G(Green+), B(Blue+), Shift(Color-)", new Vector2(1320, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Switch Model: Num Keys 1 - 4", new Vector2(1320, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "L-System:", new Vector2(1300, startY += spacing), Color.Purple);
                _spriteBatch.DrawString(font, "L-System Iterations: Up (+) and Down (-) keys", new Vector2(1320, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "View L-System String: L:", new Vector2(1320, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Input Custom Rule: C", new Vector2(1320, startY += spacing), Color.White);

                _spriteBatch.End();
            }

            _spriteBatch.Begin();
            _spriteBatch.DrawString(font, "Toggle Stats: H/h", new Vector2(30, 970), Color.White);
            _spriteBatch.DrawString(font, "Toggle Help: ?", new Vector2(30, 1000), Color.Yellow);
            _spriteBatch.End();

            base.Draw(gameTime);
        }


        struct TurtleState
        {
            public Vector3 Position;
            public Vector3 Forward;
            public Vector3 Up;
            public Matrix World;
            public float Radius;
        }

        void RenderLSystem(string instructions, Matrix view, Matrix projection)
        {
            Stack<TurtleState> stack = new();
            TurtleState turtle = new()
            {
                Position = Vector3.Zero,
                Forward = Vector3.Up,
                Up = Vector3.Forward,
                Radius = 1.0f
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
                        Matrix scale = Matrix.CreateScale(turtle.Radius, segmentLength / 2f, turtle.Radius);
                        Matrix orientation = Matrix.CreateWorld(start, turtle.Forward, turtle.Up);
                        Matrix translation = Matrix.CreateTranslation(start + turtle.Forward * (segmentLength / 2f));
                        Matrix world = scale * orientation * translation;

                        foreach (ModelMesh mesh in cylinder.Meshes)
                        {
                            foreach (Effect effect in mesh.Effects)
                            {
                                if (effect is BasicEffect basicEffect)
                                {
                                    basicEffect.World = world;
                                    basicEffect.View = view;
                                    basicEffect.Projection = projection;
                                    basicEffect.EnableDefaultLighting();
                                }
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