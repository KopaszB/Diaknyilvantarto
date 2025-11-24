using MySqlConnector;
using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPF_diakNyilvantarto
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string connString = "server=localhost;user=root;password =;database=diak_gyak;";
        private int selectedId;
        public MainWindow()
        {
            InitializeComponent();
            AdatBetolt();
        }
        private void AdatBetolt() 
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT * FROM diakok";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    MySqlDataAdapter da = new MySqlDataAdapter(cmd); //mini adatbázis-motor, ami SQL-t futtat → eredményt táblába pakol.
                    DataTable dt = new DataTable(); //egy memória-beli tábla, ebbe fog betöltődni a lekérdezés eredménye
                    da.Fill(dt); // lefuttatja a SQL parancsot, visszakapja az adatbázis adatait,ezeket soronként és oszloponként beteszi a DataTable-be
                    //saját dataview létrehozása
                    /*
                    DataView rendezve = new DataView(dt);
                    rendezve.Sort = "nev ASC";
                    diakGrid.ItemsSource = rendezve;
                    */
                    diakGrid.ItemsSource = dt.DefaultView; 
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hiba az adatbetöltés során!");
                }
            }
            
        }

        private void diakGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DataRowView row = (DataRowView)diakGrid.SelectedItem;
            if (row == null)
                return;
            else
            {
                int.TryParse(row["id"].ToString(), out selectedId);
                txtNev.Text = row["nev"].ToString();
                txtEletkor.Text = row["eletkor"].ToString();
                txtOsztaly.Text = row["osztaly"].ToString();
            }
        }

        private void Button_Click_Add(object sender, RoutedEventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                string nev = txtNev.Text;
                int eletkor;
                string osztaly = txtOsztaly.Text;
                if (!int.TryParse(txtEletkor.Text, out eletkor)) return;

                conn.Open();
                MySqlCommand cmd = new MySqlCommand(
                    "INSERT INTO diakok (nev, eletkor, osztaly) VALUES (@n, @e, @o)", conn);

                cmd.Parameters.AddWithValue("@n", nev);
                cmd.Parameters.AddWithValue("@e", eletkor);
                cmd.Parameters.AddWithValue("@o", osztaly);

                cmd.ExecuteNonQuery();
            }
            AdatBetolt();
        }

        private void Button_Click_Update(object sender, RoutedEventArgs e)
        {
            if (selectedId == -1) return;

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(
                    "UPDATE diakok SET nev=@n, eletkor=@e, osztaly=@o WHERE id=@id", conn);

                cmd.Parameters.AddWithValue("@n", txtNev.Text);
                cmd.Parameters.AddWithValue("@e", int.Parse(txtEletkor.Text));
                cmd.Parameters.AddWithValue("@o", txtOsztaly.Text);
                cmd.Parameters.AddWithValue("@id", selectedId);

                cmd.ExecuteNonQuery();
            }
            AdatBetolt();
        }

        private void Button_Click_Delete(object sender, RoutedEventArgs e)
        {
            if (selectedId == -1) return;
            var result = MessageBox.Show("Elem végleges törlése","Törlés",MessageBoxButton.OKCancel,MessageBoxImage.Warning);
            if (result==MessageBoxResult.OK)
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand("DELETE FROM diakok WHERE id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", selectedId);
                    cmd.ExecuteNonQuery();
                }
                AdatBetolt();
            }
            else
            {
                return;
            }

        }

        private void Button_Click_Refresh(object sender, RoutedEventArgs e)
        {
            txtNev.Clear();
            txtEletkor.Clear();
            txtOsztaly.Clear();
            AdatBetolt();
        }

        private void Button_Click_Search(object sender, RoutedEventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(
                    "SELECT * FROM diakok WHERE nev LIKE @k", conn);
                cmd.Parameters.AddWithValue("@k", "%" + txtNev.Text + "%");

                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                diakGrid.ItemsSource = dt.DefaultView;
            }
        }
    }
}