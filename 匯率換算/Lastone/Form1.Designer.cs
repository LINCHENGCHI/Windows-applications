namespace Lastone
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            美金換台幣 = new Button();
            button2 = new Button();
            txtAmount1 = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // 美金換台幣
            // 
            美金換台幣.Location = new Point(471, 140);
            美金換台幣.Name = "美金換台幣";
            美金換台幣.Size = new Size(75, 23);
            美金換台幣.TabIndex = 0;
            美金換台幣.Text = "美金換台幣";
            美金換台幣.UseVisualStyleBackColor = true;
            美金換台幣.Click += 美金換台幣_Click;
            // 
            // button2
            // 
            button2.Location = new Point(580, 140);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 1;
            button2.Text = "日幣換台幣";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // txtAmount1
            // 
            txtAmount1.Location = new Point(313, 141);
            txtAmount1.Name = "txtAmount1";
            txtAmount1.Size = new Size(100, 23);
            txtAmount1.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(245, 148);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 3;
            label1.Text = "金額";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(txtAmount1);
            Controls.Add(button2);
            Controls.Add(美金換台幣);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button 美金換台幣;
        private Button button2;
        private TextBox txtAmount1;
        private Label label1;
    }
}
