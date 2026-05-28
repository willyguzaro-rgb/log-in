namespace log_in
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
            textusr = new TextBox();
            textcontr = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(579, 222);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 0;
            button1.Text = "ingresar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textusr
            // 
            textusr.Location = new Point(199, 135);
            textusr.Name = "textusr";
            textusr.Size = new Size(125, 27);
            textusr.TabIndex = 1;
            // 
            // textcontr
            // 
            textcontr.Location = new Point(199, 236);
            textcontr.Name = "textcontr";
            textcontr.Size = new Size(125, 27);
            textcontr.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(textcontr);
            Controls.Add(textusr);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox textusr;
        private TextBox textcontr;
    }
}
