using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace fruitGame
{
    public partial class Form1 : Form
    {
        int speed = 5; // this is the default speed for the fruits dropping
        int score = 0; // this is the default score value
        int missed = 0; // this is the default miss value
        Random rndY = new Random(); //this will be used to generate a random Y location
        Random rndX = new Random(); // this will be used to generate a random X location

        public Form1()
        {
            InitializeComponent();
            reset(); // invoke the reset game function
        }

        private void basketMove(object sender, MouseEventArgs e)
        {
            basket.Location = new Point(e.X, e.Y);
        }

        private void gameTick(object sender, EventArgs e)
        {
            lblCatch.Text = "Fruits Caught: " + score; // show the score on fruits Caught label
            lblMiss.Text = "Fruits Missed: " + missed; // Show the misses on fruits Missed label

            //below for loop will check the fruits dropping from the top
            // for each Control we are calling X in this form
            foreach (Control X in this.Controls)
            {
                // if X is a type of picture box AND it has the tag of fruits
                if (X is PictureBox && X.Tag == "fruits")
                {
                    // then move X towards the bottom
                    X.Top += speed;
                    // if the fruits [X] reaches bottom of the screen
                    if (X.Top + X.Height > this.ClientSize.Height)
                    {
                        X.Top = rndY.Next(80, 300) * -1;
                        // position the fruits to a random Y location
                        X.Left = rndX.Next(5, this.ClientSize.Width - X.Width);
                        // position the fruits to a random X location

                        missed++; // add 1 to the missed integer
                    }
                    // if the fruits bound with the basket image
                    // if both picture boxes collide
                    if (X.Bounds.IntersectsWith(basket.Bounds))
                    {
                        X.Top = rndY.Next(100, 300) * -1;
                        // position the fruits to a random Y location
                        X.Left = rndX.Next(5, this.ClientSize.Width - X.Width);
                        // position the fruits to a random X location

                        score++; // add 1 to the score
                    }

                    // if the score is equals to or greater than 50
                    if (score >= 50)
                    {
                        speed = 10; // increase the fruits speed in 50
                    }
                    // if the missed number is greater than 5
                    // we need to stop the game
                    if (missed > 5)
                    {

                        basket.Image = Properties.Resources.basketfull; // change the basket image to empty image
                        gameTimer.Stop(); // stop the game timer
                                          // show the message box to say game is over.
                        MessageBox.Show("We lost fresh Fruits!!!" + "\r\n" + "Click OK to restart", "Game Over!");
                        // once the players click OK restart the game again
                        reset();
                    }
                }
            }
        }

        private void reset()
        {
            // check all of the controls with this loop
            // create a control called X and check it in the form components

            foreach (Control X in this.Controls)
            {
                /// if X is a picture box and it has a tag of fruits
                if (X is PictureBox && X.Tag == "fruits")
                {
                    // we move it to top of the screen
                    X.Top = rndY.Next(80, 300) * -1; // give it a random y location
                    X.Left = rndX.Next(5, this.ClientSize.Width - X.Width); // give it a random x location
                }
            }
            basket.Left = this.ClientSize.Width / 2; // reset the basket to middle of the form
            basket.Image = Properties.Resources.emptybasket; // change the basket picture to face left
            score = 0; // set score to 0
            missed = 0; // set missed to 0
            speed = 8; // set speed to 8
            gameTimer.Start(); // start the game timer
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}