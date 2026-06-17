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
using System.Windows.Forms.DataVisualization.Charting;

namespace CRUDMahasiswaADO
{
    public partial class Dashboard : Form
    {
        string connectionString =
        "Data Source=SAZZAD_LAPTOP\\SQLSERVERDEV;Initial Catalog=DBAkademikADO;Integrated Security=True";
        
        public Dashboard()
        {
            InitializeComponent();
        }

        private void chartProdi_Load(object sender, EventArgs e)
        {
            LoadChart();
        }

        private void LoadChart()
        {
            try
            {
                DataTable dt = new DataTable();

                using (SqlConnection conn =
                    new SqlConnection(connectionString))
                {
                    SqlDataAdapter da =
                        new SqlDataAdapter(
                            "sp_DashBoard",
                            conn);

                    da.SelectCommand.CommandType =
                        CommandType.StoredProcedure;

                    da.Fill(dt);
                }

                chartProdi.Series.Clear();

                Series s =
                    chartProdi.Series.Add("Mahasiswa");

                chartProdi.Titles.Clear();
                chartProdi.Titles.Add("Jumlah Mahasiswa per Kode Prodi");

                s.ChartType =
                    SeriesChartType.Column;

                foreach (DataRow row in dt.Rows)
                {
                    s.Points.AddXY(
                        row["KodeProdi"].ToString(),
                        Convert.ToInt32(row["JmlMhs"])
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


    }
}
