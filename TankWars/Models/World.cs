using System;
using System.Collections.Generic;
using TankWars;


namespace Models
{
    public class World
    {
        private Dictionary<int, Tank> tanks;
        private List<DeathAnimation> tankDeaths;
        private Dictionary<int, Powerup> powerups;
        private Dictionary<int, Projectile> proj;
        private Dictionary<int, Wall> walls;
        private List<BeamAnimation> beams;
        private int clientPlayerID;
        private int size;
        private Tank clientTank;
        private Vector2D mousePosition;

        public World()
        {
            tanks = new Dictionary<int, Tank>();
            tankDeaths = new List<DeathAnimation>();
            powerups = new Dictionary<int, Powerup>();
            proj = new Dictionary<int, Projectile>();
            walls = new Dictionary<int, Wall>();
            beams = new List<BeamAnimation>();
            size = 0;
            clientPlayerID = 0;
            clientTank = new Tank(-1, "default", new Vector2D(0.0, 0.0), null, null, 0, 3, false, false, true);
        }

        public int Size
        {
            get { return size; }
            set { size = value; }
        }
        public int ID
        {
            get { return clientPlayerID; }
            set { clientPlayerID = value; }
        }
        public Tank ClientTank
        {
            get { return clientTank; }
            set { clientTank = value; }
        }
        public Vector2D MousePosition
        {
            get { return mousePosition; }
            set { mousePosition = value; }
        }

        // Getter for dictionary values
        public IEnumerable<Tank> GetTanks()
        {
            return tanks.Values;
        }
        public IEnumerable<Projectile> GetProjectiles()
        {
            return proj.Values;
        }
        public IEnumerable<Powerup> GetPowerups()
        {
            return powerups.Values;
        }
        public IEnumerable<Wall> GetWalls()
        {
            return walls.Values;
        }
        public IEnumerable<BeamAnimation> GetBeams()
        {
            return beams;
        }
        public IEnumerable<DeathAnimation> GetTankDeaths()
        {
            return tankDeaths;
        }


        // Adders and removers for each object and thier dictionaries.
        public void AddTank(int tankID, Tank addedTank)
        {
            tanks.Add(tankID, addedTank);
        }
        public void RemoveTank(int tankID)
        {
            tanks.Remove(tankID);
        }
        public void AddPowerup(int pwrID, Powerup addedPwr)
        {
            powerups.Add(pwrID, addedPwr);
        }
        public void RemovePowerup(int pwrID)
        {
            powerups.Remove(pwrID);
        }
        public void AddProjectile(int projID, Projectile addedProj)
        {
            proj.Add(projID, addedProj);
        }
        public void RemoveProjectile(int projID)
        {
            proj.Remove(projID);
        }
        public void AddWall(int wallID, Wall theWall)
        {
            walls.Add(wallID, theWall);
        }
        public void AddBeam(int beamID, Beam theBeam, Vector2D Endpoint)
        {
            beams.Add(new BeamAnimation(theBeam, 100, Endpoint));
        }
        public void RemoveBeam(BeamAnimation beam)
        {
            beams.Remove(beam);
        }
        public void RemoveTankDeath(DeathAnimation tankDeath)
        {
            tankDeaths.Remove(tankDeath);
        }

        // Updating the world
        public void UpdateTank(int tankID, Tank updateTank)
        {
            // Update client tank if given tank is client tank
            if (tankID == ID)
                clientTank = updateTank;

            // Check if given tank exists and update it, add if not
            if (tanks.ContainsKey(tankID))
                tanks[tankID] = updateTank;
            else
                tanks.Add(tankID, updateTank);

            // Check if tank has died
            if (updateTank.Died || updateTank.Disconnected)
            {
                // Add to list of death animations to perform
                tankDeaths.Add(new DeathAnimation(updateTank));
                // And remove from list of tanks
                tanks.Remove(tankID);
            }
        }
        public void UpdatePowerup(int powerupID, Powerup updatePowerup)
        {
            powerups[powerupID] = updatePowerup;

            // Check if powerup has died, remove if true
            if (updatePowerup.Died)
                powerups.Remove(powerupID);
        }
        public void UpdateProjectile(int projID, Projectile updateProj)
        {
            proj[projID] = updateProj;

            // Check if projectile has died, remove if true
            if (updateProj.Died)
                proj.Remove(projID);
        }
    }
}
