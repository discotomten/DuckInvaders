using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SharpDX.XAudio2;

namespace DuckInvaders
{
    public class Resolution
    {
        public static int VirtualWidth { get; private set; }
        public static int VirtualHeight { get; private set; }

        private static Viewport _viewport;
        private static Matrix _scaleMatrix;

        public static void Init(GraphicsDevice device, int virtualWidth, int virtualHeight)
        {
            VirtualWidth = virtualWidth;
            VirtualHeight = virtualHeight;
            CalculateViewPort(device);
        }

        public static void CalculateViewPort(GraphicsDevice device)
        {
            float targetAspect = (float)VirtualWidth / VirtualHeight;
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
                device.PresentationParameters.BackBufferWidth / 2 - width / 2,
                device.PresentationParameters.BackBufferHeight / 2 - height / 2,
                width,
                height
            );
            _scaleMatrix = Matrix.CreateScale(
                (float)_viewport.Width / VirtualWidth,
                (float)_viewport.Height / VirtualHeight,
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
