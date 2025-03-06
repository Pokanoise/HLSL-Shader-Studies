using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CPI411.SimpleEngine;
using System.Collections.Generic;
using System;
using SharpDX.MediaFoundation;
using System.Reflection.Metadata;

namespace Assignment02
{
    public class Assignment02 : Game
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

        // Model List
        enum ModelList
        {
            box,
            sphere,
            torus,
            bunnyUV,
            teapot,
            helicopter
        }

        // Skybox List
        enum SkyboxList
        {
            testColors,
            office,
            daytime,
            custom
        }

        // Dictionary to store the models
        Dictionary<ModelList, Model> models = new Dictionary<ModelList, Model>();
        ModelList activeModel = ModelList.box;

        Dictionary<SkyboxList, string[]> skyboxImageSets = new Dictionary<SkyboxList, string[]>
        {
            { SkyboxList.testColors, new string[]   { "Skybox/Test Colors/debug_negx", "Skybox/Test Colors/debug_posx", "Skybox/Test Colors/debug_negy", "Skybox/Test Colors/debug_posy", "Skybox/Test Colors/debug_negz", "Skybox/Test Colors/debug_posz" } },
            { SkyboxList.office, new string[]       { "Skybox/Office/nvlobby_new_negx", "Skybox/Office/nvlobby_new_posx", "Skybox/Office/nvlobby_new_negy", "Skybox/Office/nvlobby_new_posy", "Skybox/Office/nvlobby_new_negz", "Skybox/Office/nvlobby_new_posz" } },
            { SkyboxList.daytime, new string[]      { "Skybox/Daytime Sky/nx", "Skybox/Daytime Sky/px", "Skybox/Daytime Sky/ny", "Skybox/Daytime Sky/py", "Skybox/Daytime Sky/nz", "Skybox/Daytime Sky/pz" } },
            { SkyboxList.custom, new string[]       { "Skybox/Forest/nx", "Skybox/Forest/px", "Skybox/Forest/ny", "Skybox/Forest/py", "Skybox/Forest/nz", "Skybox/Forest/pz" } }
        };

        // UI displays
        bool toggleHelpScreen, showStats;

        Skybox office, daytime, custom, test, currentSkybox;

        SpriteFont font;
        Texture2D texture;

        Effect effect;
        string currentTechnique = "Reflection";

        Vector3 cameraPosition = new Vector3(1, 1, 1);
        float angle = 0;
        float angle2 = 0;
        float cameraAngle = 0;
        Vector3 offset;
        float distance = 15f;
    

        public Assignment02()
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

            texture = Content.Load<Texture2D>("Models/HelicopterTexture");

            // Load the skybox from Dictionary SkyboxList
            string[] testColorsTextures = skyboxImageSets[SkyboxList.testColors];
            test = new Skybox(testColorsTextures, Content, _graphics.GraphicsDevice);

            string[] officeTextures = skyboxImageSets[SkyboxList.office];
            office = new Skybox(officeTextures, Content, _graphics.GraphicsDevice);

            string[] daytimeTextures = skyboxImageSets[SkyboxList.daytime];
            daytime = new Skybox(daytimeTextures, Content, _graphics.GraphicsDevice);

            string[] customTextures = skyboxImageSets[SkyboxList.custom];
            custom = new Skybox(customTextures, Content, _graphics.GraphicsDevice);

            // Set the default skybox
            currentSkybox = test;
            

            // Load the models from Dictionary Modellist
            foreach (ModelList model in Enum.GetValues(typeof(ModelList)))
                models[model] = Content.Load<Model>("Models/" + model.ToString().ToLower());

            effect = Content.Load<Effect>("Shaders/TheShader");

            font = Content.Load<SpriteFont>("Font");
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            
            MouseState CurrentMouseState = Mouse.GetState();

            //cameraPosition = distance * new Vector3((float)Math.Sin(angle), 0, (float)Math.Cos(angle));

            // Switch models with keys 1-6
            foreach (ModelList model in Enum.GetValues(typeof(ModelList)))
                if (Keyboard.GetState().IsKeyDown(Keys.D1 + (int)model)) activeModel = model;

            // Switch Skybox
            if (Keyboard.GetState().IsKeyDown(Keys.D7)) currentSkybox = test;
            if (Keyboard.GetState().IsKeyDown(Keys.D8)) currentSkybox = office;
            if (Keyboard.GetState().IsKeyDown(Keys.D9)) currentSkybox = daytime;
            if (Keyboard.GetState().IsKeyDown(Keys.D0)) currentSkybox = custom;


            // Switch shaders with keys F7-F10
            if (Keyboard.GetState().IsKeyDown(Keys.F7))  currentTechnique = "Reflection";
            if (Keyboard.GetState().IsKeyDown(Keys.F8))  currentTechnique = "Refraction";
            if (Keyboard.GetState().IsKeyDown(Keys.F9))  currentTechnique = "RefractionDispersion";
            if (Keyboard.GetState().IsKeyDown(Keys.F10)) currentTechnique = "Fresnel";



