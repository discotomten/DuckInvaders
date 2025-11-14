using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SharpDX.XAudio2;

namespace DuckInvaders.Content
{
    public class Resolution
    {
        private static int _virtualWidth;
        private static int _virtualHeight;

        private static Viewport _viewport;
        private static Matrix _scaleMatrix;

        public static void Init(GraphicsDevice device, int virtualWidth, int virtualHeight)
        {
            _virtualWidth = virtualWidth;
            _virtualHeight = virtualHeight;
            CalculateViewPort(device);
        }

        public static void CalculateViewPort(GraphicsDevice device)
        {
            float targetAspect = (float)_virtualWidth / _virtualHeight;
            float windowAspect = (float)device.PresentationParameters.BackBufferWidth
                / device.PresentationParameters.BackBufferHeight;
            int width, height;
            if (windowAspect > targetAspect)
            {
                height = device.PresentationParameters.BackBufferHeight;
                width = (int)(height * targetAspect);
            }
            else
            {
                width = device.PresentationParameters.BackBufferWidth;
                height = (int)(width / targetAspect);
            }

            _viewport = new Viewport(
                (device.PresentationParameters.BackBufferWidth / 2) - (width / 2),
                (device.PresentationParameters.BackBufferHeight / 2) - (height / 2),
                width,
                height
            );
            _scaleMatrix = Matrix.CreateScale(
                (float)_viewport.Width / _virtualWidth,
                (float)_viewport.Height / _virtualHeight,
                1f
            );
        }
        public static Matrix GetScaleMatrix() => _scaleMatrix;
        public static void Apply(GraphicsDevice device)
        {
            device.Viewport = _viewport;
        }
    }
}
