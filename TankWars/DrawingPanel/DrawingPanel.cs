using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Models;

namespace TankWars
{
    public class DrawingPanel : Panel
    {
        private World theWorld;
        private Image tank;
        private Image turret;
        private Image proj;
        private Image powerup;
        private Image background;
        private Image wall;

        public DrawingPanel(World w)
        {
            DoubleBuffered = true;
            theWorld = w;
            tank = Image.FromFile("..\\..\\..\\Resources\\Images\\GreenTank.png");
            turret = Image.FromFile("..\\..\\..\\Resources\\Images\\GreenTurret.png");
            proj = Image.FromFile("..\\..\\..\\Resources\\Images\\Bullet.png");
            powerup = Image.FromFile("..\\..\\..\\Resources\\Images\\Powerup.png");
            background = Image.FromFile("..\\..\\..\\Resources\\Images\\Background.png");
            wall = Image.FromFile("..\\..\\..\\Resources\\Images\\WallSprite.png");
        }


        // A delegate for DrawObjectWithTransform
        // Methods matching this delegate can draw whatever they want using e  
        public delegate void ObjectDrawer(object o, PaintEventArgs e);


        /// <summary>
        /// This method performs a translation and rotation to drawn an object in the world.
        /// </summary>
        /// <param name="e">PaintEventArgs to access the graphics (for drawing)</param>
        /// <param name="o">The object to draw</param>
        /// <param name="worldX">The X coordinate of the object in world space</param>
        /// <param name="worldY">The Y coordinate of the object in world space</param>
        /// <param name="angle">The orientation of the objec, measured in degrees clockwise from "up"</param>
        /// <param name="drawer">The drawer delegate. After the transformation is applied, the delegate is invoked to draw whatever it wants</param>
        private void DrawObjectWithTransform(PaintEventArgs e, object o, double worldX, double worldY, double angle, ObjectDrawer drawer)
        {
            // "push" the current transform
            System.Drawing.Drawing2D.Matrix oldMatrix = e.Graphics.Transform.Clone();

            e.Graphics.TranslateTransform((int)worldX, (int)worldY);
            e.Graphics.RotateTransform((float)angle);
            drawer(o, e);

            // "pop" the transform
            e.Graphics.Transform = oldMatrix;
        }

        /// <summary>
        /// Acts as a drawing delegate for DrawObjectWithTransform
        /// After performing the necessary transformation (translate/rotate)
        /// DrawObjectWithTransform will invoke this method
        /// </summary>
        /// <param name="o">The object to draw</param>
        /// <param name="e">The PaintEventArgs to access the graphics</param>
        private void TankDrawer(object o, PaintEventArgs e)
        {
            Tank t = o as Tank;

            // Get the appropriate color from the tank object
            string color = t.Color;

            // Get the location of the tank object
            double tankLocX = t.Location.GetX();
            double tankLocY = t.Location.GetY();

            // Get the direction of the turret
            double turretDirX = t.TurretDirection.GetX();
            double turretDirY = t.TurretDirection.GetY();

            // Retrieve the matching image from "Resources"
            //Image tank = Image.FromFile("..\\..\\..\\Resources\\Images\\" + color + "Tank.png");

            // Draw the tank
            e.Graphics.DrawImage(tank, (float)tankLocX, (float)tankLocY, 60f, 60f);
            // Draw the turret
            e.Graphics.DrawImage(turret, (float)tankLocX + 5f, (float)tankLocY + 5f, 50f, 50f);
        }

        /// <summary>
        /// Acts as a drawing delegate for DrawObjectWithTransform
        /// After performing the necessary transformation (translate/rotate)
        /// DrawObjectWithTransform will invoke this method
        /// </summary>
        /// <param name="o">The object to draw</param>
        /// <param name="e">The PaintEventArgs to access the graphics</param>
        //private void BeamDrawer(object o, PaintEventArgs e)
        //{
        //    Beam b = o as Beam;

        //    // Get the lorigin of the beam
        //    double beamOrgX = b.GetOrigin().getX();
        //    double beamOrgY = b
        //    double tankLocY = t.GetLocation().getY();

        //    // Retrieve the matching image from "Resources"
        //    Image tank = Image.FromFile("/Resources/Images/" + color + "Tank.png");

        //    // Draw the image
        //    e.Graphics.DrawImage(tank, (float)tankLocX, (float)tankLocY);
        //}

        /// <summary>
        /// Acts as a drawing delegate for DrawObjectWithTransform
        /// After performing the necessary transformation (translate/rotate)
        /// DrawObjectWithTransform will invoke this method
        /// </summary>
        /// <param name="o">The object to draw</param>
        /// <param name="e">The PaintEventArgs to access the graphics</param>
        private void ProjectileDrawer(object o, PaintEventArgs e)
        {
            Projectile p = o as Projectile;

            // Get the location of the projectile object
            double projLocX = p.Location.GetX();
            double projLocY = p.Location.GetY();

            // Draw the image
            e.Graphics.DrawImage(proj, (float)projLocX, (float)projLocY, 30f, 30f);
        }

