using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Programma83
{
    public partial class Form1 : Form
    {
        Random rand = new Random();
        int punkti;
        int gridas;
        int jumta;
        int reizes;
        public Form1()
        {
            InitializeComponent();
        }

        private void picMetamaisKaulins_Click(object sender, EventArgs e)
        {
            reizes = 0;
            notice.Hide();
            timer.Start();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            punkti =rand.Next(6) + 1;
            switch (punkti)
            {
                case 1: picMetamaisKaulins.Image = Properties.Resources.dice1; break;
                case 2: picMetamaisKaulins.Image = Properties.Resources.dice2; break;
                case 3: picMetamaisKaulins.Image = Properties.Resources.dice3; break;
                case 4: picMetamaisKaulins.Image = Properties.Resources.dice4; break;
                case 5: picMetamaisKaulins.Image = Properties.Resources.dice5; break;
                case 6: picMetamaisKaulins.Image = Properties.Resources.dice6; break;
            }
            reizes++;
            if (reizes == 10) 
            {
                timer.Stop();

                // Saskaita punktus
                switch (punkti)
                {
                    case 1: gridas += 2; jumta -= 2; break;
                    case 2: gridas += 1; jumta -= 1; break;
                    case 3: gridas += 1; jumta -= 1; break;
                    case 4: gridas -= 1; jumta += 1; break;
                    case 5: gridas -= 1; jumta += 1; break;
                    case 6: gridas -= 2; jumta += 2; break;
                }

                //Atrāda esošo punktu skaitu
                jumtspnkt.Text = "Jumta punkti: " + jumta;
                gridapnkt.Text = "Grīdas punkti: " + gridas;

                //Pārbauda vai ir uzvarētājs
                if (jumta > 2)
                {
                    winnerlabel.Text = "Jumts uzvar!";
                    winnerlabel.Show();
                    restart.Show();
                }
                else if (gridas > 2)
                {
                    winnerlabel.Text = "Grīda uzvar!";
                    winnerlabel.Show();
                    restart.Show();
                }
            }  
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void restart_Click(object sender, EventArgs e)
        {
            winnerlabel.Hide();
            restart.Hide();
            jumtspnkt.Text = "Jumta punkti: ";
            gridapnkt.Text = "Grīdas punkti: ";
            jumta = 0; gridas = 0;
            notice.Show();
        }
    }
}
