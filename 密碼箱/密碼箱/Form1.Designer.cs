namespace 密碼箱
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
            button1 = new Button();
            txtPassword = new TextBox();
            txtOutput = new TextBox();
            txtMessage = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(445, 89);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 0;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(147, 89);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(261, 23);
            txtPassword.TabIndex = 1;
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(113, 329);
            txtOutput.Name = "txtOutput";
            txtOutput.Size = new Size(295, 23);
            txtOutput.TabIndex = 2;
            txtOutput.TextChanged += textBox2_TextChanged;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(133, 268);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(311, 23);
            txtMessage.TabIndex = 3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtMessage);
            Controls.Add(txtOutput);
            Controls.Add(txtPassword);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox txtPassword;
        private TextBox txtOutput;
        private TextBox txtMessage;
    }
}
