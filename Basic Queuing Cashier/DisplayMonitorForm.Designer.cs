namespace Basic_Queuing_Cashier
{
    partial class DisplayMonitorForm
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
            label1 = new Label();
            lblNowServing = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Consolas", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(151, 71);
            label1.Name = "label1";
            label1.Size = new Size(299, 43);
            label1.TabIndex = 0;
            label1.Text = "Now Serving...";
            // 
            // lblNowServing
            // 
            lblNowServing.AutoSize = true;
            lblNowServing.Font = new Font("Consolas", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNowServing.ForeColor = Color.White;
            lblNowServing.Location = new Point(151, 172);
            lblNowServing.Name = "lblNowServing";
            lblNowServing.Size = new Size(180, 55);
            lblNowServing.TabIndex = 1;
            lblNowServing.Text = "label2";
            lblNowServing.Click += lblNowServing_Click;
            // 
            // DisplayMonitorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(607, 317);
            Controls.Add(lblNowServing);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "DisplayMonitorForm";
            Text = "DisplayMonitorForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblNowServing;
    }
}