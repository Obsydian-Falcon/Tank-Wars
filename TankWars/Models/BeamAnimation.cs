using System;
using System.Collections.Generic;
using System.Text;
using TankWars;

namespace Models
{
    public class BeamAnimation
    {
        private Beam beam;
        private int frameCounter;
        private Vector2D Endpoint;
        private bool hasDied;

        public BeamAnimation(Beam beam, int counter, Vector2D Endpoint)
        {
            this.beam = beam;
            frameCounter = counter;
            this.Endpoint = Endpoint;
        }

        // BeamAnimation Properties
        public Beam Beam { get { return beam; } set { beam = value; } }

        public int FrameCount { get { return frameCounter; } set { frameCounter = value; } }
        
        public bool IsDead { get { return hasDied; } set { hasDied = value; } }

        public Vector2D EndPoint { get { return Endpoint; } set { Endpoint = value; } }
    }
}
