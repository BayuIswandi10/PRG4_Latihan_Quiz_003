using System.Data.Common;
using System.Data.SqlClient;

namespace PRG4_Latihan_Quiz_003.Models
{
    public class Sparepart
    {
        public readonly string connectionString;
        public readonly SqlConnection connection;

        public Sparepart(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
            connection = new SqlConnection(connectionString);
        }
        public List<SparepartModel> GetAllData()
        {
            List<SparepartModel> sparepartList = new List<SparepartModel>();

            try
            {
                string query = "SELECT * FROM sparepart where status = 'Aktif'";
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    SparepartModel sparepart = new SparepartModel()
                    {
                        partNumber = reader["partNumber"].ToString(),
                        partDesc = reader["partDesc"].ToString(),
                        idMobil = Convert.ToInt32(reader["idMobil"]),
                        stok = Convert.ToInt32(reader["stok"]),
                        status = reader["status"].ToString(),
                    };
                    sparepartList.Add(sparepart);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return sparepartList;
        }
        public SparepartModel getData(string id)
        {
            SparepartModel sparepartList = new SparepartModel();
            try
            {
                string query = "select * from sparepart where partNumber=@p1";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", id);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                reader.Read();
                sparepartList.partNumber = reader["partNumber"].ToString();
                sparepartList.partDesc = reader["partDesc"].ToString();
                sparepartList.idMobil = Convert.ToInt32(reader["idMobil"].ToString());
                sparepartList.stok = Convert.ToInt32(reader["stok"].ToString());
                sparepartList.status = reader["status"].ToString();

                reader.Close();
                connection.Close();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return sparepartList;
        }
        public List<MobilModel> GetAllMobil()
        {
            List<MobilModel> mobilList = new List<MobilModel>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT * FROM mobil WHERE status = 'Aktif'";
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    MobilModel mobil = new MobilModel()
                    {
                        Id = Convert.ToInt32(reader["idMobil"].ToString()),
                        NamaMobil = reader["namaMobil"].ToString()
                    };

                    mobilList.Add(mobil);
                }

                reader.Close();
                connection.Close();

            }
            return mobilList;
        }
        public void insertData(SparepartModel sparepartModel)
        {
            try
            {
                string query = "insert into sparepart values(@partNumber,@partDesc,@idMobil,@stok,@status)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@partNumber", sparepartModel.partNumber);
                command.Parameters.AddWithValue("@partDesc", sparepartModel.partDesc);
                command.Parameters.AddWithValue("@idMobil", sparepartModel.idMobil);
                command.Parameters.AddWithValue("@stok", sparepartModel.stok);
                command.Parameters.AddWithValue("@status", "Aktif");

                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public void updateData(SparepartModel sparepartModel)
        {
            try
            {
                string query = "update sparepart " +
                "set partDesc = @p2" +
                ",idMobil = @p3" +
                ",stok = @p4" +
                " Where partNumber = @p1";
                using SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@p1", sparepartModel.partNumber);
                command.Parameters.AddWithValue("@p2", sparepartModel.partDesc);
                command.Parameters.AddWithValue("@p3", sparepartModel.idMobil);
                command.Parameters.AddWithValue("@p4", sparepartModel.stok);
                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void deleteData(string id)
        {
            try
            {
                string query = "update sparepart SET status = 'Tidak Aktif' where partNumber= @p1 ";
                using SqlCommand command = new SqlCommand(query, connection);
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
