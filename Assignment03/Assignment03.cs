using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Reflection;
using CPI411.SimpleEngine;
using System.Diagnostics;
using SharpDX.MediaFoundation;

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
            square,
            nm
        }


        Dictionary<TextureList, Texture2D> textures = new Dictionary<TextureList, Texture2D>();
        TextureList activeTexture = TextureList.art;
        Texture2D currentTexture;
        TextureCube currentTextureCube, nm;

        Model torus;

        Skybox office;

        String[] officeTextures = { "Skybox/Office/nvlobby_new_negx", "Skybox/Office/nvlobby_new_posx", "Skybox/Office/nvlobby_new_negy", "Skybox/Office/nvlobby_new_posy", "Skybox/Office/nvlobby_new_negz", "Skybox/Office/nvlobby_new_posz" };
        

        // UI displays
        bool toggleHelpScreen, showStats;
        SpriteFont font;

        Vector3 cameraPosition = new Vector3(1, 1, 1);
        float angle = 0;
        float angle2 = 0;
        float cameraAngle = 0;
        Vector3 offset;
        float distance = 15f;


        Vector3 lightPosition = new Vector3(10, 10, 10);
        float lightAngle = 0;

        Effect currentShader, normalTangentSpace, normalWorldSpace, bumpMapping, bumpReflection, bumpRefraction;
        int currentMode = 0;
        string bumpModeDesc = "";

        float bumpHeight = 1f;
        float bumpU = 1f;
        float bumpV = 1f;

        bool useMipMapping = true;
        bool toggleF10 = false;

        public Assignment03()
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

            textures.Add(TextureList.art, Content.Load<Texture2D>("Textures/art"));
            textures.Add(TextureList.BumpTest, Content.Load<Texture2D>("Textures/BumpTest"));
            textures.Add(TextureList.crossHatch, Content.Load<Texture2D>("Textures/crossHatch"));
            textures.Add(TextureList.monkey, Content.Load<Texture2D>("Textures/monkey"));
            textures.Add(TextureList.round, Content.Load<Texture2D>("Textures/round"));
            textures.Add(TextureList.saint, Content.Load<Texture2D>("Textures/saint"));
            textures.Add(TextureList.science, Content.Load<Texture2D>("Textures/science"));
            textures.Add(TextureList.square, Content.Load<Texture2D>("Textures/square"));
            //textures.Add(TextureList.nm, Content.Load<Texture2D>("Textures/nm"));

            currentTexture = textures[activeTexture];

            // Ensure nm is loaded properly
            nm = Content.Load<TextureCube>("Textures/nm");
            currentTextureCube = nm;

            torus = Content.Load<Model>("Models/Torus");

            normalTangentSpace = Content.Load<Effect>("Shaders/VisualizeNormalsTangent");
            normalWorldSpace = Content.Load<Effect>("Shaders/VisualizeNormalsWorld");
            bumpMapping = Content.Load<Effect>("Shaders/BumpMapping");
            bumpReflection = Content.Load<Effect>("Shaders/ReflectiveBumpMapping");
            bumpRefraction = Content.Load<Effect>("Shaders/RefractiveBumpMapping");
            currentShader = normalTangentSpace;

            font = Content.Load<SpriteFont>("Font");

            office = new Skybox(officeTextures, Content, _graphics.GraphicsDevice);
            Debug.WriteLine("Loaded Office Skybox" + officeTextures);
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
            {
                if (Keyboard.GetState().IsKeyDown(Keys.D1 + (int)texture))
                {
                    activeTexture = texture; 
                    currentTexture = textures[activeTexture];
                }
            }

            // Switch Bump Mapping Mode by Pressing F1-F5
            for (int i = 1; i <= 10; i++)
            {
                if (Keyboard.GetState().IsKeyDown((Keys)(Keys.F1 + (i - 1))))
                {
                    currentMode = i;
                }
            }

            // Switch Shaders

            // Switch Shaders
            switch (currentMode)
            {
                case 1:
                    currentShader = normalTangentSpace;
                    bumpModeDesc = "Visualize Normals in Tangent Space";
                    break;
                case 2:
                    currentShader = normalWorldSpace;
                    bumpModeDesc = "Visualize Normals in World Space(RGB)";
                    break;
                case 3:
                    currentShader = bumpMapping;
                    bumpModeDesc = "Tangent Space Bump Mapping";
                    break;
                case 4:
                    currentShader = bumpReflection;
                    bumpModeDesc = "Reflective Bump Mapping";
                    break;
                case 5:
                    currentShader = bumpRefraction;
                    bumpModeDesc = "Refractive Bump Mapping";
                    break;
                case 6:
                    currentShader = bumpMapping;
                    currentShader.CurrentTechnique = currentShader.Techniques["TechniqueF6"];
                    bumpModeDesc = "Tangent space bump mapping, without normalizing the tangent frame after interpolation, normalizing the normal vector from the normal map";
                    break;
                case 7:
                    currentShader = bumpMapping;
                    currentShader.CurrentTechnique = currentShader.Techniques["TechniqueF7"];
                    bumpModeDesc = "Tangent space bump mapping, without normalizing the tangent frame after interpolation, without normalizing the normal vector from the normal map";
                    break;
                case 8:
                    currentShader = bumpMapping;
                    currentShader.CurrentTechnique = currentShader.Techniques["TechniqueF8"];
                    bumpModeDesc = "Tangent space bump mapping, normalizing the tangent frame after interpolation, without normalizing the normal vector from the normal map";
                    break;
                case 9:
                    currentShader = bumpMapping;
                    currentShader.CurrentTechnique = currentShader.Techniques["TechniqueF9"];
                    bumpModeDesc = "Tangent space bump mapping with normalizing the tangent frame after interpolation, use an unnormalized normal vector from the normal map for the diffuse component, use a normalized normal vector to compute the specular component";
                    break;
                case 10:
                    currentShader = bumpMapping;
                    currentShader.CurrentTechnique = currentShader.Techniques["TechniqueF10"];
                    bumpModeDesc = "Display the normal map as an image";
                    break;
                default:
                    currentShader = normalTangentSpace;
                    bumpModeDesc = "Visualize Normals in Tangent Space";
                    break;
            }

            // Show nm by pressing 9
            if (Keyboard.GetState().IsKeyDown(Keys.D9)) currentTextureCube = nm;

            // Bump Height and UV Scale
            // Increase or decrease bump height with W and Shift + W
            bumpHeight += (Keyboard.GetState().IsKeyDown(Keys.W) && !Keyboard.GetState().IsKeyDown(Keys.LeftShift)) ? 0.05f : 0.0f;
            bumpHeight -= (Keyboard.GetState().IsKeyDown(Keys.W) && Keyboard.GetState().IsKeyDown(Keys.LeftShift)) ? 0.05f : 0.0f;
            bumpHeight = Math.Clamp(bumpHeight, -2.0f, 2.0f);

            bumpU += (Keyboard.GetState().IsKeyDown(Keys.U) && !Keyboard.GetState().IsKeyDown(Keys.LeftShift)) ? 0.05f : 0.0f;
            bumpU -= (Keyboard.GetState().IsKeyDown(Keys.U) && Keyboard.GetState().IsKeyDown(Keys.LeftShift)) ? 0.05f : 0.0f;
            bumpU = Math.Clamp(bumpU, -2.0f, 2.0f);

            bumpV += (Keyboard.GetState().IsKeyDown(Keys.V) && !Keyboard.GetState().IsKeyDown(Keys.LeftShift)) ? 0.05f : 0.0f;
            bumpV -= (Keyboard.GetState().IsKeyDown(Keys.V) && Keyboard.GetState().IsKeyDown(Keys.LeftShift)) ? 0.05f : 0.0f;
            bumpV = Math.Clamp(bumpV, -2.0f, 2.0f);

            // Toggle Mip Map
            if (Keyboard.GetState().IsKeyDown(Keys.M) && PreviousKeyboardState.IsKeyUp(Keys.M)) useMipMapping = !useMipMapping;

            // Toggle Texture on Screen
            if (Keyboard.GetState().IsKeyDown(Keys.F10) && PreviousKeyboardState.IsKeyUp(Keys.F10)) toggleF10 = !toggleF10;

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
                distance = MathHelper.Clamp(distance, 5.0f, 50);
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
                lightPosition = new Vector3(10, 10, 10);
                lightAngle = 0f;
                cameraPosition = new Vector3(1, 1, 1);

                angle = 0;
                angle2 = 0;
                distance = 15.0f;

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
            _graphics.GraphicsDevice.RasterizerState = rasterizerState; ;
            currentShader.CurrentTechnique = currentShader.Techniques[0];

            office.Draw(view, projection, cameraPosition);

            foreach (EffectPass pass in currentShader.CurrentTechnique.Passes)
            {
                foreach (ModelMesh mesh in torus.Meshes)
                {
                    foreach (ModelMeshPart part in mesh.MeshParts)
                    {
                        currentShader.Parameters["World"].SetValue(mesh.ParentBone.Transform);
                        currentShader.Parameters["View"].SetValue(view);
                        currentShader.Parameters["Projection"].SetValue(projection);
                        Matrix worldInverseTransposeMatrix = Matrix.Transpose(Matrix.Invert(mesh.ParentBone.Transform));
                        currentShader.Parameters["WorldInverseTranspose"].SetValue(worldInverseTransposeMatrix);

                        currentShader.Parameters["CameraPosition"].SetValue(cameraPosition);
                        currentShader.Parameters["LightPosition"].SetValue(lightPosition);
                        currentShader.Parameters["DiffuseIntensity"].SetValue(1.0f);
                        currentShader.Parameters["DiffuseColor"].SetValue(new Vector4(1.0f, 1.0f, 1.0f, 1.0f));
                        currentShader.Parameters["SpecularIntensity"].SetValue(1.0f);
                        currentShader.Parameters["SpecularColor"].SetValue(new Vector4(1.0f, 1.0f, 1.0f, 1.0f));
                        currentShader.Parameters["Shininess"].SetValue(100.0f);

                        currentShader.Parameters["normalMap"].SetValue(textures[activeTexture]);

                        if (currentMode == 4 || currentMode == 5)
                        {
                            currentShader.Parameters["environmentMap"].SetValue(office.skyBoxTexture);
                        }

                        currentShader.Parameters["bumpHeight"].SetValue(bumpHeight);
                        currentShader.Parameters["UVScale"].SetValue(new Vector2(bumpU, bumpV));
                        currentShader.Parameters["useMipMapping"].SetValue(useMipMapping);
                        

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

            if (toggleF10) _spriteBatch.Draw(currentTexture, new Vector2(0, 0), Color.White);
            _spriteBatch.End();

            if (showStats)
            {
                string techniqueName = currentShader.CurrentTechnique.Name;

                int startY = 30;
                int spacing = 30;

                String mipMapToggle = useMipMapping ? "ON" : "OFF";

                // Remove "Textures/" from the texture name
                string currentTextureName = currentTexture.Name.Replace("Textures/", "");
                _spriteBatch.Begin();
                _spriteBatch.DrawString(font, "Camera Angle: " + cameraAngle.ToString("0.00") + "\u00B0", new Vector2(30, startY), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Light Angle: " + lightAngle.ToString("0.00") + "\u00B0", new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Bump Mode: " + bumpModeDesc, new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Bump Height: " + Math.Round(bumpHeight, 2).ToString(), new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Normal Map Repeat (U,V): (" + Math.Round(bumpU, 2) + ", " + Math.Round(bumpV, 2) + ")", new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Mip Map Toggle:" + mipMapToggle , new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Texture: " + currentTextureName, new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Distance: " + distance.ToString("0.00"), new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Camera Position (X,Y,Z):", new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "___________________", new Vector2(30, startY + 5), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "( " + offset.X.ToString("0.000") + ", " + offset.Y.ToString("0.000") + ", " + offset.Z.ToString("0.000") + " )", new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.End();
            }

            if (toggleHelpScreen)
            {
                _spriteBatch.Begin();
                _spriteBatch.DrawString(font, "Controls:", new Vector2(550, 20), Color.Yellow);
                _spriteBatch.DrawString(font, "Rotate Camera: Left Mouse Drag", new Vector2(550, 50), Color.White);
                _spriteBatch.DrawString(font, "Zoom: Right Mouse Drag", new Vector2(550, 70), Color.White);
                _spriteBatch.DrawString(font, "Pan: Middle Mouse Drag", new Vector2(550, 90), Color.White);
                _spriteBatch.DrawString(font, "Rotate Light: Arrow Keys", new Vector2(550, 110), Color.White);
                _spriteBatch.DrawString(font, "Reset Camera & Light: S", new Vector2(550, 130), Color.White);
                _spriteBatch.DrawString(font, "Change Texture: 1-9", new Vector2(550, 150), Color.White);
                _spriteBatch.DrawString(font, "Change Shader: F1-F10", new Vector2(550, 170), Color.White);
                _spriteBatch.DrawString(font, "Mip-Mapping: M", new Vector2(550, 190), Color.White);
                _spriteBatch.DrawString(font, "Adjust Tiling & Height: U, V, W", new Vector2(550, 210), Color.White);
                _spriteBatch.DrawString(font, "Toggle Help Screen: ?", new Vector2(550, 230), Color.White);
                _spriteBatch.DrawString(font, "Show Parameter Values: H", new Vector2(550, 250), Color.White);
                _spriteBatch.End();
            }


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
