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
        private int size;

        public World(int size)
        {
            tanks = new Dictionary<int, Tank>();
            powerups = new Dictionary<int, Powerup>();
            proj = new Dictionary<int, Projectile>();
            this.size = size;
        }

        // Adders and removers for each object and thier dictionaries.
        public void addTank(int tankID, Tank addedTank)
        {
            tanks.Add(tankID, addedTank);
        }
        public void removeTank(int tankID)
        {
            tanks.Remove(tankID);
        }
        public void addPowerup(int pwrID, Powerup addedPwr)
        {
            powerups.Add(pwrID, addedPwr);
        }
        public void removePowerup(int pwrID)
        {
            powerups.Remove(pwrID);
        }
        public void addProjectile(int projID, Projectile addedProj)
        {
            proj.Add(projID, addedProj);
        }
        public void removeProjectile(int projID)
        {
            proj.Remove(projID);
        }
    }
}
