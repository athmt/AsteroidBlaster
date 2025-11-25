using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AsteroidBlaster
{
    internal class ScoreMultiplier
    {
        //fields
        private double X;
        private double Y;

        private Random mRandom = new Random();
        private int mSize = 30;

        private Image mScoreMultiplier = new Bitmap(Resource1.ScoreMultiplier);

        //Constructor wit ultra shuffle
        public ScoreMultiplier()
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

        //methods aand properties
        public Rectangle GetBounds()
        {
            return new Rectangle((int)X, (int)Y, mSize, mSize);
        }
        public bool CheckCollision(Rectangle Object)
        {
            return this.GetBounds().IntersectsWith(Object);
        }

        public void Draw(Graphics g)
        {
            g.DrawImage(mScoreMultiplier, (int)X, (int)Y, mSize, mSize);
        }
    }
}
