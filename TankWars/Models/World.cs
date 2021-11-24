using System;
using System.Collections.Generic;
using TankWars;


namespace Models
{
    public class World
    {
        private Dictionary<int, Tank> tanks;
        private Dictionary<int, Powerup> powerups;
        private Dictionary<int, Projectile> proj;
        private Dictionary<int, Wall> walls;
        private int clientPlayerID;
        private int size;
        private Tank clientTank;

        bool clientTankUpdated;

        public World()
        {
            tanks = new Dictionary<int, Tank>();
            powerups = new Dictionary<int, Powerup>();
            proj = new Dictionary<int, Projectile>();
            walls = new Dictionary<int, Wall>();
            size = 0;
            clientPlayerID = 0;
            clientTank = new Tank(-1, "default", new Vector2D(1000.0, -1000.0), null, null, 0, 3, false, false, true, "Green");
            clientTankUpdated = false;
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

        // Updating the world
        public void UpdateTank(int tankID, Tank updateTank)
        {
            if (!clientTankUpdated && tankID == ID)
                clientTank = updateTank;
            tanks[tankID] = updateTank;
        }
        public void UpdatePowerup(int powerupID, Powerup updatePowerup)
        {
            powerups[powerupID] = updatePowerup;
        }
        public void UpdateProjectile(int projID, Projectile updateProj)
        {
            proj[projID] = updateProj;
        }
    }
}
