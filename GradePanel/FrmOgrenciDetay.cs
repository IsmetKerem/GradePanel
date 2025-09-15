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


namespace GradePanel
{
    public partial class FrmOgrenciDetay : Form
    {
        public FrmOgrenciDetay()
        {
            InitializeComponent();
        }
        public string numara;


        SqlConnection baglanti = new SqlConnection(@"Data Source=localhost;Initial Catalog=DbNotKayit;Integrated Security=True");
        // Data Source=localhost;Initial Catalog=DbNotKayit;Integrated Security=True;Trust Server Certificate=True
        private void FrmOgrenciDetay_Load(object sender, EventArgs e)
        {
            lblogrnumara.Text= numara;
            baglanti.Open();
            SqlCommand komut = new SqlCommand("Select * From TBLDERS where OGRNUMARA=@p1", baglanti);
            komut.Parameters.AddWithValue("@p1", numara);
            SqlDataReader dr = komut.ExecuteReader();
            while (dr.Read()) 
            {
                lbladsoyad.Text = dr[2].ToString()+" " + dr[3].ToString();
                lblsinav1.Text = dr[4].ToString();
                lblsinav2.Text = dr[5].ToString();
                lblsinav3.Text = dr[6].ToString();
                lblortalama.Text = dr[7].ToString();
                lbldurum.Text = dr[8].ToString();
                if (lbldurum.Text=="True")
                {
                    lbldurum.Text = "Geçti";
                }
                if (lbldurum.Text=="False")
                {
                    lbldurum.Text = "Kaldı";
                }

            }
            baglanti.Close();
        }
    }
}
