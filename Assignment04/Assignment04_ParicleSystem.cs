using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

using CPI411.SimpleEngine;

namespace Assignment04
{
    public class Assignment04_ParicleSystem : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        ParticleManager particleManager;
        System.Random random;

        Effect effect;
        SpriteFont font;
        Texture2D texture;
        Model model;

        Matrix world = Matrix.Identity;
        Matrix view = Matrix.CreateLookAt(new Vector3(0, 0, 20), new Vector3(0, 0, 0), Vector3.UnitY);
        Matrix projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.ToRadians(45), 800f / 600f, 0.1f, 1000f);

        Vector3 particlePosition;

        Vector3 cameraPosition, cameraTarget, lightPosition;
        Matrix lightView, lightProjection, inverseCamera;
        float angle = 0;
        float angle2 = 0;
        float angleL = 0;
        float angleL2 = 0;
        float distance = 40;
        MouseState preMouse;

        KeyboardState preKeyboard;

        public Assignment04_ParicleSystem()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content"; IsMouseVisible = true;
            _graphics.GraphicsProfile = GraphicsProfile.HiDef;
        }

        protected override void Initialize()
        {
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            // *** TEMPLATE ***
            font = Content.Load<SpriteFont>("font");
            effect = Content.Load<Effect>("ParticleShader");
            texture = Content.Load<Texture2D>("fire");
            model = Content.Load<Model>("Plane(1)");
            angle = angle2 = 0;
            distance = 10;

            // *** Lab 10 ***
            random = new System.Random();
            particleManager = new ParticleManager(GraphicsDevice, 120);
            particlePosition = new Vector3(0, 0, 0);
        }

        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// game-specific content.
        /// </summary>
        protected override void UnloadContent()
        {
            // TODO: Unload any non ContentManager content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // *** TEMPLATE ***
            if (Keyboard.GetState().IsKeyDown(Keys.Left)) angleL += 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.Right)) angleL -= 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.Up)) angleL2 += 0.02f;
            if (Keyboard.GetState().IsKeyDown(Keys.Down)) angleL2 -= 0.02f;
            if (Mouse.GetState().LeftButton == ButtonState.Pressed)
            {
                angle -= (Mouse.GetState().X - preMouse.X) / 100f;
                angle2 += (Mouse.GetState().Y - preMouse.Y) / 100f;
            }
            if (Mouse.GetState().RightButton == ButtonState.Pressed)
            {
                distance += (Mouse.GetState().X - preMouse.X) / 100f;
            }
            if (Mouse.GetState().MiddleButton == ButtonState.Pressed)
            {
                Vector3 ViewRight = Vector3.Transform(Vector3.UnitX,
                    Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));
                Vector3 ViewUp = Vector3.Transform(Vector3.UnitY,
                    Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));
                cameraTarget -= ViewRight * (Mouse.GetState().X - preMouse.X) / 10f;
                cameraTarget += ViewUp * (Mouse.GetState().Y - preMouse.Y) / 10f;
            }

            // Update Camera
            cameraPosition = Vector3.Transform(new Vector3(0, 0, distance),
                Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle) * Matrix.CreateTranslation(cameraTarget));
            view = Matrix.CreateLookAt(cameraPosition, cameraTarget, Vector3.Transform(Vector3.UnitY,
                Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle)));
            // Update Light
            lightPosition = Vector3.Transform(new Vector3(0, 0, 10), Matrix.CreateRotationX(angleL2) * Matrix.CreateRotationY(angleL));

            // *** Lab 10 ****
            if (Keyboard.GetState().IsKeyDown(Keys.F1))
            {
                Particle particle = particleManager.getNext();
                particle.Position = particlePosition;
                particle.Velocity = new Vector3(5, 0, 0);//random.Next(-5, 5), 2, random.Next(-5, 5));
                particle.Acceleration = new Vector3(0, 0, 0);
                particle.MaxAge = 1;
                particle.Init();
            }
            if (Keyboard.GetState().IsKeyDown(Keys.F2))
            {
                Particle particle = particleManager.getNext();
                particle.Position = particlePosition;
                particle.Velocity = new Vector3(5, 5, 0);//random.Next(-5, 5), 2, random.Next(-5, 5));
                particle.Acceleration = new Vector3(0, -10, 0);
                particle.MaxAge = 1;
                particle.Init();
            }
            if (Keyboard.GetState().IsKeyDown(Keys.F3) && !preKeyboard.IsKeyDown(Keys.F3))
            {
                for (int i = 0; i < 60; i++)
                {
                    double angle = System.Math.PI * (i * 6) / 180.0; // Every 30 degrees
                    Particle particle = particleManager.getNext();
                    particle.Position = particlePosition;
                    particle.Velocity = new Vector3(
                        10.0f * (float)System.Math.Sin(angle),
                        0,
                        10.0f * (float)System.Math.Cos(angle));
                    particle.Acceleration = new Vector3(0, 0, 0);
                    particle.MaxAge = 1;
                    particle.Init();
                }
            }
            particleManager.Update(gameTime.ElapsedGameTime.Milliseconds * 0.001f);

            inverseCamera = Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle);

            preMouse = Mouse.GetState();
            preKeyboard = Keyboard.GetState();
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            GraphicsDevice.BlendState = BlendState.AlphaBlend;
            GraphicsDevice.DepthStencilState = new DepthStencilState();
            GraphicsDevice.DepthStencilState = DepthStencilState.None;
            effect.CurrentTechnique = effect.Techniques[0];

            effect.Parameters["World"].SetValue(Matrix.Identity);
            effect.Parameters["View"].SetValue(view);
            effect.Parameters["Projection"].SetValue(projection);
            effect.Parameters["InverseCamera"].SetValue(inverseCamera);
            effect.Parameters["Texture"].SetValue(texture); // ← MUST come before Apply()

            effect.CurrentTechnique.Passes[0].Apply();

            particleManager.Draw(GraphicsDevice);
            GraphicsDevice.RasterizerState = RasterizerState.CullNone;
            model.Draw(world, view, projection);


        }

    }
}