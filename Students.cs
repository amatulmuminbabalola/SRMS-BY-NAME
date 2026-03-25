public class Student(string firstName, string lastName, 
string middleName, string email, string phoneNumber, 
DateTime dateOfBirth, string courseName)
{
    public int Id {get; set;}
    public string FirstName = firstName;
    public string LastName = lastName;
    public string MiddleName = middleName;
    public string Email = email;
    public string PhoneNumber = phoneNumber;
    public DateTime DateOfBirth = dateOfBirth;
    public string CourseName = courseName;
    public string RegistrationNumber {get; set;}
    


    public string PrintStudentDetails()
    {
        return $"Fullname: {FirstName} {LastName} {MiddleName}Email: {Email} Course Registered: {CourseName} RegistrationNumber: {RegistrationNumber}";
    }
}