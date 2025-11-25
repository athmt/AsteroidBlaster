using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

//Atharv Patel
//6/13/2025
//Asteroid Blaster Game

namespace AsteroidBlaster
{

    public partial class Form1 : Form
    {
        List<Asteroid> Asteroids = new List<Asteroid>();
        List<Bullet> Bullets = new List<Bullet>();
        List<Bullet> SaucerBullets = new List<Bullet>();
        List<Saucer> Saucers = new List<Saucer>();
        List<ScoreMultiplier> ScoreMultipliers = new List<ScoreMultiplier>();


        Player Player1;
        Menu Menu;

        string Output;

        int BulletSpeed = 20;
        int BulletSize = 10;
        int PlayerSize = 45;
        int PlayerSpeed = 10;

        bool Up;
        bool Right;
        bool Down;
        bool Left;
        bool Warp;
        int NumOfScoreMultipliers = 0;
        bool scoreMultiplierSpawned = false;
        bool scoreMultiplierUsed = false;
        int scoreMultiplierTimer = 0;

        int Level;

        int bgTimer;
        int Timer;
        int CoolDown;
        int Lives;
        int Score;
        int nextExtraLifeScore;  //Keep track of the next score milestone for an extra life

        //Blink control variables for intro menu buttons
        private int blinkCounter;
        private bool blinkOn = true;


