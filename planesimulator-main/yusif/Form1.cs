using System.Media;
namespace Plane_Simulator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        bool isOn = false;

        private void Form1_Load(object sender, EventArgs e)
        {
            light.Visible = false;
        }

        private void landing_prep_Click(object sender, EventArgs e)
        {
            if (isOn)
            {
                SoundPlayer sound = new SoundPlayer(Properties.Resources.landing_prep);
                sound.Play();
            }
            else
            {
                MessageBox.Show("Əvvəlcə təyyarəni işə salın!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void turbulence_Click(object sender, EventArgs e)
        {
            if (isOn)
            {
                SoundPlayer sound = new SoundPlayer(Properties.Resources.turbulence);
                sound.Play();
            }
            else
            {
                MessageBox.Show("Əvvəlcə təyyarəni işə salın!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void belts_Click(object sender, EventArgs e)
        {
            if (isOn)
            {
                SoundPlayer sound = new SoundPlayer(Properties.Resources.belts);
                sound.Play();
            }
            else
            {
                MessageBox.Show("Əvvəlcə təyyarəni işə salın!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void thanks_Click(object sender, EventArgs e)
        {
            if (isOn)
            {
                SoundPlayer sound = new SoundPlayer(Properties.Resources.thanks);
                sound.Play();
            }
            else
            {
                MessageBox.Show("Əvvəlcə təyyarəni işə salın!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void beep_Click(object sender, EventArgs e)
        {
            if (isOn)
            {
                SoundPlayer sound = new SoundPlayer(Properties.Resources.beep);
                sound.Play();
            }
            else
            {
                MessageBox.Show("Əvvəlcə təyyarəni işə salın!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        bool forwardpressed = false;

        private void forward_Click(object sender, EventArgs e)
        {
            if (isOn)
            {
                timer1.Start();
            }
            else
            {
                MessageBox.Show("Əvvəlcə təyyarəni işə salın!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        bool stoppressed = false;

        private void stop_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            speed = 0;
        }

        private void power_Click(object sender, EventArgs e)
        {
            SoundPlayer sound = new SoundPlayer(Properties.Resources.power);
            sound.Play();
            if (isOn)
            {
                isOn = false;
                light.Visible = false;
                timer1.Stop();
                speed = 0;
            }
            else
            {
                isOn = true;
                light.Visible = true;
            }
        }

        private void exit_Click(object sender, EventArgs e)
        {
            if(isOn)
            {
                MessageBox.Show("Əvvəlcə təyyarəni söndürün!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                DialogResult dr = MessageBox.Show("Yeni oyuna başlamaq istəyirsiniz?", "New game", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    plane.Top = 431;
                    light.Top = 371;
                }
                else
                {
                    DialogResult d = MessageBox.Show("Təyyarəni tərk etmək istədiyinizdən əminsiniz?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (d == DialogResult.Yes && !isOn)
                    {
                        Close();
                    }
                }
            }
        }

        int speed = 0;

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (light.Top - speed <= 0)
            {
                light.Top = 0;
                plane.Top = 60;
                timer1.Stop();
            }
            else
            {
                speed++;
                plane.Top -= speed;
                light.Top -= speed;
            }
        }

    }
}
