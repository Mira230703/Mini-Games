using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Whack_a_mole
{
    public partial class Form1 : Form
    {       
        int sec = 15;                                                                               //宣告初始遊戲秒數為15秒
        Random rd = new Random();                                                                   //宣告亂數型別的rd
        int score = 0;                                                                              //計算得分的score
        string[] names;                                                                             //玩家姓名
        string[] scores;                                                                            //玩家得分
        int w_h = 80;
        int mx = 142;                                                                               //地鼠1地鼠2之間x軸的距離
        int my = 55;                                                                                //地鼠1地鼠4之間y軸的距離
        int msx = 150;
        int msy = 240;
        PictureBox[] pbox = new PictureBox[1];

        public Form1()
        {
            InitializeComponent();
            mole();
        }
        //自訂函式------------------------------------------------------------------------------------------------         
        struct ps                                                                                   //定義玩家資料的結構
        {
            public string Name;
            public int fscore;
        }

        void sub()                                                                                  //秒數遞減的事件源
        {
            if (sec == 0)                                                                           //秒數歸零遊戲結束
            {
                timer1.Stop();
                timer2.Stop();
                timer3.Stop();
                MessageBox.Show("時間到，遊戲結束\r\n得分：" + score.ToString() + "分");
                whs();
                pbox[0].Visible = false;                    
                reset();
            }
            else                                                                                    //秒數遞減
            {
                sec -= 1;
                label1.Text = "時間：" + sec.ToString() + "秒";
            }
        }

        void gamestart()
        {
            timer1.Start();                                                                         //倒計時開始
            timer2.Start();
            timer3.Start();
            timer1.Interval = 1000;                                                                 //每一秒執行一次
            timer2.Interval = 600;
            timer3.Interval = 450;
            button1.Visible = false;                                                                //開始遊戲消失
            comboBox2.Visible = false;
            label1.Visible = true;                                                                  //時間出現
            label2.Visible = true;                                                                  //分數出現
            pbox[0].Visible = true;
            textBox2.Visible = false;
            textBox3.Visible = false;
        }

        void mole()
        {
            pbox[0] = new PictureBox();                                                             //配置PictureBox實體
            pbox[0].Image = Image.FromFile("mole.png");
            pbox[0].SizeMode = PictureBoxSizeMode.StretchImage;
            pbox[0].BackColor = Color.Transparent;
            pbox[0].Width = w_h;                                                                    //地鼠的寬
            pbox[0].Height = w_h;                                                                   //地鼠的高
            pbox[0].MouseDown += mole_mousedown;                                                    //設定地鼠的MouseDown事件，計算得分
            this.Controls.Add(pbox[0]);                                                             //把地鼠加入表單
            pbox[0].Location = new Point(msx , msy);
            pbox[0].Visible = false;       
        }

        private void mole_mousedown(object sender, MouseEventArgs e)                                //按下地鼠後會執行加分
        {    
            if(timer1.Enabled==true)
            {
                sctotal();
                pbox[0].Visible = false;
            }
            else
            {
                pbox[0].Visible = true;
                MessageBox.Show("遊戲已暫停,請點擊繼續");
            }
        }

        void gameover()
        {
            timer1.Stop();                                                                          //倒計時結束
            timer2.Stop();
            timer3.Stop();
            button1.Visible = true;
            comboBox2.Visible = true;
            label1.Visible = false;                                                                 //時間隱藏
            label2.Visible = false;                                                                 //分數隱藏          
            label6.Visible = false;
            pbox[0].Visible = false;           
        }

        void sctotal()                                                                              //程式執行時點擊圖片分數增加
        {
            if (timer1.Enabled == true)
            {
                score += 10;
                label2.Text = "得分：" + score.ToString();
                label6.Visible = true;
                label6.Text = "+10";
            }
            else
            {
                MessageBox.Show("遊戲已暫停,請點擊繼續");
            }
        }

        void reset()
        {
            sec = 15;
            score = 0;

            label4.Visible = false;
            label5.Visible = true;
            pbox[0].Visible=false;
            comboBox1.Visible = false;
            comboBox2.Visible = true;
            textBox1.Enabled = true;
            textBox1.Text = "";
            button1.Visible = true;
            label1.Visible = false;                                                                 //時間隱藏
            label2.Visible = false;                                                                 //分數隱藏 
        }

        void whs()
        {
            string strName = "name.txt";
            string strScore = "score.txt";
            FileStream fName = null, fScore = null;
            string Name;
            string Score;
            byte[] data;


            Name = textBox1.Text + "\r\n";
            Score = Convert.ToString(score) + "\r\n";

            try
            {
                fName = File.Open(strName, FileMode.Append, FileAccess.Write);
                fScore = File.Open(strScore, FileMode.Append, FileAccess.Write);

                data = Encoding.Default.GetBytes(Name);
                fName.Write(data, 0, data.Length);

                data = Encoding.Default.GetBytes(Score);
                fScore.Write(data, 0, data.Length);
            }
            catch (Exception )
            {
                MessageBox.Show("error");
            }
            finally
            {
                fName.Close();
                fScore.Close();
            }
        }

        void read()
        {
            string strName = "name.txt";
            string strScore = "score.txt";
            string str;

            textBox2.Clear();
            textBox2.Visible = true;

            try
            {
                names = File.ReadAllLines(strName);
                scores = File.ReadAllLines(strScore);
            }
            catch (Exception)
            {
                MessageBox.Show("error");
            }

            for (int i = 0; i < names.Length; i++)
            {
                str = names[i] + ", " + scores[i];
                textBox2.AppendText(str + "\r\n");
                textBox2.ReadOnly = true;
            }
        }

        void ranking()
        {
            int len;
            ps[] d;
            string nameTmp;
            int scoreTmp;
            string str;
            len = names.Length;
            d = new ps[len];

            textBox2.Visible = false;
            textBox3.Clear();
            textBox3.Visible = true;
            textBox3.ReadOnly = true;

            for (int i = 0; i < len; i++)
            {
                d[i].Name = names[i];
                d[i].fscore = Convert.ToInt32(scores[i]);
            }

            for (int i = 0; i < len - 1; i++)
            {
                for (int j = len - 1; j >= i + 1; j--)
                {
                    if (d[j].fscore > d[j - 1].fscore)
                    {
                        nameTmp = d[j].Name;
                        d[j].Name = d[j - 1].Name;
                        d[j - 1].Name = nameTmp;

                        scoreTmp = d[j].fscore;
                        d[j].fscore = d[j - 1].fscore;
                        d[j - 1].fscore = scoreTmp;
                    }
                }
            }

            for (int i = 0; i < len; i++)
            {
                str = "第" + (i + 1) + "名" + d[i].Name + ", " + Convert.ToInt32(d[i].fscore);
                textBox3.AppendText(str + "\r\n");
            }
        }
        //事件----------------------------------------------------------------------------------------------------       
        //遊戲開始------------------------------------------------------------------------------------------------
        private void button1_Click(object sender, EventArgs e)
        {
            if (sec != 15 && score != 0)
            {
                sec = 15;
                score = 0;

                label1.Text = "時間：" + sec.ToString()+"秒";
                label2.Text = "得分：" + score.ToString();
            }
            else
            {
                if (textBox1.Text == "")
                {
                    MessageBox.Show("請輸入姓名再開始遊戲");
                }
                else
                {

                    label4.Visible = true;
                    label5.Visible = false;
                    textBox1.Enabled = false;
                    comboBox1.Visible = true;
                    gamestart();                                                                    //呼叫遊戲開始畫面
                    label1.Text = "時間：" + sec.ToString()+"秒";
                    label2.Text = "得分：" + score.ToString();
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            sub();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            Random rd = new Random();                                                               //建立亂數產生器
            int x = rd.Next(3);                                                                     //建立x軸亂數
            int y = rd.Next(2);                                                                     //建立y軸亂數         

            pbox[0].Location = new Point(msx + x * mx, msy+ y * my);                                //地鼠亂數產生的位置
            pbox[0].Visible = true;
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            if(label6.Visible==true)
            {
                label6.Visible = false;
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string select = comboBox1.SelectedItem.ToString();

            if (select == "Stop")                                                                   //遊戲暫停
            {
                timer1.Stop();
                timer2.Stop();
                timer3.Stop();
                label1.Text = "時間：" + sec.ToString() + "秒";
            }
            else if (select == "Continue")                                                          //遊戲繼續
            {
                timer1.Start();
                timer2.Start();
                timer3.Start();
            }
            else if (select == "Finish")                                                            //遊戲結束
            {
                gameover();                                                                         //呼叫強制遊戲結束的自訂函式
                pbox[0].Visible = false;
                MessageBox.Show("遊戲結束\r\n" + "剩餘時間：" + sec.ToString() + "秒 "
                                 + "\r\n" + "得分：" + score.ToString() + "分");
                whs();
                reset();
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            string select = comboBox2.SelectedItem.ToString();

            if (select == "History Score")
            {
                read();
            }
            else if (select == "Ranking List")
            {
                read();
                ranking();
            }
        }        
    }
}
