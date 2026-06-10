using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using CrystalDecisions.CrystalReports.Engine;

namespace CRUDMahasiswaADO
{
    public partial class Report : Form
    {
        string connectionString =
        "Data Source=SAZZAD_LAPTOP\\SQLSERVERDEV;Initial Catalog=DBAkademikADO;Integrated Security=True";

        string prodi;
        int tahun;
        public Report(string p, int t)
        {
            InitializeComponent();

            prodi = p;
            tahun = t;
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void Report_Load(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand cmd =
                        new SqlCommand("sp_Report", conn);

                    cmd.CommandType =
                        CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@inProdi",
                        prodi
                    );

                    cmd.Parameters.AddWithValue(
                        "@inTglMasuk",
                        tahun.ToString()
                    );

                    SqlDataAdapter da =
                        new SqlDataAdapter(cmd);

                    DataTable dt =
                        new DataTable();

                    da.Fill(dt);

                    ListMahasiswa rpt =
                        new ListMahasiswa();

                    rpt.SetDataSource(dt);

                    crystalReportViewer1.ReportSource =
                        rpt;

                    crystalReportViewer1.Refresh();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
