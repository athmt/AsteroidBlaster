using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace AsteroidBlaster
{
    //*************************************************************
    //Enums
    //*************************************************************
    public enum AsteroidTypes {Large, Medium, Small, LargeSaucer, SmallSaucer };
    internal class Asteroid
    {
        //*************************************************************
        //Fields
        //*************************************************************
        private Image mAsteroid;
        private Random mRandom = new Random();  //randomizer for asteroid construction
        AsteroidTypes AsteroidType;
        private int mOrientation;
        private double mSpeed;
        private int mSize;

        protected double X;
        protected double Y;

        //*************************************************************
        //Constructors
        //*************************************************************
        public Asteroid(double Top, double Left, int Orientation, double Speed, AsteroidTypes Type)
        {
            X = Top;
            Y = Left;
            mOrientation = Orientation;
            mSpeed = Speed;
            AsteroidType = Type;
        }

        public Asteroid(int Speed,  AsteroidTypes Type)
        {
            mSpeed = Speed;
            AsteroidType = Type;
            if(Type == AsteroidTypes.Large)
            {
                X = mRandom.Next(3, 1136);
                Y = mRandom.Next(3, 612); 
                X = mRandom.Next(3, 1136);
                X = mRandom.Next(3, 1136);
                X = mRandom.Next(3, 1136);
                X = mRandom.Next(3, 1136);
                Y = mRandom.Next(3, 612);
                Y = mRandom.Next(3, 612);
                Y = mRandom.Next(3, 612);
                Y = mRandom.Next(3, 612);
            }
            if(Type == AsteroidTypes.Medium)
            {
                X = mRandom.Next(3, 1161);
                Y = mRandom.Next(3, 637); 
                X = mRandom.Next(3, 1136);
                X = mRandom.Next(3, 1136);
                X = mRandom.Next(3, 1136);
                Y = mRandom.Next(3, 612);
                Y = mRandom.Next(3, 612);
                Y = mRandom.Next(3, 612);
                Y = mRandom.Next(3, 612);
            }
            if (Type == AsteroidTypes.Small)
            {
                X = mRandom.Next(3, 1186);
                Y = mRandom.Next(3, 662); 
                X = mRandom.Next(3, 1136);
                X = mRandom.Next(3, 1136);
                X = mRandom.Next(3, 1136);
                X = mRandom.Next(3, 1136);
                Y = mRandom.Next(3, 612); 
                X = mRandom.Next(3, 1136);
                X = mRandom.Next(3, 1136);
                Y = mRandom.Next(3, 612);
                Y = mRandom.Next(3, 612);
                Y = mRandom.Next(3, 612);
                Y = mRandom.Next(3, 612);
                Y = mRandom.Next(3, 612);
            }
            mOrientation = mRandom.Next(0, 7);

        }

        //*************************************************************
        //Properties
        //*************************************************************
        public virtual Rectangle GetBounds()
        {
            //return the rectangle of the player
            return new Rectangle((int)X, (int)Y, mSize, mSize);
        }
        public bool CheckCollision(Rectangle Object)
        {
            return this.GetBounds().IntersectsWith(Object);
        }

        public AsteroidTypes Type
        {
            get { return AsteroidType; }
        }

        public void Break(List<Asteroid> asteroidsList)
        {
            if (AsteroidType == AsteroidTypes.Small) //If Asteroid is small cancel the recurssion
                return; //Base Case


            AsteroidTypes nextType = AsteroidTypes.Medium; //If asteroid isnt small by default assume asteroid is large and set the nexttype to medium
            int nextSize = 75;

            if (AsteroidType == AsteroidTypes.Medium)  //if the asteroid is medium just make small ones
            {
                nextType = AsteroidTypes.Small;
                nextSize = 50;
            }

            // Break into 2–3 smaller asteroids
            int numFragments = 2;
            for (int i = 0; i < numFragments; i++)
            {
                int newOrientation = mRandom.Next(0, 8);

                Asteroid fragment = new Asteroid(this.X, this.Y, newOrientation, mSpeed, nextType);
                asteroidsList.Add(fragment);
            }
        }

        public void Move()
        {
            double VecSpeed = mSpeed/Math.Sqrt(2);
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

        public void WrapAroundScreen(int screenWidth, int screenHeight)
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

        //*************************************************************
        //Methods
        //*************************************************************
        public void Draw(Graphics g)
        {
            if (AsteroidType == AsteroidTypes.Small)
            {
                mAsteroid = new Bitmap(Resource1.SmallRock);
                mSize = 50;
            }
            if (AsteroidType == AsteroidTypes.Large)
            {
                mAsteroid = new Bitmap(Resource1.BigRock);
                mSize = 100;
            }
            if (AsteroidType == AsteroidTypes.Medium)
            {
                mAsteroid = new Bitmap(Resource1.MedRock);
                mSize = 75;
            }


            g.DrawImage(mAsteroid, (int)X,(int)Y, mSize, mSize);


        }


    }
}