        public Form1()
        {

            this.Width = 1241;
            this.Height = 717;
            InitializeComponent();
            tmrMenu.Enabled = true;
            Menu = new Menu(MenuStates.Intro);

            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        private void tmrGame_Tick(object sender, EventArgs e)
        {

            if(Timer % 20 == 0)
            {
                CoolDown--;
            }
            Timer++;


            //all game logic goes here
            if (CoolDown <= 0)
            {
                CoolDown = 0;
            }
            
            if(CoolDown == 0 && Warp)
            {
                Player1.Warp();
                CoolDown = 20;
                Warp = false;
            }


            //Player Movement
            if (Up && Right)
                Player1.UpRight();
            else if (Down && Right)
                Player1.DownRight();
            else if (Down && Left)
                Player1.DownLeft();
            else if (Up && Left)
                Player1.UpLeft();
            else if (Up)
                Player1.Up();
            else if (Right)
                Player1.Right();
            else if (Down)
                Player1.Down();
            else if (Left)
                Player1.Left();

            Player1.ThrustFeature();

            //Bullet Movement and Collision When Out of form
            for (int i = Bullets.Count - 1; i >= 0; i--)
            {
                Bullets[i].Move();

                if (!Bullets[i].CheckCollision(ClientRectangle))
                {
                    Bullets.RemoveAt(i);
                }
            }

            //Saucer Bullet Movement and Collision When Out of form
            for (int i = SaucerBullets.Count - 1; i >= 0; i--)
            {
                SaucerBullets[i].Move();

                if (!SaucerBullets[i].CheckCollision(ClientRectangle))
                {
                    SaucerBullets.RemoveAt(i);
                }
            }

            //Asteroid Movement and Wrapping around screen
            for (int i = 0; i < Asteroids.Count; i++)
            {
                Asteroids[i].Move();
                Asteroids[i].WrapAroundScreen(this.ClientSize.Width, this.ClientSize.Height);
            }

            //Saucer Movement and Wrapping around screen
            for (int i = 0; i < Saucers.Count; i++)
            {
                Saucers[i].Move();
                Saucers[i].WrapAroundScreen(this.ClientSize.Width, this.ClientSize.Height);
            }

            //Bullet Collision and Points Calculation
            for (int i = Bullets.Count - 1; i >= 0; i--)
            {
                bool bulletRemoved = false; //Track if bullet was removed

                //Check collision with Asteroids
                for (int j = Asteroids.Count - 1; j >= 0; j--)
                {
                    if (Bullets[i].CheckCollision(Asteroids[j].GetBounds()))
                    {

                        if (Asteroids[j].Type == AsteroidTypes.Large)
                        {
                                
                            UpdateScore(20);
                        }
                        else if (Asteroids[j].Type == AsteroidTypes.Medium)
                        {
                            UpdateScore(50);
                        }
                        else if (Asteroids[j].Type == AsteroidTypes.Small)
                        {
                            UpdateScore(100);
                        }
                       
                        

                        Asteroid BreakAsteroid = Asteroids[j];

                        Bullets.RemoveAt(i);
                        bulletRemoved = true;  //Bullet is removed
                        Asteroids.RemoveAt(j);
                        BreakAsteroid.Break(Asteroids);

                        break; // Exit asteroid loop because bullet is gone
                    }
                }

                //Only check saucers if bullet still exists
                if (!bulletRemoved)
                {
                    //Check collision with Saucers
                    for (int k = Saucers.Count - 1; k >= 0; k--)
                    {
                        if (Bullets[i].CheckCollision(Saucers[k].GetBounds()))
                        {
                            if (Saucers[k].Type == AsteroidTypes.LargeSaucer)
                            {
                                UpdateScore(200);
                            }
                            else if (Saucers[k].Type == AsteroidTypes.SmallSaucer)
                            {
                                UpdateScore(1000);
                            }

                            Bullets.RemoveAt(i);
                            Saucers.RemoveAt(k);

                            break; //Exit saucer loop because bullet is gone
                        }
                    }
                }
            }


            //Saucer Bullets and Asteroids + Saucers
            for (int i = SaucerBullets.Count - 1; i >= 0; i--)
            {
                bool bulletRemoved = false; //Track if bullet was removed

                //Check collision with Asteroids
                for (int j = Asteroids.Count - 1; j >= 0; j--)
                {
                    if (SaucerBullets[i].CheckCollision(Asteroids[j].GetBounds()))
                    {

                        Asteroid BreakAsteroid = Asteroids[j];

                        SaucerBullets.RemoveAt(i);
                        bulletRemoved = true;  //Bullet is removed
                        Asteroids.RemoveAt(j);
                        BreakAsteroid.Break(Asteroids);

                        break; // Exit asteroid loop because bullet is gone
                    }
                }

                //Only check saucers if bullet still exists
                if (!bulletRemoved)
                {
                    //Check collision with Saucers
                    for (int k = Saucers.Count - 1; k >= 0; k--)
                    {
                        if (SaucerBullets[i].CheckCollision(Saucers[k].GetBounds()))
                        {
                            SaucerBullets.RemoveAt(i);
                            Saucers.RemoveAt(k);

                            break; //Exit saucer loop because bullet is gone
                        }
                    }
                }
            }


            //Saucer Collisions with saucers
            // Find saucers that collide and mark for removal
            bool[] toRemove = new bool[Saucers.Count];

            for (int i = 0; i < Saucers.Count; i++)
            {
                for (int j = i + 1; j < Saucers.Count; j++)
                {
                    if (!toRemove[i] && !toRemove[j]) // Only check if both not already removed
                    {
                        Rectangle boundsforI = Saucers[i].GetBounds();
                        Rectangle boundsforJ = Saucers[j].GetBounds();

                        if (boundsforI.IntersectsWith(boundsforJ))
                        {
                            toRemove[i] = true;
                            toRemove[j] = true;
                        }
                    }
                }
            }

            //Remove from the end to avoid index shift issues
            for (int k = Saucers.Count - 1; k >= 0; k--)
            {
                if (toRemove[k])
                {
                    Saucers.RemoveAt(k);
                }
            }

            //Check collisions between Saucers and Asteroids
            for (int i = Saucers.Count - 1; i >= 0; i--)
            {
                for (int j = Asteroids.Count - 1; j >= 0; j--)
                {
                    if (Saucers[i].CheckCollision(Asteroids[j].GetBounds()))
                    {
                        //Remove both on collision (you can customize what happens)
                        Saucers.RemoveAt(i);
                        Asteroids.RemoveAt(j);
                       

                        //Break inner loop since this saucer is gone
                        break;
                    }
                }
            }
            //Score Multiplier Collisions
            for (int i = ScoreMultipliers.Count - 1; i >= 0; i--)
            {
                if (ScoreMultipliers[i].CheckCollision(Player1.GetBounds()))
                {
                    NumOfScoreMultipliers++;
                    ScoreMultipliers.RemoveAt(i);

                    scoreMultiplierSpawned = false;
                    scoreMultiplierUsed = true;
                }
            }

            //Spawner

            //Asteroid Level
            if (Level == 1)
            {
                if (Timer % 100 == 0)
                {
                    RandMedAst();
                }

                // Only spawn 1 multiplier in the entire game
                if (!scoreMultiplierSpawned && !scoreMultiplierUsed)
                {
                    RandScoreMultiplier();
                    scoreMultiplierSpawned = true;
                    scoreMultiplierTimer = 0;
                }

                if (Timer % 125 == 0)
                {
                    RandSmallAst();
                }

                if (Timer % 175 == 0)
                {
                    RandLargeAst();
                }

                //Despawn multiplier if not collected after 500 ticks
                if (scoreMultiplierSpawned)
                {
                    scoreMultiplierTimer++;
                    if (scoreMultiplierTimer >= 500 && ScoreMultipliers.Count > 0)
                    {
                        ScoreMultipliers.Clear();
                        scoreMultiplierSpawned = false;
                        scoreMultiplierUsed = true;
                    }
                }

                //Next Level after score of 10k
                if (Score >= 10000)
                {
                    Level++;
                    Asteroids.Clear();
                    ScoreMultipliers.Clear(); // Just in case
                }
            }

            //Saucer Level
            if (Level == 2)
            {
                if (Timer % 50 == 0)
                {
                    RandLargeSaucer();
                    SpawnSaucerBullet(80, 40);
                }
                if (Timer % 100 == 0)
                {
                    RandSmallSaucer();
                    SpawnSaucerBullet(35, 25);
                }

                if (Score >= 50000)
                {
                    Level++;
                    Saucers.Clear();
                }
            }

            //Chaos Level, everything spawns, and as time passes, everything spawns at a faster rate
            if (Level == 3)
            {
                int Difficulter = 0; //Makes things spawn at a faster rate

                if(Timer % 500 == 0)
                {
                    Difficulter--; 
                }
                if (Timer % 50 - Difficulter == 0)
                {
                    RandLargeAst();
                }
                if(Timer % 75 == 0)
                {
                    RandLargeSaucer();
                }
                if (Timer % 100 - Difficulter == 0)
                {
                    RandMedAst();
                }
                if (Timer % 100 == 0)
                {
                    RandSmallSaucer();
                }
                if (Timer % 75 - Difficulter == 0)
                {
                    RandSmallAst();
                }
            }


            //Player Wrapping
            Player1.WrapAroundScreen(ClientSize.Width, ClientSize.Height);

            //Game Stats Display and Updates
            UpdateLives();
            Output = $"Level: {Level}\nPoints: {Score}\nLives: {Lives}\nWarp: {CoolDown}";
            lblOutput.Text = Output;
            this.Refresh(); //to call OnPaint to draw everthing
        }

        //Spawns Random Objects
        public void RandSmallAst()
        {
            Asteroid Asteroid = new Asteroid(10, AsteroidTypes.Small);
            Asteroids.Add(Asteroid);
        }
        public void RandMedAst()
        {
            Asteroid Asteroid = new Asteroid(7, AsteroidTypes.Medium);
            Asteroids.Add(Asteroid);
        }
        public void RandLargeAst()
        {
            Asteroid Asteroid = new Asteroid(5, AsteroidTypes.Large);
            Asteroids.Add(Asteroid);
        }

        public void RandLargeSaucer()
        {
            Saucer Saucer = new Saucer(5, AsteroidTypes.LargeSaucer);

            Saucers.Add(Saucer);
            SpawnSaucerBullet(80, 40);

        }
        public void RandSmallSaucer()
        {
            Saucer Saucer = new Saucer(10, AsteroidTypes.SmallSaucer);

            Saucers.Add(Saucer);
            SpawnSaucerBullet(35, 25);


        }

        public void RandScoreMultiplier()
        {
            ScoreMultiplier S = new ScoreMultiplier();

            ScoreMultipliers.Add(S);
        }

        //Spawn Saucer Bullets, had to hard code because saucers were killing themselves off of bulelt spawn
        public void SpawnSaucerBullet(int SaucerWidth, int SaucerHeight)
        {
            if (Saucers.Count > 0)
            {
                Random rand = new Random();
                Saucer s = Saucers[rand.Next(Saucers.Count)];

                double bulletX = s.GetXPos + SaucerWidth / 2 - BulletSize / 2;
                double bulletY = s.GetYPos + SaucerHeight / 2 - BulletSize / 2;

                int spacing = 25; // how far to shift the bullet away from the saucer to prevent instant collision

                if (s.GetOrientation == 0)
                    bulletY -= spacing;
                if (s.GetOrientation == 1)
                    bulletX += spacing;
                if (s.GetOrientation == 2)
                    bulletY += spacing;
                if (s.GetOrientation == 3)
                    bulletX -= spacing;
                if (s.GetOrientation == 4)
                {
                    bulletY -= spacing;
                    bulletX += spacing;
                }
                if (s.GetOrientation == 5)
                {
                    bulletY += spacing;
                    bulletX += spacing;
                }
                if (s.GetOrientation == 6)
                {
                    bulletY += spacing;
                    bulletX -= spacing;
                }
                if (s.GetOrientation == 7)
                {
                    bulletY -= spacing;
                    bulletX -= spacing;
                }

                Bullet bullet = new Bullet(bulletY, bulletX, BulletSpeed, BulletSize, s.GetOrientation, "Alien");

                // Final safety: don't add it if it still overlaps its own saucer
                if (!bullet.CheckCollision(s.GetBounds()))
                {
                    SaucerBullets.Add(bullet);
                }
            }
        }

        //Painting
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            //draw all objects here
            if (Player1 != null)
                Player1.Draw(e.Graphics);

            foreach (Bullet Bullet in Bullets)
            {
                Bullet.Draw(e.Graphics);
            }

            foreach (Bullet Bullet in SaucerBullets)
            {
                Bullet.Draw(e.Graphics);
            }

            foreach (ScoreMultiplier S in ScoreMultipliers)
            {
                S.Draw(e.Graphics);
            }

            foreach (Asteroid Asteroid in Asteroids)
            {
                Asteroid.Draw(e.Graphics);
            }

            foreach (Saucer saucer in Saucers)
            {
                saucer.Draw(e.Graphics);
            }
        }

