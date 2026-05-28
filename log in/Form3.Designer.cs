namespace log_in
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            calculo = new Button();
            textNota1 = new TextBox();
            textNota2 = new TextBox();
            textNota4 = new TextBox();
            textNota5 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            SuspendLayout();
            // 
            // calculo
            // 
            calculo.Location = new Point(592, 215);
            calculo.Name = "calculo";
            calculo.Size = new Size(94, 29);
            calculo.TabIndex = 0;
            calculo.Text = "calcular ";
            calculo.UseVisualStyleBackColor = true;
            calculo.Click += calculo_Click;
            // 
            // textNota1
            // 
            textNota1.Location = new Point(171, 79);
            textNota1.Name = "textNota1";
            textNota1.Size = new Size(125, 27);
            textNota1.TabIndex = 1;
            // 
            // textNota2
            // 
            textNota2.Location = new Point(171, 181);
            textNota2.Name = "textNota2";
            textNota2.Size = new Size(125, 27);
            textNota2.TabIndex = 2;
            // 
            // textNota4
            // 
            textNota4.Location = new Point(171, 286);
            textNota4.Name = "textNota4";
            textNota4.Size = new Size(125, 27);
            textNota4.TabIndex = 3;
            // 
            // textNota5
            // 
            textNota5.Location = new Point(171, 383);
            textNota5.Name = "textNota5";
            textNota5.Size = new Size(125, 27);
            textNota5.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(196, 56);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 5;
            label1.Text = "label1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(224, 155);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 6;
            label2.Text = "label2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(217, 262);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 7;
            label3.Text = "label3";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(218, 355);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 8;
            label4.Text = "label4";
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textNota5);
            Controls.Add(textNota4);
            Controls.Add(textNota2);
            Controls.Add(textNota1);
            Controls.Add(calculo);
            Name = "Form3";
            Text = "Form3";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button calculo;
        private TextBox textNota1;
        private TextBox textNota2;
        private TextBox textNota4;
        private TextBox textNota5;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
    }
}