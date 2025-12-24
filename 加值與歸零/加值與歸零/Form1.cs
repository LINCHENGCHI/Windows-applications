namespace 加值與歸零
{
    public partial class Form1 : Form
    {
        // 將 txtHeight 宣告為 TextBox 型別
        private TextBox txtHeight;
        private TextBox txtWeight;
        private Label lblOutput;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double bmi, height, weight;
            height = Convert.ToDouble(txtHeight.Text);
            weight = Convert.ToDouble(txtWeight.Text);
            height = height / 100;
            bmi = weight / (height * height);
            lblOutput.Text = "你的BMI值為" + bmi.ToString("F2");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
