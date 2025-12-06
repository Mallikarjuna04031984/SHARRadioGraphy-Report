namespace WindowsFormsApplication1
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource1 = new Microsoft.Reporting.WinForms.ReportDataSource();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.Job_DetailsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.SHARDataSet = new WindowsFormsApplication1.SHARDataSet();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.Submit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Stagecmb = new System.Windows.Forms.ComboBox();
            this.MotorRefcmb = new System.Windows.Forms.ComboBox();
            this.JobNocmb = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Job_DetailsTableAdapter = new WindowsFormsApplication1.SHARDataSetTableAdapters.Job_DetailsTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.Job_DetailsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SHARDataSet)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Job_DetailsBindingSource
            // 
            this.Job_DetailsBindingSource.DataMember = "Job Details";
            this.Job_DetailsBindingSource.DataSource = this.SHARDataSet;
            // 
            // SHARDataSet
            // 
            this.SHARDataSet.DataSetName = "SHARDataSet";
            this.SHARDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            // 
            this.reportViewer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.reportViewer1.DocumentMapCollapsed = true;
            this.reportViewer1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            reportDataSource1.Name = "SharDataSet";
            reportDataSource1.Value = this.Job_DetailsBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource1);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "WindowsFormsApplication1.Report1.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(3, 130);
            this.reportViewer1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.Size = new System.Drawing.Size(865, 928);
            this.reportViewer1.TabIndex = 0;
            // 
            // Submit
            // 
            this.Submit.BackColor = System.Drawing.Color.DarkTurquoise;
            this.Submit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Submit.Location = new System.Drawing.Point(746, 63);
            this.Submit.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Submit.Name = "Submit";
            this.Submit.Size = new System.Drawing.Size(112, 37);
            this.Submit.TabIndex = 1;
            this.Submit.Text = "Search";
            this.Submit.UseVisualStyleBackColor = false;
            this.Submit.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 21);
            this.label1.TabIndex = 3;
            this.label1.Text = "Job No*:";
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.Stagecmb);
            this.groupBox1.Controls.Add(this.MotorRefcmb);
            this.groupBox1.Controls.Add(this.JobNocmb);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.Submit);
            this.groupBox1.Location = new System.Drawing.Point(3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(865, 118);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            // 
            // Stagecmb
            // 
            this.Stagecmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Stagecmb.FormattingEnabled = true;
            this.Stagecmb.Location = new System.Drawing.Point(459, 38);
            this.Stagecmb.Name = "Stagecmb";
            this.Stagecmb.Size = new System.Drawing.Size(275, 29);
            this.Stagecmb.TabIndex = 11;
            // 
            // MotorRefcmb
            // 
            this.MotorRefcmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.MotorRefcmb.FormattingEnabled = true;
            this.MotorRefcmb.Location = new System.Drawing.Point(114, 75);
            this.MotorRefcmb.Name = "MotorRefcmb";
            this.MotorRefcmb.Size = new System.Drawing.Size(273, 29);
            this.MotorRefcmb.TabIndex = 10;
            // 
            // JobNocmb
            // 
            this.JobNocmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.JobNocmb.FormattingEnabled = true;
            this.JobNocmb.Location = new System.Drawing.Point(114, 28);
            this.JobNocmb.Name = "JobNocmb";
            this.JobNocmb.Size = new System.Drawing.Size(273, 29);
            this.JobNocmb.TabIndex = 9;
            this.JobNocmb.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 79);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 21);
            this.label3.TabIndex = 6;
            this.label3.Text = "MotorRef No:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(402, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 21);
            this.label2.TabIndex = 5;
            this.label2.Text = "Stage:";
            // 
            // Job_DetailsTableAdapter
            // 
            this.Job_DetailsTableAdapter.ClearBeforeFill = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkCyan;
            this.ClientSize = new System.Drawing.Size(869, 1061);
            this.Controls.Add(this.reportViewer1);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "SHAR Radiography Report";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Job_DetailsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SHARDataSet)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }


        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource Job_DetailsBindingSource;
        private SHARDataSet SHARDataSet;
        private SHARDataSetTableAdapters.Job_DetailsTableAdapter Job_DetailsTableAdapter;
        private System.Windows.Forms.Button Submit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox JobNocmb;
        private System.Windows.Forms.ComboBox MotorRefcmb;
        private System.Windows.Forms.ComboBox Stagecmb;
    }
}

