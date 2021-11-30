using System;
using System.Collections.Generic;
using System.Text;

namespace Models
{
    public class DeathAnimation
    {
        private Tank dyingTank;
        private int frameCounter;
        private bool currentlyAnimating;

        public DeathAnimation(Tank tankToDie)
        {
            dyingTank = tankToDie;
        }

        public Tank Tank { get { return dyingTank; } set { dyingTank = value; } }

        public int FrameCount { get { return frameCounter; } set { frameCounter = value; } }

        public bool IsDead { get { return frameCounter > 12; } }

        public bool IsAnimating { get { return currentlyAnimating; } set { currentlyAnimating = value; } }
    }
}
