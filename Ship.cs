using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows;

namespace Physics
{
    internal class Ship
    {
        //private int mLeft, mTop;
        private Vector mPosition;
        private int mSpeed;
        private float mAngle;
        private Bitmap mImage;

        public Ship(int X, int Y)
        {
            mSpeed = 5;
            mPosition = new Vector(X, Y);
            mAngle = 0;
            mImage = Resource1.PlayerShip;
        }

        public float Angle
        {
            get { return mAngle; }
            set { mAngle = value; }
        }

        public void Draw(Graphics g)
        {
            // Save the current state of the graphics object
            GraphicsState state = g.Save();

            // Calculate the center of the image
            float centerX = (float)mPosition.X + mImage.Width / 2f;
            float centerY = (float)mPosition.Y + mImage.Height / 2f;

            // Apply rotation around the center of the image
            g.TranslateTransform(centerX, centerY);
            g.RotateTransform(mAngle);
            g.TranslateTransform(-mImage.Width / 2f, -mImage.Height / 2f);

            // Draw the image at the origin (after transformation)
            g.DrawImage(mImage, 0, 0);

            // Restore the graphics state
            g.Restore(state);
        }

    }
}
