using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;

namespace PRG4_Latihan_Quiz_003.Models
{
    public class Mobil
    {
        private readonly string _connectionString;

        private readonly SqlConnection connection;
        public Mobil (IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
            
            connection = new SqlConnection(_connectionString);
        }

        public List<MobilModel> getAllData()
        {
            List<MobilModel> mobilList = new List<MobilModel>();
            try
            {
                string query = "select * from mobil where status='Aktif'";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    MobilModel mobil = new MobilModel
                    {
                        Id = Convert.ToInt32(reader["idMobil"].ToString()),
                        NamaMobil = reader["namaMobil"].ToString(),
                        JenisMobil = reader["jenisMobil"].ToString(),
                        TanggalProduksi = DateTime.Parse(reader["tanggalProduksi"].ToString()),
                        MerkMobil = reader["merkMobil"].ToString(),
                        Stok = Convert.ToInt32(reader["stok"].ToString()),
                        Harga = Convert.ToInt32(reader["harga"].ToString()),
                        Status = reader["status"].ToString()

                    };
                    mobilList.Add(mobil);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return mobilList;
        }
        public MobilModel getData(int id)
        {
            MobilModel mobilList = new MobilModel();
            try
            {
                string query = "select * from mobil where idMobil=@p1";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", id);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                reader.Read();
                mobilList.Id = Convert.ToInt32(reader["idMobil"].ToString());
                mobilList.NamaMobil = reader["namaMobil"].ToString();
                mobilList.JenisMobil = reader["jenisMobil"].ToString();
                mobilList.TanggalProduksi = DateTime.Parse(reader["tanggalProduksi"].ToString());
                mobilList.MerkMobil = reader["merkMobil"].ToString();
                mobilList.Stok = Convert.ToInt32(reader["stok"].ToString());
                mobilList.Harga = Convert.ToInt32(reader["harga"].ToString());
                mobilList.Status = reader["status"].ToString();

                reader.Close();
                connection.Close();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return mobilList;
        }

        public void insertData(MobilModel mobilList)
        {
            try
            {
                string query = "insert into mobil values(@p1,@p2,@p3,@p4,@p5,@p6,@p7)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", mobilList.NamaMobil);
                command.Parameters.AddWithValue("@p2", mobilList.JenisMobil);
                command.Parameters.AddWithValue("@p3", mobilList.TanggalProduksi);
                command.Parameters.AddWithValue("@p4", mobilList.MerkMobil);
                command.Parameters.AddWithValue("@p5", mobilList.Stok);
                command.Parameters.AddWithValue("@p6", mobilList.Harga);
                command.Parameters.AddWithValue("@p7", "Aktif");

                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void updatetData(MobilModel mobilModel)
        {
            try
            {
                string query = "update mobil " +
                    "set namaMobil = @p2" +
                    ",jenisMobil = @p3" +
                    ",tanggalProduksi = @p4" +
                    ",merkMobil = @p5" +
                    ",stok = @p6" +
                    ",harga = @p7" +
                    ",status = @p8" +
                    " where idMobil = @p1";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", mobilModel.Id);
                command.Parameters.AddWithValue("@p2", mobilModel.NamaMobil);
                command.Parameters.AddWithValue("@p3", mobilModel.JenisMobil);
                command.Parameters.AddWithValue("@p4", mobilModel.TanggalProduksi);
                command.Parameters.AddWithValue("@p5", mobilModel.MerkMobil);
                command.Parameters.AddWithValue("@p6", mobilModel.Stok);
                command.Parameters.AddWithValue("@p7", mobilModel.Harga);
                command.Parameters.AddWithValue("@p8", mobilModel.Status);
                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void DeleteData(int id)
        {
            try
            {
                string query = "UPDATE mobil SET status = 'Tidak Aktif' WHERE idMobil = @p1";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", id);
                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

    }
}
