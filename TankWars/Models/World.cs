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

        private int size;

        public World(int size)
        {
            tanks = new Dictionary<int, Tank>();
            powerups = new Dictionary<int, Powerup>();
            proj = new Dictionary<int, Projectile>();
            walls = new Dictionary<int, Wall>();
            this.size = size;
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
