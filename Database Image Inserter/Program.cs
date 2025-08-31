using Microsoft.Data.SqlClient;

namespace Database_Image_Inserter
{
    class Program
    {
        static void Main(string[] args)
        {
            string imagePath = "C:\\Users\\user\\Downloads\\Wixard\\Assets\\2.jpg";
            byte[] imageData = File.ReadAllBytes(imagePath);
            string queryString = $"update [dbo].[contacts] set [Photo] = @imageData WHERE [Id] = 1";
            string connectionString = "Data Source=localhost;Initial Catalog=WixardDB;Integrated Security=True;Encrypt=False";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(queryString, connection);
                command.Parameters.AddWithValue("@imageData", imageData);
                connection.Open();

                try
                {
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }

                Console.WriteLine("Success");
            }
        }
    }
}
