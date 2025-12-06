using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//RDLC  reprt width  should be lessthan the paer size selects, if not adds bank page in between each page and  
//ConsumeContainerWHiteSpace should be true if not adds a blnk page at the end of the report.


namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        static string Connectionstring = ConfigurationManager.ConnectionStrings["WindowsFormsApplication1.Properties.Settings.SHARConnectionString"].ConnectionString;
        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'SHARDataSet.Job_Details' table. You can move, or remove it, as needed.
            // this.Job_DetailsTableAdapter.Fill(this.SHARDataSet.Job_Details);
            // TODO: This line of code loads data into the 'SHARDataSet.Job_Details' table. You can move, or remove it, as needed.
            //  this.Job_DetailsTableAdapter.Fill(this.SHARDataSet.Job_Details);
            getJobDetails();
            this.reportViewer1.RefreshReport();
            this.reportViewer1.Visible = false;

        }


        private void button1_Click(object sender, EventArgs e)
        {
        
            reportViewer1.ProcessingMode = ProcessingMode.Local;
            using (SqlConnection Con = new SqlConnection(Connectionstring))
            {
                 System.Data.DataSet ds = GetDataSet();
                //reportViewer1.LocalReport.ReportPath = "Report1.rdlc";
                ReportDataSource rds = new ReportDataSource("SharDataSet", ds.Tables[0]);
                this.reportViewer1.LocalReport.DataSources.Clear();
                this.reportViewer1.LocalReport.DataSources.Add(rds);
               // this.bindingSource1.DataSource = rds;
                this.Job_DetailsBindingSource.DataSource = rds;
                this.reportViewer1.RefreshReport();
                reportViewer1.Visible = true;
            }
            //PDF Export report file name
            reportViewer1.LocalReport.DisplayName = JobNocmb.SelectedItem.ToString();
        }
        private DataSet GetDataSet()
        {
            
            using (SqlConnection Con = new SqlConnection(Connectionstring))
            {
                string cmd = "Select * from[Job Details] where NDTJobNo = '" + JobNocmb.SelectedItem.ToString() + "'";
                    if(MotorRefcmb.SelectedIndex>0)
                        cmd+= "AND MotorRefNo='" + MotorRefcmb.SelectedItem.ToString() +"'";
                    if(Stagecmb.SelectedIndex>0)
                    cmd+= "AND Stage='" + Stagecmb.SelectedItem.ToString() + "'";
             //   SqlCommand Com = new SqlCommand("select * from [Job Details] where [NDTJobNo]='" +JobNocmb.SelectedItem.ToString() + "' or ");
                SqlCommand Com = new SqlCommand(cmd);
                Con.Open();
                Com.Connection = Con;
                Com.CommandType = CommandType.Text;
                string commandstring = string.Empty;

                
                using (SqlDataAdapter da = new SqlDataAdapter())
                {
                    Com.Connection = Con;
                    da.SelectCommand = Com;
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    return (ds);
                }
            }
        }

        private void getJobDetails()
        {
            using (SqlConnection Con = new SqlConnection(Connectionstring))
            {
                SqlCommand Com = new SqlCommand();
                Con.Open();
                Com.Connection = Con;
                Com.CommandType = CommandType.Text;
                string commandstring = string.Empty;
                Com.CommandText = "select NDTJobNo from [Job Details] ";
                
                SqlDataReader JReader= Com.ExecuteReader();
                while(JReader.Read())
                {
                    if (!JobNocmb.Items.Contains(JReader[0].ToString()))
                    {
                        JobNocmb.Items.Add(JReader[0].ToString());
                    }
                    
                }
                JReader.Close();

            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.reportViewer1.Visible = false;
            MotorRefcmb.Items.Clear();
            Stagecmb.Items.Clear();
            using (SqlConnection Con = new SqlConnection(Connectionstring))
            {
                MotorRefcmb.Items.Add("");
                Stagecmb.Items.Add("");
                SqlCommand Com = new SqlCommand();
                Con.Open();
                Com.Connection = Con;
                Com.CommandType = CommandType.Text;
                string commandstring = string.Empty;
                Com.CommandText = "select MotorRefNo,Stage from [Job Details] where [NDTJobNo]='" + JobNocmb.SelectedItem.ToString() + "'  ";

                SqlDataReader MSReader = Com.ExecuteReader();
                while (MSReader.Read())
                {
                    if (!MotorRefcmb.Items.Contains(MSReader[0].ToString()))
                    {
                        MotorRefcmb.Items.Add(MSReader[0].ToString());
                    }
                    if (!Stagecmb.Items.Contains(MSReader[1].ToString()))
                    {
                        Stagecmb.Items.Add(MSReader[1].ToString());
                    }
                }
                MSReader.Close();
            }
         }
    }
}