            // Camera transformations
            Vector3 cameraUp = Vector3.Transform(
            Vector3.Up,
                Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));

            Vector3 camera = Vector3.Transform(
            new Vector3(0, 0, distance) + offset,
                Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));
            view = Matrix.CreateLookAt(camera, Vector3.Transform(offset, Matrix.CreateRotationX(angle2) * Matrix.CreateRotationZ(angle)), cameraUp);

            // Rotate camera with left mouse button
            if ((CurrentMouseState.LeftButton == ButtonState.Pressed) && (PreviousMouseState.LeftButton == ButtonState.Pressed))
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
                distance = MathHelper.Clamp(distance, 1.0f, 50.0f);
            }


            // Check if middle mouse button is pressed
            if ((Mouse.GetState().MiddleButton == ButtonState.Pressed) && PreviousMouseState.MiddleButton == ButtonState.Pressed)
            {
                offset.X += (PreviousMouseState.X - CurrentMouseState.X) * 0.01f;
                offset.Y -= (PreviousMouseState.Y - CurrentMouseState.Y) * 0.01f;

            }

            if ((Keyboard.GetState().IsKeyDown(Keys.OemQuestion)) && PreviousKeyboardState.IsKeyUp(Keys.OemQuestion)) toggleHelpScreen = !toggleHelpScreen;
            if ((Keyboard.GetState().IsKeyDown(Keys.H)) && PreviousKeyboardState.IsKeyUp(Keys.H)) showStats = !showStats;

            PreviousMouseState = Mouse.GetState();
            PreviousKeyboardState = Keyboard.GetState();

            cameraAngle = CalculateCameraAngle();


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
            currentSkybox.Draw(view, projection, cameraPosition);
            _graphics.GraphicsDevice.RasterizerState = originalRasterizerState;

            Model modelToDraw = models[activeModel];

            effect.CurrentTechnique = effect.Techniques[currentTechnique];
            foreach (EffectPass pass in effect.CurrentTechnique.Passes)
            {
                foreach (ModelMesh mesh in modelToDraw.Meshes)
                {
                    foreach (ModelMeshPart part in mesh.MeshParts)
                    {
                        effect.Parameters["World"].SetValue(mesh.ParentBone.Transform);
                        effect.Parameters["View"].SetValue(view);
                        effect.Parameters["Projection"].SetValue(projection);

                        Matrix worldInverseTranspose =
                            Matrix.Transpose(Matrix.Invert(mesh.ParentBone.Transform));

                        effect.Parameters["WorldInverseTranspose"].SetValue(worldInverseTranspose);
                        effect.Parameters["CameraPosition"].SetValue(cameraPosition);
                        effect.Parameters["environmentMap"].SetValue(currentSkybox.skyBoxTexture);

                        if (activeModel == ModelList.helicopter)
                            effect.Parameters["decalMap"].SetValue(texture);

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

            // Add UI
            if (showStats)
            {
                _spriteBatch.Begin();
                _spriteBatch.DrawString(font, "Camera Angle: " + cameraAngle.ToString("0.00") + "\u00B0", new Vector2(30, 20), Color.LemonChiffon);
                //_spriteBatch.DrawString(font, "Light Angle: " + lightAngle.ToString("0.00") + "\u00B0", new Vector2(30, 50), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Shader: " + currentTechnique, new Vector2(30, 80), Color.LemonChiffon);

                _spriteBatch.DrawString(font, "Intensity (A,D,S):", new Vector2(30, 110), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "_____________", new Vector2(30, 115), Color.LemonChiffon);
                //_spriteBatch.DrawString(font, "( " + ambientIntensity.ToString() + ", " + diffuseIntensity.ToString() + ", " + specularIntensity.ToString() + " )", new Vector2(30, 140), Color.LemonChiffon);

                _spriteBatch.DrawString(font, "RGB (R,G,B):", new Vector2(30, 170), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "__________", new Vector2(30, 175), Color.LemonChiffon);
                //_spriteBatch.DrawString(font, "( " + diffuseColor.X.ToString() + ", " + diffuseColor.Y.ToString() + ", " + diffuseColor.Z.ToString() + " )", new Vector2(30, 200), Color.LemonChiffon);

                _spriteBatch.DrawString(font, "Distance: " + distance.ToString("0.00"), new Vector2(30, 260), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Camera Position (X,Y,Z):", new Vector2(30, 290), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "___________________", new Vector2(30, 295), Color.LemonChiffon);
                //_spriteBatch.DrawString(font, "( " + cameraPosition.X.ToString("0.000") + ", " + cameraPosition.Y.ToString("0.000") + ", " + cameraPosition.Z.ToString("0.000") + " )", new Vector2(30, 320), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "( " + offset.X.ToString("0.000") + ", " + offset.Y.ToString("0.000") + ", " + offset.Z.ToString("0.000") + " )", new Vector2(30, 320), Color.LemonChiffon);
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
                _spriteBatch.DrawString(font, "Change Model: 1-6", new Vector2(550, 150), Color.White);
                _spriteBatch.DrawString(font, "Change Shader: F1-F6", new Vector2(550, 170), Color.White);
                _spriteBatch.DrawString(font, "Adjust Light: L, R, G, B", new Vector2(550, 190), Color.White);
                _spriteBatch.DrawString(font, "Specular: +/- | Shininess: Ctrl + +/-", new Vector2(550, 210), Color.White);
                _spriteBatch.End();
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


    }
}
