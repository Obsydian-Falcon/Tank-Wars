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
            string color = t.GetColor();

            // Get the location of the tank object
            double tankLocX = t.GetLocation().GetX();
            double tankLocY = t.GetLocation().GetY();

            // Get the direction of the turret
            double turretDirX = t.GetTDirection().GetX();
            double turretDirY = t.GetTDirection().GetY();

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

            // Get the location of the tank object
            double projLocX = p.GetLocation().GetX();
            double projLocY = p.GetLocation().GetY();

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
            double powerupLocX = pwr.GetLocation().GetX();
            double powerupLocY = pwr.GetLocation().GetY();

            // Draw the image
            e.Graphics.DrawImage(powerup, (float)powerupLocX, (float)powerupLocY, 30f, 30f);
        }

        private void PaintBackgroundAndWalls(PaintEventArgs e)
        {
            e.Graphics.DrawImage(background, (float)(-(theWorld.Size) / 2), (float)(-(theWorld.Size) / 2));
            //{ "wall":1,"p1":{ "x":-575.0,"y":-575.0},"p2":{ "x":-575.0,"y":575.0} }
            foreach (Wall wall in theWorld.GetWalls())
            {
                double bigger;
                double smaller;
                // True: wall is verticle
                if (wall.GetPoint1().GetX() == wall.GetPoint2().GetX())
                {
                    if(wall.GetPoint1().GetY() > wall.GetPoint2().GetY())
                    {
                        bigger = wall.GetPoint1().GetY();
                        smaller = wall.GetPoint2().GetY();
                    }
                    else
                    {
                        bigger = wall.GetPoint2().GetY();
                        smaller = wall.GetPoint1().GetY();
                    }

                    while(smaller < bigger)
                    {
                        e.Graphics.DrawImage(this.wall, (float)wall.GetPoint1().GetX(), (float)bigger, 50f, 50f);
                        bigger -= 50;
                    }
                }
                // wall is horizontal
                else
                {
                    if (wall.GetPoint1().GetX() > wall.GetPoint2().GetX())
                    {
                        bigger = wall.GetPoint1().GetX();
                        smaller = wall.GetPoint2().GetX();
                    }
                    else
                    {
                        bigger = wall.GetPoint2().GetX();
                        smaller = wall.GetPoint1().GetX();
                    }

                    while (smaller < bigger)
                    {
                        e.Graphics.DrawImage(this.wall, (float)wall.GetPoint1().GetY(), (float)bigger);
                        bigger -= 50;
                    }
                }
            }
        }

        // This method is invoked when the DrawingPanel needs to be re-drawn
        protected override void OnPaint(PaintEventArgs e)
        {
            // Center the view on the middle of the world,
            // since the image and world use different coordinate systems
            int viewSize = Size.Width; // view is square, so we can just use width
            e.Graphics.TranslateTransform(viewSize / 2, viewSize / 2);

            // Translate each object to center the view on the player
            double playerX = theWorld.ClientTank.GetLocation().GetX();
            double playerY = theWorld.ClientTank.GetLocation().GetY();

            e.Graphics.TranslateTransform((float)(-playerX + (viewSize / 2)),(float)(-playerY + (viewSize / 2)));

            // Draw the background and walls
            lock (theWorld)
            {
                PaintBackgroundAndWalls(e);
            }

            // Draw the players
            lock (theWorld)
            {
                foreach (Tank tank in theWorld.GetTanks())
                {
                    DrawObjectWithTransform(e, tank, tank.GetLocation().GetX(), tank.GetLocation().GetY(), tank.GetOrientation().ToAngle(), TankDrawer);
                }
            }

            // Draw the powerups
            lock (theWorld)
            {
                foreach (Powerup pow in theWorld.GetPowerups())
                {
                    DrawObjectWithTransform(e, pow, pow.GetLocation().GetX(), pow.GetLocation().GetY(), 0, PowerupDrawer);
                }
            }

            // Draw the projectiles
            lock (theWorld)
            {
                foreach (Projectile proj in theWorld.GetProjectiles())
                {
                    DrawObjectWithTransform(e, proj, proj.GetLocation().GetX(), proj.GetLocation().GetY(), proj.GetOrientation().ToAngle(), ProjectileDrawer);
                }
            }

            // Do anything that Panel (from which we inherit) needs to do
            base.OnPaint(e);
        }
    }
}