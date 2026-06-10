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

namespace CRUDMahasiswaADO
{
    public partial class RekapMahasiswa : Form
    {
        string connectionString =
    "Data Source=SAZZAD_LAPTOP\\SQLSERVERDEV;Initial Catalog=DBAkademikADO;Integrated Security=True";
        public RekapMahasiswa()
        {
            InitializeComponent();
        }

        private void RekapMahasiswa_Load(object sender, EventArgs e)
        {
            // Year picker
            dtpTanggalMasuk.Format = DateTimePickerFormat.Custom;
            dtpTanggalMasuk.CustomFormat = "yyyy";
            dtpTanggalMasuk.ShowUpDown = true;

            // Temporary Prodi list
            cmbProdi.Items.Clear();

            cmbProdi.Items.Add("2123");
            cmbProdi.Items.Add("2124");
            cmbProdi.Items.Add("2125");

            cmbProdi.SelectedIndex = 0;

            btnCetak.Enabled = false;
        }

        private void btnLoad_Click(object sender, EventArgs e)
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
                        cmbProdi.Text
                    );

                    cmd.Parameters.AddWithValue(
                        "@inTglMasuk",
                        dtpTanggalMasuk.Value.Year.ToString()
                    );

                    SqlDataAdapter da =
                        new SqlDataAdapter(cmd);

                    DataTable dt =
                        new DataTable();

                    da.Fill(dt);

                    dgvPreview.DataSource = dt;

                    if (dt.Rows.Count > 0)
                    {
                        btnCetak.Enabled = true;
                    }
                    else
                    {
                        btnCetak.Enabled = false;

                        MessageBox.Show(
                            "Data tidak ditemukan"
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCetak_Click(object sender, EventArgs e)
        {
            Report frm = new Report(
                cmbProdi.Text,
                dtpTanggalMasuk.Value.Year
            );

            frm.Show();
        }
    }
}
