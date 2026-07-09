namespace ornekdegiskenler
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double ders1=Convert.ToDouble(textBox1.Text);
            double ders2=Convert.ToDouble(textBox2.Text);
            double ders3=Convert.ToDouble(textBox3.Text);
            double ort = (ders1 + ders2 + ders3) / 3;
            textBox4.Text=ort.ToString();
        }
    }
}
