using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bingo
{
    public partial class Form1 : Form
    {
        int w = 5, count = 1, row = 0, lslan = 0, rslan = 0, win = 0,
            col = 0, w_h = 45, gap = 60, oy = 40, ox = 60, coy = 380;
        int[] cnum = new int[50];                   //電腦有的數字
        Button[] pbtn = new Button[25];
        Button[] cbtn = new Button[25];
        int[] ps = new int[25];
        int[] cs = new int[25];
        int[] r = new int[5];                       //橫的
        int[] c = new int[5];
        Random rd = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        void start()
        {
            label1.Visible = true;
            label2.Visible = true;
            button1.Visible = false;
            button2.Visible = true;
            label1.Text = "玩家：0" ;
            label2.Text = "電腦：0";
            count = 1;
            win = 0;
            numbutton();
        }

        void numbutton()
        {
            for (int r = 0; r < pbtn.Length; r++)//直的
            {
                row = r / w;
                col = r % w;
                pbtn[r] = new Button();
                pbtn[r].Font = new Font("微軟正黑體", 14, FontStyle.Bold);
                pbtn[r].Text = rd.Next(1, 26).ToString();
                ps[r] = 0;
                cbtn[r] = new Button();
                cbtn[r].Font = new Font("微軟正黑體", 14, FontStyle.Bold);
                cbtn[r].Text = rd.Next(1, 26).ToString();
                cs[r] = 0;
                for (int j = 0; j < r; j++)
                {
                    while (pbtn[j].Text == pbtn[r].Text)    
                    {
                        j = 0;  
                        pbtn[r].Text = rd.Next(1, 26).ToString();   
                    }
                    while (cbtn[j].Text == cbtn[r].Text)
                    {
                        j = 0;
                        cbtn[r].Text = rd.Next(1, 26).ToString();
                    }
                }
                pbtn[r].Width = w_h;
                pbtn[r].Height = w_h;
                pbtn[r].Tag = "player";
                pbtn[r].Location = new Point(oy + col * gap, ox + row * gap);
                pbtn[r].MouseDown += mousedown;
                cbtn[r].Width = w_h;
                cbtn[r].Height = w_h;
                cbtn[r].Tag = "computer";
                cbtn[r].Location = new Point(coy + col * gap, ox + row * gap);
                cbtn[r].Enabled = false;
                cbtn[r].Visible = false;
                cbtn[r].BackColor = Color.White;
                this.Controls.Add(cbtn[r]);
                this.Controls.Add(pbtn[r]);
            }
        }

        void comnum()
        {
            if(win == 0)
            { 
                for (int i = 0; i < w; i++)
                {
                    r[i] = cs[i * 5] + cs[i * 5 + 1] + cs[i * 5 + 2] + cs[i * 5 + 3] + cs[i * 5 + 4];//列被按幾個
                    if (r[i] == w)
                        r[i] = 0;
                    c[i] = cs[i] + cs[i + 5] + cs[i + 10] + cs[i + 15] + cs[i + 20];//行被按幾個
                    if (c[i] == w)
                        c[i] = 0;
                }
                lslan = cs[0] + cs[6] + cs[12] + cs[18] + cs[24];
                if(lslan == w)
                    lslan = 0;
                rslan = cs[4] + cs[8] + cs[12] + cs[16] + cs[20];
                if(rslan == w)  
                    rslan = 0;
                if (r.Max() != w && r.Max() >= c.Max() && r.Max() >= lslan && r.Max() >= rslan)
                {
                    for (int i = 0; i < w; i++)
                    {
                        if (r[i] == r.Max())
                        {
                            for (int j = 0; j < w; j++)
                            {
                                if (cs[i * w + j] == 0)
                                {
                                    cnum[count - 1] = Convert.ToInt32(cbtn[i * w + j].Text);
                                    r[i]++;
                                    c[j]++;
                                    cbtn[i * w + j].ForeColor = Color.DarkRed;
                                    cbtn[i * w + j].BackColor = Color.MistyRose;
                                    cs[i * w + j] = 1;
                                    break;
                                }
                            }
                        }
                    }
                }
                else if (c.Max() >= r.Max() && c.Max() >= lslan && c.Max() >= rslan && c.Max() != w)
                {
                    for (int i = 0; i < w; i++)
                    {
                        if (c[i] == c.Max())
                        {
                            for (int j = 0; j < w; j++)
                            {
                                if (cs[i + j * w] == 0)
                                {
                                    cnum[count - 1] = Convert.ToInt32(cbtn[i + j * w].Text);
                                    r[j]++;
                                    c[i]++;
                                    cbtn[i + j * w].ForeColor = Color.DarkRed;
                                    cbtn[i + j * w].BackColor = Color.MistyRose;
                                    cs[i + j * w] = 1;
                                    break;
                                }
                            }
                        }
                    }
                }
                else if (lslan >= c.Max() && lslan >= r.Max() && lslan >= rslan && lslan != w)
                {
                    for (int i = 0; i < cs.Length; i += 6)
                    {
                        if (cs[i] == 0)
                        {
                            cnum[count - 1] = Convert.ToInt32(cbtn[i].Text);
                            r[i / w]++;
                            c[i % w]++;
                            cbtn[i].ForeColor = Color.DarkRed;
                            cbtn[i].BackColor = Color.MistyRose;
                            cs[i] = 1;
                            break;
                        }
                    }
                }
                else if (rslan >= c.Max() && rslan >= r.Max() && rslan >= lslan && rslan != w)
                {
                    for (int i = 4; i < cs.Length - i; i += 4)
                    {
                        if (cs[i] == 0)
                        {
                            cnum[count - 1] = Convert.ToInt32(cbtn[i].Text);
                            r[i / w]++;
                            c[i % w]++;
                            cbtn[i].ForeColor = Color.DarkRed;
                            cbtn[i].BackColor = Color.MistyRose;
                            cs[i] = 1;
                            break;
                        }
                    }
                }
                for (int j = 0; j < ps.Length; j++)
                {
                    if (pbtn[j].Text == Convert.ToString(cnum[count - 1]))
                    {
                        ps[j] = 1;
                        pbtn[j].ForeColor = Color.MidnightBlue;
                        pbtn[j].BackColor = Color.Lavender;
                        pbtn[j].Enabled = false;
                    }
                    if (pbtn[j].BackColor != Color.Lavender && pbtn[j].BackColor != Color.RoyalBlue)
                        pbtn[j].Enabled = true;
                }
                judge();
                count++;
            }
        }

        void judge()
        {
            int pline = 0, cline = 0;            
            for (int i = 0; i < 5; i++)
            {                                                                                                                                                     //橫的判斷
                if (ps[i*5].ToString() + ps[i * 5 + 1].ToString() + ps[i * 5 + 2].ToString() + ps[i * 5 + 3].ToString() + ps[i * 5 + 4].ToString() =="11111")
                {
                    pline++;
                    label1.Text = "玩家：" + Convert.ToString(pline);
                    for (int j = 0; j < 5; j++)
                        pbtn[i*5+j].BackColor = Color.RoyalBlue;
                }
                if (cs[i * 5].ToString() + cs[i * 5 + 1].ToString() + cs[i * 5 + 2].ToString() + cs[i * 5 + 3].ToString() + cs[i * 5 + 4].ToString() == "11111")
                {
                    cline++;
                    label2.Text = "電腦：" + Convert.ToString(cline);
                    for (int j = 0; j < 5; j++)
                        cbtn[i * 5 + j].BackColor = Color.Salmon;
                }
                if(ps[i].ToString() + ps[i + 5].ToString() + ps[i + 10].ToString() + ps[i + 15].ToString() + ps[i + 20].ToString() == "11111")
                {
                    pline++;
                    label1.Text = "玩家：" + Convert.ToString(pline);
                    for (int j = 0; j < 24; j += 5)
                        pbtn[i + j].BackColor = Color.RoyalBlue;
                }
                if (cs[i].ToString() + cs[i + 5].ToString() + cs[i + 10].ToString() + cs[i + 15].ToString() + cs[i + 20].ToString() == "11111")
                {
                    cline++;
                    label2.Text = "電腦：" + Convert.ToString(cline);
                    for (int j = 0; j < 24; j += 5)
                        cbtn[i + j].BackColor = Color.Salmon;
                }
            }   
            if (ps[0].ToString() + ps[6].ToString() + ps[12].ToString() + ps[18].ToString() + ps[24].ToString() == "11111")
            {
                pline++;
                label1.Text = "玩家：" + Convert.ToString(pline);
                for (int i = 0; i < ps.Length; i += 6)
                    pbtn[i].BackColor = Color.RoyalBlue;
            }
            if (cs[0].ToString() + cs[6].ToString() + cs[12].ToString() + cs[18].ToString() + cs[24].ToString() == "11111")
            {
                cline++;
                label2.Text = "電腦：" + Convert.ToString(cline);
                for (int i = 0; i < ps.Length; i += 6)
                    cbtn[i].BackColor = Color.Salmon;
            }            
            if (ps[4].ToString() + ps[8].ToString() + ps[12].ToString() + ps[16].ToString() + ps[20].ToString() == "11111")
            {
                pline++;
                label1.Text = "玩家：" + Convert.ToString(pline);
                for (int i = 4; i < 21; i += 4)
                    pbtn[i].BackColor = Color.RoyalBlue;
            }
            if (cs[4].ToString() + cs[8].ToString() + cs[12].ToString() + cs[16].ToString() + cs[20].ToString() == "11111")
            {
                cline++;
                label2.Text = "電腦：" + Convert.ToString(cline);
                for (int i = 4; i < 21; i += 4)
                    cbtn[i].BackColor = Color.Salmon;
            }
            if (pline >= 3 && cline >= 3 && win == 0)
            {
                win = 1;
                MessageBox.Show("平手");
                reset();
                return;
            }
            else if (pline >= 3)
            {
                win = 1;
                MessageBox.Show("玩家赢了");
                reset();
                return;
            }
            else if (cline >= 3)
            {
                win = 1;
                MessageBox.Show("電腦赢了");
                reset();
                return;
            }
        }

        void reset()
        {
            timer1.Stop();
            label1.Visible = false;
            label2.Visible = false;
            button1.Visible = true;
            button2.Visible = false;
            button2.Text = "電腦顯示";
            count = 1;
            for (int i = 0; i < pbtn.Length; i++)
            {
                pbtn[i].Visible = false;
                cbtn[i].Visible = false; 
                r[i/5] = 0;
                c[i%5] = 0;
            }
        }

        private void mousedown(object sender, EventArgs e)
        {
            Button btn = (Button)sender; 
            btn.Enabled = false;
            if(count%2 != 0)
            { 
                if (btn.Tag == "player")
                {
                    btn.ForeColor = Color.MidnightBlue;
                    btn.BackColor = Color.Lavender;  
                    for (int i = 0; i < cbtn.Length; i++)
                    {
                        if (cbtn[i].Text == btn.Text)
                        {
                            r[i / 5]++;
                            c[i % 5]++;
                            cbtn[i].ForeColor = Color.DarkRed;
                            cbtn[i].BackColor = Color.MistyRose;
                            cs[i] = 1;
                            cnum[count-1] = Convert.ToInt32(btn.Text);
                        }
                        if (pbtn[i].Text == btn.Text)
                            ps[i] = 1;
                        pbtn[i].Enabled = false;
                    }
                }
                judge();
                if (win == 0)
                {
                    timer1.Start();
                    count++;
                }
                else
                {
                    timer1.Stop();
                    count+=0;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (button2.Text == "電腦顯示")
            {
                button2.Text = "電腦覆蓋";
                for (int r = 0; r < cbtn.Length; r++)
                    cbtn[r].Visible = true;
            }
            else
            {
                button2.Text = "電腦顯示";
                for (int r = 0; r < cbtn.Length; r++)
                    cbtn[r].Visible = false;
            }         
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            comnum();
            timer1.Stop();
        }
    }
}
