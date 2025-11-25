using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AsteroidBlaster
{
    internal class Bullet
    {
        //Fields
        private Image mBullet;

        private string mOwner;

        private double X;
        private double Y;

        private int mSize;
        private double mSpeed;
        private int mOrientation = 0; //0 = Up, 1 = Right, 2 = Down, 3 = Left, 4 = UpRight, 5 = DownRight, 6 = DownLeft, 7 = UpLeft

        //Constructors
        public Bullet(double Top, double Left, double Speed, int Size, int Orientation, string Owner) 
        {
            X = Left;
            Y = Top;
            mSpeed = Speed;
            mSize = Size;
            mOrientation = Orientation;

            if(Owner == "Human")
            {
                mBullet = new Bitmap(Resource1.Bullet);
            }

            if (Owner == "Alien")
            {
                mBullet = new Bitmap(Resource1.Bullet1);
            }
        }

        //Methods
        public Rectangle GetBounds()
        {
            return new Rectangle((int)X, (int)Y, mSize, mSize);
        }

        public bool CheckCollision(Rectangle Object)
        {
            return this.GetBounds().IntersectsWith(Object);
        }


        public string Owner
        {
            get { return mOwner; }
        }

        //Movement using vectors
        public void Move()
        {
            double VecSpeed = mSpeed / Math.Sqrt(2); //This does the vector calulcation of a right triangle hypotenuse length to get equal speeds all directions
            if (mOrientation == 0)
                Y -= VecSpeed;
            if (mOrientation == 1)
                X += VecSpeed;
            if (mOrientation == 2)
                Y += VecSpeed;
            if (mOrientation == 3)
                X -= VecSpeed;
            if (mOrientation == 4)
            {
                Y -= VecSpeed;
                X += VecSpeed;
            }
            if (mOrientation == 5)
            {
                Y += VecSpeed;
                X += VecSpeed;
            }
            if (mOrientation == 6)
            {
                Y += VecSpeed;
                X -= VecSpeed;
            }
            if (mOrientation == 7)
            {
                Y -= VecSpeed;
                X -= VecSpeed;
            }
        }
        
        public void Draw(Graphics g)
        {
            g.DrawImage(mBullet, (int)X, (int)Y, mSize, mSize);

        }
    }
}
