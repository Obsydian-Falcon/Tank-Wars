using System;
using System.Collections.Generic;
using TankWars;
using NetworkUtil;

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
        private Tank clientTank;
        private Vector2D mousePosition;

        // Server only
        private Dictionary<long, SocketState> clients;
        private Dictionary<int, Tank> deadTanks;
        private Dictionary<int, Tank> poweredUpTanks;
        private List<Beam> shotBeams;
        private int universeSize;
        private int msPerFrame;
        private int framesPerShot;
        private int respawnRate;
        private int startingHP;
        private int projectileSpeed;
        private double engineStrength;
        private int tankSize;
        private int wallSize;
        private int maxPowerups;
        private int maxPowerupDelay;

        public World()
        {
            tanks = new Dictionary<int, Tank>();
            tankDeaths = new List<DeathAnimation>();
            powerups = new Dictionary<int, Powerup>();
            proj = new Dictionary<int, Projectile>();
            walls = new Dictionary<int, Wall>();
            beams = new List<BeamAnimation>();
            clientPlayerID = 0;
            clientTank = new Tank(-1, "default", new Vector2D(0.0, 0.0), null, null, 0, 3, false, false, true);

            // Server only
            clients = new Dictionary<long, SocketState>();
            deadTanks = new Dictionary<int, Tank>();
            poweredUpTanks = new Dictionary<int, Tank>();
            shotBeams = new List<Beam>();
            universeSize = 0;
            msPerFrame = 0;
            framesPerShot = 0;
            respawnRate = 0;
            startingHP = 0;
            projectileSpeed = 0;
            engineStrength = 0.0;
            tankSize = 0;
            wallSize = 0;
            maxPowerups = 0;
            maxPowerupDelay = 0;
        }

        public int Size
        {
            get { return universeSize; }
            set { universeSize = value; }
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

        // Server settings properties
        public int MSPerFrame { get { return msPerFrame; } set { msPerFrame = value; } }
        public int FramesPerShot { get { return framesPerShot; } set { framesPerShot = value; } }
        public int RespawnRate { get { return respawnRate; } set { respawnRate = value; } }
        public int StartingHP { get { return startingHP; } set { startingHP = value; } }
        public int ProjectileSpeed { get { return projectileSpeed; } set { projectileSpeed = value; } }
        public double EngineStrength { get { return engineStrength; } set { engineStrength = value; } }
        public int TankSize { get { return tankSize; } set { tankSize = value; } }
        public int WallSize { get { return wallSize; } set { wallSize = value; } }
        public int MaxPowerups { get { return maxPowerups; } set { maxPowerups = value; } }
        public int MaxPowerupDelay { get { return maxPowerupDelay; } set { maxPowerupDelay = value; } }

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
        public IEnumerable<SocketState> GetClients()
        {
            return clients.Values;
        }
        public IEnumerable<Tank> GetDeadTanks()
        {
            return deadTanks.Values;
        }
        public IEnumerable<Tank> GetPoweredUpTanks()
        {
            return poweredUpTanks.Values;
        }
        public IEnumerable<Beam> GetShotBeams()
        {
            return shotBeams;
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
        public void AddClient(SocketState state)
        {
            clients.Add(state.ID, state);
        }
        public void RemoveClient(SocketState state)
        {
            clients.Remove(state.ID);
        }
        public void AddDeadTank(int tankID, Tank addedTank)
        {
            deadTanks.Add(tankID, addedTank);
        }
        public void RemoveDeadTank(int tankID)
        {
            deadTanks.Remove(tankID);
        }
        public void AddPoweredUpTank(int tankID, Tank addedTank)
        {
            poweredUpTanks.Add(tankID, addedTank);
        }
        public void RemovePoweredUpTank(int tankID)
        {
            poweredUpTanks.Remove(tankID);
        }
        public void AddShotBeam(Beam beam)
        {
            shotBeams.Add(beam);
        }
        public void RemoveAllShotBeams()
        {
            shotBeams.Clear();
        }

        public Tank GetTank(int ID)
        {
            tanks.TryGetValue(ID, out Tank tank);
            return tank;
        }
        public Tank GetDeadTank(int ID)
        {
            deadTanks.TryGetValue(ID, out Tank tank);
            return tank;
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
