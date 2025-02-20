using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CPI411.SimpleEngine;

namespace Lab05
{
    public class Lab05 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Skybox skybox;

        string[] skyboxTextures =
            {
                "SunsetPNG1",   "SunsetPNG2",
                "SunsetPNG3",   "SunsetPNG4",
                "SUnsetPNG5",   "SunsetPNG6"
            };


        // *** World Matrix *** \\
        Matrix world = Matrix.Identity;

        // *** View Matrix *** \\
        Matrix view = Matrix.CreateLookAt(
                                            new Vector3(1, 0, 25),
                                            new Vector3(),
                                            new Vector3(0, 1, 0));

        // *** Projection Matrix *** \\
        Matrix projection = Matrix.CreatePerspectiveFieldOfView(
                            MathHelper.ToRadians(90),
                            1.33f,
                            0.1f, 500);     // set far plane to 500

        Effect effect;

        Vector3 ambient = new Vector3(0.1f, 0.1f, 0.1f);
        Vector3 diffuseColor = new Vector3(0.3f, 0.45f, 0.1f);
        Vector3 lightPosition = new Vector3(100000, 1000000, 100000);

        // *****
        Vector3 specularColor = new Vector3(1, 1, 1);
        float specularIntensity = 1.0f;
        float shininess = 20f;


        float ambientIntensity = 1.0f;
        float diffuseIntensity = 1.0f;

        float angle = 0;
        float angle2 = 0;
        float distance = 15f;

        MouseState PreviousMouseState;

        SpriteFont font;

        int currentTechnique = 0;

        Vector3 cameraPosition = new Vector3(1, 1, 1);

        public Lab05()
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

            // TODO: use this.Content to load your game content here
            skybox = new Skybox(skyboxTextures, Content, GraphicsDevice);
            font = Content.Load<SpriteFont>("Font");
            
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here
            MouseState CurrentMouseState = Mouse.GetState();

            cameraPosition = distance * new Vector3((float)System.Math.Sin(angle), 0, (float)System.Math.Cos(angle));

            Vector3 cameraUp = Vector3.Transform(
            Vector3.Up,
            Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));

            Vector3 camera = Vector3.Transform(
            new Vector3(0, 0, 20),
            Matrix.CreateRotationX(angle2) * Matrix.CreateRotationY(angle));
            view = Matrix.CreateLookAt(camera, Vector3.Zero, cameraUp);

            if ((CurrentMouseState.LeftButton == ButtonState.Pressed) && PreviousMouseState.LeftButton == ButtonState.Pressed)
            {
                angle += (PreviousMouseState.X - CurrentMouseState.X) / 100.0f;
                angle2 += (PreviousMouseState.Y - CurrentMouseState.Y) / 100.0f;
            }

            if ((CurrentMouseState.RightButton == ButtonState.Pressed) && PreviousMouseState.RightButton == ButtonState.Pressed)
            {
                angle += (PreviousMouseState.X - CurrentMouseState.X) / 100.0f;
                angle2 += (PreviousMouseState.Y - CurrentMouseState.Y) / 100.0f;
            }

            PreviousMouseState = Mouse.GetState();

            if (Keyboard.GetState().IsKeyDown(Keys.D1)) currentTechnique = 0;
            if (Keyboard.GetState().IsKeyDown(Keys.D2)) currentTechnique = 1;
            if (Keyboard.GetState().IsKeyDown(Keys.D3)) currentTechnique = 2;


            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            RasterizerState rasterizerState = new RasterizerState();
            rasterizerState.CullMode = CullMode.None;
            GraphicsDevice.RasterizerState = rasterizerState;
            skybox.Draw(view, projection, cameraPosition);

            _spriteBatch.Begin();
            _spriteBatch.DrawString(font, "angle:" + angle, Vector2.UnitX * 12 +
            Vector2.UnitY * 12, Color.White);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
