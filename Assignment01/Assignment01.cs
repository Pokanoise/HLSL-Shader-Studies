using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SharpDX.MediaFoundation;
using System;
using System.Collections.Generic;

/*  Checklist

Basic User Interfaces (20Pts)

    ✅ • Rotate the camera : Mouse Left Drag (5 Pts)
    ✅ • Change the distance of camera to the center: Mouse Right Drag (5 Pts)
    • Translate the camera: Mouse Middle Drag (5 Pts)
    ✅ • Rotate the light: Arrow keys(5 Pts)
    ✅• Reset camera and light: "S" Key to reset the camera and light as a default

Geometry Loader (10Pts)

    ✅ • 1: A box with six sides is displayed
    ✅ • 2: A sphere
    ✅ • 3: A torus
    ✅ • 4: A tea pot
    ✅ • 5: A bunny mesh model

Shader/Lighting Models (70 Pts)
_____________________________________________________

    ✅ • F1. Gouraud (Phong per vertex) (5 Pts)
    ✅ • F2. Phong per pixel (5 Pts)
    ✅ • F3. PhongBlinn (5 Pts)
    ✅ • F4. Schlick (5 Pts)
    ✅ • F5. Toon (5 Pts)
    ✅ • F6. HalfLife (5 Pts)

    The light properties can be changed by pressing (10 Pts)

    ✅ • L/l: Increase the intensity of light (+ Shift key: decrease)
    ✅ • R/r: Increase the red value of light (+ Shift key: decrease)
    ✅ • G/g: Increase the green value of light (+ Shift key: decrease)
    ✅ • B/b: Increase the blue value of light (+ Shift key: decrease)

    The specular intensity can be changed by pressing (5 Pts)
    ✅• + (plus): Increases the intensity
    ✅ • - (minus): Decreases the intensity

    The shininess can be changed by pressing (5 Pts)
    ✅ • Left Control and + (plus): Increases
    ✅ • Left Control and – (minus): Decreases

    The text information can be displayed by pressing:
    • ?: Show/hide the help screen showing the information of key/mouse controls (10 Pts)
    • H/h: Show/hide all information used in the shader such as camera angle, light angle, shader
    type, intensity, specular, rgb values of light, etc.(10 Pts)
*/
namespace Assignment01
{
    public class Assignment01 : Game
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
        Matrix projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.ToRadians(90), 1.33f, 0.1f, 100);

        Effect effect;

        // Deafult Shader
        string currentTechnique = "Gourand";

        Vector3 ambient = new Vector3(0.1f, 0.1f, 0.1f);
        Vector3 diffuseColor = new Vector3(1, 1, 1f);
        Vector3 specularColor = new Vector3(1f, 1f, 1f);
        Vector3 lightPosition = new Vector3(1, 1, 1);

        float ambientIntensity = 1f;
        float diffuseIntensity = 1.0f;
        float specularIntensity = 1.0f;
        float shininess = 0.5f;


        Vector3 cameraPosition = new Vector3(1, 1, 1);
        Point prevMousePosition;
        float angle = 0;
        float angle2 = 0;
        float distance = 15f;

        float lightAngle = 0;
        float cameraAngle = 0;
        Vector3 offset; 

        MouseState PreviousMouseState;
        KeyboardState PreviousKeyboardState;  

        // Model List
        enum ModelList
        {
            box,
            bunny,
            sphere,
            teapot,
            torus
        }

        // Dictionary to store the models
        Dictionary<ModelList, Model> models = new Dictionary<ModelList, Model>();
        ModelList activeModel = ModelList.box;

        // UI displays
        bool toggleHelpScreen, showStats;

        SpriteFont font;

        public Assignment01()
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
         
            // Load models from Dictionary models
            models[ModelList.box]    = Content.Load<Model>("box");
            models[ModelList.bunny]  = Content.Load<Model>("bunny");
            models[ModelList.sphere] = Content.Load<Model>("sphere");
            models[ModelList.teapot] = Content.Load<Model>("teapot");
            models[ModelList.torus]  = Content.Load<Model>("Torus");

            effect = Content.Load<Effect>("TheShader");

            font = Content.Load<SpriteFont>("font");

        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // Get current mouse state
            MouseState CurrentMouseState = Mouse.GetState();
            KeyboardState previousKeyboardState;

          

            // Update camera position based on angle and distance
            cameraPosition = distance * new Vector3((float)Math.Sin(angle), 0, (float)Math.Cos(angle));

            // Reset the light and camera
            if (Keyboard.GetState().IsKeyDown(Keys.S))
            {
                currentTechnique = "Gourand";
                lightPosition = new Vector3(1, 1, 1);
                lightAngle = 0f;
                cameraPosition = new Vector3(1, 1, 1);
                
                angle = 0;
                angle2 = 0;
                distance = 10.0f;

                diffuseColor.X = 1f;
                diffuseColor.Y = 1f;
                diffuseColor.Z = 1f;

                shininess = 0.5f;
                offset = Vector3.One;

            }

            float lightRotationFactor = 0.05f;

            KeyboardState keyboardState = Keyboard.GetState();

            // Rotate the light
            if (keyboardState.IsKeyDown(Keys.Up))
                lightPosition = Vector3.Transform(lightPosition, Matrix.CreateRotationY(lightRotationFactor));
            if (keyboardState.IsKeyDown(Keys.Down))
                lightPosition = Vector3.Transform(lightPosition, Matrix.CreateRotationY(-lightRotationFactor));
            if (keyboardState.IsKeyDown(Keys.Left))
                lightPosition = Vector3.Transform(lightPosition, Matrix.CreateRotationX(-lightRotationFactor));
            if (keyboardState.IsKeyDown(Keys.Right))
                lightPosition = Vector3.Transform(lightPosition, Matrix.CreateRotationX(lightRotationFactor));



            // Switch models
            if (Keyboard.GetState().IsKeyDown(Keys.D1)) activeModel = ModelList.box;
            if (Keyboard.GetState().IsKeyDown(Keys.D2)) activeModel = ModelList.bunny;
            if (Keyboard.GetState().IsKeyDown(Keys.D3)) activeModel = ModelList.sphere;
            if (Keyboard.GetState().IsKeyDown(Keys.D4)) activeModel = ModelList.teapot;
            if (Keyboard.GetState().IsKeyDown(Keys.D5)) activeModel = ModelList.torus;

            //Swith Shaders
            if (Keyboard.GetState().IsKeyDown(Keys.F1)) currentTechnique = "Gourand";
            if (Keyboard.GetState().IsKeyDown(Keys.F2)) currentTechnique = "Phong";  
            if (Keyboard.GetState().IsKeyDown(Keys.F3)) currentTechnique = "PhongBlinn";
            if (Keyboard.GetState().IsKeyDown(Keys.F4)) currentTechnique = "Schlick";
            if (Keyboard.GetState().IsKeyDown(Keys.F5)) currentTechnique = "Toon";
            if (Keyboard.GetState().IsKeyDown(Keys.F6)) currentTechnique = "Halflife";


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


            // Change Light Intensity
            if (Keyboard.GetState().IsKeyDown(Keys.OemPlus)) specularIntensity += 0.1f;
            if (Keyboard.GetState().IsKeyDown(Keys.OemMinus)) specularIntensity -= 0.1f;

            float adjustment = keyboardState.IsKeyDown(Keys.LeftShift) ? 1f : -1f;

            // Adjust light color components
            if (keyboardState.IsKeyDown(Keys.R))
                diffuseColor.X = MathHelper.Clamp(diffuseColor.X + adjustment, 0f, 255f);
            if (keyboardState.IsKeyDown(Keys.G))
                diffuseColor.Y = MathHelper.Clamp(diffuseColor.Y + adjustment, 0f, 255f);
            if (keyboardState.IsKeyDown(Keys.B))
                diffuseColor.Z = MathHelper.Clamp(diffuseColor.Z + adjustment, 0f, 255f);

            // Adjust specular intensity
            if (keyboardState.IsKeyDown(Keys.OemPlus))
                specularIntensity = MathHelper.Clamp(specularIntensity + 0.1f, 0f, 2f);
            if (keyboardState.IsKeyDown(Keys.OemMinus))
                specularIntensity = MathHelper.Clamp(specularIntensity - 0.1f, 0f, 2f);

            // Adjust shininess
            if (keyboardState.IsKeyDown(Keys.LeftControl) && keyboardState.IsKeyDown(Keys.OemPlus))
                shininess = MathHelper.Clamp(shininess + 0.05f, 0f, 1f);
            if (keyboardState.IsKeyDown(Keys.LeftControl) && keyboardState.IsKeyDown(Keys.OemMinus))
                shininess = MathHelper.Clamp(shininess - 0.05f, 0f, 1f);

            if ((Keyboard.GetState().IsKeyDown(Keys.OemQuestion)) && PreviousKeyboardState.IsKeyUp(Keys.OemQuestion)) toggleHelpScreen = !toggleHelpScreen;
            if ((Keyboard.GetState().IsKeyDown(Keys.H)) && PreviousKeyboardState.IsKeyUp(Keys.H)) showStats = !showStats;

            PreviousMouseState = Mouse.GetState();
            PreviousKeyboardState = Keyboard.GetState();

            lightAngle = CalculateLightSurfaceAngle();
            cameraAngle = CalculateCameraAngle();

            base.Update(gameTime);
        }


        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(new Color(5, 5, 80));

            GraphicsDevice.BlendState = BlendState.Opaque;
            GraphicsDevice.DepthStencilState = new DepthStencilState();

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

                        effect.Parameters["AmbientColor"].SetValue(ambient);
                        effect.Parameters["DiffuseColor"].SetValue(diffuseColor);
                        effect.Parameters["SpecularColor"].SetValue(specularColor);
                        effect.Parameters["AmbientIntensity"].SetValue(ambientIntensity);
                        effect.Parameters["DiffuseIntensity"].SetValue(diffuseIntensity);
                        effect.Parameters["SpecularIntensity"].SetValue(specularIntensity);
                        effect.Parameters["LightPosition"].SetValue(lightPosition);
                        effect.Parameters["DiffuseColor"].SetValue(diffuseColor);
                        effect.Parameters["Shininess"].SetValue(shininess);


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
                _spriteBatch.DrawString(font, "Light Angle: " + lightAngle.ToString("0.00") + "\u00B0", new Vector2(30, 50), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Shader: " + currentTechnique, new Vector2(30, 80), Color.LemonChiffon);

                _spriteBatch.DrawString(font, "Intensity (A,D,S):", new Vector2(30, 110), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "_____________", new Vector2(30, 115), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "( " + ambientIntensity.ToString() + ", " + diffuseIntensity.ToString() + ", " + specularIntensity.ToString() + " )",new Vector2(30, 140), Color.LemonChiffon);

                _spriteBatch.DrawString(font, "RGB (R,G,B):", new Vector2(30, 170), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "__________", new Vector2(30, 175), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "( " + diffuseColor.X.ToString() + ", " + diffuseColor.Y.ToString() + ", " + diffuseColor.Z.ToString() + " )", new Vector2(30, 200), Color.LemonChiffon);

                _spriteBatch.DrawString(font, "Shininess: " + (shininess * 100).ToString("0") + "%", new Vector2(30, 230), Color.LemonChiffon);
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
                _spriteBatch.DrawString(font, "Change Model: 1-5", new Vector2(550, 150), Color.White);
                _spriteBatch.DrawString(font, "Change Shader: F1-F6", new Vector2(550, 170), Color.White);
                _spriteBatch.DrawString(font, "Adjust Light: L, R, G, B", new Vector2(550, 190), Color.White);
                _spriteBatch.DrawString(font, "Specular: +/- | Shininess: Ctrl + +/-", new Vector2(550, 210), Color.White);
                _spriteBatch.End();
            }

            _spriteBatch.Begin();
            _spriteBatch.DrawString(font, "Toggle Shader Info: H/h", new Vector2(30, 425), Color.LightBlue);
            _spriteBatch.DrawString(font, "Toggle Help: ?", new Vector2(30, 400), Color.Yellow);
            _spriteBatch.End();

            base.Draw(gameTime);
        }

        float CalculateLightSurfaceAngle()
        {
            float lightSurfaceAngle = (float)Math.Atan2(lightPosition.X, lightPosition.Z);
            return MathHelper.ToDegrees(lightSurfaceAngle); // Convert radians to degrees
        }

        float CalculateCameraAngle()
        {
            return MathHelper.ToDegrees((float)Math.Atan2(cameraPosition.Z, cameraPosition.X));
        }


    }
}
