using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace frog
{
    public partial class Form1 : Form
    {
        int x;
        int y;
        int[] mx = new int[19];
        int[] my = new int[19];
        int move = 52;
        int fmove = 20;
        int smove = 40;
        int tmove = 60;
        int gap = 50;
        int life = 3;
        int sec = 3;
        PictureBox[] pBox = new PictureBox[19];
        Random rd = new Random();
        bool onwoodleaf = false;
        bool onleaf = false;

        public Form1()
        {
            InitializeComponent();
            KeyPreview = true;
            this.KeyDown += new KeyEventHandler(Form1_KeyDown);
        }

        void start()
        {
            pBox[0] = pictureBox2; pBox[1] = pictureBox3; pBox[2] = pictureBox4;
            pBox[3] = pictureBox5; pBox[4] = pictureBox11; pBox[5] = pictureBox12;
            pBox[6] = pictureBox13; pBox[7] = pictureBox14; pBox[8] = pictureBox15;
            pBox[9] = pictureBox16; pBox[10] = pictureBox17; pBox[11] = pictureBox18;
            pBox[12] = pictureBox19; pBox[13] = pictureBox20; pBox[14] = pictureBox10;
            pBox[15] = pictureBox6; pBox[16] = pictureBox7; pBox[17] = pictureBox8;
            pBox[18] = pictureBox9;

            for (int i = 0; i < pBox.Length; i++)
            {
                pBox[i].Visible = true;
                pictureBox1.Controls.Add(pBox[i]);
            }
            life = 3;
            button1.Visible = false;
            button2.Visible = false;
            button3.Visible = false;
            timer1.Start();
            timer2.Start();
            timer3.Start();
            timer4.Start();
        }

        void reset()
        {
            timer1.Stop();
            timer2.Stop();
            timer3.Stop();
            timer4.Stop();
            timer5.Stop();
            for (int i = 0; i < pBox.Length; i++)
            {
                pBox[i].Visible = false;
            }
            pictureBox2.Location = new Point(240, 390);
        }
        
        void judge()
        {
            for(int i=1;i<4;i++)
            {
                if (pBox[i].Bounds.IntersectsWith(pictureBox2.Bounds))
                {
                    backstart();
                }                
                if (pBox[0].Left <= pictureBox1.Left || pBox[0].Right >= pictureBox1.Right || pBox[0].Bottom >= pictureBox1.Bottom)
                {
                    backstart();
                }
            }   
            switch (life)
            {
                case 0:
                    pictureBox6.Visible = false;
                    button2.Visible = true;                    
                    reset();
                    break;
                case 1:
                    pictureBox7.Visible = false;
                    break;
                case 2:
                    pictureBox8.Visible = false;
                    break;
            }
        }

        void fallinriver()
        {
            for(int i=5;i<10;i+=2)
            {
                if(pBox[i].Bounds.IntersectsWith(pictureBox2.Bounds))
                {
                    timer6.Start();
                    label1.Visible = true;
                    label1.Text = "剩餘秒數：" + sec.ToString() + "秒";
                    onleaf = true;
                }
            }           
        }
        
        void backstart()
        {
            life--;
            pBox[0].Location = new Point(240, 390);
            timer5.Stop();
            label1.Visible= false;
            sec = 3;
        }
        
        void win()
        {
            if (pBox[18].Bounds.IntersectsWith(pBox[0].Bounds))
            {
                reset();
                button3.Visible = true;
            }
            else if (pBox[0].Bottom <= pBox[18].Bottom)
            {
                if(pBox[0].Right <= pBox[18].Left || pBox[0].Left >= pBox[18].Right)
                backstart();
            }
        }

        void fcrossriver()
        {
            x = pBox[1].Location.X;
            y = pBox[1].Location.Y;

            if (pBox[1].Right <= pictureBox1.Left)
            {
                pBox[1].Location = new Point(660, y);
            }
            else
            {
                x -= gap;
                pBox[1].Location = new Point(x , y);
            }
            for (int i=4;i<8;i++)
            {
                mx[i] = pBox[i].Location.X;
                my[i] = pBox[i].Location.Y;

                if (pBox[i].Right <= pictureBox1.Left)
                {
                    if (i == 4)
                    {
                        pBox[i].Location = new Point(660, my[i]);
                    }
                    else
                    {
                        pBox[i].Location = new Point(pBox[i - 1].Location.X + pBox[i - 1].Width + gap, my[i]);
                    }
                }
                else
                {
                    mx[i] -= fmove;
                    pBox[i].Location = new Point(mx[i], my[i]);
                }
                if (pBox[0].Bounds.IntersectsWith(pBox[i].Bounds))
                {
                    onwoodleaf = true;
                    pBox[0].Location = new Point(pBox[0].Location.X - fmove, pBox[0].Location.Y);
                }
            }
        }

        void scrossriver()
        {
            x = pBox[2].Location.X;
            y = pBox[2].Location.Y;

            if (pBox[2].Right <= pictureBox1.Left)
            {
                pBox[2].Location = new Point(660, y);
            }
            else
            {
                x -= gap;
                pBox[2].Location = new Point(x, y);
            }
            for (int i = 8; i < 11; i++)
            {
                mx[i] = pBox[i].Location.X;
                my[i] = pBox[i].Location.Y;

                if (pBox[i].Right <= pictureBox1.Left)
                {
                    if (i == 8)
                    {
                        pBox[i].Location = new Point(660, my[i]);
                    }
                    else
                    {
                        pBox[i].Location = new Point(pBox[i - 1].Location.X + pBox[i - 1].Width + gap, my[i]);
                    }
                }
                else
                {
                    mx[i] -= smove;
                    pBox[i].Location = new Point(mx[i], my[i]);
                }
                if (pBox[0].Bounds.IntersectsWith(pBox[i].Bounds))
                {
                    onwoodleaf = true;
                    pBox[0].Location = new Point(pBox[0].Location.X - smove, pBox[0].Location.Y);
                }
            }
        }

        void tcrossriver()
        {
            x = pBox[3].Location.X;
            y = pBox[3].Location.Y;

            if (pBox[3].Right <= pictureBox1.Left)
            {
                pBox[3].Location = new Point(660, y);
            }
            else
            {
                x -= gap;
                pBox[3].Location = new Point(x, y);
            }
            for (int i = 11; i < 14; i++)
            {
                mx[i] = pBox[i].Location.X;
                my[i] = pBox[i].Location.Y;

                if (pBox[i].Right <= pictureBox1.Left)
                {
                    if (i == 11)
                    {
                        pBox[i].Location = new Point(660, my[i]);
                    }
                    else
                    {
                        pBox[i].Location = new Point(pBox[i - 1].Location.X + pBox[i - 1].Width + gap, my[i]);
                    }
                }
                else
                {
                    mx[i] -= tmove;
                    pBox[i].Location = new Point(mx[i], my[i]);
                }
                if (pBox[0].Bounds.IntersectsWith(pBox[i].Bounds))
                {
                    onwoodleaf = true;
                    pBox[0].Location = new Point(pBox[0].Location.X - tmove, pBox[0].Location.Y);
                }
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)                                                              //目的：控制青蛙移動且不超出遊戲畫面
        {
            x = pictureBox2.Location.X;
            y = pictureBox2.Location.Y;

            if (pictureBox2.Top - move > pictureBox1.Top && e.KeyCode == Keys.Up)
            {
                y -= move;
            }
            else if (pictureBox2.Bottom + move < pictureBox1.Bottom && e.KeyCode == Keys.Down)
            {
                y += move;
            }
            else if (pictureBox2.Left - move > pictureBox1.Left && e.KeyCode == Keys.Left)
            {
                x -= move;
            }
            else if (pictureBox2.Right + move < pictureBox1.Right && e.KeyCode == Keys.Right)
            {
                x += move;
            }

            pictureBox2.Location = new Point(x, y);
            onwoodleaf = false;
            onleaf = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            judge();
            win();
            fallinriver();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            fcrossriver();
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            scrossriver();
        }

        private void timer4_Tick(object sender, EventArgs e)
        {
            tcrossriver();
        }

        private void timer5_Tick(object sender, EventArgs e)
        {
            sec--;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            start();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            start();
        }

        private void timer6_Tick(object sender, EventArgs e)
        {
            if (onleaf == true)
            {
                timer5.Start();
                if (sec == 0)
                    backstart();
            }
            else
            {
                sec = 3;
                timer5.Stop();
                label1.Visible = false;
            }
            if (pBox[0].Bottom < pBox[14].Bottom && pBox[0].Top > pBox[14].Top && onwoodleaf == false)
            {
                backstart();
            }
        }
    }
}
