using System;
using System.Drawing;
using System.Security.Policy;
using System.Windows.Forms;

namespace AsteroidBlaster
{
    internal class Player
    {
        //*************************************************************
        //Fields
        //*************************************************************
        private Image mPlayerSprite = new Bitmap(Resource1.PlayerShip1);
        private double X, Y;
        private int mSize;
        private double VelocityX = 0, VelocityY = 0;
        private double Acceleration = 0.4;
        private double MaxSpeed = 10;
        private double Damping = 0.96;
        private int mOrientation = 0; // 0-7
        private Random mRandom = new Random();

        //*************************************************************
        //Constructors
        //*************************************************************
        public Player(double Top, double Left, int Size, double Speed)
        {
            X = Left;
            Y = Top;
            MaxSpeed = Speed;
            mSize = Size;
        }

        //*************************************************************
        //Properties
        //*************************************************************
        public Rectangle GetBounds()
        {
            return new Rectangle((int)X, (int)Y, mSize, mSize);
        }

        public Image GetPlayerSprite
        {
            get { return mPlayerSprite; }
            set { mPlayerSprite = value; }
        }

        public double GetXPos
        {
            get { return X; }
            set { X = value; }
        }

        public double GetYPos
        {
            get { return Y; }
            set { Y = value; }
        }

        public int GetOrientation
        {
            get { return mOrientation; }
            set { mOrientation = value; }
        }

        //*************************************************************
        //Methods
        //*************************************************************

        //All Movment and and direction + orientation
        public void Up() 
        {
            mOrientation = 0;
            mSize = 50;
            mPlayerSprite = new Bitmap(Resource1.PlayerShip);
            VelocityY -= Acceleration;
        }

        public void Right()
        {
            mOrientation = 1;
            mSize = 50;
            mPlayerSprite = new Bitmap(Resource1.PlayerShip);
            mPlayerSprite.RotateFlip(RotateFlipType.Rotate90FlipNone);
            VelocityX += Acceleration;
        }

        public void Down()
        {
            mOrientation = 2;
            mSize = 50;
            mPlayerSprite = new Bitmap(Resource1.PlayerShip);
            mPlayerSprite.RotateFlip(RotateFlipType.Rotate180FlipNone);
            VelocityY += Acceleration;
        }

        public void Left()
        {
            mOrientation = 3;
            mSize = 50;
            mPlayerSprite = new Bitmap(Resource1.PlayerShip);
            mPlayerSprite.RotateFlip(RotateFlipType.Rotate270FlipNone);
            VelocityX -= Acceleration;
        }

        public void UpRight()
        {
            mOrientation = 4;
            mSize = 45;
            mPlayerSprite = new Bitmap(Resource1.PlayerShip1);
            VelocityY -= Acceleration / Math.Sqrt(2);
            VelocityX += Acceleration / Math.Sqrt(2);
        }

        public void DownRight()
        {
            mOrientation = 5;
            mSize = 45;
            mPlayerSprite = new Bitmap(Resource1.PlayerShip1);
            mPlayerSprite.RotateFlip(RotateFlipType.Rotate90FlipNone);
            VelocityY += Acceleration / Math.Sqrt(2);
            VelocityX += Acceleration / Math.Sqrt(2);
        }

        public void DownLeft()
        {
            mOrientation = 6;
            mSize = 45;
            mPlayerSprite = new Bitmap(Resource1.PlayerShip1);
            mPlayerSprite.RotateFlip(RotateFlipType.Rotate180FlipNone);
            VelocityY += Acceleration / Math.Sqrt(2);
            VelocityX -= Acceleration / Math.Sqrt(2);
        }

        public void UpLeft()
        {
            mOrientation = 7;
            mSize = 45;
            mPlayerSprite = new Bitmap(Resource1.PlayerShip1);
            mPlayerSprite.RotateFlip(RotateFlipType.Rotate270FlipNone);
            VelocityY -= Acceleration / Math.Sqrt(2);
            VelocityX -= Acceleration / Math.Sqrt(2);
        }

        //Does the thrusting
        public void ThrustFeature()
        {
            // Clamp max speed
            double speed = Math.Sqrt(VelocityX * VelocityX + VelocityY * VelocityY); //This calculates the total speed magnitude of the velocity vector using the Pythagorean theorem:
            if (speed > MaxSpeed) //This limits the speed to MaxSpeed.
            {
                VelocityX = (VelocityX / speed) * MaxSpeed;
                VelocityY = (VelocityY / speed) * MaxSpeed;
            }

            X += VelocityX; //This moves the ship based on current velocity.
            Y += VelocityY;

            VelocityX *= Damping; //if no new thrust is added, the ship will slow down to 0, because it is dampenning the magintude of the 
            VelocityY *= Damping;
        }

        public void Warp() //Random Teleport
        {
            X = mRandom.Next(3, 1241);
            Y = mRandom.Next(3, 717);
        }

        public void WrapAroundScreen(int screenWidth, int screenHeight) //Wraps around the screen, so if player goes off bounds they teleport
        {
            if (X < 0)
                X = screenWidth;
            else if (X > screenWidth)
                X = 0;

            if (Y < 0)
                Y = screenHeight;
            else if (Y > screenHeight)
                Y = 0;
        }

        //Drawing method
        public void Draw(Graphics g)
        {
            g.DrawImage(mPlayerSprite, (int)X, (int)Y, mSize, mSize);
        }
    }
}