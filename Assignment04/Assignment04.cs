using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using CPI411.SimpleEngine;

namespace Assignment04
{
    public class Assignment04 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        private Random random;
        
        // Matrices
        private Matrix world = Matrix.Identity;
        private Matrix view = Matrix.CreateLookAt(new Vector3(20f, 0f, 0f), new Vector3(0f, 0f, 0f), Vector3.UnitY);
        private Matrix projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.ToRadians(45f), 1.3333334f, 0.1f, 100f);
        private Matrix inverseCamera = Matrix.Identity;

        // Camera
        private Vector3 cameraPosition;
        private Vector3 cameraTarget;
        private float distance = 30f;

        // Light
        private Vector3 lightPosition;
        private float angle = 0f;
        private float angle2 = 0f;
        private float angleL = 0f;
        private float angleL2 = 0f;

        // Input
        private MouseState preMouse;
        private KeyboardState preKey;

        // Models
        private Model plane;
        private int emitterShape = 0;

        // Physics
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
        private bool usingWind = false;
        private bool basicUpwards = true;
        private bool usingRandomness = true;
        private bool usingUserVelocity = false;
        private bool usingAge = false;

        // Debug
        private SpriteFont font;
        private bool toggleHelpScreen, showStats;

        private int counter = 0;

        private ParticleManager particleManager;

        private Texture2D[] textures;
        private int currentTexture = 3;
        private Effect effect;
        private Vector3 particlePosition;

        public Assignment04()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            effect = Content.Load<Effect>("ParticleShader");
            font = Content.Load<SpriteFont>("font");

            textures = new Texture2D[3];
            textures[0] = base.Content.Load<Texture2D>("smoke");
            textures[1] = Content.Load<Texture2D>("water");
            textures[2] = Content.Load<Texture2D>("fire");

            plane = base.Content.Load<Model>("Plane(1)");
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
                usingWind = false;
                gravity = -8f;
                randomness = 5f;
                basicUpwards = true;
                usingRandomness = true;
                velocityOverride = Vector3.Zero;
                lifeSpan = 4;
                age = 0;
                usingAge = false;
            }
            if (Keyboard.GetState().IsKeyDown(Keys.Left))  this.angleL += 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.Right)) this.angleL -= 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.Up))    this.angleL2 += 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.Down))  this.angleL2 -= 0.02f;

            if (Mouse.GetState().LeftButton == ButtonState.Pressed)
            {
                this.angle -= (float)(Mouse.GetState().X - this.preMouse.X) / 100f;
                this.angle2 += (float)(Mouse.GetState().Y - this.preMouse.Y) / 100f;
            }

            if (Mouse.GetState().RightButton == ButtonState.Pressed) 
                this.distance += (float)(Mouse.GetState().X - this.preMouse.X) / 100f;
            
            if (Mouse.GetState().MiddleButton == ButtonState.Pressed)
            {
                Vector3 ViewRight = Vector3.Transform(Vector3.UnitX, Matrix.CreateRotationX(this.angle2) * Matrix.CreateRotationY(this.angle));
                Vector3 ViewUp = Vector3.Transform(Vector3.UnitY, Matrix.CreateRotationX(this.angle2) * Matrix.CreateRotationY(this.angle));
                this.cameraTarget -= ViewRight * (float)(Mouse.GetState().X - this.preMouse.X) / 10f;
                this.cameraTarget += ViewUp * (float)(Mouse.GetState().Y - this.preMouse.Y) / 10f;
            }

            this.cameraPosition = Vector3.Transform(new Vector3(0f, 10f, this.distance), Matrix.CreateRotationX(this.angle2) * Matrix.CreateRotationY(this.angle) * Matrix.CreateTranslation(this.cameraTarget));
            this.view = Matrix.CreateLookAt(this.cameraPosition, this.cameraTarget, Vector3.Transform(Vector3.UnitY, Matrix.CreateRotationX(this.angle2) * Matrix.CreateRotationY(this.angle)));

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
                        if (usingUserVelocity) particle.Velocity = velocityOverride;
               
                        particle.Init();
                        break;

                    case 1:
                        particle = particleManager.getNext();
                        particle.Position = particlePosition;
                        particle.MaxAge = (float)lifeSpan;
                        particle.Position += Vector3.UnitX * 2f * (float)Math.Sin((double)MathHelper.ToRadians((float)(5 * counter)));
                        particle.Velocity = Vector3.Zero;

                        fountainTypeEvaluator(particle, fountainType, emitterShape);
                        if (usingUserVelocity) particle.Velocity = velocityOverride;
                        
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
                            if (usingUserVelocity) particle.Velocity = velocityOverride;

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
                                    if (usingUserVelocity) particle.Velocity = velocityOverride;
                                    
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
            for (int i = 1; i <= 4; i++)
            {
                if (Keyboard.GetState().IsKeyDown((Keys)Enum.Parse(typeof(Keys), "D" + i)))
                    currentTexture = i == 1 ? 3 : i - 2;
            }

            for (int i = 1; i <= 3; i++)
            {
                if (Keyboard.GetState().IsKeyDown((Keys)Enum.Parse(typeof(Keys), "F" + i)))
                    this.fountainType = i - 1;
            }

            if (Keyboard.GetState().IsKeyDown(Keys.F4) && !this.preKey.IsKeyDown(Keys.F4))
                this.emitterShape = (this.emitterShape + 1) % 4;
            


            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);


            base.Draw(gameTime);
        }

        void fountainTypeEvaluator(Particle particle, int fountainType, int emitterShape)
        {
            if (emitterShape < 2)
            {
                switch (fountainType)
                {
                    case 0:
                        particle.Velocity += Vector3.UnitY * 5f * (float)(basicUpwards ? 1 : (-1));
                        particle.Acceleration = Vector3.Zero;
                        break;

                    case 1:
                        particle.Velocity += new Vector3(((float)random.NextDouble() - 0.5f) * 2f * randomness, ((float)random.NextDouble() - 0.5f) * 2f * randomness, ((float)random.NextDouble() - 0.5f) * 2f * randomness);
                        particle.Acceleration = Vector3.UnitY * gravity;
                        break;

                    case 2:
                        particle.Velocity += new Vector3(((float)random.NextDouble() - 0.5f) * 2f * randomness, ((float)random.NextDouble() - 0.5f) * 2f * randomness, ((float)random.NextDouble() - 0.5f) * 2f * randomness);
                        particle.Acceleration = Vector3.UnitY * gravity;
                        break;
                }
            }
        }
    }
}
