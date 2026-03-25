using System.Globalization;
using MySql.Data.MySqlClient;

public class StudentManager
{
    const string connectionString = "Server=localhost;Database=srms_db;User ID=root;Password=Etztemilee24;";
    // List<Student> studentDb = new List<Student>();
    int count = 0;
    public void CreateStudent()
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);

        Console.Write("Enter your firstname: ");
        string firstName = Console.ReadLine()!;

        Console.Write("Enter your lastname: ");
        string lastName = Console.ReadLine()!;

        Console.Write("Enter your middlename: ");
        string middleName = Console.ReadLine()!;

        Console.Write("Enter your email: ");
        string email = Console.ReadLine()!;

        Console.Write("Enter your phonenumber: ");
        string phoneNumber = Console.ReadLine()!;

        Console.Write("Enter your prefered course name: ");
        string course = Console.ReadLine()!;

        Console.Write("Enter your date of birth(e.g 15/06/1990): ");
        string dateofBirthString = Console.ReadLine()!;
        var format = "dd/MM/yyyy";
        DateTime dateOfBirth = DateTime.ParseExact(dateofBirthString, format, CultureInfo.InvariantCulture);
        var registrationNumber = GenerateRegNumber(course);
        int age = ValidateStudentAge(dateOfBirth);

        while (age < 18)
        {
            Console.WriteLine("Sorry!, You Cannot proceed due to your minority");
            return;
        }

        string insertQuery = "INSERT INTO students ( RegistrationNumber) VALUES ( @registrationNumber)";
        using MySqlCommand cmd = new MySqlCommand(insertQuery, connection);
        string insertQuery2 = "INSERT INTO students (FirstName, LastName, MiddleName, Email, PhoneNumber, DateOfBirth, CourseName, RegistrationNumber) VALUES (@firstName, @lastName, @middleName, @email, @phoneNumber, @dateOfBirth, @courseName, @registrationNumber)";
        using MySqlCommand command = new MySqlCommand(insertQuery, connection);
        cmd.Parameters.AddWithValue("@firstName", firstName);
        cmd.Parameters.AddWithValue("@lastName", lastName);
        cmd.Parameters.AddWithValue("@middleName", middleName);
        cmd.Parameters.AddWithValue("@email", email);
        cmd.Parameters.AddWithValue("@phoneNumber", phoneNumber);
        cmd.Parameters.AddWithValue("@dateOfBirth", dateOfBirth);
        cmd.Parameters.AddWithValue("@courseName", course);
        cmd.Parameters.AddWithValue("@registrationNumber", registrationNumber);

        connection.Open();
        cmd.ExecuteNonQuery();
        connection.Close();
        count++;
        Console.WriteLine($"{count} student(s) added successfully!");

        return;

    }

    public void ViewAllStudents()
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);

        string selectQuery = "SELECT * FROM students";
        using MySqlCommand cmd = new MySqlCommand(selectQuery, connection);

        connection.Open();
        using MySqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            Console.WriteLine($"ID: {reader["Id"]}, FullName: {reader["FirstName"]} {reader["LastName"]} {reader["MiddleName"]}, RegNo: {reader["RegistrationNumber"]}, Course: {reader["CourseName"]}");
        }
        connection.Close();
    }
    public void RetrieveStudentByRegNumber()
    {

        Console.WriteLine("Enter Your RegistrationNumber : ");
        string regNumber = Console.ReadLine()!;

        using MySqlConnection connection = new MySqlConnection(connectionString);

        string selectQuery = "SELECT * FROM students WHERE RegistrationNumber = @RegistrationNumber";
        using MySqlCommand cmd = new MySqlCommand(selectQuery, connection);

        connection.Open();
        using MySqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            Console.WriteLine($"RegistrationNumber: {reader["RegistrationNumber"]}, FullName: {reader["FirstName"]} {reader["LastName"]} {reader["MiddleName"]}, Course: {reader["CourseName"]}");
        }
        connection.Close();
    }
    public void UpdateStudent()
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);

        Console.WriteLine("Enter your registration number to update: ");
        string regNumber = Console.ReadLine()!;


        Console.WriteLine("Enter your PhoneNomber number to update: ");
        string phoneNumber = Console.ReadLine()!;

        Console.WriteLine("Enter your @Email to update: ");
        string email = Console.ReadLine()!;

        string query = "UPDATE students SET Email = @Email, PhoneNumber = @Phone WHERE RegistrationNumber = @RegNumber";
        using MySqlCommand cmd = new MySqlCommand(query, connection);
        cmd.Parameters.AddWithValue("@RegNumber", regNumber);
        cmd.Parameters.AddWithValue("@Phone", phoneNumber);
        cmd.Parameters.AddWithValue("@Email", email);

        connection.Open();
        int rowsAffected = cmd.ExecuteNonQuery();
        if (rowsAffected > 0)
        {
            Console.WriteLine("Student updated successfully!");
        }
        else
        {
            Console.WriteLine("Student not found.");
        }

        connection.Close();

    }

    public void DeleteStudent()
    {
        using MySqlConnection connection = new MySqlConnection(connectionString);

        Console.Write("Enter Registration Number to delete: ");
        string regNumber = Console.ReadLine()!;

        string query = "DELETE FROM students WHERE RegistrationNumber = @RegNumber";

        using MySqlCommand cmd = new MySqlCommand(query, connection);

        cmd.Parameters.AddWithValue("@RegNumber", regNumber);

        connection.Open();

        int rowsAffected = cmd.ExecuteNonQuery();

        if (rowsAffected > 0)
        {
            Console.WriteLine("Student deleted successfully!");
        }
        else
        {
            Console.WriteLine("Student not found.");
        }

        connection.Close();
    }




    // public void ViewAllStudents()
    // {
    //      using MySqlConnection connection = new MySqlConnection(connectionString);

    //      string selectQuery = "SELECT * FROM students";
    //         using MySqlCommand cmd = new MySqlCommand(selectQuery, connection);

    //         connection.Open();
    //         using MySqlDataReader reader = cmd.ExecuteReader();

    //         while(reader.Read())
    //         {
    //             Console.WriteLine($"ID: {reader["Id"]}, FullName: {reader["FirstName"]} {reader["LastName"]} {reader["MiddleName"]}, RegNo: {reader["RegistrationNumber"]}, Course: {reader["CourseName"]}");
    //         }
    //         connection.Close();
    // }

    private int ValidateStudentAge(DateTime dateOfBirth)
    {
        DateTime today = DateTime.UtcNow;
        int age = today.Year - dateOfBirth.Year;

        if (dateOfBirth.Date > today.AddYears(-age))
        {
            age--;

        }
        return age;
    }
    private string GenerateRegNumber(string courseName)
    {
        string firstLetter = courseName.Substring(0, 1);
        string lastLetter = courseName.Substring(courseName.Length - 1, 1);

        string regNo = $"{firstLetter}{lastLetter}-" + Guid.NewGuid().ToString().Substring(0, 7).Replace("-", "").Trim();
        return regNo.ToUpper();
    }
}