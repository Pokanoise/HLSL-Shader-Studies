using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using CPI411.SimpleEngine;
using System.Net.Mail;

namespace Assignment04
{
    public class Assignment04 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private Random random;

        // Matrices
        Matrix world = Matrix.Identity;
        Matrix view = Matrix.CreateLookAt(new Vector3(0, 0, 20), new Vector3(0, 0, 0), Vector3.UnitY);
        Matrix projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.ToRadians(45), 800f / 600f, 0.1f, 1000f);
        Matrix inverseCamera = Matrix.Identity;

        // Camera
        Vector3 cameraPosition, cameraTarget, offset;
        float cameraAngle;
        float distance = 50f;

        // Light
        Vector3 lightPosition;
        Matrix lightView, lightProjection;
        float angle = 0;
        float angle2 = 0;
        float angleL = 0;
        float angleL2 = 0;
        float lightAngle;
        
        // Input
        private MouseState preMouse;
        private KeyboardState preKey;

        // Models
        private Model plane;
        private int emitterShape = 0;

        // Physics
        private Vector3 particlePosition;
        private float bounciness = 1f;
        private float friction = 0.5f;
        private float gravity = -8f;
        private float randomness = 5f;
        private int lifeSpan = 4;
        private int time = 0;
        private int age = 0;
        private int fountainType = 0;
        private Vector3 wind = Vector3.Zero;
        private Vector3 velocityOverride = Vector3.Zero;


        // Toggles
        private bool toggleWind = false;
        private bool basicUpwards = true;
        private bool toggleRandomness = true;
        private bool userVelocity = false;
        private bool usingAge = false;

        // Debug
        private SpriteFont font;
        private bool toggleHelpScreen, showStats;

        private int counter = 0;

        private ParticleManager particleManager;

        private Texture2D[] textures;
        private int currentTexture = 3;
        private Effect effect;
        float alpha = 1f;

        public Assignment04()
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

            effect = Content.Load<Effect>("ParticleSystem");
            font = Content.Load<SpriteFont>("font");

            textures = new Texture2D[3];
            textures[0] = Content.Load<Texture2D>("smoke");
            textures[1] = Content.Load<Texture2D>("water");
            textures[2] = Content.Load<Texture2D>("fire");
            

            plane = Content.Load<Model>("Plane(1)");
            random = new Random();

            particleManager = new ParticleManager(GraphicsDevice, 10000);
            particlePosition = new Vector3(0f, 4f, 0f);

            toggleHelpScreen = false;
            showStats = false;
            angleL = 0;
            angleL2 = 0;
            distance = 30f;
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            if (Keyboard.GetState().IsKeyDown(Keys.S))
            {
                angle = (this.angle2 = (this.angleL = (this.angleL2 = 0f)));
                distance = 30f;
                cameraTarget = Vector3.Zero;
                angleL = 0;
                angleL2 = 0;
                counter = 0;
                time = 0;
                bounciness = 1f;
                friction = 0.5f;
                wind = Vector3.Zero;
                toggleWind = false;
                gravity = -8f;
                randomness = 5f;
                basicUpwards = true;
                toggleRandomness = false;
                velocityOverride = Vector3.Zero;
                lifeSpan = 4;
                age = 0;
                usingAge = false;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.Left)) angleL += 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.Right)) angleL -= 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.Up)) angleL2 += 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.Down)) angleL2 -= 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.S)) { angle = angle2 = angleL = angleL2 = 0; distance = 30; cameraTarget = Vector3.Zero; }

            // Rotate camera with left mouse button
            if ((Mouse.GetState().LeftButton == ButtonState.Pressed) && (preMouse.LeftButton == ButtonState.Pressed))
            {
                angle += (preMouse.X - Mouse.GetState().X) / 100.0f;
                angle2 += (preMouse.Y - Mouse.GetState().Y) / 100.0f;
            }

            // Change camera distance with right mouse button drag (zoom in/out)
            if ((Mouse.GetState().RightButton == ButtonState.Pressed) && (preMouse.RightButton == ButtonState.Pressed))
            {
                float zoomSpeed = 0.1f;
                distance += (preMouse.Y - Mouse.GetState().Y) * zoomSpeed;
                distance = MathHelper.Clamp(distance, 5.0f, 50);
            }

            if (Mouse.GetState().MiddleButton == ButtonState.Pressed)
            {
                Vector3 ViewRight = Vector3.Transform(Vector3.UnitX + offset,
                    Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));
                Vector3 ViewUp = Vector3.Transform(Vector3.UnitY + offset,
                    Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));
                cameraTarget -= ViewRight * (Mouse.GetState().X - preMouse.X) / 10f;
                cameraTarget += ViewUp * (Mouse.GetState().Y - preMouse.Y) / 10f;
            }

            // Camera transformations
            Vector3 cameraUp = Vector3.Transform(Vector3.Up, Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));
            Vector3 camera = Vector3.Transform(new Vector3(0, 0, distance) + offset, Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));
            view = Matrix.CreateLookAt(camera, Vector3.Transform(offset, Matrix.CreateRotationX(angle2) * Matrix.CreateRotationZ(angle)), cameraUp);

            cameraPosition = Vector3.Transform(new Vector3(0, 0, distance),
                Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle) * Matrix.CreateTranslation(cameraTarget));
            view = Matrix.CreateLookAt(
                cameraPosition,
                cameraTarget,
                Vector3.Transform(Vector3.UnitY, Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle)));
            lightPosition = Vector3.Transform(
                new Vector3(0, 0, 10),
                Matrix.CreateRotationX(angleL2) * Matrix.CreateRotationY(angleL));
            lightView = Matrix.CreateLookAt(lightPosition, Vector3.Zero, Vector3.UnitY);
            lightProjection = Matrix.CreatePerspectiveFieldOfView(MathHelper.PiOver2, 1f, 1f, 50f);

            if (Keyboard.GetState().IsKeyDown(Keys.P))
            {
                Particle particle = particleManager.getNext();
                particle.Position = particlePosition;
                particle.Velocity = Vector3.Zero;
                particle.Acceleration = Vector3.Zero;
                particle.MaxAge = 1;
            }


            particleManager.Update(gameTime.ElapsedGameTime.Milliseconds * 0.001f);

            float groundHeight = 0f; // change this if your ground is higher/lower

            foreach (var particle in particleManager.particles)
            {
                if (particle.IsActive())
                {
                    if (particle.Position.Y < groundHeight)
                    {
                        particle.Position = new Vector3(particle.Position.X, groundHeight, particle.Position.Z);

                        particle.Velocity = new Vector3(
                            particle.Velocity.X * (1f - friction),                     // friction slows horizontal
                            -particle.Velocity.Y * bounciness,                         // bounce up
                            particle.Velocity.Z * (1f - friction));

                        if (Math.Abs(particle.Velocity.Y) < 0.1f)
                        {
                            particle.Velocity = Vector3.Zero;
                            particle.Acceleration = Vector3.Zero;
                        }

                        alpha = blendParticle();
                        blendParticle();

                        float blendParticle()
                        {
                            return alpha = 1f - (particle.Age / particle.MaxAge);

                        }

                    }
                }

            }


            preMouse = Mouse.GetState();



            // Particle System
            if (Keyboard.GetState().IsKeyDown(Keys.P))
            {
                Particle particle = null;

                switch (emitterShape)
                {
                    case 0:
                        particle = particleManager.getNext();
                        particle.Position = particlePosition;
                        particle.MaxAge = (float)lifeSpan;
                        particle.Velocity = Vector3.Zero;

                        fountainTypeEvaluator(particle, fountainType, emitterShape);
                        if (userVelocity) particle.Velocity = velocityOverride;
               
                        particle.Init();
                        break;

                    case 1:
                        particle = particleManager.getNext();
                        particle.Position = particlePosition;
                        particle.MaxAge = (float)lifeSpan;
                        particle.Position += Vector3.UnitX * 2f * (float)Math.Sin((double)MathHelper.ToRadians((float)(5 * counter)));
                        particle.Velocity = Vector3.Zero;

                        fountainTypeEvaluator(particle, fountainType, emitterShape);
                        if (userVelocity) particle.Velocity = velocityOverride;
                        
                        particle.Init();
                        counter++;
                        break;

                    case 2:
                        for (int i = 0; i < 60; i++)
                        {
                            particle = particleManager.getNext();
                            particle.Position = particlePosition;
                            particle.MaxAge = (float)lifeSpan;
                            particle.Velocity = new Vector3(10f * (float)Math.Sin((double)MathHelper.ToRadians((float)(i * 6))), 0f, 10f * (float)Math.Cos((double)MathHelper.ToRadians((float)(i * 6))));

                            fountainTypeEvaluator(particle, fountainType, emitterShape);
                            if (userVelocity) particle.Velocity = velocityOverride;

                            particle.Init();
                        }

                        break;

                    case 3:
                        for (int i = 0; i <= 31; i++)
                        {
                            for (int j = 0; j <= 31; j++)
                            {
                                if (i == 0 || i == 31 || (j == 0 && i > 0 && i < 31) || (j == 31 && i > 0 && i < 31))
                                {
                                    particle = particleManager.getNext();
                                    particle.Position = particlePosition;
                                    particle.MaxAge = (float)lifeSpan;
                                    particle.Velocity = new Vector3((float)(i - 16), 0f, (float)(j - 16));

                                    fountainTypeEvaluator(particle, fountainType, emitterShape);
                                    if (userVelocity) particle.Velocity = velocityOverride;
                                    if (toggleWind) particle.Velocity = particle.Velocity + wind;
                                    
                                    particle.Init();
                                }
                            }
                        }

                        break;
                }
            }


            particleManager.Update(gameTime.ElapsedGameTime.Milliseconds * 0.001f);

            inverseCamera = Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle);


            // Particle Key Controls
            if (Keyboard.GetState().IsKeyDown(Keys.D1)) currentTexture = 3;
            if (Keyboard.GetState().IsKeyDown(Keys.D2)) currentTexture = 0;     // smoke
            if (Keyboard.GetState().IsKeyDown(Keys.D3)) currentTexture = 1;     // water
            if (Keyboard.GetState().IsKeyDown(Keys.D4)) currentTexture = 2;     // fire

            // Toggles
            if (Keyboard.GetState().IsKeyDown(Keys.W) && !preKey.IsKeyDown(Keys.W))
                toggleWind = !toggleWind;

            if (Keyboard.GetState().IsKeyDown(Keys.V) && !preKey.IsKeyDown(Keys.V))
                userVelocity = !userVelocity;

            // Increase/decrease bounciness with B/N
            if (Keyboard.GetState().IsKeyDown(Keys.B)) bounciness = MathHelper.Clamp(bounciness + 0.01f, 0f, 1f);
            if (Keyboard.GetState().IsKeyDown(Keys.N)) bounciness = MathHelper.Clamp(bounciness - 0.01f, 0f, 1f);

            // Increase/decrease friction with F/G
            if (Keyboard.GetState().IsKeyDown(Keys.F)) friction = MathHelper.Clamp(friction + 0.01f, 0f, 1f);
            if (Keyboard.GetState().IsKeyDown(Keys.G)) friction = MathHelper.Clamp(friction - 0.01f, 0f, 1f);

            // Increase LifeSpan
            if (Keyboard.GetState().IsKeyDown(Keys.L) && preKey.IsKeyUp(Keys.L) && !Keyboard.GetState().IsKeyDown(Keys.LeftShift)) lifeSpan++;
            if (Keyboard.GetState().IsKeyDown(Keys.L) && preKey.IsKeyUp(Keys.L) && Keyboard.GetState().IsKeyDown(Keys.LeftShift)) lifeSpan--;
            lifeSpan = MathHelper.Clamp(lifeSpan, 1, 10);

            // Toggle basic upwards
            if (Keyboard.GetState().IsKeyDown(Keys.U) && preKey.IsKeyUp(Keys.U))
                basicUpwards = !basicUpwards;

            // Alter User Velocity
            if (userVelocity)
            {
                KeyboardState keyState = Keyboard.GetState();
                bool shiftDown = keyState.IsKeyDown(Keys.LeftShift) || keyState.IsKeyDown(Keys.RightShift);

                float step = 0.1f;
                float direction = shiftDown ? -1f : 1f;

                if (keyState.IsKeyDown(Keys.I)) velocityOverride.X += direction * step;
                if (keyState.IsKeyDown(Keys.J)) velocityOverride.Y += direction * step;
                if (keyState.IsKeyDown(Keys.K)) velocityOverride.Z += direction * step;
            }

            // Alter Wind
            if (toggleWind)
            {
                if (toggleRandomness)
                {
                    KeyboardState keyState = Keyboard.GetState();
                    bool shiftDown = keyState.IsKeyDown(Keys.LeftShift) || keyState.IsKeyDown(Keys.RightShift);

                    float step = 0.1f;
                    float direction = shiftDown ? -1f : 1f;

                    if (keyState.IsKeyDown(Keys.D6)) wind.X += direction * step * randomness;
                    if (keyState.IsKeyDown(Keys.D7)) wind.Y += direction * step * randomness;
                    if (keyState.IsKeyDown(Keys.D8)) wind.Z += direction * step * randomness;
                }
                else
                {
                    KeyboardState keyState = Keyboard.GetState();
                    bool shiftDown = keyState.IsKeyDown(Keys.LeftShift) || keyState.IsKeyDown(Keys.RightShift);

                    float step = 0.1f;
                    float direction = shiftDown ? -1f : 1f;

                    if (keyState.IsKeyDown(Keys.D6)) wind.X += direction * step;
                    if (keyState.IsKeyDown(Keys.D7)) wind.Y += direction * step;
                    if (keyState.IsKeyDown(Keys.D8)) wind.Z += direction * step;
                }
                    
            }

            // Toggle basic upwards
            if (Keyboard.GetState().IsKeyDown(Keys.LeftControl) && Keyboard.GetState().IsKeyDown(Keys.R) && preKey.IsKeyUp(Keys.R))
                toggleRandomness = !toggleRandomness;


            for (int i = 1; i <= 3; i++)
            {
                if (Keyboard.GetState().IsKeyDown((Keys)Enum.Parse(typeof(Keys), "F" + i)))
                    this.fountainType = i - 1;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.F4) && !this.preKey.IsKeyDown(Keys.F4))
                this.emitterShape = (this.emitterShape + 1) % 4;

            if ((Keyboard.GetState().IsKeyDown(Keys.OemQuestion)) && preKey.IsKeyUp(Keys.OemQuestion)) toggleHelpScreen = !toggleHelpScreen;
            if ((Keyboard.GetState().IsKeyDown(Keys.H)) && preKey.IsKeyUp(Keys.H)) showStats = !showStats;


            cameraAngle = CalculateCameraAngle();
            CalculateCameraAngle();
            lightAngle = CalculateLightSurfaceAngle();
            CalculateLightSurfaceAngle();

            preKey = Keyboard.GetState();
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(new Color(5, 5, 80));
            GraphicsDevice.BlendState = BlendState.AlphaBlend;
            GraphicsDevice.DepthStencilState = new DepthStencilState();
            plane.Draw(this.world, this.view, this.projection);
            GraphicsDevice.DepthStencilState = DepthStencilState.DepthRead;
            GraphicsDevice.RasterizerState = RasterizerState.CullNone;
            effect.CurrentTechnique = this.effect.Techniques[0];
            effect.CurrentTechnique.Passes[0].Apply();

            Matrix InverseCamera = Matrix.CreateRotationX(this.angle2) * Matrix.CreateRotationY(this.angle);

            effect.Parameters["InverseCamera"].SetValue(InverseCamera);
            effect.Parameters["View"].SetValue(this.view);
            effect.Parameters["Projection"].SetValue(this.projection);
            effect.Parameters["World"].SetValue(this.world);
            effect.Parameters["Texture"].SetValue(textures[1]); // ← MUST come before Apply()

            effect.Parameters["UseTexture"].SetValue(false);

            Vector3 lightDirection = Vector3.Transform(new Vector3(0f, 10f, -0.01f), Matrix.CreateRotationX(this.angleL2) * Matrix.CreateRotationY(this.angleL));

            if (currentTexture != 3)
            {
               effect.Parameters["Texture"].SetValue(this.textures[this.currentTexture]);
               effect.Parameters["UseTexture"].SetValue(true);
            }

            effect.Parameters["Alpha"].SetValue(alpha);

            this.particleManager.Draw(base.GraphicsDevice);

            if (showStats)
            {
                int startY = 30;
                int spacing = 30;


                // Remove "Textures/" from the texture name
                string currentTextureName = getCurrentTextureName(currentTexture);

                _spriteBatch.Begin();
                _spriteBatch.DrawString(font, "Camera Angle: " + cameraAngle.ToString("0.00") + "\u00B0", new Vector2(30, startY), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Camera Distance: " + distance.ToString("0.00"), new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Camera Position (X,Y,Z):", new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "___________________", new Vector2(30, startY + 5), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "( " + cameraPosition.X.ToString("0.000") + ", " + cameraPosition.Y.ToString("0.000") + ", " + cameraPosition.Z.ToString("0.000") + " )", new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Light Angle: " + lightAngle.ToString("0.00") + "\u00B0", new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Particle Texture: " + currentTextureName, new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Particle LifeSpan: " + lifeSpan + "s", new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Fountain Type: " + getFountainType(), new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Fountain Shape: " + getFountainShape(), new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Bounciness: " + bounciness.ToString("0.00"), new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Friction: " + friction.ToString("0.00"), new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Wind: " + (toggleWind ? "On" : "Off"), new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Wind Randomness " + (toggleRandomness ? "On" : "Off"), new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Wind Force: " + $"[{wind.X:0.00}, {wind.Y:0.00}, {wind.Z:0.00}]", new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "Toggle Upwards: " + (basicUpwards ? "On" : "Off"), new Vector2(30, startY += spacing), Color.LemonChiffon);
                _spriteBatch.DrawString(font, "User Velocity (V): " + (userVelocity ? "On" : "Off"), new Vector2(30, startY += spacing), Color.LemonChiffon);

                if (userVelocity)
                {
                    startY += spacing;
                    _spriteBatch.DrawString(
                        font,
                        "Velocity Override: v = xi + yj + zk --> ",
                        new Vector2(30, startY),
                        Color.LemonChiffon
                    );

                    startY += 5;
                    _spriteBatch.DrawString(
                        font,
                        "__________________________",
                        new Vector2(30, startY),
                        Color.LemonChiffon
                    );

                    startY += spacing;
                    _spriteBatch.DrawString(
                        font,
                        $"[{velocityOverride.X:0.00}, {velocityOverride.Y:0.00}, {velocityOverride.Z:0.00}]",
                        new Vector2(30, startY),
                        Color.LemonChiffon
                    );
                }



                _spriteBatch.End();
            }

            if (toggleHelpScreen)
            {
                int startY = 20;
                int spacing = 30;

                _spriteBatch.Begin();
                _spriteBatch.DrawString(font, "Controls:", new Vector2(1350, startY), Color.Yellow);
                _spriteBatch.DrawString(font, "Rotate Camera: Left Mouse Drag", new Vector2(1350, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Zoom: Right Mouse Drag", new Vector2(1350, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Pan: Middle Mouse Drag", new Vector2(1350, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Rotate Light: Arrow Keys", new Vector2(1350, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Reset Camera & Light: S", new Vector2(1350, startY += spacing), Color.White);

                _spriteBatch.DrawString(font, "Change Particle Texture: Num Keys 1-4", new Vector2(1350, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Change Fountain Type: F1-F3", new Vector2(1350, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Change Fountain Shape: F4", new Vector2(1350, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Toggle Wind: W", new Vector2(1350, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Wind Vector (x,y,z): Num Keys 6-8", new Vector2(1350, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Toggle Wind Randomness: CNTRL + R", new Vector2(1350, startY += spacing), Color.White);

                _spriteBatch.DrawString(font, "Toggle Upwards Force: U", new Vector2(1350, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Adjust LifeSpan: L (Up), Shift + L (Down)", new Vector2(1350, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Adjust Bounciness: B (Up), N (Down)", new Vector2(1350, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Adjust Friction: F (Up), G (Down)", new Vector2(1350, startY += spacing), Color.White);

                startY += spacing;
                _spriteBatch.DrawString(font, "User Velocity Controls:", new Vector2(1350, startY), Color.Yellow);
                _spriteBatch.DrawString(font, "Toggle User Velocity: V", new Vector2(1350, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Adjust Velocity: I (X), J (Y), K (Z)", new Vector2(1350, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Hold Shift to Decrease", new Vector2(1350, startY += spacing), Color.White);
                _spriteBatch.DrawString(font, "Reset Velocity: R", new Vector2(1350, startY += spacing), Color.White);

                
                _spriteBatch.End();
            }


            _spriteBatch.Begin();
            _spriteBatch.DrawString(font, "Toggle Stats: H/h", new Vector2(30, 970), Color.White);
            _spriteBatch.DrawString(font, "Toggle Help: ?", new Vector2(30, 1000), Color.Yellow);
            _spriteBatch.End();

            base.Draw(gameTime);
        }

        void fountainTypeEvaluator(Particle particle, int fountainType, int emitterShape)
        {
            if (emitterShape < 2)
            {
                switch (fountainType)
                {
                    case 0: // Basic
                        particle.Velocity += Vector3.UnitY * 5f * (float)(basicUpwards ? 1 : (-1));
                        particle.Acceleration = Vector3.UnitY;
                        break;

                    case 1: // Medium
                        particle.Velocity += new Vector3(
                            ((float)random.NextDouble() - 0.5f) * 2f * randomness,
                            ((float)random.NextDouble() - 0.5f) * 2f * randomness,
                            ((float)random.NextDouble() - 0.5f) * 2f * randomness);
                        particle.Acceleration = Vector3.UnitY * gravity;
                        break;

                    case 2: // Advanced
                        particle.Velocity += new Vector3(
                            ((float)random.NextDouble() - 0.5f) * 2f * randomness,
                            ((float)random.NextDouble() - 0.5f) * 2f * randomness,
                            ((float)random.NextDouble() - 0.5f) * 2f * randomness);

                        if (toggleWind)
                        {
                            Vector3 windForce = wind + new Vector3(
                                ((float)random.NextDouble() - 0.5f),
                                0f,
                                ((float)random.NextDouble() - 0.5f));
                            particle.Acceleration += wind;
                        }


                        if (userVelocity)
                        {
                            particle.Velocity += velocityOverride;
                        }

                        break;
                }
            }
        }



        string getCurrentTextureName(int currentTexture)
        {
            switch (currentTexture)
            {
                case 0: return "smoke";
                case 1: return "water";
                case 2: return "fire";
                case 3: return "none";
                default: return "unknown";
            }
        }

        string getFountainType()
        {
            switch (fountainType)
            {
                case 0: return "Fountain Basic";
                case 1: return "Fountain Medium";
                case 2: return "Fountain Advanced";
                default: return "Unknown";
            }
        }

        string getFountainShape()
        {
            switch (emitterShape)
            {
                case 0: return "Default (Upwards)";
                case 1: return "Spiral";
                case 2: return "Circular Ring";
                case 3: return "Square";
                default: return "Unknown Shape";
            }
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
