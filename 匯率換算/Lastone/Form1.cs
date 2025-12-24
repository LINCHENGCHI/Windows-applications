namespace Lastone
{
    public partial class Form1 : Form
    {
        private double amount;

        public Form1()
        {
            InitializeComponent();
        }

        private void 美金換台幣_Click(object sender, EventArgs e)
        {
            const double Rate = 32.1;
            string str = "可換成台幣 = ";
            amount = Convert.ToDouble(txtAmount1.Text);
            MessageBox.Show(str + (amount * Rate).ToString("0.00") + "元");

        }

        private void button2_Click(object sender, EventArgs e)
        {
            const double Rate = 0.22;
            string str = "可換成台幣 = ";
            amount = Convert.ToDouble(txtAmount1.Text);
            MessageBox.Show(str + (amount * Rate).ToString("0.00") + "元");
        }
    }
}
