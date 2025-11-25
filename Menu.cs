using System;
using System.Drawing;

namespace AsteroidBlaster
{
    //*************************************************************
    //Enums
    //*************************************************************
    public enum MenuStates { Game, Settings, Intro};

    internal class Menu
    {
        //*************************************************************
        //Fields
        //*************************************************************
        private MenuStates mMenuState;
        private Image mSettings = new Bitmap(Resource1.Settings);

        //*************************************************************
        //Constructors
        //*************************************************************
        public Menu(MenuStates Menu)
        {
            mMenuState = Menu;
        }

        public MenuStates GetMenu
        {
            get { return mMenuState; }
            set { mMenuState = value; }
        }


    }
}
