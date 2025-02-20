using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;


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
        Vector3 diffuseColor = new Vector3(0.3f, 0.45f, 0.1f);
        Vector3 lightPosition = new Vector3(1, 1, 1);

        float ambientIntensity = 0.5f;
        float diffuseIntensity = 1.0f;
        float specularIntensity = 1.0f;
        float shininess = 20f;


        Vector3 cameraPosition = new Vector3(1, 1, 1);

        float angle = 0;
        float angle2 = 0;
        float distance = 15f;

        float lightAngle = 0;

        MouseState PreviousMouseState;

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

            // Update camera position based on angle and distance
            cameraPosition = distance * new Vector3((float)Math.Sin(angle), 0, (float)Math.Cos(angle));

            // Reset the light and camera
            if (Keyboard.GetState().IsKeyDown(Keys.S))
            {
                currentTechnique = "Gourand";
                lightPosition = new Vector3(1, 1, 1);
                lightAngle = 0f;

                cameraPosition = new Vector3(1, 1, 1);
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
                new Vector3(0, 0, distance),
                Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));

            view = Matrix.CreateLookAt(camera, Vector3.Zero, cameraUp);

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


            // Translate the camera move along the X-Plane
            if ((CurrentMouseState.MiddleButton == ButtonState.Pressed) && (PreviousMouseState.MiddleButton == ButtonState.Pressed))
            {
                cameraPosition += new Vector3(0, 100 * (CurrentMouseState.X - PreviousMouseState.Y), 0);
            }

            {

                // Clamp the translations
                
            }

            // Change Specular Intensity
            if (Keyboard.GetState().IsKeyDown(Keys.OemPlus)) specularIntensity += 0.1f;
            if (Keyboard.GetState().IsKeyDown(Keys.OemMinus)) specularIntensity -= 0.1f;

            // Change Shininess
            if ((Keyboard.GetState().IsKeyDown(Keys.LeftControl) && Keyboard.GetState().IsKeyDown(Keys.OemPlus))) shininess += 0.1f;
            if ((Keyboard.GetState().IsKeyDown(Keys.LeftControl) && Keyboard.GetState().IsKeyDown(Keys.OemMinus))) shininess -= 0.1f;


            PreviousMouseState = Mouse.GetState();

            base.Update(gameTime);
        }


        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.IndianRed);

            // TODO: Add your drawing code here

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
            if (showStats == false)
            {
                _spriteBatch.Begin();
                _spriteBatch.DrawString(font, "Camera Angle: " + angle.ToString(), new Vector2(30, 20), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Light Angle: " + lightAngle.ToString(), new Vector2(30, 50), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Shader: " + currentTechnique, new Vector2(30, 80), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Intensity (Amb, Diff, Spec):", new Vector2(30, 110), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "____________________", new Vector2(30, 115), Color.LemonChiffon);

                _spriteBatch.DrawString(font, "( " + ambientIntensity.ToString() + ", " + diffuseIntensity.ToString() + ", " + specularIntensity.ToString() + " )",new Vector2(30, 140), Color.LemonChiffon);

               



                _spriteBatch.End();
            }

            base.Draw(gameTime);
        }
    }
}
