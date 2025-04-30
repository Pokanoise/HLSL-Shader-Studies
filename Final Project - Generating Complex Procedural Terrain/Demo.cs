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
    public class Demo : Game
    {
        private readonly GraphicsDeviceManager _graphics;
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

        // *** ADD Skybox *** 


        // *** ADD Other Variables ***






        SpriteFont font;

        public Demo()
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
                float zoomSpeed = 0.5f;
                distance += (PreviousMouseState.Y - CurrentMouseState.Y) * zoomSpeed;
                distance = MathHelper.Clamp(distance, 300.0f, 5000.0f);
            }

            if ((Mouse.GetState().MiddleButton == XNAButtonState.Pressed) && PreviousMouseState.MiddleButton == XNAButtonState.Pressed)
            {
                offset.X += (PreviousMouseState.X - CurrentMouseState.X) * 0.01f;
                offset.Y -= (PreviousMouseState.Y - CurrentMouseState.Y) * 0.01f;
            }

            //  *** Add Demo Logic here *** 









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

            // Add Drawing Logic Here
           

            base.Draw(gameTime);
        }

        // Add other methods here



        float CalculateCameraAngle()
        {
            return MathHelper.ToDegrees((float)Math.Atan2(cameraPosition.Z, cameraPosition.X));
        }
    }
}
