using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using CPI411.SimpleEngine;


namespace Cellular_Shading_for_Organic_Topology
{
    public class Demo : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        // *** Matrices *** \\
        Matrix world = Matrix.Identity;
        Matrix view = Matrix.CreateLookAt(new Vector3(1, 0, 25), new Vector3(), new Vector3(0, 1, 0));
        Matrix projection = Matrix.CreatePerspectiveFieldOfView(MathHelper.ToRadians(90), 1.33f, 0.1f, 50000);

        Vector3 cameraPosition = new Vector3(1, 1, 1);
        Vector3 cameraTarget = new Vector3(0, 0, 0);

        float angle, angle2;
        float distance = 1000;
        Vector3 offset;


        MouseState PreviousMouseState;

        public Demo()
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

        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            MouseState CurrentMouseState = Mouse.GetState();

            // Camera transformations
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
                float zoomSpeed = 0.1f;
                distance += (PreviousMouseState.Y - CurrentMouseState.Y) * zoomSpeed;
                distance = MathHelper.Clamp(distance, 3.0f, 50.0f);
            }

            if ((Mouse.GetState().MiddleButton == ButtonState.Pressed) && PreviousMouseState.MiddleButton == ButtonState.Pressed)
            {
                offset.X += (PreviousMouseState.X - CurrentMouseState.X) * 0.01f;
                offset.Y -= (PreviousMouseState.Y - CurrentMouseState.Y) * 0.01f;
            }

            PreviousMouseState = Mouse.GetState();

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

            _graphics.GraphicsDevice.RasterizerState = originalRasterizerState;


            base.Draw(gameTime);
        }
    }
}