        //KeyDown
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {

            e.Handled = true;
            e.SuppressKeyPress = true;
            if (e.KeyCode == Keys.W)
                Up = true;
            if (e.KeyCode == Keys.A)
                Left = true;
            if (e.KeyCode == Keys.D)
                Right = true;
            if (e.KeyCode == Keys.S)
                Down = true;
            if(CoolDown == 0)
            {
                if (e.KeyCode == Keys.Q)
                {
                    Warp = true;
                }
            }

        }

        //KeyUp
        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W)
                Up = false;
            if (e.KeyCode == Keys.A)
                Left = false;
            if (e.KeyCode == Keys.D)
                Right = false;
            if (e.KeyCode == Keys.S)
                Down = false;
            if (e.KeyCode == Keys.Q)
            {
                Warp = false;
                if(CoolDown == 0)
                {
                    CoolDown = 20;
                }
            }

        }

        //Shoot bullets
        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            int X = e.X;
            int Y = e.Y;
            if (Menu.GetMenu == MenuStates.Game)
            {//Direction the bullets will travel
                if (Player1.GetOrientation == 0)
                {
                    Bullet Bullet = new Bullet(Player1.GetYPos, Player1.GetXPos + 18, BulletSpeed, BulletSize, Player1.GetOrientation, "Human");
                    Bullets.Add(Bullet);
                }
                if (Player1.GetOrientation == 1)
                {
                    Bullet Bullet = new Bullet(Player1.GetYPos + 18, Player1.GetXPos + 50, BulletSpeed, BulletSize, Player1.GetOrientation, "Human");
                    Bullets.Add(Bullet);
                }
                if (Player1.GetOrientation == 2)
                {
                    Bullet Bullet = new Bullet(Player1.GetYPos + 50, Player1.GetXPos + 20, BulletSpeed, BulletSize, Player1.GetOrientation, "Human");
                    Bullets.Add(Bullet);
                }
                if (Player1.GetOrientation == 3)
                {
                    Bullet Bullet = new Bullet(Player1.GetYPos + 20, Player1.GetXPos, BulletSpeed, BulletSize, Player1.GetOrientation, "Human");
                    Bullets.Add(Bullet);
                }


                if (Player1.GetOrientation == 4)
                {
                    Bullet Bullet = new Bullet(Player1.GetYPos, Player1.GetXPos + 38, BulletSpeed, BulletSize, Player1.GetOrientation, "Human");
                    Bullets.Add(Bullet);
                }
                if (Player1.GetOrientation == 5)
                {
                    Bullet Bullet = new Bullet(Player1.GetYPos + 35, Player1.GetXPos + 45, BulletSpeed, BulletSize, Player1.GetOrientation, "Human");
                    Bullets.Add(Bullet);
                }
                if (Player1.GetOrientation == 6)
                {
                    Bullet Bullet = new Bullet(Player1.GetYPos + 38, Player1.GetXPos, BulletSpeed, BulletSize, Player1.GetOrientation, "Human");
                    Bullets.Add(Bullet);
                }
                if (Player1.GetOrientation == 7)
                {
                    Bullet Bullet = new Bullet(Player1.GetYPos, Player1.GetXPos, BulletSpeed, BulletSize, Player1.GetOrientation, "Human");
                    Bullets.Add(Bullet);
                }
            }


            if (Menu.GetMenu == MenuStates.Intro)
            {
                if (e.X < 1107 + 51 && e.X > 1107 && e.Y < 75 + 49 && e.Y > 75)
                {
                    Menu.GetMenu = MenuStates.Settings;
                }
            }

        }


        //Update Lives
        private void UpdateLives()
        {
            if (Lives > 0)
            {
                for (int i = Asteroids.Count - 1; i >= 0; i--)
                {
                    if (Asteroids[i].CheckCollision(Player1.GetBounds()))
                    {
                        Lives--;
                        Asteroids.RemoveAt(i);
                    }
                }
                for (int i = Saucers.Count - 1; i >= 0; i--)
                {
                    if (Saucers[i].CheckCollision(Player1.GetBounds()))
                    {
                        Lives--;
                        Saucers.RemoveAt(i);
                    }
                }

                for (int i = SaucerBullets.Count - 1; i >= 0; i--)
                {
                    if (SaucerBullets[i].CheckCollision(Player1.GetBounds()))
                    {
                        Lives--;
                        SaucerBullets.RemoveAt(i);
                    }
                }
            }
            else
            {
                //Game Over logic
                tmrMenu.Enabled = true;
                Menu = new Menu(MenuStates.Intro);
                bgTimer = 0;
                //Cleanup
                Asteroids.Clear();
                Bullets.Clear();
                Saucers.Clear();
                ScoreMultipliers.Clear();
                SaucerBullets.Clear();
                Player1 = null;
            }

        }

        //Counts Scores
        private void UpdateScore(int points)
        {
            if (NumOfScoreMultipliers > 0)
                Score += points * 10;
            else
                Score += points;

            if (Score >= nextExtraLifeScore)
            {
                Lives++;

                if (nextExtraLifeScore == 40000)
                    nextExtraLifeScore = 100000;
                else
                    nextExtraLifeScore += 100000;
            }
        }

        //menu system based on timer
        private void tmrMenu_Tick(object sender, EventArgs e)
        {

            bgTimer++;
            Random Random = new Random();
            int Xpos = Random.Next(0, ClientSize.Width);

            if (bgTimer % 20 == 0)
            {
                Xpos = Random.Next(0, ClientSize.Width);
                Asteroid Asteroid = new Asteroid(Xpos, 0, 6, 30, AsteroidTypes.Large);
                Asteroids.Add(Asteroid);

            }

            for (int i = Asteroids.Count - 1; i >= 0; i--)
            {
                Asteroids[i].Move();

                //Check if asteroid bounds intersect with form's client rectangle
                Rectangle asteroidBounds = Asteroids[i].GetBounds();
                Rectangle screenBounds = this.ClientRectangle;

                //if not intersecting screen, remove it
                if (!screenBounds.IntersectsWith(asteroidBounds))
                {
                    Asteroids.RemoveAt(i);
                }
            }



            if (Menu.GetMenu == MenuStates.Intro)
            {

                pnlIntro.Location = new Point((ClientSize.Width - pnlIntro.Width) / 2, (ClientSize.Height - pnlIntro.Height) / 2);


                pnlIntro.Enabled = true;
                pnlIntro.Visible = true;



                pnlSettings.Visible = false;
                pnlSettings.Enabled = false;

                tmrGame.Enabled = false;
                lblOutput.Visible = false;

                //Blink Effect
                blinkCounter++;
                if (blinkCounter >= 17)
                {
                    blinkOn = !blinkOn;
                    label1.Visible = blinkOn;
                    label2.Visible = blinkOn;
                    blinkCounter = 0;
                }
            }
            if (Menu.GetMenu == MenuStates.Game)
            {
                tmrGame.Enabled = true;
                tmrMenu.Enabled = false;
                lblOutput.Visible = true;
                pnlIntro.Visible = false;
                pnlIntro.Enabled = false;

                // Make sure buttons are visible when game starts
                btnStart.Visible = true;
                btnSettings.Visible = true;
            }
            if (Menu.GetMenu == MenuStates.Settings)
            {
                pnlSettings.Location = new Point((ClientSize.Width - pnlIntro.Width) / 2, (ClientSize.Height - pnlIntro.Height) / 2);
                pnlIntro.Enabled = !true;
                pnlIntro.Visible = !true;
                pnlSettings.Enabled = true;
                pnlSettings.Visible = true;
                tmrGame.Enabled = false;
                lblOutput.Visible = false;

                // Make sure buttons are visible in settings too
                btnStart.Visible = true;
                btnSettings.Visible = true;

            }


            this.Refresh();
        }

        //resets everything
        private void StartGame()
        {
            Player1 = new Player((ClientSize.Height - PlayerSize) / 2 - 70, (ClientSize.Width - PlayerSize) / 2, PlayerSize, PlayerSpeed);
            Asteroids.Clear();
            Bullets.Clear();

            tmrMenu.Enabled = false;
            bgTimer = 0;

            pnlIntro.Visible = false;
            pnlIntro.Enabled = false;
            pnlSettings.Visible = false;
            pnlSettings.Enabled = false;


            NumOfScoreMultipliers = 0;
            scoreMultiplierSpawned = false;
            scoreMultiplierUsed = false;
            scoreMultiplierTimer = 0;
            Level = 2;
            Timer = 0;
            CoolDown = 20;
            Lives = 3;
            Score = 0;
            NumOfScoreMultipliers = 0;
            lblOutput.Visible = true;
            lblOutput.Enabled = true;
            nextExtraLifeScore = 40000;

            Menu = new Menu(MenuStates.Game);
            tmrGame.Enabled = true;
        }

        //buttons
        private void btnStart_Click(object sender, EventArgs e)
        {
            StartGame();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            Menu.GetMenu = MenuStates.Settings;
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            Menu.GetMenu = MenuStates.Intro;
        }
    }
}
