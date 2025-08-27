namespace Basic_Queuing_Cashier
{
    partial class QueuingForm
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
            q = new Button();
            lblQueue = new Label();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // q
            // 
            q.BackColor = Color.Firebrick;
            q.Font = new Font("OCR A Extended", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            q.ForeColor = Color.White;
            q.Location = new Point(75, 111);
            q.Name = "q";
            q.Size = new Size(217, 151);
            q.TabIndex = 0;
            q.Text = "Cashier";
            q.UseVisualStyleBackColor = false;
            q.Click += btnCashier_Click;
            // 
            // lblQueue
            // 
            lblQueue.AutoSize = true;
            lblQueue.Font = new Font("OCR A Extended", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQueue.ForeColor = Color.White;
            lblQueue.Location = new Point(473, 185);
            lblQueue.Name = "lblQueue";
            lblQueue.Size = new Size(125, 35);
            lblQueue.TabIndex = 1;
            lblQueue.Text = ".....";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("OCR A Extended", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(22, 300);
            label1.Name = "label1";
            label1.Size = new Size(325, 24);
            label1.TabIndex = 2;
            label1.Text = "Click to get a number";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("OCR A Extended", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(353, 95);
            label2.Name = "label2";
            label2.Size = new Size(389, 35);
            label2.TabIndex = 3;
            label2.Text = "Position in queue";
            // 
            // QueuingForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblQueue);
            Controls.Add(q);
            Name = "QueuingForm";
            Text = "QueuingForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button q;
        private Label lblQueue;
        private Label label1;
        private Label label2;
    }
}
