namespace hw05_Calculate_discount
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
            txtAmount = new TextBox();
            label1 = new Label();
            label2 = new Label();
            chkMember = new CheckBox();
            btnCalculate = new Button();
            label3 = new Label();
            lblResult = new TextBox();
            label4 = new Label();
            SuspendLayout();
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(301, 79);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(228, 27);
            txtAmount.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(301, 56);
            label1.Name = "label1";
            label1.Size = new Size(124, 20);
            label1.TabIndex = 1;
            label1.Text = "กรอกยอดซื้อทั้งหมด";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(301, 116);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 2;
            // 
            // chkMember
            // 
            chkMember.AutoSize = true;
            chkMember.Location = new Point(375, 122);
            chkMember.Name = "chkMember";
            chkMember.Size = new Size(94, 24);
            chkMember.TabIndex = 3;
            chkMember.Text = "เป็นสมาชิก";
            chkMember.UseVisualStyleBackColor = true;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(375, 164);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(94, 29);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "ยืนยัน";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click_1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(469, 72);
            label3.Name = "label3";
            label3.Size = new Size(0, 20);
            label3.TabIndex = 5;
            // 
            // lblResult
            // 
            lblResult.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(243, 204);
            lblResult.Multiline = true;
            lblResult.Name = "lblResult";
            lblResult.ScrollBars = ScrollBars.Vertical;
            lblResult.Size = new Size(365, 219);
            lblResult.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(301, 9);
            label4.Name = "label4";
            label4.Size = new Size(221, 28);
            label4.TabIndex = 7;
            label4.Text = "โปรแกรมคำนวณส่วนลด";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(820, 450);
            Controls.Add(label4);
            Controls.Add(lblResult);
            Controls.Add(label3);
            Controls.Add(btnCalculate);
            Controls.Add(chkMember);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtAmount);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtAmount;
        private Label label1;
        private Label label2;
        private CheckBox chkMember;
        private Button btnCalculate;
        private Label label3;
        private TextBox lblResult;
        private Label label4;
    }
}
