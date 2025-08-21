namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        // Controles agregados manualmente para la calculadora
        private Label Lblop1;
        private Label Lblop2;
        private Label Lblrta;
        private TextBox Txtop1;
        private TextBox Txtop2;
        private TextBox Txtrta;
        private Button Btnsuma;
        private Button Btnresta;
        private Button Btnprod;
        private Button Btncoc;
        private Button Btnsalir;

        public Form1()
        {
            InitializeComponent();
        }

        private void Btnsuma_Click(object sender, EventArgs e)
        {
            Txtrta.Text = (Int32.Parse(Txtop1.Text) + Int32.Parse(Txtop2.Text)).ToString();
        }

        private void Btnresta_Click(object sender, EventArgs e)
        {
            Txtrta.Text = Convert.ToString(Convert.ToInt32(Txtop1.Text) - Convert.ToInt32(Txtop2.Text));
        }

        private void Btnprod_Click(object sender, EventArgs e)
        {
            Txtrta.Text = (Int32.Parse(Txtop1.Text) * Int32.Parse(Txtop2.Text)).ToString();
        }

        private void Btncoc_Click(object sender, EventArgs e)
        {
            int num = Int32.Parse(Txtop1.Text);
            int den = Int32.Parse(Txtop2.Text);
            if (den != 0)
            {
                Txtrta.Text = (num / den).ToString();
            }
            else
            {
                MessageBox.Show("El divisor no puede ser cero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
