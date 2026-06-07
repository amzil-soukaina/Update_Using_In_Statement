using System;
using System.Data.SqlClient;


public class Program
{
    static string GetConnection = "Server=.;Database= ContactsDB;User Id= AB; Password=75849";

    struct stContactIds
    {
        public int id1;
        public int id2;
        public int id3;
    }
    static void UpdateUsingInStatment(string FirstName, stContactIds IDs)
    {
        SqlConnection connection = new SqlConnection(GetConnection);
        string query = @"Update Contacts 
                        Set FirstName = @FirstName
                        Where ContactID In ( @id1 , @id2, @id3 )";

        SqlCommand command = new SqlCommand(query, connection);

        command.Parameters.AddWithValue("@FirstName", FirstName);
        command.Parameters.AddWithValue("@id1", IDs.id1);
        command.Parameters.AddWithValue("@id2", IDs.id2);
        command.Parameters.AddWithValue("@id3", IDs.id3);

        try
        {
            connection.Open();
            int AffectedNum = command.ExecuteNonQuery();

            if (AffectedNum > 0)
                Console.WriteLine($" {AffectedNum} Succefully Affected");
            else
                Console.WriteLine("Faild Affected");

            connection.Close();
        }
        catch(Exception ex)
        {
            Console.WriteLine("Error " + ex.Message);
        }
    }
    public struct stContact{
    
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string DateOfBirth { get; set; }
        public int CountryID { get; set; }
    }
    public static void Main()
    {
        stContactIds Ids = new stContactIds();
        Ids.id1 = 8;
        Ids.id2 = 9;
        Ids.id3 = 10;
        UpdateUsingInStatment("Hosam",Ids);
    }
}


