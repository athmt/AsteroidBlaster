using System;
using System.Drawing;
using System.Windows.Forms;

namespace AsteroidBlaster
{
    //*************************************************************
    //Enums
    //*************************************************************

    internal class Saucer : Asteroid
    {
        //*************************************************************
        //Fields
        //*************************************************************
        private static readonly Random mRandom = new Random();
        private AsteroidTypes saucerType;
        private Image saucerImage;
        private int mWidth;
        private int mHeight;
        private double mSpeed;
        private int mOrientation;

        //*************************************************************
        //Constructors
        //*************************************************************
        public Saucer(double Top, double Left, int Orientation, double Speed, AsteroidTypes Type) : base(Top, Left, Orientation, Speed, Type)
        {
            mSpeed = Speed;
            X = Left;
            Y = Top;
            mOrientation = Orientation;
            saucerType = Type;
            LoadSaucerImage();
        }

        public Saucer(int Speed, AsteroidTypes Type) : base(Speed, Type) 
        {
            mSpeed = Speed;
            saucerType = Type;
            LoadSaucerImage();
            if(Type == AsteroidTypes.LargeSaucer)
            {
                //Ultra Randomizer
                X = mRandom.Next(3, 1161);
                Y = mRandom.Next(3, 577);
                X = mRandom.Next(3, 1161);
                X = mRandom.Next(3, 1161);
                X = mRandom.Next(3, 1161);
                X = mRandom.Next(3, 1161);
                X = mRandom.Next(3, 1161);
                Y = mRandom.Next(3, 577);
                Y = mRandom.Next(3, 577);
                Y = mRandom.Next(3, 577);
                Y = mRandom.Next(3, 577);
                Y = mRandom.Next(3, 577);
            }
            if(Type == AsteroidTypes.SmallSaucer)
            {
                X = mRandom.Next(3, 1206);
                Y = mRandom.Next(3, 682);
                X = mRandom.Next(3, 1206);
                X = mRandom.Next(3, 1206);
                X = mRandom.Next(3, 1206);
                X = mRandom.Next(3, 1206);
                X = mRandom.Next(3, 1206);
                Y = mRandom.Next(3, 682);
                Y = mRandom.Next(3, 682);
                Y = mRandom.Next(3, 682);
                Y = mRandom.Next(3, 682);
                Y = mRandom.Next(3, 682);
            }
            mOrientation = mRandom.Next(0, 7);
        }

        //*************************************************************
        //Methods
        //*************************************************************
        private void LoadSaucerImage()
        {
            if (saucerType == AsteroidTypes.LargeSaucer)
            {
                saucerImage = new Bitmap(Resource1.SaucerLarge);
                mWidth = 80;
                mHeight = 40;
            }
            if(saucerType == AsteroidTypes.SmallSaucer)
            {
                saucerImage = new Bitmap(Resource1.SaucerSmall); 
                mWidth = 35;
                mHeight = 25;
            }
        }

        public int GetOrientation
        {
            get { return mOrientation; }
            set { mOrientation = value; }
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

        //*************************************************************
        //Properties
        //*************************************************************
        public new void Draw(Graphics g)
        {
            g.DrawImage(saucerImage, (int)X, (int)Y, mWidth, mHeight);
        }

        public override Rectangle GetBounds()
        {
            return new Rectangle((int)X, (int)Y, mWidth, mHeight);
        }

    }
}
