namespace BUMANGLAG_IT202WM_LABACT3CDBS_MIDTERM
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtBudget;
        private System.Windows.Forms.TextBox txtCost;
        private System.Windows.Forms.ComboBox cmbUrgency;
        private System.Windows.Forms.TextBox txtImportance;
        private System.Windows.Forms.ComboBox cmbRisk;
        private System.Windows.Forms.Button btnEvaluate;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblBudget;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.Label lblUrgency;
        private System.Windows.Forms.Label lblImportance;
        private System.Windows.Forms.Label lblRisk;
        private System.Windows.Forms.Label lblOutput;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.GroupBox grpResult;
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
            this.txtBudget = new System.Windows.Forms.TextBox();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.cmbUrgency = new System.Windows.Forms.ComboBox();
            this.txtImportance = new System.Windows.Forms.TextBox();
            this.cmbRisk = new System.Windows.Forms.ComboBox();
            this.btnEvaluate = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblBudget = new System.Windows.Forms.Label();
            this.lblCost = new System.Windows.Forms.Label();
            this.lblUrgency = new System.Windows.Forms.Label();
            this.lblImportance = new System.Windows.Forms.Label();
            this.lblRisk = new System.Windows.Forms.Label();
            this.lblOutput = new System.Windows.Forms.Label();
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.grpResult = new System.Windows.Forms.GroupBox();
            this.grpInput.SuspendLayout();
            this.grpResult.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtBudget
            // 
            this.txtBudget.Location = new System.Drawing.Point(177, 38);
            this.txtBudget.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtBudget.Name = "txtBudget";
            this.txtBudget.Size = new System.Drawing.Size(126, 26);
            this.txtBudget.TabIndex = 0;
            // 
            // txtCost
            // 
            this.txtCost.Location = new System.Drawing.Point(177, 88);
            this.txtCost.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtCost.Name = "txtCost";
            this.txtCost.Size = new System.Drawing.Size(126, 26);
            this.txtCost.TabIndex = 1;
            // 
            // cmbUrgency
            // 
            this.cmbUrgency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrgency.FormattingEnabled = true;
            this.cmbUrgency.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.cmbUrgency.Location = new System.Drawing.Point(177, 138);
            this.cmbUrgency.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbUrgency.Name = "cmbUrgency";
            this.cmbUrgency.Size = new System.Drawing.Size(126, 28);
            this.cmbUrgency.TabIndex = 2;
            // 
            // txtImportance
            // 
            this.txtImportance.Location = new System.Drawing.Point(177, 188);
            this.txtImportance.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtImportance.Name = "txtImportance";
            this.txtImportance.Size = new System.Drawing.Size(126, 26);
            this.txtImportance.TabIndex = 3;
            // 
            // cmbRisk
            // 
            this.cmbRisk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRisk.FormattingEnabled = true;
            this.cmbRisk.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.cmbRisk.Location = new System.Drawing.Point(177, 238);
            this.cmbRisk.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbRisk.Name = "cmbRisk";
            this.cmbRisk.Size = new System.Drawing.Size(126, 28);
            this.cmbRisk.TabIndex = 4;
            // 
            // btnEvaluate
            // 
            this.btnEvaluate.Location = new System.Drawing.Point(34, 300);
            this.btnEvaluate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnEvaluate.Name = "btnEvaluate";
            this.btnEvaluate.Size = new System.Drawing.Size(112, 38);
            this.btnEvaluate.TabIndex = 5;
            this.btnEvaluate.Text = "Evaluate";
            this.btnEvaluate.UseVisualStyleBackColor = true;
            this.btnEvaluate.Click += new System.EventHandler(this.btnEvaluate_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(191, 300);
            this.btnReset.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(112, 38);
            this.btnReset.TabIndex = 6;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lblBudget
            // 
            this.lblBudget.AutoSize = true;
            this.lblBudget.Location = new System.Drawing.Point(30, 41);
            this.lblBudget.Name = "lblBudget";
            this.lblBudget.Size = new System.Drawing.Size(65, 20);
            this.lblBudget.TabIndex = 7;
            this.lblBudget.Text = "Budget:";
            // 
            // lblCost
            // 
            this.lblCost.AutoSize = true;
            this.lblCost.Location = new System.Drawing.Point(30, 91);
            this.lblCost.Name = "lblCost";
            this.lblCost.Size = new System.Drawing.Size(46, 20);
            this.lblCost.TabIndex = 8;
            this.lblCost.Text = "Cost:";
            // 
            // lblUrgency
            // 
            this.lblUrgency.AutoSize = true;
            this.lblUrgency.Location = new System.Drawing.Point(30, 141);
            this.lblUrgency.Name = "lblUrgency";
            this.lblUrgency.Size = new System.Drawing.Size(72, 20);
            this.lblUrgency.TabIndex = 9;
            this.lblUrgency.Text = "Urgency:";
            // 
            // lblImportance
            // 
            this.lblImportance.AutoSize = true;
            this.lblImportance.Location = new System.Drawing.Point(30, 191);
            this.lblImportance.Name = "lblImportance";
            this.lblImportance.Size = new System.Drawing.Size(140, 20);
            this.lblImportance.TabIndex = 10;
            this.lblImportance.Text = "Importance (1-10):";
            // 
            // lblRisk
            // 
            this.lblRisk.AutoSize = true;
            this.lblRisk.Location = new System.Drawing.Point(30, 241);
            this.lblRisk.Name = "lblRisk";
            this.lblRisk.Size = new System.Drawing.Size(85, 20);
            this.lblRisk.TabIndex = 11;
            this.lblRisk.Text = "Risk Level:";
            // 
            // lblOutput
            // 
            this.lblOutput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOutput.Location = new System.Drawing.Point(22, 38);
            this.lblOutput.Name = "lblOutput";
            this.lblOutput.Size = new System.Drawing.Size(450, 300);
            this.lblOutput.TabIndex = 12;
            this.lblOutput.Text = "Results will appear here...";
            // 
            // grpInput
            // 
            this.grpInput.Controls.Add(this.lblBudget);
            this.grpInput.Controls.Add(this.txtBudget);
            this.grpInput.Controls.Add(this.lblRisk);
            this.grpInput.Controls.Add(this.txtCost);
            this.grpInput.Controls.Add(this.lblImportance);
            this.grpInput.Controls.Add(this.cmbUrgency);
            this.grpInput.Controls.Add(this.lblUrgency);
            this.grpInput.Controls.Add(this.txtImportance);
            this.grpInput.Controls.Add(this.lblCost);
            this.grpInput.Controls.Add(this.cmbRisk);
            this.grpInput.Controls.Add(this.btnEvaluate);
            this.grpInput.Controls.Add(this.btnReset);
            this.grpInput.Location = new System.Drawing.Point(14, 15);
            this.grpInput.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpInput.Name = "grpInput";
            this.grpInput.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpInput.Size = new System.Drawing.Size(338, 362);
            this.grpInput.TabIndex = 13;
            this.grpInput.TabStop = false;
            this.grpInput.Text = "Decision Factors";
            // 
            // grpResult
            // 
            this.grpResult.Controls.Add(this.lblOutput);
            this.grpResult.Location = new System.Drawing.Point(358, 15);
            this.grpResult.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpResult.Name = "grpResult";
            this.grpResult.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpResult.Size = new System.Drawing.Size(493, 362);
            this.grpResult.TabIndex = 14;
            this.grpResult.TabStop = false;
            this.grpResult.Text = "Evaluation Results";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(865, 391);
            this.Controls.Add(this.grpResult);
            this.Controls.Add(this.grpInput);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Life Decision Support System";
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            this.grpResult.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
    }
}