        /// <summary>
        /// Acts as a drawing delegate for DrawObjectWithTransform
        /// After performing the necessary transformation (translate/rotate)
        /// DrawObjectWithTransform will invoke this method
        /// </summary>
        /// <param name="o">The object to draw</param>
        /// <param name="e">The PaintEventArgs to access the graphics</param>
        private void PowerupDrawer(object o, PaintEventArgs e)
        {
            Powerup pwr = o as Powerup;

            // Get the location of the tank object
            double powerupLocX = pwr.Location.GetX();
            double powerupLocY = pwr.Location.GetY();

            // Draw the image
            e.Graphics.DrawImage(powerup, (float)powerupLocX, (float)powerupLocY, 30f, 30f);
        }

        private void VerticalWallDrawerP1(object o, PaintEventArgs e)
        {
            Wall wall = o as Wall;
            double TempPoint = wall.Point1.GetY();

            while (TempPoint > wall.Point2.GetY())
            {
                e.Graphics.DrawImage(this.wall, (float)wall.Point1.GetX(), (float)TempPoint, 50f, 50f);
                TempPoint -= 50;
            }
        }

        private void VerticalWallDrawerP2(object o, PaintEventArgs e)
        {
            Wall wall = o as Wall;
            double TempPoint = wall.Point2.GetY();

            while (TempPoint > wall.Point1.GetY())
            {
                e.Graphics.DrawImage(this.wall, (float)wall.Point2.GetX(), (float)TempPoint, 50f, 50f);
                TempPoint -= 50;
            }
        }

        private void HorizontalWallDrawerP1(object o, PaintEventArgs e)
        {
            Wall wall = o as Wall;
            double TempPoint = wall.Point1.GetX();

            while (TempPoint > wall.Point2.GetX())
            {
                e.Graphics.DrawImage(this.wall, (float)TempPoint, (float)wall.Point1.GetY(), 50f, 50f);
                TempPoint -= 50;
            }
        }

        private void HorizontalWallDrawerP2(object o, PaintEventArgs e)
        {
            Wall wall = o as Wall;
            double TempPoint = wall.Point2.GetX();

            while (TempPoint > wall.Point1.GetX())
            {
                e.Graphics.DrawImage(this.wall, (float)TempPoint, (float)wall.Point2.GetY(), 50f, 50f);
                TempPoint -= 50;
            }
        }

        private void DrawWall(Wall wall, PaintEventArgs e)
        {
            //{ "wall":1,"p1":{ "x":-575.0,"y":-575.0},"p2":{ "x":-575.0,"y":575.0} }
            double p1Y = wall.Point1.GetY(), p1X = wall.Point1.GetX();
            double p2Y = wall.Point2.GetY(), p2X = wall.Point2.GetX();

            // wall is verticle
            if (wall.Point1.GetX() == wall.Point2.GetX())
            {
                // Which Y coord is the lowest
                if (p1Y > p2Y)
                {
                    DrawObjectWithTransform(e, wall, wall.Point1.GetX(), p1Y,
                            0, VerticalWallDrawerP1);
                }
                else
                {
                    DrawObjectWithTransform(e, wall, wall.Point2.GetX(), p2Y,
                            0, VerticalWallDrawerP2);
                }
            }
            // wall is horizontal
            else
            {
                // Which X coord is the rightmost
                if (p1X > p2X)
                {
                    DrawObjectWithTransform(e, wall, wall.Point1.GetY(), p1X,
                            0, HorizontalWallDrawerP1);
                }
                else
                {
                    DrawObjectWithTransform(e, wall, wall.Point2.GetY(), p2X,
                            0, HorizontalWallDrawerP2);
                }
            }
        }

        // This method is invoked when the DrawingPanel needs to be re-drawn
        protected override void OnPaint(PaintEventArgs e)
        {
            // Draw the background
            lock (theWorld)
            {
                e.Graphics.DrawImage(background, (float)(-(theWorld.Size) / 2), (float)(-(theWorld.Size) / 2),
                (float)theWorld.Size, (float)theWorld.Size);
            }

            // Update the object's coordinate system to center the view on the player
            double playerX = theWorld.ClientTank.Location.GetX();
            double playerY = theWorld.ClientTank.Location.GetY();
            e.Graphics.TranslateTransform((float)(-(playerX) + (this.Size.Width / 2)),(float)(-(playerY) + (this.Size.Width / 2)));

            // Draw the walls
            lock (theWorld)
            {
                foreach (Wall wall in theWorld.GetWalls())
                {
                    DrawWall(wall, e);
                }
            }

            // Draw the players
            lock (theWorld)
            {
                foreach (Tank tank in theWorld.GetTanks())
                {
                    DrawObjectWithTransform(e, tank, tank.Location.GetX(), tank.Location.GetY(), tank.BodyDirection.ToAngle(), TankDrawer);
                }
            }

            // Draw the powerups
            lock (theWorld)
            {
                foreach (Powerup pow in theWorld.GetPowerups())
                {
                    DrawObjectWithTransform(e, pow, pow.Location.GetX(), pow.Location.GetY(), 0, PowerupDrawer);
                }
            }

            // Draw the projectiles
            lock (theWorld)
            {
                foreach (Projectile proj in theWorld.GetProjectiles())
                {
                    DrawObjectWithTransform(e, proj, proj.Location.GetX(), proj.Location.GetY(), proj.Direction.ToAngle(), ProjectileDrawer);
                }
            }

            // Do anything that Panel (from which we inherit) needs to do
            base.OnPaint(e);
        }
    }
}