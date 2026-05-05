using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace Lab10_OOP_Kravchenko
{
    public partial class Form1 : Form
    {

        private Thread thread1;
        private Thread thread2;
        private Thread thread3;

        private bool isRunningIDEA = false;
        private bool isRunningMDC4 = false;
        private bool isRunningA5 = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Draw_Rect()
        {
            try
            {
                Random rnd = new Random();
                while (isRunningIDEA)
                {
                    if (panel1.IsHandleCreated)
                    {
                        using (Graphics g = panel1.CreateGraphics())
                        {
                            g.DrawRectangle(Pens.Pink, rnd.Next(0, panel1.Width - 20), rnd.Next(0, panel1.Height - 20), 20, 20);
                        }
                    }
                    Thread.Sleep(50);
                }
            }
            catch { }
        }

        private void Draw_Eclips()
        {
            try
            {
                Random rnd = new Random();
                while (isRunningMDC4)
                {
                    if (panel2.IsHandleCreated)
                    {
                        using (Graphics g = panel2.CreateGraphics())
                        {
                            g.DrawEllipse(Pens.LightBlue, rnd.Next(0, panel2.Width - 20), rnd.Next(0, panel2.Height - 20), 20, 20);
                        }
                    }
                    Thread.Sleep(50);
                }
            }
            catch { }
        }

        private void Rnd_Num()
        {
            try
            {
                Random rnd = new Random();
                while (isRunningA5)
                {
                    string data = rnd.Next(0, 10).ToString();
                    if (richTextBox1.IsHandleCreated)
                    {
                        richTextBox1.Invoke((MethodInvoker)delegate {
                            richTextBox1.AppendText(data + " ");
                        });
                    }
                    Thread.Sleep(100);
                }
            }
            catch { }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (thread1 == null || !thread1.IsAlive)
            {
                isRunningIDEA = true;
                thread1 = new Thread(Draw_Rect);
                thread1.IsBackground = true;
                thread1.Start();
            }
        }

        private void button2_Click(object sender, EventArgs e) => isRunningIDEA = false;

        private void button3_Click(object sender, EventArgs e)
        {
            if (thread2 == null || !thread2.IsAlive)
            {
                isRunningMDC4 = true;
                thread2 = new Thread(Draw_Eclips);
                thread2.IsBackground = true;
                thread2.Start();
            }
        }

        private void button4_Click(object sender, EventArgs e) => isRunningMDC4 = false;

        private void button5_Click(object sender, EventArgs e)
        {
            if (thread3 == null || !thread3.IsAlive)
            {
                isRunningA5 = true;
                thread3 = new Thread(Rnd_Num);
                thread3.IsBackground = true;
                thread3.Start();
            }
        }

        private void button6_Click(object sender, EventArgs e) => isRunningA5 = false;

        private void button7_Click(object sender, EventArgs e)
        {
            button1_Click(null, null);
            button3_Click(null, null);
            button5_Click(null, null);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            isRunningIDEA = false;
            isRunningMDC4 = false;
            isRunningA5 = false;

            panel1.Refresh();
            panel2.Refresh();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            isRunningIDEA = isRunningMDC4 = isRunningA5 = false;
            base.OnFormClosing(e);
        }
    }
}
